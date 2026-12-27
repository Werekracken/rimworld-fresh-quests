using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Sculpture
{
    public class CompProperties_Sculpture : CompProperties_Art
    {
        public CompProperties_Sculpture()
        {
            compClass = typeof(CompSculpture);
        }
    }

    /// <summary>The game's own art, except that it's always of the visitor who asked for it.</summary>
    public class CompSculpture : CompArt
    {
        /// <summary>The visitor's thing ID. Their name alone isn't enough, because two visitors could share one.</summary>
        private int subjectId = -1;

        /// <summary>Written once, when the sculpture is made, because the visitor and their quest won't be around forever.</summary>
        private string description;

        public bool IsOf(Pawn pawn) => subjectId == pawn.thingIDNumber;

        /// <summary>The game calls this once, as soon as the sculpture has a quality.</summary>
        protected override void InitializeArtInternal(Thing relatedThing, ArtGenerationContext source)
        {
            if (subjectId < 0 && QuestPart_Sculpture.Latest() is { visitor: { } visitor } part)
            {
                subjectId = visitor.thingIDNumber;
                parent.TryGetQuality(out QualityCategory quality);
                description = SculptureText.Description(part, quality);
            }
            base.InitializeArtInternal(relatedThing, source);
        }

        protected override string GenerateTitle(ArtGenerationContext context)
        {
            return subjectId >= 0 && QuestPart_Sculpture.Latest() is { visitor: not null } part ? SculptureText.Title(part) : "FQ_SculptureUnknownTitle".Translate();
        }

        public override TaggedString GenerateImageDescription() => description ?? "FQ_SculptureUnknownDescription".Translate();

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref subjectId, "subjectId", -1);
            Scribe_Values.Look(ref description, "description");
        }
    }

    /// <summary>Sculptures can only be made while the visitor is there to pose.</summary>
    public class RecipeWorker_Sculpture : RecipeWorker
    {
        public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
        {
            return base.AvailableOnNow(thing, part) && thing?.MapHeld is { } map && QuestPart_Sculpture.Ongoing().Any(p => p.visitor?.MapHeld == map);
        }
    }
}
