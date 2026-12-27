using RimWorld;
using Verse;

namespace FreshQuests.Loan
{
    /// <summary>
    /// The sealed case. It knows what's inside it, because it can outlast the quest. The game's own usable item
    /// code does the rest: the option to open it, the confirmation, and the work.
    /// </summary>
    public class CompLoanCase : CompUseEffect
    {
        public CaseContents contents;

        /// <summary>The loan it's security for, or null if that's over.</summary>
        private QuestPart_Loan Loan => QuestPart_Loan.For(parent);

        public override TaggedString ConfirmMessage(Pawn p)
        {
            return Loan is { } loan ? "FQ_LoanOpenConfirm".Translate(loan.lent, loan.borrower.Named("PAWN")) : null;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (contents == null)
            {
                return;
            }
            QuestPart_Loan loan = Loan;
            Map map = parent.MapHeld;
            IntVec3 position = parent.PositionHeld;
            TaggedString text = "FQ_LoanOpened".Translate(usedBy.Named("PAWN"), contents.Description.Named("INSIDE"));
            if (loan != null)
            {
                text += "\n\n" + "FQ_LoanOpenedSettled".Translate(loan.borrower.Named("PAWN"));
            }
            parent.Destroy();
            contents.Drop(position, map);
            Find.LetterStack.ReceiveLetter("FQ_LoanOpenedLabel".Translate(), text, LetterDefOf.NeutralEvent, new TargetInfo(position, map), null, loan?.quest);
            loan?.EndEarly(QuestEndOutcome.Unknown);
        }

        public override string CompInspectStringExtra()
        {
            if (contents == null)
            {
                return null;
            }
            string text = "FQ_LoanCaseMark".Translate(contents.Mark);
            return Loan is { } loan ? text + "\n" + loan.OwedText : text;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Deep.Look(ref contents, "contents");
        }
    }
}
