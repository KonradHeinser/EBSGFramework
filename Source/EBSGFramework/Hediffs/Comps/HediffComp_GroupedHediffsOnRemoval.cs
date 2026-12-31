using System.Collections.Generic;
using RimWorld;
using Verse;

namespace EBSGFramework;

public class HediffComp_GroupedHediffsOnRemoval : HediffComp
{
    public HediffCompProperties_GroupedHediffsOnRemoval Props => (HediffCompProperties_GroupedHediffsOnRemoval)props;

    public override void CompPostPostRemoved()
    {
        base.CompPostPostRemoved();

        var s = parent.Severity;
        var target = parent is HediffWithTarget t ? t.target as Pawn : null;
        foreach (var group in Props.hediffsToGive)
        {
            var o = group.FirstOrDefault(h => h.validSeverity.ValidValue(s) && h.successChance?.Success(Pawn, target) != false);

            if (o != null)
            {
                var casterIsPsychic = (Pawn?.StatOrOne(StatDefOf.PsychicSensitivity) ?? 0) > 0;
                var targetIsPsychic = (target?.StatOrOne(StatDefOf.PsychicSensitivity) ?? 0) > 0;
                var checkPawn = Pawn != null && (!o.psychic || casterIsPsychic);
                var checkTarget = target != null && (!o.psychic || targetIsPsychic);

                var severity = o.severity.RandomInRange;
                var flag = false;
                var partChecks = new List<BodyPartDef>();
                if (!o.bodyParts.NullOrEmpty())
                    partChecks = new List<BodyPartDef>(o.bodyParts);
                else if (o.onlyBrain)
                    partChecks.Add(Pawn.health.hediffSet.GetBrain().def);

                if (checkPawn && (o.applyToSelf || o.onlyApplyToSelf))
                {
                    EBSGUtilities.HandleHediffToGive(Pawn, target, o.hediffDef, severity, o.replaceExisting, o.skipExisting, partChecks);

                    if (!o.hediffDefs.NullOrEmpty())
                        foreach (var hd in o.hediffDefs)
                            EBSGUtilities.HandleHediffToGive(Pawn, target, hd, severity, o.replaceExisting, o.skipExisting, partChecks);
                }
                if (checkTarget && o.applyToTarget && !o.onlyApplyToSelf)
                {
                    EBSGUtilities.HandleHediffToGive(target, Pawn, o.hediffDef, severity, o.replaceExisting, o.skipExisting, partChecks);

                    if (!o.hediffDefs.NullOrEmpty())
                        foreach (var hd in o.hediffDefs)
                            EBSGUtilities.HandleHediffToGive(target, Pawn, hd, severity, o.replaceExisting, o.skipExisting, partChecks);
                } 
            }
        }
    }
}