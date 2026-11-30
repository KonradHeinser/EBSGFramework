using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace EBSGFramework
{
    public class Gene_Dependency : HediffAdder
    {
        public int lastIngestedTick;

        public IDGExtension cachedIDGExtension;

        public IDGExtension IDGExtension
        {
            get
            {
                if (cachedIDGExtension == null)
                {
                    cachedIDGExtension = def.GetModExtension<IDGExtension>();
                }
                return cachedIDGExtension;
            }
        }
        
        private Hediff_Dependency linkedHediff; 

        public Hediff_Dependency LinkedHediff
        {
            get
            {
                if (linkedHediff?.pawn == pawn)
                    return linkedHediff;
                List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
                foreach (var t in hediffs)
                {
                    if (t is Hediff_Dependency hediff_Dependency)
                    {
                        if (def.chemical != null && hediff_Dependency.chemical == def.chemical || 
                            hediff_Dependency.AssignedLabel == IDGExtension.dependencyLabel) 
                            return linkedHediff = hediff_Dependency;
                    }
                }
                AddDependencyHediff();
                return linkedHediff;
            }
        }

        public override void PostAdd()
        {
            if (!ModLister.CheckBiotech("Chemical dependency")) return;
            base.PostAdd();

            if (IDGExtension == null)
            {
                Log.Error(def + " is missing the IDGExtension. Removing the gene to avoid more errors.");
                pawn.genes.RemoveGene(this);
            }
            if (def.chemical == null && IDGExtension.dependencyLabel == null)
            {
                Log.Error(def + " is not using a chemical and doesn't have a dependency label. Removing the gene to avoid more errors.");
                pawn.genes.RemoveGene(this);
            }
            if (IDGExtension.dependencyHediff == null)
            {
                Log.Error(def + " doesn't have an assigned hediff. Removing the gene to avoid more errors.");
                pawn.genes.RemoveGene(this);
            }

            if (def.chemical?.addictionHediff != null)
            {
                Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(def.chemical.addictionHediff);
                if (firstHediffOfDef != null)
                {
                    pawn.health.RemoveHediff(firstHediffOfDef);
                }
            }
            AddDependencyHediff();
            lastIngestedTick = Find.TickManager.TicksGame;
        }

        public override void PostRemove()
        {
            Hediff_Dependency linkedHediff = LinkedHediff;
            if (LinkedHediff != null)
                pawn.health.RemoveHediff(linkedHediff);
            base.PostRemove();
        }

        private void AddDependencyHediff()
        {
            Hediff hediff = HediffMaker.MakeHediff(IDGExtension.dependencyHediff, pawn);
            if (hediff is Hediff_Dependency hediff_Dependency)
            {
                if (def.chemical != null) hediff_Dependency.chemical = def.chemical;
                else hediff_Dependency.LinkedGene = this;

                pawn.health.AddHediff(hediff_Dependency);
                linkedHediff = hediff_Dependency;
            }
            else
            {
                Log.Error(def + "'s linked hediff is not using the EBSGFramework.Hediff_Dependency class. Removing the gene to avoid more errors.");
                pawn.genes.RemoveGene(this);
            }
        }

        public bool ValidIngest(Thing thing, bool currentlyConsuming = false)
        {
            if (!thing.def.IsIngestible) 
                return false;
            
            if (def.chemical != null)
            {
                if (thing.def.thingCategories.NullOrEmpty() || thing.def.thingCategories.Contains(ThingCategoryDefOf.Drugs))
                {
                    CompDrug compDrug = thing.TryGetComp<CompDrug>();
                    if (compDrug != null && compDrug.Props.chemical == def.chemical)
                        return true;
                }
            }

            if (!currentlyConsuming)
            {
                if (!pawn.FoodIsSuitable(thing.def))
                    return false;
            
                CompRottable compRottable = thing.TryGetComp<CompRottable>();
                if (compRottable?.Stage == RotStage.Rotting || compRottable?.Stage == RotStage.Dessicated)
                    return false;

                if (pawn.foodRestriction?.CurrentFoodPolicy?.Allows(thing) != true && !thing.def.IsDrug)
                    return false;

                if (!LinkedHediff.Desperate && FoodUtility.ThoughtsFromIngesting(pawn, thing, thing.def)
                        .Any(t => t.thought.stages[0].baseMoodEffect <= -10f || t.thought.durationDays > 1f))
                        return false; // Allows for the consumption of most raw food since the mood debuff is usually overshadowed by the effects of the deficiency 
            }

            if (IDGExtension != null)
            {
                CompIngredients ingredients = thing.TryGetComp<CompIngredients>();
                if (!IDGExtension.validThings.NullOrEmpty())
                    foreach (ThingDef thingDef in IDGExtension.validThings)
                    {
                        if (thing.def == thingDef)
                            return true;
                        if (IDGExtension.checkIngredients &&
                            ingredients?.ingredients.NullOrEmpty() == false &&
                            ingredients.ingredients.Contains(thingDef))
                            return true;
                    }

                if (!IDGExtension.validCategories.NullOrEmpty())
                {
                    if (!thing.def.thingCategories.NullOrEmpty())
                        foreach (ThingCategoryDef thingCategory in IDGExtension.validCategories)
                            if (thing.def.thingCategories.Contains(thingCategory))
                                return true;
                    
                    if (IDGExtension.checkIngredients)
                    {
                        if (IDGExtension.validCategories.Contains(ThingCategoryDefOf.MeatRaw) &&
                            FoodUtility.GetFoodKind(thing) == FoodKind.Meat)
                            return true;
                        if (IDGExtension.validCategories.Contains(ThingCategoryDefOf.PlantFoodRaw) &&
                            FoodUtility.GetFoodKind(thing) == FoodKind.NonMeat)
                            return true;

                        if (ingredients?.ingredients.NullOrEmpty() == false)
                            foreach (ThingDef ingredient in ingredients.ingredients.Where(i => !i.thingCategories.NullOrEmpty()))
                                if (IDGExtension.validCategories.Any(thingCategory => ingredient.thingCategories.Contains(thingCategory)))
                                    return true;
                    }
                }
            }

            return false;
        }

        public override void Notify_IngestedThing(Thing thing, int numTaken)
        {
            if (ValidIngest(thing, true))
                Reset();
        }

        public override void Reset()
        {
            Hediff_Dependency linkedHediff = LinkedHediff;
            if (linkedHediff != null)
                linkedHediff.Severity = linkedHediff.def.initialSeverity;
            else AddDependencyHediff();

            lastIngestedTick = Find.TickManager.TicksGame;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastIngestedTick, "lastIngestedTick");
        }
    }
}
