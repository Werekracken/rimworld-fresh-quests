using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using Aftermath = FreshQuests.Loan.LoanRules.Aftermath;
using Claim = FreshQuests.Loan.LoanRules.Claim;
using Complication = FreshQuests.Loan.LoanRules.Complication;
using Debt = FreshQuests.Loan.LoanRules.Debt;

namespace FreshQuests.Loan
{
    /// <summary>
    /// Keeps track of a loan, and sends people to the colony about it. Everything random was decided when the
    /// quest was made, so reloading a save doesn't change how a choice turns out.
    /// </summary>
    public class QuestPart_Loan : QuestPartActivable
    {
        private const int CheckInterval = 60;

        /// <summary>How long to wait before trying again if nobody can come now.</summary>
        private const int RetryTicks = GenDate.TicksPerHour;

        /// <summary>How long someone stays before giving up on being talked to.</summary>
        private const int VisitTicks = GenDate.TicksPerDay;

        /// <summary>Why someone has come to the colony.</summary>
        public enum Visit
        {
            None,
            Offer,
            Buyer,
            Claimant,
            SecondLoan,
            Repayment,
        }

        /// <summary>Why the borrower won't be coming back.</summary>
        private enum Fate
        {
            Fine,
            Ruined,
            Caught,
        }

        public MapParent mapParent;
        public Pawn borrower;
        public LoanVentureDef venture;
        public Complication complication;
        public Claim claim;
        public float termRoll;
        public float eventRoll;
        public float offerRoll;
        public float rescueRoll;
        public List<float> rideRolls = new();
        public List<float> rideTermRolls = new();

        /// <summary>The buyer or the claimant, while they're here.</summary>
        private Pawn stranger;

        private Thing loanCase;

        /// <summary>All the silver that was handed over.</summary>
        public int lent;

        private Debt debt;
        private Fate fate;
        private int timesRidden;
        private int dueTick = -1;

        /// <summary>When the complication comes, or -1 if there isn't one left.</summary>
        private int eventTick = -1;

        private int retryTick = -1;

        public Visit CurrentVisit { get; private set; }

        public Pawn Visitor => CurrentVisit switch
        {
            Visit.None => null,
            Visit.Buyer or Visit.Claimant => stranger,
            _ => borrower,
        };

        public Map Map => mapParent?.Map;

        private static int Now => Find.TickManager.TicksGame;

        /// <summary>It stops growing once the borrower is back.</summary>
        public int Owed => debt.Owed(dueTick >= 0 && Now > dueTick ? dueTick : Now);

        public string OwedText => "FQ_LoanOwed".Translate(lent, Owed);

        public bool HasCase => loanCase is { Destroyed: false } && Map != null && loanCase.MapHeld == Map;

        public CaseContents Contents => loanCase?.TryGetComp<CompLoanCase>()?.contents;

        /// <summary>What the borrower pays. Without the case, it's only what they borrowed.</summary>
        public int Repayment => HasCase ? Owed : lent;

        public int BuyerOffer => LoanRules.BuyerOffer(lent, offerRoll);

        public int SecondLoan => LoanRules.SecondLoan(lent);

        public bool CanRide => complication == Complication.LetItRide && HasCase && timesRidden < LoanRules.RideRisks.Length;

        public float RideRisk => LoanRules.RideRisks[timesRidden];

        /// <summary>How the venture is going: one step further each time the player lets it ride.</summary>
        public LoanVentureDef.Stage Stage => venture.stages[timesRidden];

        /// <summary>What the player risks besides the silver if they help or let it ride. The borrower says so first.</summary>
        public Aftermath Risk => venture.stages[CurrentVisit == Visit.Repayment ? timesRidden + 1 : timesRidden].afterLost;

