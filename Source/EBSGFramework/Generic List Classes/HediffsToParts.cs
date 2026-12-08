using System.Collections.Generic;
using Verse;

namespace EBSGFramework
{
    public class HediffToParts
    {
        public HediffDef hediff;

        public List<BodyPartDef> bodyParts;

        public bool onlyIfNew = false;

        public FloatRange severity = new FloatRange(0.5f);

        public int? degree = null; // Used for adding hediffs via traits

        public float chance = 1f;

        public FloatRange validAges = new FloatRange(0f, 9999f);

        public bool removeOnRemove = true; // When false, things that remove all items in a HediffToParts list will ignore this item

        public List<ThingDef> consumedThings; // Only used for the Gene extension version

        public bool DegreeCheck(int? traitDegree)
        {
            if (!degree.HasValue)
                return true;

            if (!traitDegree.HasValue)
                return true;

            return degree == traitDegree;
        }
    }
}
