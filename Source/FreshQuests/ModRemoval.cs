using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace FreshQuests
{
    /// <summary>
    /// Clears everything of this mod's out of the current game, so that the player can save it and then turn the mod off.
    /// It finds things by which mod they're from, so most of what a new quest adds is covered too.
    /// </summary>
    public static class ModRemoval
    {
        private static ModContentPack Mod => FreshQuestsDefOf.FQ_Gambler.modContentPack;

        /// <summary>Whether the current game is ready for the mod to be turned off. Loading a game with the mod on undoes it.</summary>
        public static bool IsPrepared => Current.Game.GetComponent<StoryHistory>() == null;

        /// <summary>While a gravship flies, what's aboard isn't on any map, so it can't be found.</summary>
        public static bool IsGravshipFlying => WorldComponent_GravshipController.CutsceneInProgress || Find.WorldObjects.AllWorldObjects.Any(o => o is Gravship);

        /// <summary>The order matters: ending a quest sends its visitors home, which needs the quest to still be there.</summary>
        public static void Prepare()
        {
            EndQuests();
            StopFeuds();
            // Copied before anything is destroyed.
            List<Thing> things = AllThings();
            foreach (Pawn pawn in things.OfType<Pawn>())
            {
                Forget(pawn);
            }
            RemoveBills();
            foreach (Thing thing in things.Where(t => !t.Destroyed && IsOurs(t)))
            {
                thing.Destroy();
            }
            ClearStorage(things);
            RewriteHistory(things);
            // What the storyteller has picked lately, which it avoids picking again.
            foreach (IIncidentTarget target in Find.Maps.Cast<IIncidentTarget>().Append(Find.World).Concat(Find.WorldObjects.Caravans))
            {
                target.StoryState.RecentRandomQuests.RemoveAll(IsOurs);
            }
            // Last, because the rest might use them. The game makes new ones if it's loaded with the mod on.
            Current.Game.components.RemoveAll(IsOurClass);
            foreach (Map map in Find.Maps)
            {
                map.components.RemoveAll(IsOurClass);
            }
        }

        private static bool IsOurs(Def def) => def != null && def.modContentPack == Mod;

        private static bool IsOurs(Thing thing)
        {
            return IsOurs(thing.GetInnerIfMinified()?.def) || (thing is UnfinishedThing unfinished && IsOurs(unfinished.Recipe));
        }

        /// <summary>Includes the game's own jobs, such as working on one of this mod's bills or hauling one of its items.</summary>
        private static bool IsOurs(Job job)
        {
            var targets = new[] { job.targetA, job.targetB, job.targetC }.Concat(job.targetQueueA ?? []).Concat(job.targetQueueB ?? []);
            return IsOurs(job.def) || IsOurs(job.bill?.recipe) || IsOurs(job.quest?.root) || targets.Any(t => t.Thing != null && IsOurs(t.Thing));
        }

        private static bool IsOurClass(object thing) => thing?.GetType().Assembly == typeof(ModRemoval).Assembly;

        private static void EndQuests()
        {
            foreach (Quest quest in Find.QuestManager.QuestsListForReading.Where(q => IsOurs(q.root)).ToList())
            {
                if (!quest.Historical)
                {
                    quest.End(QuestEndOutcome.Unknown, sendLetter: false, playSound: false);
                }
                Find.QuestManager.Remove(quest);
                // Letters and messages stay in the history, but can't lead to a quest that's gone.
                foreach (IArchivable item in Find.Archive.ArchivablesListForReading.Concat(Find.LetterStack.LettersListForReading))
                {
                    if (item is ChoiceLetter letter && letter.quest == quest)
                    {
                        letter.quest = null;
                    }
                    else if (item is Message message && message.quest == quest)
                    {
                        message.quest = null;
                    }
                }
            }
        }

        /// <summary>A feud carries on after its quest. Without the mod, nobody in it would know what to do.</summary>
        private static void StopFeuds()
        {
            foreach (Map map in Find.Maps)
            {
                foreach (Lord lord in map.lordManager.lords.Where(l => IsOurClass(l.LordJob)).ToList())
                {
                    List<Pawn> pawns = lord.ownedPawns.ToList();
                    map.lordManager.RemoveLord(lord);
                    LordMaker.MakeNewLord(lord.faction, new LordJob_ExitMapBest(LocomotionUrgency.Jog, canDig: true, canDefendSelf: true), map, pawns);
                    foreach (Pawn pawn in pawns.Where(p => p.Spawned && !p.Downed))
                    {
                        pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
                    }
                }
            }
        }

        /// <summary>Everything in the game, including what's packed up, carried, or in a caravan, or belongs to somebody who has left.</summary>
        private static List<Thing> AllThings()
        {
            IEnumerable<IThingHolder> holders = Find.Maps.Cast<IThingHolder>().Append(Find.World).Concat(Find.WorldPawns.AllPawnsAliveOrDead);
            return holders.SelectMany(h => ThingOwnerUtility.GetAllThingsRecursively(h)).Concat(Find.WorldPawns.AllPawnsAliveOrDead).Distinct().ToList();
        }

        /// <summary>Stops them doing anything for a quest, and takes away the moods that quests gave them.</summary>
        private static void Forget(Pawn pawn)
        {
            pawn.jobs?.jobQueue?.RemoveAll(pawn, IsOurs);
            if (pawn.CurJob != null && IsOurs(pawn.CurJob))
            {
                // They find something else to do once the game is unpaused. Anything sooner might involve this mod again.
                pawn.jobs.EndCurrentJob(JobCondition.InterruptForced, startNewJob: false);
            }
            if (pawn.interactions != null)
            {
                // Remembers the last thing they talked about.
                ReplaceDefs(pawn.interactions);
            }
            if (pawn.needs?.mood?.thoughts?.memories is { } memories)
            {
                foreach (ThoughtDef thought in memories.Memories.Select(m => m.def).Where(IsOurs).Distinct().ToList())
                {
                    memories.RemoveMemoriesOfDef(thought);
                }
            }
        }

        /// <summary>
        /// Takes this mod out of what the game remembers. The social log can do without a talk about posing. But the
        /// colony's own art can show somebody making a visitor sculpture, and wounds can lead to a line in the combat log
        /// about a sculpture that was in the way. Those stay, and are about something ordinary instead.
        /// </summary>
        private static void RewriteHistory(List<Thing> things)
        {
            Find.PlayLog.AllEntries.RemoveAll(e => DefFields(e).Any(f => IsOurs((Def)f.GetValue(e))));
            foreach (LogEntry entry in Find.BattleLog.Battles.SelectMany(b => b.Entries))
            {
                ReplaceDefs(entry);
            }
            // Shots in the air know what cover they might hit.
            foreach (Projectile projectile in things.OfType<Projectile>())
            {
                ReplaceDefs(projectile);
            }
            foreach (Tale tale in Find.TaleManager.AllTalesListForReading)
            {
                object about = tale switch
                {
                    Tale_SinglePawnAndDef t => t.defData,
                    Tale_DoublePawnAndDef t => t.defData,
                    Tale_SinglePawnAndThing t => t.thingData,
                    _ => null,
                };
                if (about != null)
                {
                    ReplaceDefs(about);
                }
            }
        }

        /// <summary>Makes something that refers to one of this mod's items refer to the closest thing in the game, and anything else of this mod's to nothing.</summary>
        private static void ReplaceDefs(object holder)
        {
            foreach (FieldInfo field in DefFields(holder))
            {
                if (field.GetValue(holder) is Def def && IsOurs(def))
                {
                    field.SetValue(holder, def is ThingDef thing ? ClosestTo(thing) : null);
                }
            }
        }

        private static ThingDef ClosestTo(ThingDef ours) => DefDatabase<ThingDef>.GetNamed(ours.IsArt ? "SculptureSmall" : "AncientSmallCrate");

        /// <summary>Every field that can refer to a def, including the ones that the game keeps to itself.</summary>
        private static IEnumerable<FieldInfo> DefFields(object holder)
        {
            for (Type type = holder.GetType(); type != null; type = type.BaseType)
            {
                foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (typeof(Def).IsAssignableFrom(field.FieldType))
                    {
                        yield return field;
                    }
                }
            }
        }

        private static void RemoveBills()
        {
            foreach (Bill bill in BillUtility.GlobalBills().Where(b => IsOurs(b.recipe)).ToList())
            {
                bill.billStack?.Delete(bill);
            }
        }

        /// <summary>Stockpiles, shelves, and bills save the name of every item they allow, even if there aren't any.</summary>
        private static void ClearStorage(List<Thing> things)
        {
            var ours = DefDatabase<ThingDef>.AllDefs.Where(IsOurs).ToList();
            var storage = things.Where(t => !t.Destroyed).Select(t => t.GetInnerIfMinified()).ToList();
            // A shelf in a group uses the group's settings, but still saves its own, so this includes both. So does the plan
            // for a shelf that isn't built yet.
            var filters = Find.Maps.SelectMany(m => m.zoneManager.AllZones).OfType<IStoreSettingsParent>()
                .Concat(storage.OfType<IStoreSettingsParent>())
                .Select(s => s.GetStoreSettings())
                .Concat(storage.OfType<IStorageGroupMember>().Select(m => m.ThingStoreSettings))
                .Select(s => s?.filter)
                .Concat(BillUtility.GlobalBills().Select(b => b.ingredientFilter))
                .Where(f => f != null).Distinct().ToList();
            foreach (ThingFilter filter in filters)
            {
                foreach (ThingDef def in ours)
                {
                    filter.SetAllow(def, allow: false);
                }
            }
        }
    }
}
