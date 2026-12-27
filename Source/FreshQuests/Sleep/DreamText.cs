using RimWorld;
using Verse;
using Verse.Grammar;

namespace FreshQuests.Sleep
{
    /// <summary>Writes the dream that gave a trait away. The words are in the FQ_SleepDreams rules.</summary>
    public static class DreamText
    {
        public static string For(Pawn dreamer, Trait trait)
        {
            var request = default(GrammarRequest);
            request.Includes.Add(FreshQuestsDefOf.FQ_SleepDreams);
            request.Rules.AddRange(GrammarUtility.RulesForPawn("DREAMER", dreamer, request.Constants, addRelationInfoSymbol: false));
            request.Constants.Add("trait", trait.def.defName);
            request.Constants.Add("degree", trait.Degree.ToString());
            return GrammarResolver.Resolve("dream", request);
        }
    }
}
