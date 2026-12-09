using Verse;

namespace EBSGFramework;

public class CritDamageExtension : DefModExtension
{
    public SuccessChance meleeChance;
    public SoundDef meleeSound;
    public SuccessChance rangedChance;
    public SoundDef rangedSound;
    public FloatRange meleeFactor = new FloatRange(2);
    public FloatRange rangedFactor = new FloatRange(2);
}