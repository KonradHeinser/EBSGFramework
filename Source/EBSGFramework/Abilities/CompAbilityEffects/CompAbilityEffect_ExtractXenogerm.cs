using RimWorld;
using UnityEngine;
using Verse;

namespace EBSGFramework;

public class CompAbilityEffect_ExtractXenogerm : CompAbilityEffect
{
    public new CompProperties_AbilityExtractXenogerm Props => (CompProperties_AbilityExtractXenogerm)props;

    public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
    {
        base.Apply(target, dest);

        if (ModLister.CheckBiotech("xenogerm extraction"))
        {
            AffectTarget(target.Pawn);
            AffectCaster(parent.pawn);
        }
    }
    
    private void AffectTarget(Pawn pawn)
    {
        if (pawn == null || pawn == parent.pawn)
            return;

        var duration = parent.def.GetStatValueAbstract(StatDefOf.Ability_Duration, pawn).SecondsToTicks();

        // The durations check the toggle, and if it's set to True, they figure out the duration with the override/statBases and the potential duration multiplier
        int shockDuration = Mathf.RoundToInt(Props.targetLossShock ?
            (Props.targetLossShockDurationSecondsOverride != FloatRange.Zero ? 
                Props.targetLossShockDurationSecondsOverride.RandomInRange :
                duration > 0 ? duration : -1) *
                pawn.StatOrOne(Props.targetLossShockDurationMultiplier) : 
            0);
        
        int replicationDuration = Mathf.RoundToInt(Props.targetXenogermReplication ?
            (Props.targetXenogermReplicationDurationSecondsOverride != FloatRange.Zero ?
                Props.targetXenogermReplicationDurationSecondsOverride.RandomInRange :
                duration > 0 ? duration : -1) *
                pawn.StatOrOne(Props.targetXenogermReplicationDurationMultiplier) : 
            0);
        
        ExtractXenogerm(pawn, shockDuration, replicationDuration);
    }
    
    private void AffectCaster(Pawn pawn)
    {
        var duration = parent.def.GetStatValueAbstract(StatDefOf.Ability_Duration, pawn).SecondsToTicks();

        int shockDuration = Mathf.RoundToInt(Props.casterLossShock ?
            (Props.casterLossShockDurationSecondsOverride != FloatRange.Zero ? 
                Props.casterLossShockDurationSecondsOverride.RandomInRange :
                duration > 0 ? duration : -1) *
                pawn.StatOrOne(Props.casterLossShockDurationMultiplier) : 
            0);
        
        int replicationDuration = Mathf.RoundToInt(Props.casterXenogermReplication ?
            (Props.casterXenogermReplicationDurationSecondsOverride != FloatRange.Zero ?
                Props.casterXenogermReplicationDurationSecondsOverride.RandomInRange :
                duration > 0 ? duration : -1) *
                pawn.StatOrOne(Props.casterXenogermReplicationDurationMultiplier) : 
            0);
        
        ExtractXenogerm(pawn, shockDuration, replicationDuration);
    }
    
    private void ExtractXenogerm(Pawn pawn, int shockDuration = 0, int replicationDuration = 0)
    {
        switch (shockDuration)
        {
            case 0: // The related bool was set to false
                break;
            case -1: // The duration was not overridden or set in the statBases
                pawn.health.AddHediff(HediffDefOf.XenogermLossShock);
                break;
            default:
                Hediff hediff = HediffMaker.MakeHediff(HediffDefOf.XenogermLossShock, pawn);
                hediff.TryGetComp<HediffComp_Disappears>()?.ticksToDisappear = shockDuration;
                pawn.health.AddHediff(hediff);
                break;
        }
        
        switch (replicationDuration)
        {
            case 0:
                break;
            case -1:
                pawn.health.AddHediff(HediffDefOf.XenogermReplicating);
                break;
            default:
                Hediff hediff = HediffMaker.MakeHediff(HediffDefOf.XenogermReplicating, pawn);
                hediff.TryGetComp<HediffComp_Disappears>()?.ticksToDisappear = replicationDuration;
                pawn.health.AddHediff(hediff);
                break;
        }
    }
}