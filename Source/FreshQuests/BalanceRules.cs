using System;

namespace FreshQuests
{
    /// <summary>
    /// How likely this mod's quests should be, whatever else is in the game. Free of RimWorld code, so that the unit
    /// tests can run it. DESIGN.md explains why.
    /// </summary>
    public static class BalanceRules
    {
        /// <summary>The chance that a trader caravan normally brings a gambler, if there's room for one.</summary>
        public const float NormalGamblerChance = 0.5f;

        /// <summary>The range of the slider in the mod settings, where 1 is normal.</summary>
        public const float LeastOften = 0.5f;
        public const float MostOften = 10f;
        public const float OftenStep = 0.5f;

        /// <summary>
        /// What one of this mod's quests should weigh when the game picks from the random pool. Normally that's as much as
        /// the likeliest other quest, so that none of mine stands out.
        /// </summary>
        /// <param name="likeliest">What the likeliest other quest that could come weighs now.</param>
        /// <param name="defWeight">The weight in the quest's def. A quest that should be rarer than the rest can have less than 1.</param>
        /// <param name="howOften">The slider in the mod settings.</param>
        public static float TargetWeight(float likeliest, float defWeight, float howOften) => likeliest * defWeight * howOften;

        public static float GamblerChance(float howOften) => Math.Min(1f, NormalGamblerChance * howOften);
    }
}
