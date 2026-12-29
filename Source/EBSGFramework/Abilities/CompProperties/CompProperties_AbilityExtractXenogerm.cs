using RimWorld;
using Verse;

namespace EBSGFramework;

public class CompProperties_AbilityExtractXenogerm : CompProperties_AbilityEffect
{
    public bool targetLossShock = false;
    
    public StatDef targetLossShockDurationMultiplier;
    
    public FloatRange targetLossShockDurationSecondsOverride = FloatRange.Zero;
    
    public bool targetXenogermReplication = false;
    
    public StatDef targetXenogermReplicationDurationMultiplier;
    
    public FloatRange targetXenogermReplicationDurationSecondsOverride = FloatRange.Zero;
    
    public bool casterLossShock = false;
    
    public StatDef casterLossShockDurationMultiplier;
    
    public FloatRange casterLossShockDurationSecondsOverride = FloatRange.Zero;
    
    public bool casterXenogermReplication = false;
    
    public StatDef casterXenogermReplicationDurationMultiplier;
    
    public FloatRange casterXenogermReplicationDurationSecondsOverride = FloatRange.Zero;
    
    public CompProperties_AbilityExtractXenogerm()
    {
        compClass = typeof(CompAbilityEffect_ExtractXenogerm);
    }
}