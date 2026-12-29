using System.Text.RegularExpressions;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>Checks that every quest's stories share.</summary>
    internal static class StoryText
    {
        /// <summary>
        /// The game capitalizes a pronoun after a full stop, but not at the very start of the text, or after a
        /// quotation mark.
        /// </summary>
        /// <param name="text">A part of a story.</param>
        /// <param name="person">The only person that the game fills in there.</param>
        /// <param name="isWholeSentence">False if it goes in the middle of one.</param>
        public static void AssertCanBeFilledIn(string text, string person = "PAWN", bool isWholeSentence = true)
        {
            Assert.All(Regex.Matches(text, @"\{([^}]*)\}"), m => Assert.Matches($"^{person}_(nameDef|pronoun|objective|possessive)$", m.Groups[1].Value));
            if (isWholeSentence)
            {
                Assert.DoesNotMatch(@"(^|[.!?]"" )\{\w+_(pronoun|objective|possessive)\}", text);
            }
        }
    }
}
