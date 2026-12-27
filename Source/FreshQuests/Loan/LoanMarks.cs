using RimWorld.Planet;
using Verse;

namespace FreshQuests.Loan
{
    /// <summary>Draws the question mark above whoever has come about a loan. RimWorld adds one of these to every map by itself.</summary>
    public class LoanMarks : MapComponent
    {
        public LoanMarks(Map map) : base(map)
        {
        }

        public override void MapComponentUpdate()
        {
            if (map != Find.CurrentMap || WorldRendererUtility.WorldSelected)
            {
                return;
            }
            foreach (QuestPart_Loan part in QuestPart_Loan.Ongoing())
            {
                if (part.Visitor?.MapHeld == map && part.CanTalkNow)
                {
                    QuestMark.Draw(part.Visitor);
                }
            }
        }
    }
}
