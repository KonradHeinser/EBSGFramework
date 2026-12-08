using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace EBSGFramework
{
    public class CompUsable_HediffModule : CompUsable
    {
        private Texture2D icon;

        private Color? iconColor;
        public Texture2D Icon
        {
            get
            {
                if (icon == null && Props.floatMenuFactionIcon != null)
                    icon = Find.FactionManager.FirstFactionOfDef(Props.floatMenuFactionIcon)?.def?.FactionIcon;

                return icon;
            }
        }

        public Color IconColor
        {
            get
            {
                if (!iconColor.HasValue && Props.floatMenuFactionIcon != null)
                    iconColor = Find.FactionManager.FirstFactionOfDef(Props.floatMenuFactionIcon)?.Color;

                return iconColor ?? Color.white;
            }
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p, bool forced = false, bool ignoreReserveAndReachable = false)
        {
            AcceptanceReport result = base.CanBeUsedBy(p, forced, ignoreReserveAndReachable);
            if (!result.Accepted)
                return result;

            CompUseEffect_HediffModule parentComp = parent.TryGetComp<CompUseEffect_HediffModule>();
            bool excluded = false;

            if (p.health?.hediffSet?.hediffs.NullOrEmpty() == false)
                foreach (Hediff h in p.health.hediffSet.hediffs)
                    if (h is HediffWithComps hediff && !hediff.comps.NullOrEmpty())
                        foreach (HediffComp c in hediff.comps)
                            if (c is HediffComp_Modular comp && !comp.GetOpenSlots(parentComp, out excluded).NullOrEmpty())
                                return true;
            
            return "EBSG_RejectApply".Translate() + ": " + (parentComp?.Props.NoSlotMessage(excluded) ?? "EBSG_NoSlots".Translate());
        }

        public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn pawn)
        {
            string label = "EBSG_Install".Translate(parent.Label);

            AcceptanceReport report = CanBeUsedBy(pawn, true, Props.ignoreOtherReservations);
            if (!report.Accepted)
            {
                yield return new FloatMenuOption(label + ((report.Reason != null) ? (" (" + report.Reason + ")") : ""), null);
                yield break;
            }

            if (!pawn.CanReach(parent, PathEndMode.Touch, Danger.Deadly))
            {
                yield return new FloatMenuOption(label + " (" + "NoPath".Translate() + ")", null);
                yield break;
            }

            if (!pawn.CanReserve(parent, 1, -1, null, Props.ignoreOtherReservations))
            {
                Pawn reservedPawn = pawn.Map.reservationManager.FirstRespectedReserver(parent, pawn) ?? pawn.Map.physicalInteractionReservationManager.FirstReserverOf(parent);
                string newLabel = label;

                if (reservedPawn != null)
                {
                    newLabel += " (" + "ReservedBy".Translate(reservedPawn.LabelShort, reservedPawn) + ")";
                }
                else
                {
                    newLabel += " (" + "Reserved".Translate() + ")";
                }

                yield return new FloatMenuOption(newLabel, null);
                yield break;
            }

            if (!pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
            {
                yield return new FloatMenuOption(label + " (" + "Incapable".Translate().CapitalizeFirst() + ")", null);
                yield break;
            }

            if (Props.userMustHaveHediff != null && !pawn.HasHediff(Props.userMustHaveHediff))
            {
                yield return new FloatMenuOption(label + " (" + "MustHaveHediff".Translate(Props.userMustHaveHediff) + ")", null);
                yield break;
            }

            CompUseEffect_HediffModule parentComp = parent.TryGetComp<CompUseEffect_HediffModule>();
            bool foundSlots = false;

            if (pawn.health?.hediffSet?.hediffs.NullOrEmpty() == false)
            {
                foreach (Hediff h in pawn.health.hediffSet.hediffs)
                    if (h is HediffWithComps hediff && !hediff.comps.NullOrEmpty())
                    {
                        foreach (HediffComp c in  hediff.comps)
                            if (c is HediffComp_Modular comp)
                            {
                                List<ModuleSlot> slots = comp.GetOpenSlots(parentComp, out _);

                                if (!slots.NullOrEmpty())
                                    foreach (ModuleSlot slot in slots)
                                    {
                                        HediffComp_Modular duplicateComp = comp;

                                        string labeled = "EBSG_InstallIn".Translate(parent.Label, hediff.Label, 
                                            hediff.Part?.Label != null ? $"{hediff.Part.Label}, {slot.slotName.TranslateOrFormat()}" : slot.slotName.TranslateOrFormat());
                                        foundSlots = true;

                                        FloatMenuOption floatMenuOption = FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(labeled, Action, Icon, IconColor, Props.floatMenuOptionPriority), pawn, parent);
                                        yield return floatMenuOption;
                                        continue;

                                        void Action()
                                        {
                                            if (pawn.CanReserveAndReach(parent, PathEndMode.Touch, Danger.Deadly, 1, -1, null, Props.ignoreOtherReservations)) 
                                                StartModuleJob(pawn, duplicateComp, parentComp, slot, Props.ignoreOtherReservations);
                                        }
                                    }
                            }
                    }
            }
            if (!foundSlots)
                yield return new FloatMenuOption(parentComp?.Props.noSlotMessage ?? "EBSG_NoSlots".Translate(), null);
        }

        public virtual void StartModuleJob(Pawn pawn, HediffComp_Modular modular, CompUseEffect_HediffModule parentComp, ModuleSlot slot, bool forced = false)
        {
            parentComp.ownerHediff = modular.parent;
            parentComp.usedSlot = slot.slotID;
            TryStartUseJob(pawn, null, forced);
        }
    }
}
