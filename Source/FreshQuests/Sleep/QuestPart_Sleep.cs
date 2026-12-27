using System.Collections.Generic;
using System.Linq;
using System.Text;
using FreshQuests.Loan;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FreshQuests.Sleep
{
    /// <summary>
    /// Runs the study: keeps track of who was studied, and goes over the night's dreams each morning. The researcher is a
    /// temporary colonist while they stay, like the guests in the game's own quests.
    /// </summary>
    public class QuestPart_Sleep : QuestPartActivable
    {
        private const int CheckInterval = 250;

        public Pawn researcher;

        /// <summary>Where they come from. Their own faction is the player's while they stay.</summary>
        public Faction faction;

        /// <summary>Decides what turns up, so that reloading a save doesn't change it.</summary>
        public int seed;

        /// <summary>The dream that everyone shares. It's picked when the quest is accepted.</summary>
        private SleepDreamDef dream;

        /// <summary>How many parts of the dream the player has heard. A night when nobody is studied doesn't use one up.</summary>
        private int dreamParts;

        private int nightsDone;
        private int nextMorningTick = -1;
        private int paid;

        /// <summary>The thing IDs of the colonists who were studied since the last morning.</summary>
        private List<int> studied = new List<int>();

        /// <summary>The thing IDs of the colonists this study revealed a trait of.</summary>
        private List<int> revealed = new List<int>();

        private static int Now => Find.TickManager.TicksGame;

        private int EndTick => nextMorningTick + ((SleepRules.Nights - nightsDone - 1) * GenDate.TicksPerDay);

        private bool HeardWholeDream => dream != null && dreamParts >= dream.nights.Count;

        private bool IsMidDream => dreamParts > 0 && !HeardWholeDream;

        /// <summary>What the researcher says when asked about ending the study.</summary>
        public string AskText => (IsMidDream ? "FQ_SleepAskMidDream" : "FQ_SleepAsk").Translate(researcher.Named("PAWN")).Resolve();

        /// <summary>What they say if it ends early.</summary>
        public string GoodbyeText => (IsMidDream ? "FQ_SleepGoodbyeMidDream" : "FQ_SleepGoodbye").Translate(researcher.Named("PAWN"), Remark(dream?.unfinished)).Resolve();

        public string ProgressText => "FQ_SleepProgress".Translate(nightsDone, SleepRules.Nights, paid, revealed.Count);

        public override string DescriptionPart => State == QuestPartState.Enabled && !quest.Historical ? ProgressText : null;

        public override string ExpiryInfoPart => quest.Historical ? null : "FQ_SleepEndsIn".Translate((EndTick - Now).ToStringTicksToPeriod());

        public override string ExpiryInfoPartTip => "FQ_SleepEndsOn".Translate(GenDate.DateFullStringWithHourAt(GenDate.TickGameToAbs(EndTick), QuestUtility.GetLocForDates()));

        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                if (researcher != null)
                {
                    yield return researcher;
                }
            }
        }

        public bool CanTalkNow => quest.State == QuestState.Ongoing
            && researcher is { Dead: false, Spawned: true, Downed: false }
            && researcher.CanCasuallyInteractNow(canInteractWhileDrafted: true)
            && !researcher.HostileTo(Faction.OfPlayer);

        /// <summary>The ongoing quest where this person is the researcher, if there is one.</summary>
        public static QuestPart_Sleep For(Pawn pawn) => Ongoing().FirstOrDefault(p => p.researcher == pawn);

        public static IEnumerable<QuestPart_Sleep> Ongoing() => All().Where(p => p.quest.State == QuestState.Ongoing);

        /// <summary>The thing IDs of everyone a study has ever revealed a trait of. Nobody has a second one to find.</summary>
        public static HashSet<int> EveryoneRevealed() => All().SelectMany(p => p.revealed).ToHashSet();

        private static IEnumerable<QuestPart_Sleep> All()
        {
            return Find.QuestManager.QuestsListForReading
                .Where(q => q.root == FreshQuestsDefOf.FQ_Sleep)
                .SelectMany(q => q.PartsListForReading)
                .OfType<QuestPart_Sleep>();
        }

        /// <summary>The colonists who can take part. Children are left out, because they're still growing into their traits.</summary>
        public static IEnumerable<Pawn> SubjectsOn(Map map)
        {
            return map.mapPawns.FreeColonistsSpawned.Where(p => !p.IsQuestLodger() && p.DevelopmentalStage.Adult() && p.needs?.rest != null && p.story?.traits != null);
        }

        /// <summary>Whether someone is really asleep, and not only unconscious.</summary>
        public static bool IsAsleep(Pawn pawn) => pawn.jobs?.curDriver?.asleep == true;

        public override bool QuestPartReserves(Pawn p) => p == researcher;

        protected override void Enable(SignalArgs receivedArgs)
        {
            base.Enable(receivedArgs);
            dream = SleepDreamDef.Pick(All().Where(p => p != this).Select(p => p.dream));
            if (researcher.MapHeld is { } map)
            {
                KeepHoursFor(map);
                PlanMorning(map);
            }
        }

        public override void QuestPartTick()
        {
            if (Now % CheckInterval != 0 || researcher?.MapHeld is not { } map)
            {
                return;
            }
            if (nextMorningTick < 0)
            {
                PlanMorning(map);
            }
            if (Now >= nextMorningTick)
            {
                GoOverNotes(map, revealAll: false);
            }
        }

        public override string ExtraInspectString(ISelectable target) => target == researcher ? "FQ_SleepEndsIn".Translate((EndTick - Now).ToStringTicksToPeriod()).Resolve() : null;

        /// <summary>For testing: brings the next morning forward to now, as if everyone had been studied.</summary>
        public void SkipToMorning(bool revealAll)
        {
            if (researcher?.MapHeld is { } map)
            {
                studied = SubjectsOn(map).Select(p => p.thingIDNumber).ToList();
                GoOverNotes(map, revealAll);
            }
        }

        /// <summary>Sends the researcher home before the study is done. The player keeps what they've been paid.</summary>
        public void EndEarly() => Finish(paid > 0 ? QuestEndOutcome.Success : QuestEndOutcome.Unknown);

        /// <summary>For testing: starts a different dream from the beginning.</summary>
        public void ChangeDream(SleepDreamDef other)
        {
            dream = other;
            dreamParts = 0;
        }

        public bool WasStudied(Pawn pawn) => studied.Contains(pawn.thingIDNumber);

        public void Notify_Studied(Pawn pawn)
        {
            if (!WasStudied(pawn))
            {
                studied.Add(pawn.thingIDNumber);
            }
        }

        /// <summary>Gives the researcher a schedule that has them up while the colony sleeps.</summary>
        private void KeepHoursFor(Map map)
        {
            if (researcher.timetable is not { } timetable)
            {
                return;
            }
            var schedules = SubjectsOn(map).Select(p => p.timetable).Where(t => t != null).ToList();
            int bedHour = SleepRules.BedHour(hour => schedules.Count(t => t.GetAssignment(hour) == TimeAssignmentDefOf.Sleep));
            for (int hour = 0; hour < GenDate.HoursPerDay; hour++)
            {
                timetable.SetAssignment(hour, SleepRules.IsInBed(hour, bedHour) ? TimeAssignmentDefOf.Sleep : TimeAssignmentDefOf.Anything);
            }
        }

        private void PlanMorning(Map map) => nextMorningTick = Now + SleepRules.TicksToMorning(GenLocalDate.HourFloat(map));

        /// <summary>What everyone dreamed last night, to add to the letter. The dream itself is in italics, to set it apart.</summary>
        private string NextPartOfDream()
        {
            if (dream == null || HeardWholeDream)
            {
                return "";
            }
            string intro = dreamParts == 0 ? "FQ_SleepDreamBegins" : dreamParts < dream.nights.Count - 1 ? "FQ_SleepDreamGoesOn" : "FQ_SleepDreamEnds";
            return "\n\n" + intro.Translate(researcher.Named("PAWN")).Resolve() + "\n\n<i>" + dream.nights[dreamParts++] + "</i>";
        }

        /// <summary>What the researcher says or does about the dream, to put inside a longer text.</summary>
        private NamedArgument Remark(string text) => (text ?? "").Formatted(researcher.Named("PAWN")).Resolve().Named("REMARK");

        /// <summary>Pays for the night, and tells the player what turned up.</summary>
        private void GoOverNotes(Map map, bool revealAll)
        {
            var known = EveryoneRevealed();
            var unknown = SubjectsOn(map).Where(p => WasStudied(p) && !known.Contains(p.thingIDNumber)).ToList();
            float chance = revealAll ? 1f : SleepRules.RevealChance(unknown.Count);
            string sharedDream = studied.Count > 0 ? NextPartOfDream() : "";
            var findings = new StringBuilder();
            var lookTargets = new List<Pawn>();
            foreach (Pawn dreamer in unknown)
            {
                if (TryReveal(dreamer, chance) is { } finding)
                {
                    findings.Append("\n\n").Append(finding);
                    lookTargets.Add(dreamer);
                }
            }
            int studiedCount = studied.Count;
            int pay = SleepRules.PayFor(studiedCount);
            ColonySilver.Place(ThingDefOf.Silver, pay, researcher.PositionHeld, map);
            paid += pay;
            nightsDone++;
            studied.Clear();
            PlanMorning(map);

            bool done = nightsDone >= SleepRules.Nights;
            string key = studiedCount == 0 ? "FQ_SleepNobodyStudied" : lookTargets.Count == 0 ? "FQ_SleepNothingFound" : "FQ_SleepFound";
            string personal = findings.Length > 0 ? "\n\n" + "FQ_SleepPersonal".Translate(researcher.Named("PAWN")).Resolve() : "";
            string next = !done ? "FQ_SleepAnotherNight" : HeardWholeDream ? "FQ_SleepDoneWithDream" : "FQ_SleepDone";
            TaggedString text = key.Translate(researcher.Named("PAWN"), studiedCount.Named("STUDIED"), pay.Named("SILVER"))
                + sharedDream + personal + findings.ToString()
                + "\n\n" + next.Translate(researcher.Named("PAWN"), (SleepRules.Nights - nightsDone).Named("NIGHTS"), SleepRules.FinishedGoodwill.Named("GOODWILL"), Remark(dream?.finished));
            if (lookTargets.Count == 0)
            {
                lookTargets.Add(researcher);
            }
            Find.LetterStack.ReceiveLetter("FQ_SleepLetterLabel".Translate(nightsDone), text, LetterDefOf.NeutralEvent, lookTargets, faction, quest);
            if (done)
            {
                Finish(QuestEndOutcome.Success);
                faction?.TryAffectGoodwillWith(Faction.OfPlayer, SleepRules.FinishedGoodwill, reason: HistoryEventDefOf.QuestGoodwillReward);
            }
        }

        /// <summary>Maybe gives someone a trait, chosen the way the game chooses them for new people, so it's never one they have or that conflicts.</summary>
        /// <returns>What to tell the player, or null if nothing turned up.</returns>
        private string TryReveal(Pawn dreamer, float chance)
        {
            Rand.PushState(Gen.HashCombineInt(Gen.HashCombineInt(seed, dreamer.thingIDNumber), nightsDone));
            try
            {
                if (!Rand.Chance(chance) || PawnGenerator.GenerateTraitsFor(dreamer, 1, growthMomentTrait: true).FirstOrDefault() is not { } trait)
                {
                    return null;
                }
                string personalDream = DreamText.For(dreamer, trait);
                dreamer.story.traits.GainTrait(trait);
                revealed.Add(dreamer.thingIDNumber);
                return personalDream + "\n\n" + "FQ_SleepTrait".Translate(dreamer.Named("PAWN"), trait.Label.Named("TRAIT")).Resolve() + "\n" + trait.TipString(dreamer);
            }
            finally
            {
                Rand.PopState();
            }
        }

        private void Finish(QuestEndOutcome outcome)
        {
            SendHome();
            quest.End(outcome, sendLetter: false, playSound: false);
        }

        private void SendHome() => LeaveQuestPartUtility.MakePawnsLeave(new List<Pawn> { researcher }, sendLetter: false, quest, wakeUp: true);

        /// <summary>Sends the researcher home if they're still staying.</summary>
        public override void Cleanup()
        {
            base.Cleanup();
            if (researcher is { Dead: false } && researcher.Faction == Faction.OfPlayer)
            {
                SendHome();
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref researcher, "researcher");
            Scribe_References.Look(ref faction, "faction");
            Scribe_Values.Look(ref seed, "seed");
            Scribe_Defs.Look(ref dream, "dream");
            Scribe_Values.Look(ref dreamParts, "dreamParts");
            Scribe_Values.Look(ref nightsDone, "nightsDone");
            Scribe_Values.Look(ref nextMorningTick, "nextMorningTick", -1);
            Scribe_Values.Look(ref paid, "paid");
            Scribe_Collections.Look(ref studied, "studied", LookMode.Value);
            Scribe_Collections.Look(ref revealed, "revealed", LookMode.Value);
            studied ??= new List<int>();
            revealed ??= new List<int>();
        }

        public override void Notify_FactionRemoved(Faction faction)
        {
            if (this.faction == faction)
            {
                this.faction = null;
            }
        }

        public override void ReplacePawnReferences(Pawn replace, Pawn with)
        {
            if (researcher == replace)
            {
                researcher = with;
            }
        }
    }
}