        public override string DescriptionPart => lent > 0 && quest.State == QuestState.Ongoing ? OwedText : null;

        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                if (Visitor is { Spawned: true } visitor)
                {
                    yield return visitor;
                }
                if (HasCase)
                {
                    yield return loanCase;
                }
            }
        }

        public bool CanTalkNow => quest.State == QuestState.Ongoing
            && Visitor is { Dead: false, Spawned: true, Downed: false } visitor
            && visitor.CanCasuallyInteractNow()
            && !visitor.HostileTo(Faction.OfPlayer);

        public static QuestPart_Loan For(Pawn pawn) => Ongoing().FirstOrDefault(p => p.Visitor == pawn);

        public static QuestPart_Loan For(Thing loanCase) => Ongoing().FirstOrDefault(p => p.loanCase == loanCase);

        public static IEnumerable<QuestPart_Loan> Ongoing()
        {
            return Find.QuestManager.QuestsListForReading
                .Where(q => q.root == FreshQuestsDefOf.FQ_Loan && q.State == QuestState.Ongoing)
                .SelectMany(q => q.PartsListForReading)
                .OfType<QuestPart_Loan>();
        }

        /// <summary>The borrower has to be the same person when they come back, so the game can't discard them.</summary>
        public override bool QuestPartReserves(Pawn p) => p != null && (p == borrower || p == stranger);

        protected override void Enable(SignalArgs receivedArgs)
        {
            base.Enable(receivedArgs);
            if (!TryStartVisit(Visit.Offer, "FQ_LoanOfferLabel".Translate(), quest.description))
            {
                quest.End(QuestEndOutcome.Unknown, sendLetter: false, playSound: false);
            }
        }

        public override void QuestPartTick()
        {
            if (Now % CheckInterval != 0)
            {
                return;
            }
            if (Map == null)
            {
                quest.End(QuestEndOutcome.Unknown);
            }
            else if (CurrentVisit != Visit.None)
            {
                CheckVisitor();
            }
            else if (Now >= retryTick && !IsBorrowerStillHere)
            {
                if (Now >= dueTick)
                {
                    ComeDue();
                }
                else if (eventTick >= 0 && Now >= eventTick)
                {
                    StartComplication();
                }
            }
        }

        /// <summary>For testing: brings the next visit forward to now, or the end of the loan, without its complication.</summary>
        public void SkipAhead(bool toEnd)
        {
            if (CurrentVisit != Visit.None)
            {
                return;
            }
            if (toEnd)
            {
                eventTick = -1;
            }
            int skipped = System.Math.Max(0, (eventTick >= 0 ? eventTick : dueTick) - Now);
            debt = debt with { Since = debt.Since - skipped };
            dueTick -= skipped;
            eventTick = eventTick >= 0 ? eventTick - skipped : -1;
            retryTick = -1;
        }

        /// <summary>For testing: ruins the borrower, and brings the news now.</summary>
        public void FailNow()
        {
            fate = Fate.Ruined;
            SkipAhead(toEnd: true);
        }

        /// <summary>For testing: tells a different story from now on. The quest's description stays the same.</summary>
        public void ChangeVenture(LoanVentureDef other)
        {
            venture = other;
        }

        // What the player can decide

        /// <summary>Makes the loan, and hands over the case.</summary>
        public void Lend(int amount, Pawn colonist)
        {
            lent = amount;
            debt = Debt.New(amount, Now);
            int term = LoanRules.TermTicks(termRoll);
            dueTick = Now + term;
            if (complication is Complication.Buyer or Complication.Claimant or Complication.SecondLoan)
            {
                eventTick = Now + LoanRules.EventTicks(term, eventRoll);
            }
            ColonySilver.Give(Map, amount, borrower);
            loanCase = ThingMaker.MakeThing(FreshQuestsDefOf.FQ_LoanCase);
            loanCase.TryGetComp<CompLoanCase>().contents = CaseContents.Make(amount, borrower.Faction.def.techLevel, stolen: complication == Complication.Claimant && claim == Claim.Honest);
            GenPlace.TryPlaceThing(loanCase, colonist.Position, colonist.Map, ThingPlaceMode.Near);
            FinishVisit();
        }

        public void SellCase(Pawn colonist)
        {
            Goods.Place(ThingDefOf.Silver, BuyerOffer, colonist.Position, colonist.Map);
            loanCase.Destroy();
            EndEarly(QuestEndOutcome.Success);
        }

        /// <summary>Nothing comes of the visit, so the loan goes on as before.</summary>
        public void SendStrangerHome() => FinishVisit();

        /// <summary>Gives the case to the claimant. Someone honest pays back the loan, and their people are grateful.</summary>
        public void GiveUpCase(Pawn colonist)
        {
            Pawn claimant = stranger;
            bool honest = claim == Claim.Honest;
            loanCase.Destroy();
            if (honest)
            {
                Goods.Place(ThingDefOf.Silver, lent, colonist.Position, colonist.Map);
            }
            EndEarly(honest ? QuestEndOutcome.Success : QuestEndOutcome.Fail);
            if (honest)
            {
                ChangeGoodwill(claimant, LoanRules.ReturnedGoodwill);
            }
        }

        /// <summary>Keeps the case. If the claim was honest, the borrower won't get away with it for long.</summary>
        public void RefuseClaim()
        {
            Pawn claimant = stranger;
            FinishVisit();
            if (claim == Claim.Honest)
            {
                fate = Fate.Caught;
                ChangeGoodwill(claimant, LoanRules.RefusedGoodwill);
            }
        }

        public void AnswerSecondLoan(bool help)
        {
            if (help)
            {
                int amount = SecondLoan;
                ColonySilver.Give(Map, amount, borrower);
                debt = debt.Add(amount, Now);
                lent += amount;
            }
            if (LoanRules.RescueFails(help, rescueRoll))
            {
                fate = Fate.Ruined;
            }
            FinishVisit();
        }

        public void LetItRide()
        {
            if (LoanRules.RideFails(timesRidden, rideRolls[timesRidden]))
            {
                fate = Fate.Ruined;
            }
            debt = debt.Ride(dueTick);
            // What they owed until now, and what they earn from now on, both leave out the time they waited here.
            debt = debt with { Since = Now };
            dueTick = Now + LoanRules.RideTicks(rideTermRolls[timesRidden]);
            timesRidden++;
            FinishVisit();
        }

        /// <summary>Pays the player and takes the case back.</summary>
        public void Repay(IntVec3 position)
        {
            Goods.Place(ThingDefOf.Silver, Repayment, position, Map);
            if (Stage.afterRepaid == Aftermath.Raid)
            {
                LoanBattles.TryPlanRaid(Map, borrower);
            }
            if (HasCase)
            {
                loanCase.Destroy();
            }
            EndEarly(QuestEndOutcome.Success);
        }

        public void TurnDownOffer() => EndEarly(QuestEndOutcome.Unknown);

        /// <summary>Ends the quest without the game's letter, because the player was just told what happened.</summary>
        public void EndEarly(QuestEndOutcome outcome)
        {
            FinishVisit();
            quest.End(outcome, sendLetter: false, playSound: false);
        }

        // What happens by itself

        private void StartComplication()
        {
            bool started = complication switch
            {
                Complication.Buyer => TrySendStranger(Visit.Buyer),
                Complication.Claimant => TrySendStranger(Visit.Claimant),
                _ => !CanBorrowerCome || TryStartVisit(Visit.SecondLoan, "FQ_LoanSecondLabel".Translate(borrower.Named("PAWN")), "FQ_LoanSecondLetter".Translate(borrower.Named("PAWN"))),
            };
            if (started)
            {
                eventTick = -1;
            }
        }

        /// <summary>They might still be on their way out, or recovering in one of the colony's beds. Nothing else happens until they leave.</summary>
        private bool IsBorrowerStillHere => borrower is { Dead: false, Spawned: true, IsPrisonerOfColony: false }
            && borrower.Map == Map && borrower.Faction is { IsPlayer: false } && !borrower.HostileTo(Faction.OfPlayer);

        private bool CanBorrowerCome => borrower is { Dead: false, Destroyed: false, Spawned: false } && !borrower.IsKidnapped()
            && borrower.Faction is { IsPlayer: false } faction && !faction.HostileTo(Faction.OfPlayer);

        /// <summary>Returns false to try again later. If there's no case to ask about, nobody comes.</summary>
        private bool TrySendStranger(Visit visit)
        {
            var factions = VisitingFactions.For(Map).ToList();
            if (!HasCase || factions.Count == 0)
            {
                return true;
            }
            if (!CanSomeoneCome())
            {
                return false;
            }
            var others = factions.Where(f => f != borrower?.Faction).ToList();
            Faction faction = (others.Count > 0 ? others : factions).RandomElement();
            stranger = PawnGenerator.GeneratePawn(new PawnGenerationRequest(faction.def.basicMemberKind ?? faction.RandomPawnKind(), faction, forceGenerateNewPawn: true, developmentalStages: DevelopmentalStage.Adult));
            string label = visit == Visit.Buyer ? "FQ_LoanBuyerLabel" : "FQ_LoanClaimantLabel";
            string letter = visit == Visit.Buyer ? "FQ_LoanBuyerLetter" : "FQ_LoanClaimantLetter";
            return TryStartVisit(visit, label.Translate(), letter.Translate(stranger.Named("PAWN"), faction.Named("FACTION")));
        }

        private void ComeDue()
        {
            if (fate != Fate.Fine || !CanBorrowerCome)
            {
                if (fate == Fate.Ruined && Stage.afterLost is Aftermath.Feud or Aftermath.RivalRaids && !CanSomeoneCome())
                {
                    return;
                }
                LoseBorrower();
                return;
            }
            TryStartVisit(Visit.Repayment, "FQ_LoanReturnLabel".Translate(borrower.Named("PAWN")), "FQ_LoanReturnLetter".Translate(borrower.Named("PAWN")));
        }

        /// <summary>The loan won't be repaid. The player keeps the case, unless a feud breaks out over it.</summary>
        private void LoseBorrower()
        {
            NamedArgument person = borrower.Named("PAWN");
            TaggedString letter = fate switch
            {
                Fate.Ruined => "FQ_LoanLostRuined".Translate(person, Stage.lost.Formatted(person).Named("STORY")),
                Fate.Caught => "FQ_LoanLostCaught".Translate(person),
                _ => "FQ_LoanLostGone".Translate(person),
            };
            Aftermath aftermath = fate == Fate.Ruined ? Stage.afterLost : Aftermath.None;
            LookTargets targets = HasCase ? loanCase : LookTargets.Invalid;
            LetterDef letterDef = LetterDefOf.NegativeEvent;
            if (aftermath == Aftermath.Feud && LoanBattles.TryStartFeud(Map, borrower, venture.rivals, out Faction first, out Faction second, out List<Pawn> fighters))
            {
                letter += "\n\n" + FeudText(first, second);
                targets = fighters;
                if (HasCase)
                {
                    loanCase.Destroy();
                }
            }
            else if (aftermath == Aftermath.RivalRaids && LoanBattles.TryStartRivalRaids(Map, borrower, venture.rivals, out first, out second, out fighters))
            {
                letter += "\n\n" + (HasCase ? "FQ_LoanRivalRaidsCase" : "FQ_LoanRivalRaidsNoCase").Translate(first.Named("FIRST"), second.Named("SECOND"));
                targets = fighters;
                letterDef = LetterDefOf.ThreatBig;
            }
            else if (HasCase)
            {
                if (aftermath is Aftermath.Feud or Aftermath.RivalRaids)
                {
                    letter += "\n\n" + "FQ_LoanFeudNobody".Translate();
                }
                letter += "\n\n" + "FQ_LoanLostKeepCase".Translate();
            }
            if (aftermath == Aftermath.Raid && LoanBattles.TryPlanRaid(Map, borrower))
            {
                letter += "\n\n" + "FQ_LoanLostRaid".Translate();
            }
            Find.LetterStack.ReceiveLetter("FQ_LoanLostLabel".Translate(), letter, letterDef, targets, null, quest);
            EndEarly(QuestEndOutcome.Fail);
        }

        private TaggedString FeudText(Faction first, Faction second)
        {
            NamedArgument one = first.Named("FIRST");
            NamedArgument other = second.Named("SECOND");
            return (HasCase ? "FQ_LoanFeudCase" : "FQ_LoanFeudNoCase").Translate(one, other) + "\n\n" + "FQ_LoanFeudLoot".Translate();
        }

        /// <summary>Nobody comes during a fight, or if there's no way in.</summary>
        private bool CanSomeoneCome()
        {
            if (!GenHostility.AnyHostileActiveThreatToPlayer(Map) && RCellFinder.TryFindRandomPawnEntryCell(out _, Map, CellFinder.EdgeRoadChance_Friendly))
            {
                return true;
            }
            retryTick = Now + RetryTicks;
            return false;
        }

        /// <summary>Sends someone to wait near the colony, like the game's own visitors.</summary>
        private bool TryStartVisit(Visit visit, TaggedString label, TaggedString text)
        {
            // The first visit can't wait, because the player has already been told about the quest.
            if ((visit != Visit.Offer && !CanSomeoneCome()) || !RCellFinder.TryFindRandomPawnEntryCell(out IntVec3 entry, Map, CellFinder.EdgeRoadChance_Friendly))
            {
                return false;
            }
            CurrentVisit = visit;
            Pawn visitor = Visitor;
            // Whatever was lent has been spent since.
            visitor.inventory.innerContainer.RemoveAll(t => t.def == ThingDefOf.Silver);
            GenSpawn.Spawn(visitor, entry, Map);
            if (!RCellFinder.TryFindRandomSpotJustOutsideColony(visitor, out IntVec3 spot))
            {
                spot = entry;
            }
            // An empty list of gifts, or the game might pick one for them to leave.
            var job = new LordJob_VisitColony(visitor.Faction, spot, VisitTicks) { gifts = new List<Thing>() };
            LordMaker.MakeNewLord(visitor.Faction, job, Map, new List<Pawn> { visitor });
            Find.LetterStack.ReceiveLetter(label, text, visit == Visit.Repayment ? LetterDefOf.PositiveEvent : LetterDefOf.NeutralEvent, visitor, visitor.Faction, quest);
            return true;
        }

        /// <summary>Notices when someone is gone before the player talked to them.</summary>
        private void CheckVisitor()
        {
            Pawn visitor = Visitor;
            if (visitor == null || visitor.Dead || visitor.Destroyed || visitor.IsKidnapped() || visitor.IsPrisonerOfColony
                || visitor.Faction is null or { IsPlayer: true } || visitor.HostileTo(Faction.OfPlayer))
            {
                LoseVisitor();
            }
            else if (visitor.MapHeld != Map)
            {
                IgnoreVisitor();
            }
        }

        /// <summary>They were killed, captured, or attacked. The game's own consequences are enough.</summary>
        private void LoseVisitor()
        {
            ClearLetter(Visitor);
            switch (CurrentVisit)
            {
                case Visit.Offer:
                    CurrentVisit = Visit.None;
                    quest.End(QuestEndOutcome.Fail);
                    break;
                case Visit.Buyer:
                case Visit.Claimant:
                    if (CurrentVisit == Visit.Claimant && claim == Claim.Honest)
                    {
                        fate = Fate.Caught;
                    }
                    CurrentVisit = Visit.None;
                    stranger = null;
                    break;
                default:
                    CurrentVisit = Visit.None;
                    LoseBorrower();
                    break;
            }
        }

        /// <summary>They left without being talked to, which counts as a no. The borrower still pays, though.</summary>
        private void IgnoreVisitor()
        {
            switch (CurrentVisit)
            {
                case Visit.Offer:
                    TurnDownOffer();
                    break;
                case Visit.Buyer:
                    FinishVisit();
                    break;
                case Visit.Claimant:
                    RefuseClaim();
                    break;
                case Visit.SecondLoan:
                    AnswerSecondLoan(help: false);
                    break;
                default:
                    IntVec3 spot = DropCellFinder.TradeDropSpot(Map);
                    Find.LetterStack.ReceiveLetter("FQ_LoanLeftLabel".Translate(), "FQ_LoanLeftLetter".Translate(Repayment, borrower.Named("PAWN")), LetterDefOf.PositiveEvent, new TargetInfo(spot, Map), null, quest);
                    Repay(spot);
                    break;
            }
        }

        /// <summary>Sends whoever is here home.</summary>
        private void FinishVisit()
        {
            Pawn visitor = Visitor;
            ClearLetter(visitor);
            CurrentVisit = Visit.None;
            stranger = null;
            if (visitor is { Dead: false, Spawned: true } && !visitor.IsPrisonerOfColony && !visitor.HostileTo(Faction.OfPlayer))
            {
                LeaveQuestPartUtility.MakePawnsLeave(new List<Pawn> { visitor }, sendLetter: false, quest, wakeUp: true);
                // Or else they'd finish walking to wherever they were going first.
                if (!visitor.Downed && !visitor.InBed())
                {
                    visitor.jobs.EndCurrentJob(JobCondition.InterruptForced);
                }
            }
        }

        /// <summary>
        /// Takes the letter about a visit off the screen when the visit is over. The game leaves it there until the player
        /// dismisses it, so it could look like someone is back when they aren't. It's still in the history.
        /// </summary>
        private void ClearLetter(Pawn visitor)
        {
            if (visitor == null)
            {
                return;
            }
            foreach (Letter letter in Find.LetterStack.LettersListForReading
                .Where(l => l is ChoiceLetter choice && choice.quest == quest && l.lookTargets?.targets.Any(t => t.Thing == visitor) == true).ToList())
            {
                Find.LetterStack.RemoveLetter(letter);
            }
        }

        private static void ChangeGoodwill(Pawn visitor, int change)
        {
            visitor?.Faction?.TryAffectGoodwillWith(Faction.OfPlayer, change, reason: HistoryEventDefOf.QuestGoodwillReward);
        }

        /// <summary>If the quest ends for another reason, such as the colony moving, nobody should be left waiting.</summary>
        public override void Cleanup()
        {
            base.Cleanup();
            FinishVisit();
        }

        public override void ReplacePawnReferences(Pawn replace, Pawn with)
        {
            if (borrower == replace)
            {
                borrower = with;
            }
            if (stranger == replace)
            {
                stranger = with;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref mapParent, "mapParent");
            Scribe_References.Look(ref borrower, "borrower");
            Scribe_Defs.Look(ref venture, "venture");
            Scribe_References.Look(ref stranger, "stranger");
            if (Scribe.mode == LoadSaveMode.Saving && loanCase is { Destroyed: true })
            {
                loanCase = null;
            }
            Scribe_References.Look(ref loanCase, "loanCase");
            Scribe_Values.Look(ref complication, "complication");
            Scribe_Values.Look(ref claim, "claim");
            Scribe_Values.Look(ref termRoll, "termRoll");
            Scribe_Values.Look(ref eventRoll, "eventRoll");
            Scribe_Values.Look(ref offerRoll, "offerRoll");
            Scribe_Values.Look(ref rescueRoll, "rescueRoll");
            Scribe_Collections.Look(ref rideRolls, "rideRolls", LookMode.Value);
            Scribe_Collections.Look(ref rideTermRolls, "rideTermRolls", LookMode.Value);
            Scribe_Values.Look(ref lent, "lent");
            Scribe_Values.Look(ref fate, "fate");
            Scribe_Values.Look(ref timesRidden, "timesRidden");
            Scribe_Values.Look(ref dueTick, "dueTick", -1);
            Scribe_Values.Look(ref eventTick, "eventTick", -1);
            Scribe_Values.Look(ref retryTick, "retryTick", -1);

            Visit visit = CurrentVisit;
            Scribe_Values.Look(ref visit, "visit");
            CurrentVisit = visit;

            (float settled, float principal, float rate, int since) = debt;
            Scribe_Values.Look(ref settled, "settled");
            Scribe_Values.Look(ref principal, "principal");
            Scribe_Values.Look(ref rate, "rate");
            Scribe_Values.Look(ref since, "since");
            debt = new Debt(settled, principal, rate, since);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // It could be from another mod that has been removed.
                venture ??= StoryHistory.Pick<LoanVentureDef>(borrower?.Faction);
            }
        }
    }
}
