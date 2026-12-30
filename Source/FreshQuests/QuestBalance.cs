using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>
    /// Sets how much this mod's quests weigh in RimWorld's random pool, so that each is as likely as the likeliest other
    /// quest, whatever the expansions and other mods add. It only reads the other quests. <see cref="BalanceRules"/> has the numbers.
    /// RimWorld adds one of these to every game by itself. There's nothing to save, because it works everything out again.
    /// </summary>
    public class QuestBalance : GameComponent
    {
        /// <summary>How often the storyteller can offer a quest, in ticks.</summary>
        private const int StorytellerInterval = 1000;

        /// <summary>
        /// When to work in each of those intervals. The storyteller's turn is at 0, and is slow when it picks a quest. Most
        /// other scheduled work, in the game and in mods, is on a multiple of 60 or 250 ticks, and this never is.
        /// </summary>
        private const int QuietTick = 537;
        private const int IntervalsPerDay = GenDate.TicksPerDay / StorytellerInterval;

        /// <summary>
        /// How long checking a quest can take, in milliseconds, before it's too slow to do again during play. It's well
        /// under the 16 that the game has to draw each frame. Slow ones mostly search the world for a place, and rarely
        /// change their answer.
        /// </summary>
        private const double SlowCheck = 5;

        /// <summary>What each quest weighs in its def. The game only has one place for the weight, so it has to be kept.</summary>
        private static readonly Dictionary<QuestScriptDef, float> DefWeights = new();

        /// <summary>The quests in the pool, starting with the one that was checked the longest ago. Broken and slow ones are left out.</summary>
        private readonly Queue<QuestScriptDef> toCheck = new();

        /// <summary>The quests that could run when they were last checked.</summary>
        private readonly HashSet<QuestScriptDef> canRun = new();

        /// <summary>How long each quest took to check last time, in milliseconds.</summary>
        private readonly Dictionary<QuestScriptDef, double> checkTimes = new();

#pragma warning disable IDE0060 // The game only makes one with a constructor like this.
        public QuestBalance(Game game)
        {
        }
#pragma warning restore IDE0060

        private static float Points => StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.GiveQuest, Find.World).points;

        private static bool IsOurs(QuestScriptDef quest) => quest.modContentPack == FreshQuestsDefOf.FQ_Gambler.modContentPack;

        /// <summary>
        /// Checks every quest while the loading screen is still up. Working out if a quest can run can mean searching the
        /// world for a place, so doing them all during play would be a noticeable pause.
        /// </summary>
        public override void FinalizeInit() => LongEventHandler.ExecuteWhenFinished(CheckAll);

        /// <summary>Checks one or two quests at a time, so that each quick one is checked at least once a day.</summary>
        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % StorytellerInterval != QuietTick)
            {
                return;
            }
            float points = Points;
            for (int i = (toCheck.Count + IntervalsPerDay - 1) / IntervalsPerDay; i > 0; i--)
            {
                CheckNext(points);
            }
            SetWeights(points);
        }

        /// <summary>Works everything out again now.</summary>
        public void CheckAll()
        {
            toCheck.Clear();
            canRun.Clear();
            checkTimes.Clear();
            foreach (QuestScriptDef quest in DefDatabase<QuestScriptDef>.AllDefs.Where(q => q.IsRootRandomSelected))
            {
                toCheck.Enqueue(quest);
            }
            float points = Points;
            for (int i = toCheck.Count; i > 0; i--)
            {
                CheckNext(points);
            }
            SetWeights(points);
        }

        /// <summary>For when the player changes the settings. Those only affect this mod's quests, so the rest can wait their turn.</summary>
        public void CheckOurs()
        {
            float points = Points;
            foreach (QuestScriptDef quest in DefDatabase<QuestScriptDef>.AllDefs.Where(q => IsOurs(q) && q.IsRootRandomSelected))
            {
                Check(quest, points);
            }
            SetWeights(points);
        }

        private void CheckNext(float points)
        {
            QuestScriptDef quest = toCheck.Dequeue();
            if (Check(quest, points))
            {
                toCheck.Enqueue(quest);
            }
        }

        /// <summary>Notes whether a quest can run now. Returns false if it's broken or slow, and shouldn't be checked again during play.</summary>
        private bool Check(QuestScriptDef quest, float points)
        {
            canRun.Remove(quest);
            // Some quests pick things at random to see if they can run, which shouldn't change what happens in the game.
            Rand.PushState();
            var time = Stopwatch.StartNew();
            try
            {
                if (quest.CanRun(points, Find.World))
                {
                    canRun.Add(quest);
                }
                return time.Elapsed.TotalMilliseconds < SlowCheck;
            }
            catch (Exception)
            {
                // It's from another mod. The game has logged it, and would every day if this kept checking.
                return false;
            }
            finally
            {
                checkTimes[quest] = time.Elapsed.TotalMilliseconds;
                Rand.PopState();
            }
        }

        /// <summary>
        /// The game's own function includes everything that affects a quest's chances, such as coming up recently. With
        /// Royalty, it also takes up to 99% off a quest that can't give royal favor when none has for a while. Working
        /// from the result cancels that for this mod's quests, and not for any others.
        /// </summary>
        private void SetWeights(float points)
        {
            float likeliest = canRun.Where(q => !IsOurs(q) && !q.rootIncreasesPopulation).Select(q => Weight(q, points)).DefaultIfEmpty().Max();
            foreach (QuestScriptDef quest in DefDatabase<QuestScriptDef>.AllDefs.Where(q => IsOurs(q) && q.IsRootRandomSelected))
            {
                DefWeights.TryAdd(quest, quest.rootSelectionWeight);
                quest.rootSelectionWeight = DefWeights[quest];
                float now = Weight(quest, points);
                // It's 0 if the quest can't come yet. A def's weight must never be 0, because that takes it out of the pool.
                if (now > 0f && likeliest > 0f)
                {
                    quest.rootSelectionWeight *= BalanceRules.TargetWeight(likeliest, DefWeights[quest], FreshQuestsMod.Settings.HowOften) / now;
                }
            }
        }

        private static float Weight(QuestScriptDef quest, float points) => NaturalRandomQuestChooser.GetNaturalRandomSelectionWeight(quest, points, Find.World.StoryState);

        /// <summary>For testing: what could come now, with the weights that the storyteller would use, and what was slow to check.</summary>
        public string Describe()
        {
            float points = Points;
            var pool = canRun.Where(q => !q.rootIncreasesPopulation).Select(q => (Quest: q, Weight: Weight(q, points))).Where(q => q.Weight > 0f).OrderByDescending(q => q.Weight).ToList();
            float total = pool.Sum(q => q.Weight);
            string likeliest = pool.Where(q => !IsOurs(q.Quest)).Select(q => q.Quest.defName).FirstOrDefault() ?? "nothing";
            return $"The likeliest quest that isn't a Fresh Quest is {likeliest}. The slider is at {FreshQuestsMod.Settings.HowOften:0.#}x, so each Fresh Quest aims for {FreshQuestsMod.Settings.HowOften:0.#} times its weight. Quests that add colonists are drawn separately.\n\n"
                + "Each quest's chance of being the next one drawn from the random pool, and its weight, which only means something next to the others:\n"
                + string.Join("\n", pool.Select(q => $"{q.Quest.defName}: {(q.Weight / total).ToStringPercent("0.#")} (weight {q.Weight:0.###})"))
                + $"\n\nChecking all {checkTimes.Count} quests took {checkTimes.Values.Sum():0.0} ms. The game remembers the answers until time passes, so unpause before measuring again. The slowest were:\n"
                + string.Join("\n", checkTimes.OrderByDescending(c => c.Value).Take(10).Select(c => $"{c.Key.defName}: {c.Value:0.0} ms"));
        }
    }
}
