using System.Collections.Generic;
using Verse;

namespace EBSGFramework;

public class HediffCompProperties_GroupedHediffsOnRemoval : HediffCompProperties
{
    public List<List<HediffToGive>> hediffsToGive;

    public HediffCompProperties_GroupedHediffsOnRemoval()
    {
        compClass = typeof(HediffComp_GroupedHediffsOnRemoval);
    }

    public override IEnumerable<string> ConfigErrors(HediffDef parentDef)
    {
        foreach (var error in base.ConfigErrors(parentDef))
            yield return error;
        if (hediffsToGive.NullOrEmpty())
            yield return "No hediffsToGive";
    }
}