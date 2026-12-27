using RimWorld;
using Verse;
using Verse.Grammar;

namespace FreshQuests.Sculpture
{
    /// <summary>
    /// Writes a sculpture's title and description, which are about the visitor instead of a random event. The
    /// words are in the FQ_SculptureArt rules, and end with the same remarks on style as the game's other art.
    /// </summary>
    public static class SculptureText
    {
        public static string Title(QuestPart_Sculpture part) => GenText.CapitalizeAsTitle(GrammarResolver.Resolve("r_art_name", RequestFor(part)));

        /// <param name="part">The visitor's quest.</param>
        /// <param name="quality">Better work gets a better description.</param>
        public static string Description(QuestPart_Sculpture part, QualityCategory quality)
        {
            GrammarRequest request = RequestFor(part);
            request.Constants.Add("quality", ((int)quality).ToString());
            return GrammarResolver.Resolve("r_art_description", request);
        }

        private static GrammarRequest RequestFor(QuestPart_Sculpture part)
        {
            var request = default(GrammarRequest);
            request.Includes.Add(FreshQuestsDefOf.FQ_SculptureArt);
            request.Includes.Add(RulePackDefOf.ArtDescriptionUtility_Global);
            request.Rules.AddRange(GrammarUtility.RulesForPawn("SITTER", part.visitor, request.Constants, addRelationInfoSymbol: false, addTags: false));
            request.Rules.Add(new Rule_String("HOME_name", part.faction?.Name ?? part.visitor.Faction.Name));
            // What they really talked about comes up more often than the other topics.
            request.Rules.Add(new Rule_String($"topic(p=6)->{part.story.topic.Formatted(part.visitor.Named("PAWN")).Resolve()}"));
            return request;
        }
    }
}
