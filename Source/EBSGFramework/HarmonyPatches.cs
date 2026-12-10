using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace EBSGFramework
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatches
    {
        private static readonly Type patchType = typeof(HarmonyPatches);

        private static EBSGCache_Component cache;

        public static EBSGCache_Component Cache
        {
            get
            {
                cache ??= Current.Game?.GetComponent<EBSGCache_Component>();
                return cache?.loaded == true ? cache : null;
            }
        }

        static HarmonyPatches()
        {
            var harmony = new Harmony("Rimworld.Alite.EBSG.main");

            harmony.Patch(AccessTools.Method(typeof(EquipmentUtility), nameof(EquipmentUtility.CanEquip), new[] { typeof(Thing), typeof(Pawn), typeof(string).MakeByRefType(), typeof(bool) }),
                postfix: new HarmonyMethod(patchType, nameof(CanEquipPostfix)));
            harmony.Patch(AccessTools.Method(typeof(JobGiver_OptimizeApparel), "ApparelScoreGain"),
                postfix: new HarmonyMethod(patchType, nameof(ApparelScoreGainPostFix)));
            harmony.Patch(AccessTools.Method(typeof(Pawn_RelationsTracker), nameof(Pawn_RelationsTracker.SecondaryLovinChanceFactor)),
                postfix: new HarmonyMethod(patchType, nameof(SecondaryLovinChanceFactorPostFix)));
            harmony.Patch(AccessTools.Method(typeof(Thing), nameof(Thing.TakeDamage)),
                prefix: new HarmonyMethod(patchType, nameof(TakeDamagePrefix)));
            harmony.Patch(AccessTools.Method(typeof(Thing), nameof(Thing.TakeDamage)),
                postfix: new HarmonyMethod(patchType, nameof(TakeDamagePostfix)));
            harmony.Patch(AccessTools.PropertyGetter(typeof(ThingFilter), nameof(ThingFilter.AllowedThingDefs)),
                postfix: new HarmonyMethod(patchType, nameof(AllowedThingDefsPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Pawn_PathFollower), "CostToMoveIntoCell", new[] { typeof(Pawn), typeof(IntVec3) }),
                postfix: new HarmonyMethod(patchType, nameof(CostToMoveIntoCellPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Pawn), "DoKillSideEffects"),
                postfix: new HarmonyMethod(patchType, nameof(DoKillSideEffectsPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Ability), "PreActivate"),
                postfix: new HarmonyMethod(patchType, nameof(PreActivatePostfix)));
            harmony.Patch(AccessTools.Method(typeof(StatWorker_MeleeDPS), "GetMeleeDamage"),
                postfix: new HarmonyMethod(patchType, nameof(MeleeDPSPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Pawn_Ownership), "ClaimBedIfNonMedical"),
                prefix: new HarmonyMethod(patchType, nameof(ClaimBedIfNonMedicalPrefix)));
            harmony.Patch(AccessTools.PropertyGetter(typeof(SkillRecord), "Aptitude"),
                postfix: new HarmonyMethod(patchType, nameof(SkillAptitudePostfix)));
            harmony.Patch(AccessTools.Method(typeof(PawnRenderNode_Head), "GraphicFor"),
                postfix: new HarmonyMethod(patchType, nameof(GraphicForHeadPostfix)));
            harmony.Patch(AccessTools.Method(typeof(PawnRenderNode_Body), "GraphicFor"),
                postfix: new HarmonyMethod(patchType, nameof(GraphicForBodyPostfix)));
            harmony.Patch(AccessTools.Method(typeof(JobDriver_Lovin), "GenerateRandomMinTicksToNextLovin"),
                postfix: new HarmonyMethod(patchType, nameof(PostLovinPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Pawn), "ButcherProducts"),
                postfix: new HarmonyMethod(patchType, nameof(ButcherProductsPostfix)));
            harmony.Patch(AccessTools.Method(typeof(PawnRenderer), "RenderPawnAt"),
                postfix: new HarmonyMethod(patchType, nameof(RenderPawnAtPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Pawn), "PreApplyDamage"),
                new HarmonyMethod(patchType, nameof(PreApplyDamagePrefix)));
            harmony.Patch(AccessTools.Method(typeof(ThingWithComps), "PreApplyDamage"),
                postfix: new HarmonyMethod(patchType, nameof(PreApplyDamagePostfix)));
            harmony.Patch(AccessTools.Method(typeof(Verb), "CanHitTarget"),
                postfix: new HarmonyMethod(patchType, nameof(CanHitTargetFromPostfix)));
            harmony.Patch(AccessTools.Constructor(typeof(Stance_Warmup), new[] {typeof(int), typeof(LocalTargetInfo), typeof(Verb)}),
                postfix: new HarmonyMethod(patchType, nameof(StanceWarmupPostfix)));
            harmony.Patch(AccessTools.Method(typeof(PawnGenerator), "GenerateInitialHediffs"),
                postfix: new HarmonyMethod(patchType, nameof(GenerateInitialHediffsPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Bill_ResurrectMech), nameof(Bill_ResurrectMech.CreateProducts)),
                postfix: new HarmonyMethod(patchType, nameof(ResurrectMechProductsPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Stance_Warmup), "Interrupt"),
                postfix: new HarmonyMethod(patchType, nameof(WarmupInterruptPostfix)));
            harmony.Patch(AccessTools.Method(typeof(PawnNameColorUtility), "PawnNameColorOf"),
                postfix: new HarmonyMethod(patchType, nameof(PawnNameColorOfPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Pawn_HealthTracker), "MakeDowned"),
                postfix: new HarmonyMethod(patchType, nameof(MakeDownedPostfix)));
            harmony.Patch(AccessTools.Method(typeof(TransportersArrivalActionUtility), "AnyNonDownedColonist"),
                postfix: new HarmonyMethod(patchType, nameof(AnyNonDownedColonistPostfix)));
            harmony.Patch(AccessTools.Method(typeof(TransportersArrivalActionUtility), "AnyPotentialCaravanOwner"),
                postfix: new HarmonyMethod(patchType, nameof(AnyNonDownedColonistPostfix)));
            harmony.Patch(AccessTools.Method(typeof(TraitSet), nameof(TraitSet.RecalculateSuppression)),
                postfix: new HarmonyMethod(patchType, nameof(RecalculateSuppressionPostfix)));
            
            // Stuff From Athena
            harmony.Patch(AccessTools.Method(typeof(Projectile), "Impact"),
                prefix: new HarmonyMethod(patchType, nameof(ProjectileImpactPrefix)));
            harmony.Patch(AccessTools.PropertyGetter(typeof(CompTurretGun), "CanShoot"),
                postfix: new HarmonyMethod(patchType, nameof(TurretCanShootPostfix)));
            
            // Stuff For Athena Stuff not from Athena
            harmony.Patch(AccessTools.Method(typeof(PawnTechHediffsGenerator), "InstallPart"),
                postfix: new HarmonyMethod(patchType, nameof(InstallInitialPartPostfix)));
            
            // Coma Gene stuff
            harmony.Patch(AccessTools.PropertyGetter(typeof(Need_Food), "IsFrozen"),
                postfix: new HarmonyMethod(patchType, nameof(NeedFrozenPostfix)));
            harmony.Patch(AccessTools.PropertyGetter(typeof(Need_Learning), "IsFrozen"),
                postfix: new HarmonyMethod(patchType, nameof(NeedFrozenPostfix)));

            harmony.Patch(AccessTools.Method(typeof(ForbidUtility), nameof(ForbidUtility.IsForbidden), new[] { typeof(Thing), typeof(Pawn) }),
                postfix: new HarmonyMethod(patchType, nameof(IsForbiddenPostfix)));
            harmony.Patch(AccessTools.Method(typeof(PawnGenerator), "TryGenerateNewPawnInternal"),
                postfix: new HarmonyMethod(patchType, nameof(TryGenerateNewPawnInternalPostfix)));
            harmony.Patch(AccessTools.Method(typeof(PawnGenerator), "GeneratePawnRelations"),
                prefix: new HarmonyMethod(patchType, nameof(GeneratePawnRelationsPrefix)));
            harmony.Patch(AccessTools.Method(typeof(GenRecipe), nameof(GenRecipe.MakeRecipeProducts)),
                postfix: new HarmonyMethod(patchType, nameof(MakeRecipeProductsPostfix)));

            // Needs Harmony patches
            harmony.Patch(AccessTools.Method(typeof(Need_Seeker), nameof(Need_Seeker.NeedInterval)),
                postfix: new HarmonyMethod(patchType, nameof(SeekerNeedMultiplier)));
            harmony.Patch(AccessTools.Method(typeof(Need_Joy), nameof(Need_Joy.GainJoy)),
                prefix: new HarmonyMethod(patchType, nameof(GainJoyPrefix)));
            harmony.Patch(AccessTools.Method(typeof(Need_Indoors), nameof(Need_Indoors.NeedInterval)),
                postfix: new HarmonyMethod(patchType, nameof(IndoorsIntervalPostfix)));
            harmony.Patch(AccessTools.Method(typeof(Need_Outdoors), nameof(Need_Outdoors.NeedInterval)),
                postfix: new HarmonyMethod(patchType, nameof(OutdoorsIntervalPostfix)));
            harmony.Patch(AccessTools.PropertyGetter(typeof(Pawn_PsychicEntropyTracker), "PsyfocusFallPerDay"),
                postfix: new HarmonyMethod(patchType, nameof(PsyfocusFallPerDayPostFix)));
            harmony.Patch(AccessTools.Method(typeof(Need_Food), nameof(Need_Food.FoodFallPerTickAssumingCategory)),
                postfix: new HarmonyMethod(patchType, nameof(FoodFallRatePostfix)));

            // Stat Harmony patches
            harmony.Patch(AccessTools.Method(typeof(HediffGiver_Bleeding), nameof(HediffGiver_Bleeding.OnIntervalPassed)),
                postfix: new HarmonyMethod(patchType, nameof(BloodRecoveryPostfix)));
            
            harmony.Patch(AccessTools.Method(typeof(SkillRecord), nameof(SkillRecord.Learn)),
                prefix: new HarmonyMethod(patchType, nameof(SkillFallPrefix)));

            // Vanilla code bug fixes
            if (EBSG_Settings.defaultToRecipeIcon)
                harmony.Patch(AccessTools.Method(typeof(Widgets), nameof(Widgets.DefIcon)),
                    prefix: new HarmonyMethod(patchType, nameof(DefIconPrefix)));

            // Slavery Harmony Patches
            if (ModsConfig.IdeologyActive)
            {
                harmony.Patch(AccessTools.Method(typeof(SlaveRebellionUtility), nameof(SlaveRebellionUtility.InitiateSlaveRebellionMtbDays)),
                    postfix: new HarmonyMethod(patchType, nameof(InitiateSlaveRebellionPostfix)));
                harmony.Patch(AccessTools.Method(typeof(SlaveRebellionUtility), nameof(SlaveRebellionUtility.CanParticipateInSlaveRebellion)),
                    postfix: new HarmonyMethod(patchType, nameof(ParticipateInSlaveRebellionPostfix)));
            }

            // Biotech specific stuff
            if (ModsConfig.BiotechActive)
            {
                harmony.Patch(AccessTools.Method(typeof(InteractionWorker_RomanceAttempt), nameof(InteractionWorker_RomanceAttempt.RomanceFactors)),
                    postfix: new HarmonyMethod(patchType, nameof(RomanceFactorsPostFix)));
                harmony.Patch(AccessTools.Method(typeof(Thought), nameof(Thought.MoodOffset)),
                    postfix: new HarmonyMethod(patchType, nameof(GeneticThoughtMultiplier)));
                harmony.Patch(AccessTools.Method(typeof(Thought_SituationalSocial), nameof(Thought_SituationalSocial.OpinionOffset)),
                    postfix: new HarmonyMethod(patchType, nameof(GeneticThoughtMultiplier)));
                harmony.Patch(AccessTools.Method(typeof(Hediff_Pregnant), "PostAdd"),
                    postfix: new HarmonyMethod(patchType, nameof(PregnantAddPostfix)));
                harmony.Patch(AccessTools.PropertyGetter(typeof(Pawn_AgeTracker), nameof(Pawn_AgeTracker.GrowthPointsPerDay)),
                    postfix: new HarmonyMethod(patchType, nameof(GrowthPointStatPostfix)));
                harmony.Patch(AccessTools.Method(typeof(GeneUtility), "SatisfyChemicalGenes"),
                    postfix: new HarmonyMethod(patchType, nameof(SatisfyChemicalGenesPostfix)));
                harmony.Patch(AccessTools.Method(typeof(Caravan_NeedsTracker), "TrySatisfyChemicalDependencies"),
                    postfix: new HarmonyMethod(patchType, nameof(TrySatisfyChemicalDependenciesPostfix)));
                harmony.Patch(AccessTools.Method(typeof(GeneUtility), nameof(GeneUtility.IsBloodfeeder)),
                    postfix: new HarmonyMethod(patchType, nameof(IsBloodfeederPostfix)));
                harmony.Patch(AccessTools.Method(typeof(GeneUIUtility), "RecacheGenes"),
                    postfix: new HarmonyMethod(patchType, nameof(RecacheGenesPostfix)));
                harmony.Patch(AccessTools.Method(typeof(Dialog_CreateXenotype), "DrawGene"),
                    prefix: new HarmonyMethod(patchType, nameof(DrawGenePrefix)));
                harmony.Patch(AccessTools.Method(typeof(GeneDef), nameof(GeneDef.ConflictsWith)),
                    postfix: new HarmonyMethod(patchType, nameof(GeneConflictsWithPostfix)));
                harmony.Patch(AccessTools.PropertyGetter(typeof(Gene_Deathrest), nameof(Gene_Deathrest.DeathrestEfficiency)),
                    postfix: new HarmonyMethod(patchType, nameof(DeathrestEfficiencyPostfix)));
                harmony.Patch(AccessTools.Method(typeof(Need_Deathrest), nameof(Need_Deathrest.NeedInterval)),
                    postfix: new HarmonyMethod(patchType, nameof(DeathrestNeedIntervalPostfix)));
                harmony.Patch(AccessTools.Method(typeof(Need_KillThirst), nameof(Need_KillThirst.NeedInterval)),
                    postfix: new HarmonyMethod(patchType, nameof(KillThirstPostfix)));
                harmony.Patch(AccessTools.PropertyGetter(typeof(Gene_Hemogen), nameof(Gene_Hemogen.InitialResourceMax)),
                    postfix: new HarmonyMethod(patchType, nameof(HemogenMaxPostFix)));
                harmony.Patch(AccessTools.PropertySetter(typeof(Hediff_Pregnant), nameof(Hediff_Pregnant.GestationProgress)),
                    new HarmonyMethod(patchType, nameof(PregnancySpeedPrefix)));
                harmony.Patch(AccessTools.Method(typeof(CompAbilityEffect_ReimplantXenogerm), nameof(CompAbilityEffect_ReimplantXenogerm.PawnIdeoCanAcceptReimplant)),
                    postfix: new HarmonyMethod(patchType, nameof(PawnIdeoCanAcceptReimplantPostfix)));
                harmony.Patch(AccessTools.Method(typeof(Xenogerm), nameof(Xenogerm.PawnIdeoDisallowsImplanting)),
                     postfix: new HarmonyMethod(patchType, nameof(PawnIdeoDisallowsImplantingPostFix)));
                harmony.Patch(AccessTools.Method(typeof(TraitSet), nameof(TraitSet.GainTrait)),
                     postfix: new HarmonyMethod(patchType, nameof(GainTraitPostfix)));
                harmony.Patch(AccessTools.Method(typeof(TraitSet), nameof(TraitSet.RemoveTrait)),
                     prefix: new HarmonyMethod(patchType, nameof(RemoveTraitPrefix)));
                harmony.Patch(AccessTools.Method(typeof(StatPart_FertilityByGenderAge), "AgeFactor"),
                    postfix: new HarmonyMethod(patchType, nameof(FertilityByAgeAgeFactorPostfix)));
                harmony.Patch(AccessTools.PropertyGetter(typeof(Verb_LaunchProjectile), nameof(Verb_LaunchProjectile.Projectile)),
                    postfix: new HarmonyMethod(patchType, nameof(LaunchProjectileProjectilePostfix)));
                harmony.Patch(AccessTools.Method(typeof(Verb_MeleeAttackDamage), "DamageInfosToApply"),
                    postfix: new HarmonyMethod(patchType, nameof(DamageInfosToApplyPostfix)));
                harmony.Patch(AccessTools.PropertyGetter(typeof(Pawn), nameof(Pawn.CombinedDisabledWorkTags)),
                    postfix: new HarmonyMethod(patchType, nameof(CombinedDisabledWorkTagsPostfix)));
            }
        }

        // Bug fixes
        public static bool DefIconPrefix(Rect rect, ref Def def, float scale = 1f, Material material = null)
        {
            if (def is not BuildableDef && def is RecipeDef { UIIconThing: not null, UIIcon: not null } recipe)
            {
                Widgets.DrawTextureFitted(rect, recipe.UIIcon, scale, material);
                return false;
            }
            return true;
        }

        // EBSG Framework stuff

        public static void CanEquipPostfix(ref bool __result, Thing thing, Pawn pawn, ref string cantReason)
        {
            if (!__result || thing == null || pawn == null) return;
            var extension = thing.def.GetModExtension<EquipRestrictExtension>();
            var flag = true;
            if (extension != null)
            {
                // Check if the thing stops the pawn from equipping, and update the reason if so
                if (!extension.CanEquip(pawn, out var r, pawn.gender))
                {
                    cantReason = r;
                    __result = false;
                    return;
                }
            }
            if (pawn.genes?.GenesListForReading.NullOrEmpty() == false)
            {
                var xenotype = pawn.genes.Xenotype;
                extension = xenotype?.GetModExtension<EquipRestrictExtension>();
                if (extension != null)
                {
                    if (thing.def.IsWeapon)
                    {
                        if (!extension.CanEquipWeapon(thing as ThingWithComps, out var r, xenotype.LabelCap))
                        {
                            cantReason = r;
                            __result = false;
                            return;
                        }
                    }
                    else if (thing is Apparel apparel)
                    {
                        if (!extension.CanEquipApparel(apparel, out var r, xenotype.LabelCap))
                        {
                            cantReason = r;
                            __result = false;
                            return;
                        }
                    }
                    else
                    {
                        if (!extension.CanEquipEquipment(thing, out var r, xenotype.LabelCap))
                        {
                            cantReason = r;
                            __result = false;
                            return;
                        }
                    }
                }

                if (Cache != null)
                {
                    var restricted = Cache.GloballyRestrictedEquipment(pawn, thing, out var source);
                    switch (restricted)
                    {
                        case RestrictType.All:
                            cantReason = "EBSG_NoEquipment".Translate(source);
                            __result = false;
                            return;
                        case RestrictType.Apparel:
                            cantReason = "EBSG_NoApparel".Translate(source);
                            __result = false;
                            return;
                        case RestrictType.Weapon:
                            cantReason = "EBSG_NoWeapon".Translate(source);
                            __result = false;
                            return;
                        case RestrictType.None:
                        default:
                            break;
                    }

                    if (!Cache.equipRestricting.NullOrEmpty())
                    {
                        var genes = pawn.GetAllGenesOnListFromPawn(Cache.equipRestricting);
                        if (!genes.NullOrEmpty())
                            foreach (var gene in genes)
                            {
                                extension = gene.GetModExtension<EquipRestrictExtension>();

                                if (thing.def.IsWeapon)
                                {
                                    if (!extension.CanEquipWeapon(thing as ThingWithComps, out var r, gene.LabelCap))
                                    {
                                        cantReason = r;
                                        __result = false;
                                        return;
                                    }
                                }
                                else if (thing is Apparel apparel)
                                {
                                    if (!extension.CanEquipApparel(apparel, out var r, gene.LabelCap))
                                    {
                                        cantReason = r;
                                        __result = false;
                                        return;
                                    }
                                }
                                else
                                {
                                    if (!extension.CanEquipEquipment(thing, out var r, gene.LabelCap))
                                    {
                                        cantReason = r;
                                        __result = false;
                                        return;
                                    }
                                }
                            }
                    }
                }
            }
        }

        public static void ApparelScoreGainPostFix(Pawn pawn, Apparel ap, ref float __result)
        {
            if (__result == -1000f || pawn == null || ap == null) return;

            var equipRestrict = ap.def.GetModExtension<EquipRestrictExtension>();

            if (equipRestrict?.CanEquip(pawn, out _, pawn.gender) == false)
            {
                __result = -1000f;
                return;
            }

            if (Cache == null)
                return;

            var restricted = Cache.GloballyRestrictedEquipment(pawn, ap, out _);
            switch (restricted)
            {
                case RestrictType.All:
                case RestrictType.Apparel:
                    __result = -1000f;
                    return;
                case RestrictType.Weapon:
                case RestrictType.None:
                default:
                    break;
            }

            if (pawn.HasAnyGenes() && !Cache.equipRestricting.NullOrEmpty())
            {
                var genes = pawn.GetAllGenesOnListFromPawn(Cache.equipRestricting);

                if (!genes.NullOrEmpty())
                    foreach (var extension in genes.Select(gene => gene.GetModExtension<EquipRestrictExtension>()))
                        if (!extension.CanEquipApparel(ap, out _))
                        {
                            __result = -1000f;
                            return;
                        }
            }
        }
        
        public static void TryGenerateNewPawnInternalPostfix(ref Pawn __result)
        {
            if (__result?.genes != null)
            {
                var flagApparel = __result.apparel?.WornApparel.NullOrEmpty() == false; // Need for apparel check
                var flagWeapon = __result.equipment?.AllEquipmentListForReading.NullOrEmpty() == false; // Need for weapon check

                if (!flagWeapon && !flagApparel)
                    return;
                
                if (__result.genes.Xenotype != null && __result.genes.Xenotype.HasModExtension<EquipRestrictExtension>())
                {
                    var extension = __result.genes.Xenotype.GetModExtension<EquipRestrictExtension>();
                    if (extension.noEquipment)
                    {
                        __result.equipment?.DestroyAllEquipment();
                        __result.apparel?.DestroyAll();
                        return;
                    }

                    if (flagApparel)
                    {
                        if (extension.noApparel)
                        {
                            __result.apparel.DestroyAll();
                            flagApparel = false;
                        }
                        else if (extension.NeedApparelCheck)
                        {
                            var apparels = new List<Apparel>(__result.apparel.WornApparel);
                            foreach (var apparel in apparels.Where(a => !extension.CanEquipApparel(a, out _)))
                                __result.apparel.Remove(apparel);
                        }
                    }

                    if (flagWeapon)
                    {
                        if (extension.noWeapons)
                        {
                            __result.equipment.DestroyAllEquipment();
                            flagWeapon = false;
                        }
                        else if (extension.NeedWeaponCheck)
                        {
                            var equipment = new List<ThingWithComps>(__result.equipment.AllEquipmentListForReading);
                            foreach (var thing in equipment.Where(w => !extension.CanEquipWeapon(w, out _)))
                                __result.equipment.DestroyEquipment(thing);
                        }
                    }
                }

                flagApparel &= __result.apparel?.WornApparel.NullOrEmpty() == false;
                flagWeapon &= __result.equipment?.AllEquipmentListForReading.NullOrEmpty() == false;

                if (!flagApparel && !flagWeapon) return; // If both weapons and apparel have been cleared, everything should be gone already

                if (__result?.genes?.GenesListForReading.NullOrEmpty() == false)
                {
                    if (Cache != null)
                    {
                        if (!Cache.noEquipment.NullOrEmpty() && __result.HasAnyOfRelatedGene(Cache.noEquipment))
                        {
                            if (flagWeapon) __result.equipment.DestroyAllEquipment();
                            if (flagApparel) __result.apparel.DestroyAll();
                            return;
                        }

                        if (!Cache.noApparel.NullOrEmpty() && __result.HasAnyOfRelatedGene(Cache.noApparel))
                        {
                            __result.apparel.DestroyAll();
                            if (!flagWeapon) // If the pawn spawns without equipment
                                return;
                            flagApparel = false;
                        }

                        if (!Cache.noWeapon.NullOrEmpty() && __result.HasAnyOfRelatedGene(Cache.noWeapon))
                        {
                            __result.equipment.DestroyAllEquipment();
                            if (!flagApparel) // If apparel was cleared by something else
                                return;
                            flagWeapon = false;
                        }

                        if (!Cache.equipRestricting.NullOrEmpty())
                            foreach (var extension in __result.GetAllGenesOnListFromPawn(Cache.equipRestricting).Select(gene => gene.GetModExtension<EquipRestrictExtension>()))
                            {
                                if (flagApparel)
                                {
                                    var apparels = new List<Apparel>(__result.apparel.WornApparel);
                                    foreach (var apparel in apparels.Where(a => !extension.CanEquipApparel(a, out _)))
                                        __result.apparel.Remove(apparel);
                                    flagApparel &= __result.apparel?.WornApparel.NullOrEmpty() == false;
                                }

                                if (flagWeapon)
                                {
                                    var equipment = new List<ThingWithComps>(__result.equipment.AllEquipmentListForReading);
                                    foreach (var weapon in equipment.Where(thing => extension.CanEquipWeapon(thing, out _)))
                                        __result.equipment.DestroyEquipment(weapon);
                                    flagWeapon &= __result.equipment?.AllEquipmentListForReading.NullOrEmpty() == false;
                                }

                                if (!flagApparel && !flagWeapon) return; // If both weapons and apparel have been cleared, everything should be gone already
                            }
                    }
                    // If the pawn is generated before a game is loaded, the cache doesn't exist, and we need to brute force search
                    else
                        foreach (var extension in __result.genes.GenesListForReading.Select(gene => gene.def.GetModExtension<EquipRestrictExtension>()).Where(e => e != null))
                        {
                            if (flagApparel)
                            {
                                var apparels = new List<Apparel>(__result.apparel.WornApparel);
                                foreach (var apparel in apparels.Where(a => !extension.CanEquipApparel(a, out _)))
                                    __result.apparel.Remove(apparel);
                                flagApparel &= __result.apparel?.WornApparel.NullOrEmpty() == false;
                            }

                            if (flagWeapon)
                            {
                                var equipment = new List<ThingWithComps>(__result.equipment.AllEquipmentListForReading);
                                foreach (var weapon in equipment.Where(thing => extension.CanEquipWeapon(thing, out _)))
                                    __result.equipment.DestroyEquipment(weapon);
                                flagWeapon &= __result.equipment?.AllEquipmentListForReading.NullOrEmpty() == false;
                            }

                            if (!flagApparel && !flagWeapon) return; // If both weapons and apparel have been cleared, everything should be gone already
                        }
                }
            }
        }

        private static bool checkedGenderGenes;

        private static List<GeneDef> genderGenes = new List<GeneDef>();

        public static List<GeneDef> GenderGenes
        {
            get
            {
                if (!checkedGenderGenes)
                {
                    genderGenes = new List<GeneDef>(DefDatabase<GeneDef>.AllDefsListForReading.Where(g => 
                        g.GetModExtension<EBSGExtension>()?.genderByAge?.NullOrEmpty() == false));
                    checkedGenderGenes = true;
                }
                
                return genderGenes;
            }
        }

        public static bool GeneratePawnRelationsPrefix(Pawn pawn)
        {
            if (EBSGDefOf.EBSG_Recorder.pawnKindsWithoutIntialRelationships?.Contains(pawn.kindDef) == true)
                return false;

            if (pawn.HasAnyOfRelatedGene(GenderGenes))
                return false;

            return true;
        }

        public static bool DrawGenePrefix(GeneDef geneDef, ref bool __result)
        {
            var recorder = EBSGDefOf.EBSG_Recorder;
            if (recorder != null)
            {
                if (!recorder.hiddenGenes.NullOrEmpty() && recorder.hiddenGenes.Contains(geneDef) || 
                    (!recorder.hiddenTemplates.NullOrEmpty() && 
                    recorder.hiddenTemplates.Any(template => geneDef.defName.StartsWith(template.defName + "_", StringComparison.Ordinal))))
                {
                    __result = false;
                    return false;
                }
            }
            return true;
        }

        public static void GeneConflictsWithPostfix(GeneDef other, GeneDef __instance, ref bool __result)
        {
            if (!__result)
            {
                if (__instance.HasModExtension<EBSGExtension>())
                {
                    var extension = __instance.GetModExtension<EBSGExtension>();
                    if (!extension.conflictingGenes.NullOrEmpty() && extension.conflictingGenes.Contains(other))
                    {
                        __result = true;
                        return;
                    }
                }
                if (other.HasModExtension<EBSGExtension>())
                {
                    var extension = other.GetModExtension<EBSGExtension>();
                    if (!extension.conflictingGenes.NullOrEmpty() && extension.conflictingGenes.Contains(__instance))
                        __result = true;
                }
            }
        }

        // Things represents the temporary list, while equipment represents the universal one. thing is the item in question. False means it wasn't in either list
        private static bool CheckEquipLists(List<ThingDef> things, List<ThingDef> equipment, ThingDef thing)
        {
            return (!things.NullOrEmpty() && things.Contains(thing)) || (!equipment.NullOrEmpty() && equipment.Contains(thing));
        }

        public static void SecondaryLovinChanceFactorPostFix(ref float __result, Pawn otherPawn, Pawn ___pawn)
        {
            if (__result != 0 && ModsConfig.BiotechActive && otherPawn.genes != null && 
                Cache?.grcGenes.NullOrEmpty() == false && otherPawn.GetAllGenesOnListFromPawn(Cache.grcGenes, out var matches))
                foreach (var gene in matches)
                {
                    var num = 1f;
                    var extension = gene.GetModExtension<GRCExtension>();
                    if (extension.carrierStat != null)
                        num *= otherPawn.StatOrOne(extension.carrierStat, extension.carrierReq);

                    if (!extension.carrierStats.NullOrEmpty()) 
                        num = extension.carrierStats.Aggregate(num, (current, stat) => current * otherPawn.StatOrOne(stat, extension.carrierReq));

                    if (extension.otherStat != null)
                        num *= ___pawn.StatOrOne(extension.otherStat, extension.otherReq);

                    if (!extension.otherStats.NullOrEmpty()) 
                        num = extension.otherStats.Aggregate(num, (current, stat) => current * ___pawn.StatOrOne(stat, extension.otherReq));

                    __result = Mathf.Clamp01(__result * num);
                    if (__result == 0) return;
                }
        }

        public static void RomanceFactorsPostFix(ref string __result, Pawn romancer, Pawn romanceTarget)
        {
            if (romancer.genes != null && Cache?.grcGenes.NullOrEmpty() == false &&
                romancer.GetAllGenesOnListFromPawn(Cache.grcGenes, out var matches))
            {
                var num = 1f;

                foreach (var extension in matches.Select(gene => gene.GetModExtension<GRCExtension>()))
                {
                    if (extension.carrierStat != null)
                        num *= romancer.StatOrOne(extension.carrierStat, extension.carrierReq);
                    
                    if (!extension.carrierStats.NullOrEmpty()) 
                        num = extension.carrierStats.Aggregate(num, (current, stat) => current * romancer.StatOrOne(stat, extension.carrierReq));

                    if (extension.otherStat != null)
                        num *= romanceTarget.StatOrOne(extension.otherStat, extension.otherReq);

                    if (!extension.otherStats.NullOrEmpty()) 
                        num = extension.otherStats.Aggregate(num, (current, stat) => current * romanceTarget.StatOrOne(stat, extension.otherReq));
                }

                var stringBuilder = new StringBuilder(__result);
                stringBuilder.AppendLine(" - " + "EBSG_GeneticRomanceChance".Translate() + ": x" + num.ToStringPercent());
                __result = stringBuilder.ToString();
            }
        }

        public static void GeneticThoughtMultiplier(Pawn ___pawn, ref float __result, ThoughtDef ___def)
        {
            if (___def.HasModExtension<EBSGExtension>() && ___pawn.genes != null)
            {
                var extension = ___def.GetModExtension<EBSGExtension>();
                var ensureReverse = false;
                var positiveValue = __result > 0;

                if (!extension.geneticMultipliers.NullOrEmpty())
                    foreach (var geneticMultiplier in extension.geneticMultipliers.Where(geneticMultiplier => ___pawn.HasRelatedGene(geneticMultiplier.gene) && geneticMultiplier.multiplier != 0 && !___pawn.PawnHasAnyOfGenes(out _, geneticMultiplier.nullifyingGenes)))
                    {
                        __result *= geneticMultiplier.multiplier;
                        ensureReverse |= geneticMultiplier.multiplier < 0;
                    }

                if (ensureReverse && positiveValue == __result > 0) __result *= -1;
            }
            // This is a universal mood factor, as opposed to the specialized ones above. Usually ends up returning 1
            if (__result != 0 && Cache != null) __result *= Cache.GetGeneMoodFactor(___pawn);
        }

        public static void AllowedThingDefsPostfix(ref IEnumerable<ThingDef> __result)
        {
            if (Cache?.indestructibleThings.NullOrEmpty() == false)
                __result = __result?.Where(def => !Cache.indestructibleThings.Contains(def));
        }

        public static void CostToMoveIntoCellPostfix(Pawn pawn, IntVec3 c, ref float __result)
        {
            if (pawn.Map != null && __result != 10000 && pawn.health?.hediffSet?.hediffs.NullOrEmpty() == false)
            {
                // If impassable due to a thing, it's probably a wall
                
                if (Cache != null && Cache.GetPawnTerrainComp(pawn, out var terrainComp))
                {
                    // Universal Checks
                    if (!pawn.CheckGeneTrio(terrainComp.pawnHasAnyOfGenes, terrainComp.pawnHasAllOfGenes, terrainComp.pawnHasNoneOfGenes) ||
                        !pawn.CheckHediffTrio(terrainComp.pawnHasAnyOfHediffs, terrainComp.pawnHasAllOfHediffs, terrainComp.pawnHasNoneOfHediffs) ||
                        !pawn.CheckPawnCapabilitiesTrio(terrainComp.pawnCapLimiters, terrainComp.pawnSkillLimiters, terrainComp.pawnStatLimiters) ||
                        !pawn.AllNeedLevelsMet(terrainComp.pawnNeedLevels)) return;

                    var num = (c.x != pawn.Position.x && c.z != pawn.Position.z) ? pawn.TicksPerMoveDiagonal : pawn.TicksPerMoveCardinal;
                    if (num == __result) return; // Checking to see if something like VE's hover is taking effect
                    var terrainDef = pawn.Map.terrainGrid.TerrainAt(c);

                    if (!terrainComp.terrainSets.NullOrEmpty() && terrainDef != null)
                        foreach (var terrain in terrainComp.terrainSets.Where(terrain => pawn.CheckGeneTrio(terrain.pawnHasAnyOfGenes, terrain.pawnHasAllOfGenes, terrain.pawnHasNoneOfGenes) &&
                                     pawn.CheckHediffTrio(terrain.pawnHasAnyOfHediffs, terrain.pawnHasAllOfHediffs, terrain.pawnHasNoneOfHediffs) &&
                                     pawn.CheckPawnCapabilitiesTrio(terrain.pawnCapLimiters, terrain.pawnSkillLimiters, terrain.pawnStatLimiters) &&
                                     pawn.AllNeedLevelsMet(terrain.pawnNeedLevels)).Where(terrain => terrain.newCost >= 0 && ((terrain.terrain != null && terrain.terrain == terrainDef) ||
                                     (!terrain.terrains.NullOrEmpty() && terrain.terrains.Contains(terrainDef)))))
                        {
                            __result = num + terrain.newCost;
                            return;
                        }
                    if (terrainComp.universalCostOverride >= 0) __result = num + terrainComp.universalCostOverride;
                }
            }
        }

        public static void DoKillSideEffectsPostfix(DamageInfo? dinfo, Hediff exactCulprit, bool spawned, Pawn __instance)
        {
            if (Cache?.murderousNeeds.NullOrEmpty() == false && dinfo?.Instigator != null && dinfo.Value.Instigator is Pawn pawn && pawn.needs != null && !pawn.needs.AllNeeds.NullOrEmpty())
                foreach (var need in pawn.needs.AllNeeds)
                    if (need is Need_Murderous murderNeed)
                        murderNeed.Notify_KilledPawn(dinfo, __instance);
        }

        public static void SkillAptitudePostfix(ref int __result, Pawn ___pawn, SkillDef ___def)
        {
            if (Cache?.skillChanging.NullOrEmpty() == false && ___pawn.GetSpecifiedGenesFromPawn(Cache.skillChanging, out var genes))
                foreach (var g in genes.Cast<Gene_SkillChanging>())
                    if (g.changedSkills?.Contains(___def) == true)
                        __result += g.changedAmounts[g.changedSkills.IndexOf(___def)];

            if (Cache?.skillChangeHediffs.NullOrEmpty() == false && ___pawn.PawnHasAnyOfHediffs(Cache.skillChangeHediffs, out List<Hediff> matches))
                foreach (var hediff in matches)
                {
                    var skillChange = hediff.TryGetComp<HediffComp_TemporarySkillChange>();
                    if (skillChange?.changedSkills?.Contains(___def) == true)
                        __result += skillChange.changedAmounts[skillChange.changedSkills.IndexOf(___def)];
                }
        }

        public static void GraphicForHeadPostfix(Pawn pawn, ref Graphic __result)
        {
            var shader = ShaderUtility.GetSkinShader(pawn);
            if (shader == null) return;
            if (pawn.Drawer.renderer.CurRotDrawMode == RotDrawMode.Dessicated)
            {
                string path = null;
                if (Cache?.desiccatedHeads.NullOrEmpty() == false && pawn.GetAllGenesOnListFromPawn(Cache.desiccatedHeads, out var matches))
                    foreach (var extension in matches.Select(gene => gene.GetModExtension<EBSGBodyExtension>()))
                    {
                        if ((pawn.DevelopmentalStage == DevelopmentalStage.Baby || pawn.DevelopmentalStage == DevelopmentalStage.Child))
                        {
                            if (pawn.gender == Gender.Male && extension.desMaleChildHead != null)
                                path = extension.desMaleChildHead;
                            else if (pawn.gender == Gender.Female && extension.desFemaleChildHead != null)
                                path = extension.desFemaleChildHead;
                            else if (extension.desChildHead != null)
                                path = extension.desChildHead;
                        }
                        else
                        {
                            if (extension.referenceGender)
                            {
                                if (pawn.gender == Gender.Male && extension.desMaleHead != null)
                                    path = extension.desMaleHead;
                                else if (pawn.gender == Gender.Female && extension.desFemaleHead != null)
                                    path = extension.desFemaleHead;
                                else if (extension.desHead != null)
                                    path = extension.desHead;
                            }
                            else
                            {
                                if (pawn.story?.bodyType == BodyTypeDefOf.Male && extension.desMaleHead != null)
                                    path = extension.desMaleHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Female && extension.desFemaleHead != null)
                                    path = extension.desFemaleHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Fat && extension.desFatHead != null)
                                    path = extension.desFatHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Hulk && extension.desHulkHead != null)
                                    path = extension.desHulkHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Thin && extension.desThinHead != null)
                                    path = extension.desThinHead;
                                else if (extension.desHead != null)
                                    path = extension.desHead;
                            }
                        }
                    }
                if (path != null)
                {
                    __result = GraphicDatabase.Get<Graphic_Multi>(path, shader, Vector2.one, Color.white);
                }
            }
            else if (Cache?.ageBasedHeads.NullOrEmpty() == false && pawn.GetAllGenesOnListFromPawn(Cache.ageBasedHeads, out var matches))
            {
                foreach (var gene in matches)
                {
                    var extension = gene.GetModExtension<EBSGBodyExtension>();
                    if (!extension.InAges(pawn)) continue; // Checks the age first because that involves the least amount of work
                    string path = null;
                    foreach (var link in extension.ageGraphics.Where(link => link.ageRange.Includes(pawn.ageTracker.AgeBiologicalYearsFloat)))
                    {
                        if (pawn.DevelopmentalStage == DevelopmentalStage.Baby || pawn.DevelopmentalStage == DevelopmentalStage.Child)
                        {
                            if (pawn.gender == Gender.Male && link.maleChildHead != null)
                                path = link.maleChildHead;
                            else if (pawn.gender == Gender.Female && link.femaleChildHead != null)
                                path = link.femaleChildHead;
                            else if (link.childHead != null)
                                path = link.childHead;
                        }
                        else
                        {
                            if (link.referenceGender)
                            {
                                if (pawn.gender == Gender.Male && link.maleHead != null)
                                    path = link.maleHead;
                                else if (pawn.gender == Gender.Female && link.femaleHead != null)
                                    path = link.femaleHead;
                                else if (link.head != null)
                                    path = link.head;
                            }
                            else
                            {
                                if (pawn.story?.bodyType == BodyTypeDefOf.Male && link.maleHead != null)
                                    path = link.maleHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Female && link.femaleHead != null)
                                    path = link.femaleHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Fat && link.fatHead != null)
                                    path = link.fatHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Hulk && link.hulkHead != null)
                                    path = link.hulkHead;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Thin && link.thinHead != null)
                                    path = link.thinHead;
                                else if (link.head != null)
                                    path = link.head;
                            }
                        }
                        break;
                    }
                    if (path != null)
                    {
                        __result = GraphicDatabase.Get<Graphic_Multi>(path, shader, Vector2.one, pawn.story?.SkinColor ?? Color.white);
                        return;
                    }
                }
            }
            else if (Cache == null && pawn.genes?.GenesListForReading.NullOrEmpty() == false) // Should only occur while in the initial game creation stuff
                foreach (var gene in pawn.genes.GenesListForReading)
                    if (gene.def.HasModExtension<EBSGBodyExtension>())
                    {
                        var extension = gene.def.GetModExtension<EBSGBodyExtension>();
                        if (extension.InAges(pawn))
                        {
                            string path = null;
                            foreach (var link in extension.ageGraphics.Where(link => link.ageRange.Includes(pawn.ageTracker.AgeBiologicalYearsFloat)))
                            {
                                if (pawn.DevelopmentalStage == DevelopmentalStage.Baby || pawn.DevelopmentalStage == DevelopmentalStage.Child)
                                {
                                    if (pawn.gender == Gender.Male && link.maleChildHead != null)
                                        path = link.maleChildHead;
                                    else if (pawn.gender == Gender.Female && link.femaleChildHead != null)
                                        path = link.femaleChildHead;
                                    else if (link.childHead != null)
                                        path = link.childHead;
                                }
                                else
                                {
                                    if (link.referenceGender)
                                    {
                                        if (pawn.gender == Gender.Male && link.maleHead != null)
                                            path = link.maleHead;
                                        else if (pawn.gender == Gender.Female && link.femaleHead != null)
                                            path = link.femaleHead;
                                        else if (link.head != null)
                                            path = link.head;
                                    }
                                    else
                                    {
                                        if (pawn.story?.bodyType == BodyTypeDefOf.Male && link.maleHead != null)
                                            path = link.maleHead;
                                        else if (pawn.story?.bodyType == BodyTypeDefOf.Female && link.femaleHead != null)
                                            path = link.femaleHead;
                                        else if (pawn.story?.bodyType == BodyTypeDefOf.Fat && link.fatHead != null)
                                            path = link.fatHead;
                                        else if (pawn.story?.bodyType == BodyTypeDefOf.Hulk && link.hulkHead != null)
                                            path = link.hulkHead;
                                        else if (pawn.story?.bodyType == BodyTypeDefOf.Thin && link.thinHead != null)
                                            path = link.thinHead;
                                        else if (link.head != null)
                                            path = link.head;
                                    }
                                }
                                break;
                            }
                            if (path != null)
                            {
                                __result = GraphicDatabase.Get<Graphic_Multi>(path, shader, Vector2.one, pawn.story?.SkinColor ?? Color.white);
                                return;
                            }
                        }
                    }
        }

        public static void GraphicForBodyPostfix(Pawn pawn, ref Graphic __result)
        {
            var shader = ShaderUtility.GetSkinShader(pawn);
            if (shader == null) return;
            if (pawn.Drawer.renderer.CurRotDrawMode == RotDrawMode.Dessicated)
            {
                if (Cache?.desiccatedBodies.NullOrEmpty() == false && pawn.GetAllGenesOnListFromPawn(Cache.desiccatedBodies, out var matches))
                    foreach (var gene in matches)
                    {
                        var extension = gene.GetModExtension<EBSGBodyExtension>();
                        string path = null;
                        if (pawn.DevelopmentalStage == DevelopmentalStage.Baby || pawn.DevelopmentalStage == DevelopmentalStage.Child)
                        {
                            if (pawn.gender == Gender.Male && extension.desMaleChild != null)
                                path = extension.desMaleChild;
                            else if (pawn.gender == Gender.Female && extension.desFemaleChild != null)
                                path = extension.desFemaleChild;
                            else if (extension.desChild != null)
                                path = extension.desChild;
                        }
                        else
                        {
                            if (extension.referenceGender)
                            {
                                if (pawn.gender == Gender.Male && extension.desMale != null)
                                    path = extension.desMale;
                                else if (pawn.gender == Gender.Female && extension.desFemale != null)
                                    path = extension.desFemale;
                                else if (extension.desBody != null)
                                    path = extension.desBody;
                            }
                            else
                            {
                                if (pawn.story?.bodyType == BodyTypeDefOf.Male && extension.desMale != null)
                                    path = extension.desMale;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Female && extension.desFemale != null)
                                    path = extension.desFemale;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Fat && extension.desFat != null)
                                    path = extension.desFat;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Hulk && extension.desHulk != null)
                                    path = extension.desHulk;
                                else if (pawn.story?.bodyType == BodyTypeDefOf.Thin && extension.desThin != null)
                                    path = extension.desThin;
                                else if (extension.desBody != null)
                                    path = extension.desBody;
                            }
                        }

                        if (path != null)
                        {
                            __result = GraphicDatabase.Get<Graphic_Multi>(path, shader, Vector2.one, Color.white);
                            return;
                        }
                    }
            }
            else if (Cache?.ageBasedBodies.NullOrEmpty() == false && pawn.GetAllGenesOnListFromPawn(Cache.ageBasedBodies, out var matches))
            {
                foreach (var gene in matches)
                {
                    var extension = gene.GetModExtension<EBSGBodyExtension>();
                    if (!extension.InAges(pawn)) continue; // Checks the age first because that involves the least amount of work
                    string path = null;
                    foreach (var link in extension.ageGraphics)
                        if (link.ageRange.Includes(pawn.ageTracker.AgeBiologicalYearsFloat))
                        {
                            if (pawn.DevelopmentalStage == DevelopmentalStage.Baby || pawn.DevelopmentalStage == DevelopmentalStage.Child)
                            {
                                if (pawn.gender == Gender.Male && link.maleChild != null)
                                    path = link.maleChild;
                                else if (pawn.gender == Gender.Female && link.femaleChild != null)
                                    path = link.femaleChild;
                                else if (link.child != null)
                                    path = link.child;
                            }
                            else
                            {
                                if (link.referenceGender)
                                {
                                    if (pawn.gender == Gender.Male && link.male != null)
                                        path = link.male;
                                    else if (pawn.gender == Gender.Female && link.female != null)
                                        path = link.female;
                                    else if (link.body != null)
                                        path = link.body;
                                }
                                else
                                {
                                    if (pawn.story?.bodyType == BodyTypeDefOf.Male && link.male != null)
                                        path = link.male;
                                    else if (pawn.story?.bodyType == BodyTypeDefOf.Female && link.female != null)
                                        path = link.female;
                                    else if (pawn.story?.bodyType == BodyTypeDefOf.Fat && link.fat != null)
                                        path = link.fat;
                                    else if (pawn.story?.bodyType == BodyTypeDefOf.Hulk && link.hulk != null)
                                        path = link.hulk;
                                    else if (pawn.story?.bodyType == BodyTypeDefOf.Thin && link.thin != null)
                                        path = link.thin;
                                    else if (link.body != null)
                                        path = link.body;
                                }
                            }
                            break;
                        }
                    if (path != null)
                    {
                        __result = GraphicDatabase.Get<Graphic_Multi>(path, shader, Vector2.one, pawn.story?.SkinColor ?? Color.white);
                        return;
                    }
                }
            }
            else if (Cache == null && pawn.genes?.GenesListForReading.NullOrEmpty() == false) // Should only occur while in the initial game creation stuff
                foreach (var gene in pawn.genes.GenesListForReading)
                    if (gene.def.HasModExtension<EBSGBodyExtension>())
                    {
                        var extension = gene.def.GetModExtension<EBSGBodyExtension>();
                        if (extension.InAges(pawn))
                        {
                            string path = null;
                            foreach (var link in extension.ageGraphics)
                                if (link.ageRange.Includes(pawn.ageTracker.AgeBiologicalYearsFloat))
                                {
                                    if (pawn.DevelopmentalStage == DevelopmentalStage.Baby || pawn.DevelopmentalStage == DevelopmentalStage.Child)
                                    {
                                        if (pawn.gender == Gender.Male && link.maleChild != null)
                                            path = link.maleChild;
                                        else if (pawn.gender == Gender.Female && link.femaleChild != null)
                                            path = link.femaleChild;
                                        else if (link.child != null)
                                            path = link.child;
                                    }
                                    else
                                    {
                                        if (link.referenceGender)
                                        {
                                            if (pawn.gender == Gender.Male && link.male != null)
                                                path = link.male;
                                            else if (pawn.gender == Gender.Female && link.female != null)
                                                path = link.female;
                                            else if (link.body != null)
                                                path = link.body;
                                        }
                                        else
                                        {
                                            if (pawn.story?.bodyType == BodyTypeDefOf.Male && link.male != null)
                                                path = link.male;
                                            else if (pawn.story?.bodyType == BodyTypeDefOf.Female && link.female != null)
                                                path = link.female;
                                            else if (pawn.story?.bodyType == BodyTypeDefOf.Fat && link.fat != null)
                                                path = link.fat;
                                            else if (pawn.story?.bodyType == BodyTypeDefOf.Hulk && link.hulk != null)
                                                path = link.hulk;
                                            else if (pawn.story?.bodyType == BodyTypeDefOf.Thin && link.thin != null)
                                                path = link.thin;
                                            else if (link.body != null)
                                                path = link.body;
                                        }
                                    }
                                    break;
                                }
                            if (path != null)
                            {
                                __result = GraphicDatabase.Get<Graphic_Multi>(path, shader, Vector2.one, pawn.story?.SkinColor ?? Color.white);
                                return;
                            }
                        }
                    }
        }

        public static void PregnantAddPostfix(Hediff_Pregnant __instance, Pawn ___pawn)
        {
            // Hediff checks are used to minimize the risk of accidentally messing up another mod's pregnancy changes
            if (Cache?.pregnancyReplacingGenes.NullOrEmpty() == false && __instance.def == HediffDefOf.PregnantHuman && ___pawn.HasHediff(HediffDefOf.PregnantHuman) &&
                ___pawn.PawnHasAnyOfGenes(out var pregGene, Cache.pregnancyReplacingGenes))
            {
                var extension = pregGene.GetModExtension<PregnancyReplacerExtension>();

                if (extension.fatherRequiresOneOf.NullOrEmpty() || __instance.Father.HasAnyOfRelatedGene(extension.fatherRequiresOneOf))
                {
                    ___pawn.AddOrAppendHediffs(extension.initialSeverity, extension.increaseSeverity, extension.motherHediff, extension.replacementHediffs, __instance.Father);
                    __instance.Father.AddOrAppendHediffs(extension.initialSeverity, extension.increaseSeverity, extension.fatherHediff, null, ___pawn);
                    if (!extension.spawnThings.NullOrEmpty())
                    {
                        if (EBSGUtilities.GenerateThingFromCountClass(extension.spawnThings, out var things, ___pawn, __instance.Father))
                            if (___pawn.Spawned)
                                foreach (var thing in things)
                                    GenSpawn.Spawn(thing, ___pawn.Position, ___pawn.Map);
                            else
                                ___pawn.inventory.innerContainer.TryAddRangeOrTransfer(things);
                    }
                    if (extension.filth != null && ___pawn.Spawned)
                        FilthMaker.TryMakeFilth(___pawn.Position, ___pawn.Map, extension.filth, extension.filthCount.RandomInRange);
                }

                ___pawn.health.RemoveHediff(__instance);
            }
        }

        public static void PostLovinPostfix(Pawn pawn, JobDriver_Lovin __instance)
        {
            if (Cache?.lovinAddinGenes.NullOrEmpty() != false) return;
            var Partner = (Pawn)(Thing)__instance.job.GetTarget(TargetIndex.A);
            if (Partner == null) return; // Shouldn't be able to happen but better to be safe
            var lovinGenes = pawn.GetAllGenesOnListFromPawn(Cache.lovinAddinGenes)
                .Select(g => g.GetModExtension<PostLovinThingsExtension>())
                .Where(e => !e.Disabled(pawn, Partner))
                .ToList();
                
            if (lovinGenes.Any())
                foreach (var extension in lovinGenes)
                {
                    pawn.AddHediffToParts(extension.hediffsToApplySelf);
                    Partner.AddHediffToParts(extension.hediffsToApplyPartner);
                    if (!extension.spawnThings.NullOrEmpty())
                    {
                        if (EBSGUtilities.GenerateThingFromCountClass(extension.spawnThings, out var things, pawn, Partner))
                            if (pawn.Spawned)
                                foreach (var thing in things)
                                    GenSpawn.Spawn(thing, pawn.Position, pawn.Map);
                            else
                                pawn.inventory.innerContainer.TryAddRangeOrTransfer(things);
                    }
                    if (extension.filth != null && pawn.Spawned)
                        FilthMaker.TryMakeFilth(pawn.Position, pawn.Map, extension.filth, extension.filthCount.RandomInRange);

                    if (extension.damageToSelf != null && Rand.Chance(extension.selfDamageChance))
                    {
                        BodyPartRecord hitPart = null;
                        if (!extension.selfBodyParts.NullOrEmpty())
                            hitPart = pawn.GetSemiRandomPartFromList(extension.selfBodyParts);
                        pawn.TakeDamage(new DamageInfo(extension.damageToSelf, extension.damageToSelfAmount, hitPart: hitPart));
                    }

                    if (extension.damageToPartner != null && Rand.Chance(extension.partnerDamageChance))
                    {
                        BodyPartRecord hitPart = null;
                        if (!extension.partnerBodyParts.NullOrEmpty())
                            hitPart = Partner.GetSemiRandomPartFromList(extension.partnerBodyParts);
                        Partner.TakeDamage(new DamageInfo(extension.damageToPartner, extension.damageAmount, hitPart: hitPart));
                    }

                    if (extension.selfMemory != null && pawn.needs?.mood?.thoughts?.memories != null)
                    {
                        pawn.needs.mood.thoughts.memories.RemoveMemoriesOfDefWhereOtherPawnIs(ThoughtDefOf.GotSomeLovin, Partner);
                        pawn.needs.mood.thoughts.memories.TryGainMemory(extension.selfMemory, Partner);
                    }

                    if (extension.partnerMemory != null && Partner.needs?.mood?.thoughts?.memories != null)
                    {
                        Partner.needs.mood.thoughts.memories.RemoveMemoriesOfDefWhereOtherPawnIs(ThoughtDefOf.GotSomeLovin, pawn);
                        Partner.needs.mood.thoughts.memories.TryGainMemory(extension.partnerMemory, pawn);
                    }
                }

            if (Cache?.partnerLovinMemoryReplacer.NullOrEmpty() == false && Partner.HasAnyGenes() &&
                Partner.genes.GenesListForReading.Any(g => g.Active && g.def.GetModExtension<PostLovinThingsExtension>()?.DisabledByOther(pawn) == false))
                pawn.needs?.mood?.thoughts?.memories?.RemoveMemoriesOfDefWhereOtherPawnIs(ThoughtDefOf.GotSomeLovin, Partner);
        }

        public static void ButcherProductsPostfix(Pawn __instance, ref IEnumerable<Thing> __result, float efficiency)
        {
            if (Cache?.butcherProductGenes.NullOrEmpty() == false && __instance.PawnHasAnyOfGenes(out _, Cache.butcherProductGenes))
            {
                var newResult = new List<Thing>(__result);

                ThingDef meat = null;
                var meatAmountFactor = 1f;
                ThingDef leather = null;
                var leatherAmountFactor = 1f;

                foreach (var gene in __instance.GetAllGenesOnListFromPawn(Cache.butcherProductGenes))
                {
                    var extension = gene.GetModExtension<ButcherProductExtension>();

                    if (meat == null && extension.meatReplacement != null)
                    {
                        meat = extension.meatReplacement;
                        meatAmountFactor = extension.meatAmountFactor;
                    }

                    if (leather == null && extension.leatherReplacement != null)
                    {
                        leather = extension.leatherReplacement;
                        leatherAmountFactor = extension.leatherAmountFactor;
                    }

                    if (EBSGUtilities.GenerateThingFromCountClass(extension.things, out var things, __instance))
                    {
                        if (extension.useEfficiency)
                            foreach (var thing in things)
                                thing.stackCount = GenMath.RoundRandom(thing.stackCount * efficiency);
                        newResult.AddRange(things);
                    }
                }

                if (meat != null && __instance.RaceProps.meatDef != null)
                    for (var i = 0; i < newResult.Count; i++)
                        if (newResult[i].def == __instance.RaceProps.meatDef)
                        {
                            var thing = ThingMaker.MakeThing(meat);
                            thing.stackCount = GenMath.RoundRandom(__instance.StatOrOne(StatDefOf.MeatAmount) * efficiency * meatAmountFactor);
                            newResult.Replace(newResult[i], thing);
                            break;
                        }

                if (leather != null && __instance.RaceProps.leatherDef != null)
                    for (var i = 0; i < newResult.Count; i++)
                        if (newResult[i].def == __instance.RaceProps.leatherDef)
                        {
                            var thing = ThingMaker.MakeThing(leather);
                            thing.stackCount = GenMath.RoundRandom(__instance.StatOrOne(StatDefOf.LeatherAmount) * efficiency * leatherAmountFactor);
                            newResult.Replace(newResult[i], thing);
                            break;
                        }

                __result = newResult.AsEnumerable();
            }
        }

        public static void RenderPawnAtPostfix(Vector3 drawLoc, Pawn ___pawn)
        {
            if (Cache?.shieldHediffs.NullOrEmpty() == false && !___pawn.DeadOrDowned && 
                ___pawn.PawnHasAnyOfHediffs(Cache.shieldHediffs, out List<Hediff> shields))
                foreach (var shield in shields)
                    if (shield.TryGetComp<HediffComp_Shield>()?.Draw(drawLoc) == true)
                        break; // Only draws the first one it finds to avoid clutter
        }

        public static void PreApplyDamagePrefix(ref DamageInfo dinfo, Thing __instance)
        {
            if (!__instance.Spawned || dinfo.Instigator == null)
                return;
            if (dinfo.Def.isExplosive)
                return;

            bool ranged = dinfo.Weapon?.IsRangedWeapon == true || dinfo.Def?.isRanged == true;
            bool melee = dinfo.WeaponBodyPartGroup != null || dinfo.Weapon?.IsMeleeWeapon != false;
            
            if (!ranged && !melee) return;
            
            if (Cache?.critDamageGenes?.NullOrEmpty() == false && dinfo.Instigator is Pawn p && p.GetAllGenesOnListFromPawn(Cache.critDamageGenes, out var crits))
            {
                var dmg = dinfo.Amount;
                foreach (var c in crits.Select(g => g.GetModExtension<CritDamageExtension>()))
                {
                    if (ranged)
                    {
                        if (c.rangedChance?.Success(p, __instance) != false)
                        {
                            c.rangedSound.PlayOneShot(SoundInfo.InMap(__instance));
                            dmg *= c.rangedFactor.RandomInRange;
                        }
                    }
                    else if (c.meleeChance?.Success(p, __instance) != false)
                    {
                        c.meleeSound?.PlayOneShot(SoundInfo.InMap(__instance));
                        dmg *= c.meleeFactor.RandomInRange;
                    }

                    if (dmg == 0)
                        break;
                }
                dinfo.SetAmount(dmg);
            }
        }

        public static void PreApplyDamagePostfix(ref DamageInfo dinfo, ref bool absorbed, Thing __instance)
        {
            if (!absorbed && Cache?.shieldHediffs.NullOrEmpty() == false &&
                __instance is Pawn pawn && pawn.PawnHasAnyOfHediffs(Cache.shieldHediffs, out List<Hediff> shields))
                foreach (var s in shields.Select(shield => shield.TryGetComp<HediffComp_Shield>()))
                {
                    s.PostPreApplyDamage(ref dinfo, out absorbed);
                    if (absorbed) return;
                }
        }

        public static void CanHitTargetFromPostfix(ref bool __result, Verb __instance)
        {
            if (!__result) return;

            if (__instance.EquipmentSource?.def.HasModExtension<TurretRoofBlocked>() == true)
            {
                __result = !__instance.Caster.PositionHeld.Roofed(__instance.Caster.MapHeld);
                return;
            }

            if (Cache?.shieldHediffs.NullOrEmpty() == false && __instance.Caster is Pawn pawn &&
                pawn.PawnHasAnyOfHediffs(Cache.shieldHediffs, out List<Hediff> shields))
                foreach (var shield in shields)
                    if (shield.TryGetComp<HediffComp_Shield>()?.CompAllowVerbCast(__instance) == false)
                    {
                        __result = false;
                        return;
                    }
        }

        public static void StanceWarmupPostfix(Verb verb, LocalTargetInfo focusTarg)
        {
            if (Cache?.shieldEquipment.NullOrEmpty() == false || Cache?.shieldHediffs.NullOrEmpty() == false)
                if (focusTarg.HasThing && focusTarg.Thing is Pawn pawn && !pawn.Downed &&
                    (!(verb is Verb_CastAbility cast) || cast.Ability.def.hostile))
                {
                    if (!Cache.shieldEquipment.NullOrEmpty() && pawn.apparel?.WornApparel.NullOrEmpty() == false)
                    {
                        var shields = new List<Apparel>(pawn.apparel.WornApparel.Where((arg) => Cache.shieldEquipment.Contains(arg.def)));
                        if (!shields.NullOrEmpty())
                            foreach (var apparel in shields)
                            {
                                var shield = apparel.GetComp<CompShieldEquipment>();
                                shield.ResetDisplayCooldown();
                            }
                    }
                    if (!Cache.shieldHediffs.NullOrEmpty() && pawn.PawnHasAnyOfHediffs(Cache.shieldHediffs, out List<Hediff> shieldHediffs))
                        foreach (var hediff in shieldHediffs)
                        {
                            var shield = hediff.TryGetComp<HediffComp_Shield>();
                            shield.ResetDisplayCooldown();
                        }
                }
        }

        public static void SatisfyChemicalGenesPostfix(Pawn pawn)
        {
            if (Cache?.idgGenes.NullOrEmpty() == false && pawn.HasAnyOfRelatedGene(Cache.idgGenes))
                foreach (var gene in pawn.genes.GenesListForReading)
                    if (gene is Gene_Dependency dependency)
                        dependency.Reset();
        }

        public static void TrySatisfyChemicalDependenciesPostfix(Pawn pawn, Caravan_NeedsTracker __instance, Caravan ___caravan)
        {
            if (Cache?.idgGenes.NullOrEmpty() == false && pawn.HasAnyOfRelatedGene(Cache.idgGenes))
                foreach (var gene in pawn.genes.GenesListForReading)
                    if (gene is Gene_Dependency dependency && dependency.LinkedHediff.ShouldSatisfy)
                    {
                        var inventory = CaravanInventoryUtility.AllInventoryItems(___caravan);
                        if (!inventory.NullOrEmpty())
                            foreach (var thing in inventory)
                                if (dependency.ValidIngest(thing))
                                {
                                    __instance.IngestDrug(pawn, thing, CaravanInventoryUtility.GetOwnerOf(___caravan, thing));
                                    break;
                                }
                    }
        }

        public static void GenerateInitialHediffsPostfix(Pawn pawn, PawnGenerationRequest request)
        {
            if (pawn.kindDef.HasModExtension<ForceStartingHediffsExtension>() && request.AllowedDevelopmentalStages.Newborn() &&
                !pawn.kindDef.startingHediffs.NullOrEmpty())
                HealthUtility.AddStartingHediffs(pawn, pawn.kindDef.startingHediffs);
        }

        public static void ResurrectMechProductsPostfix(ref Thing __result)
        {
            if (__result is Pawn pawn && pawn.kindDef.HasModExtension<ForceStartingHediffsExtension>() &&
                !pawn.kindDef.startingHediffs.NullOrEmpty())
                HealthUtility.AddStartingHediffs(pawn, pawn.kindDef.startingHediffs);
        }

        public static void WarmupInterruptPostfix(Verb ___verb, LocalTargetInfo ___focusTarg)
        {
            if (___verb is Verb_CastAbility abilityVerb)
            {
                var dot = abilityVerb.ability.CompOfType<CompAbilityEffect_DamageOverTime>();
                dot?.Interrupted(___focusTarg.Pawn);
                var interrupt = abilityVerb.ability.CompOfType<CompAbilityEffect_InterruptOnDamaged>();
                interrupt?.Interrupted(___focusTarg.Pawn);
            }
        }

        public static void PawnNameColorOfPostfix(ref Color __result, Pawn pawn)
        {
            var newColor = Cache?.GetPawnNameColor(pawn);
            if (newColor != null)
                __result = (Color)newColor;
        }

        public static void MakeDownedPostfix(DamageInfo? dinfo, ref Pawn ___pawn, Hediff hediff)
        {
            if (dinfo?.Instigator != null && ___pawn?.needs?.mood?.thoughts?.memories != null
                && dinfo?.Instigator.Faction != ___pawn.Faction && 
                (___pawn.GuestStatus == null || dinfo?.Instigator.Faction != ___pawn.GetExtraHostFaction()) &&
                ___pawn.GetAllGenesOnListFromPawn(Cache?.downedMemoryGenes, out var matches))
            {
                var enemy = dinfo?.Instigator as Pawn;

                foreach (var extension in matches.Select(item => item.GetModExtension<EBSGExtension>()).Where(extension => 
                             extension.ignoredHediffsCausingDowning.NullOrEmpty() || !extension.ignoredHediffsCausingDowning.Contains(hediff.def)))
                {
                    if (extension.downedMemory != null)
                        ___pawn.needs.mood.thoughts.memories.TryGainMemory(extension.downedMemory, enemy);

                    if (enemy != null)
                    {
                        if (extension.downedByPawnMemory != null)
                            ___pawn.needs.mood.thoughts.memories.TryGainMemory(extension.downedByPawnMemory, enemy);

                        if (enemy.IsSubhuman || enemy.RaceProps.IsAnomalyEntity)
                        {
                            if (extension.downedByEntityMemory != null)
                                ___pawn.needs.mood.thoughts.memories.TryGainMemory(extension.downedByEntityMemory, enemy);
                        }
                        else if (enemy.RaceProps.Humanlike)
                        {
                            if (extension.downedByHumanlikeMemory != null)
                                ___pawn.needs.mood.thoughts.memories.TryGainMemory(extension.downedByHumanlikeMemory, enemy);
                        }
                        else if (enemy.RaceProps.Insect)
                        {
                            if (extension.downedByInsectMemory != null)
                                ___pawn.needs.mood.thoughts.memories.TryGainMemory(extension.downedByInsectMemory, enemy);
                        }
                        else if (enemy.IsAnimal)
                        {
                            if (extension.downedByAnimalMemory != null)
                                ___pawn.needs.mood.thoughts.memories.TryGainMemory(extension.downedByAnimalMemory, enemy);
                        }
                        else if (enemy.IsMechanical())
                        {
                            if (extension.downedByMechMemory != null)
                                ___pawn.needs.mood.thoughts.memories.TryGainMemory(extension.downedByMechMemory, enemy);
                        }
                    }
                }
            }
        }

        public static void AnyNonDownedColonistPostfix(ref bool __result, IEnumerable<IThingHolder> pods)
        {
            if (!__result && pods.Count() == 1 && pods.First() is CompTransporter transporter && transporter.parent is Building_LaunchAbilityPod)
                __result = true;
        }

        public static void RecalculateSuppressionPostfix(List<Trait> ___allTraits, Pawn ___pawn)
        {
            // If the pawn doesn't have genes or traits, get out of here
            if (!ModsConfig.BiotechActive || ___pawn.genes?.GenesListForReading.NullOrEmpty() != false || ___allTraits.NullOrEmpty())
                return;

            // Only need to continue if one of the traits is active and not caused by a gene
            var geneTraits = ___allTraits.Where(t => !t.suppressedByTrait && t.suppressedByGene == null && t.sourceGene == null);
            if (geneTraits.EnumerableNullOrEmpty())
                return;
            
            if (Cache == null) // When generating initial characters, we need to go through all their genes to check if they have the extension, and if the extension has the bool set to True
                SuppressTraits(___pawn.genes.GenesListForReading.FirstOrDefault(g => g.def.GetModExtension<EBSGExtension>()?.suppressNonGeneticTraits == true), geneTraits);
            else if (Cache.suppressNonGeneticTraits.Any())
                SuppressTraits(___pawn.genes.GenesListForReading.FirstOrDefault(g => Cache.suppressNonGeneticTraits.Contains(g.def)), geneTraits);
        }

        private static void SuppressTraits(Gene cause, IEnumerable<Trait> traits)
        {
            if (cause == null) return;

            foreach (var trait in traits)
                trait.suppressedByGene = cause;
        }
        
        public static void ProjectileImpactPrefix(Projectile __instance)
        {
            var impactEffect = __instance.TryGetComp<ProjectileComp_ImpactEffect>();
            impactEffect?.Impact();
        }

        public static void TurretCanShootPostfix(CompTurretGun __instance, ref bool __result)
        {
            if (__result && __instance.gun.def.HasModExtension<TurretRoofBlocked>() && __instance.parent is Thing t && t.MapHeld != null)
                __result = !t.PositionHeld.Roofed(t.MapHeld);
        }

        public static void InstallInitialPartPostfix(Pawn pawn, ThingDef partDef)
        {
            var modular = partDef.GetCompProperties<CompProperties_UseEffectHediffModule>();
            if (modular == null) return;
            foreach (var holder in pawn.health.hediffSet.hediffs.Select(h => h.TryGetComp<HediffComp_Modular>()))
            {
                if (holder == null) continue;
                var slots = holder.GetOpenSlots(modular, out _);
                if (slots.NullOrEmpty()) continue;
                
                // Need to make the thing so it can be stored as if it were used naturally
                var thing = ThingMaker.MakeThing(partDef) as ThingWithComps;
                var comp = thing.GetComp<CompUseEffect_HediffModule>();
                comp.ownerHediff = holder.parent;
                comp.usedSlot = slots.First().slotID;
                holder.InstallModule(thing);
                return;
            }
            // If we have reached this point, then we have a modular hediff with no holder available
            Log.Warning($"Tried to add {partDef.defName} to {pawn.LabelShort}, but could not find a place to attach it to. Please double-check that the module is being added after the main hediff.");
        }

        public static bool ClaimBedIfNonMedicalPrefix(ref bool __result, Building_Bed newBed, Pawn ___pawn)
        {
            if (newBed.TryGetComp<CompComaGeneBindable>(out _))
            {
                __result = ___pawn.ownership.ClaimDeathrestCasket(newBed);
                return false;
            }
            return true;
        }

        public static void NeedFrozenPostfix(ref bool __result, Pawn ___pawn)
        {
            if (Cache?.ComaNeedsExist() == true && !__result)
            {
                var comaNeed = ___pawn.needs.TryGetNeed<Need_ComaGene>();
                if (comaNeed != null)
                    if (comaNeed.Comatose)
                        __result = true;
                    else
                        foreach (var need in ___pawn.needs.AllNeeds)
                            if (need is Need_ComaGene coma && coma.Comatose)
                            {
                                __result = true;
                                break;
                            }
            }
        }

        public static void MeleeDPSPostfix(ref float __result, StatRequest req, bool applyPostProcess = true)
        {
            if (req.Thing is Pawn pawn)
                __result *= pawn.StatOrOne(EBSGDefOf.EBSG_OutgoingDamageFactor);
        }

        public static void FertilityByAgeAgeFactorPostfix(ref float __result, Pawn pawn)
        {
            if (Cache?.fertilityChangingGenes.NullOrEmpty() == false && pawn != null && pawn.RaceProps.Humanlike && pawn.Spawned)
                if (pawn.PawnHasAnyOfGenes(out var gene, Cache.fertilityChangingGenes))
                {
                    var extension = gene.GetModExtension<FertilityByGenderAgeExtension>();
                    var alreadyFoundGenes = new List<GeneDef>
                    {
                        gene
                    };

                    // Goes down the list of overriding genes until it finds one that doesn't have any overriding genes, catches itself in an eternal loop, or the pawn doesn't have an overriding gene
                    while (!extension.overridingGenes.NullOrEmpty())
                        if (pawn.PawnHasAnyOfGenes(out var first, extension.overridingGenes))
                        {
                            if (alreadyFoundGenes.Contains(first)) break; // Ensures nobody can put it in an eternal loop
                            extension = first.GetModExtension<FertilityByGenderAgeExtension>();
                            if (extension == null) // In the event that an overriding gene doesn't have the extension, assuming it's just there to override the effects from the base gene
                                return;
                            alreadyFoundGenes.Add(first);
                        }
                        else break; // If the pawn doesn't have an overriding gene, then this is the final gene to use

                    if (extension.maleFertilityAgeFactor != null && pawn.gender == Gender.Male)
                        __result = extension.maleFertilityAgeFactor.Evaluate(pawn.ageTracker.AgeBiologicalYearsFloat);
                    else if (extension.femaleFertilityAgeFactor != null && pawn.gender == Gender.Female)
                        __result = extension.femaleFertilityAgeFactor.Evaluate(pawn.ageTracker.AgeBiologicalYearsFloat);
                    else if (extension.fertilityAgeFactor != null)
                        __result = extension.fertilityAgeFactor.Evaluate(pawn.ageTracker.AgeBiologicalYearsFloat);
                }
        }

        public static void PreActivatePostfix(Ability __instance, Pawn ___pawn)
        {
            if (Cache?.needEquippableAbilityPatches == true && ___pawn.RaceProps.Humanlike && !___pawn.DeadOrDowned && (___pawn.Spawned || ___pawn.GetCaravan() != null))
            {
                if (___pawn.apparel?.WornApparel.NullOrEmpty() == false)
                {
                    var equipment = new List<Apparel>(___pawn.apparel.WornApparel);
                    foreach (var thing in equipment)
                        thing.TryGetComp<CompAbilityLimitedCharges>()?.UsedAbility(__instance);
                }

                if (___pawn.equipment?.AllEquipmentListForReading.NullOrEmpty() == false)
                {
                    var equipment = new List<ThingWithComps>(___pawn.equipment.AllEquipmentListForReading);
                    foreach (var thing in equipment)
                        thing.TryGetComp<CompAbilityLimitedCharges>()?.UsedAbility(__instance);
                }
            }
        }

        public static void IsForbiddenPostfix(Thing t, Pawn pawn, ref bool __result)
        {
            if (!__result && t is Corpse corpse && (t.Faction == null || pawn.Faction == null || t.Faction != pawn.Faction))
            {
                var multipleLives = Current.Game.GetComponent<MultipleLives_Component>();
                if (multipleLives != null && multipleLives.loaded && !multipleLives.forbiddenCorpses.NullOrEmpty())
                    __result = multipleLives.forbiddenCorpses.Contains(corpse);
            }
        }

        public static void IsBloodfeederPostfix(Pawn pawn, ref bool __result)
        {
            if (!__result)
                __result = pawn.HasAnyOfRelatedGene(EBSGDefOf.EBSG_Recorder?.bloodfeederGenes);
        }

        public static void RecacheGenesPostfix(Thing target, ref List<Gene> ___xenogenes, ref List<Gene> ___endogenes)
        {
            if (target is Pawn pawn)
            {
                var remXenogenes = new List<Gene>();
                var remEndogenes = new List<Gene>();
                
                if (pawn.genes?.Xenotype?.GetModExtension<EBSGExtension>()?.hideAllInactiveGenesForXenotype == true)
                {
                    if (!___xenogenes.NullOrEmpty())
                        remXenogenes.AddRange(___xenogenes.Where((arg) => arg.Overridden));

                    if (!___endogenes.NullOrEmpty())
                        remEndogenes.AddRange(___endogenes.Where(arg => arg.Overridden));
                }
                else
                {
                    if (pawn.genes?.Xenotype?.HasModExtension<EBSGExtension>() == true)
                    {
                        var extension = pawn.genes.Xenotype.GetModExtension<EBSGExtension>();
                        if (extension.hideAllInactiveSkinColorGenesForXenotype)
                        {
                            if (!___xenogenes.NullOrEmpty())
                                remXenogenes.AddRange(___xenogenes.Where((arg) => arg.Overridden && arg.def.endogeneCategory == EndogeneCategory.Melanin));

                            if (!___endogenes.NullOrEmpty())
                                remEndogenes.AddRange(___endogenes.Where(arg => arg.Overridden && arg.def.endogeneCategory == EndogeneCategory.Melanin));
                        }

                        if (extension.hideAllInactiveHairColorGenesForXenotype)
                        {
                            if (!___xenogenes.NullOrEmpty())
                                remXenogenes.AddRange(___xenogenes.Where((arg) => arg.Overridden && arg.def.endogeneCategory == EndogeneCategory.HairColor));

                            if (!___endogenes.NullOrEmpty())
                                remEndogenes.AddRange(___endogenes.Where(arg => arg.Overridden && arg.def.endogeneCategory == EndogeneCategory.HairColor));
                        }
                    }

                    if (Cache?.hiddenWhenInactive?.NullOrEmpty() == false)
                    {
                        if (!___xenogenes.NullOrEmpty())
                            remXenogenes.AddRange(___xenogenes.Where((arg) => arg.Overridden && Cache.hiddenWhenInactive.Contains(arg.def)));

                        if (!___endogenes.NullOrEmpty())
                            remEndogenes.AddRange(___endogenes.Where(arg => arg.Overridden && Cache.hiddenWhenInactive.Contains(arg.def)));
                    }
                }

                if (!remXenogenes.NullOrEmpty())
                    ___xenogenes.RemoveWhere((arg) => remXenogenes.Contains(arg));

                if (!remEndogenes.NullOrEmpty())
                    ___endogenes.RemoveWhere((arg) => remEndogenes.Contains(arg));
            }
        }

        public static void PawnIdeoCanAcceptReimplantPostfix(ref bool __result, Pawn implanter, Pawn implantee)
        {
            if (__result && Cache?.propagateEvents.NullOrEmpty() == false && implanter.genes != null)
                foreach (var gene in implanter.genes.GenesListForReading)
                    if (Cache.propagateEvents.ContainsKey(gene.def) && !IdeoUtility.DoerWillingToDo(Cache.propagateEvents[gene.def], implantee))
                    {
                        __result = false;
                        return;
                    }
        }

        public static void PawnIdeoDisallowsImplantingPostFix(ref bool __result, Pawn selPawn, ref Xenogerm __instance)
        {
            if (!__result && Cache?.propagateEvents.NullOrEmpty() == false)
                foreach (var gene in __instance.GeneSet.GenesListForReading)
                    if (Cache.propagateEvents.ContainsKey(gene) && !IdeoUtility.DoerWillingToDo(Cache.propagateEvents[gene], selPawn))
                    {
                        __result = true;
                        return;
                    }
        }

        public static void GainTraitPostfix(TraitSet __instance, Trait trait)
        {
            var t = __instance.GetTrait(trait.def);
            // Check to make sure the trait was added, wasn't suppressed, and try to minimize the risk of duplicates messing things up
            if (t != null && __instance.allTraits.Last() == t)
            {
                var extension = t.def.GetModExtension<EBSGExtension>();
                if (extension?.hediffsToApply.NullOrEmpty() == false)
                    t.pawn.AddHediffToParts(extension.hediffsToApply, degree: t.Degree);
            }
        }

        public static void RemoveTraitPrefix(TraitSet __instance, Trait trait)
        {
            var t = __instance.GetTrait(trait.def);
            // Check to make sure the pawn actually has the trait
            if (t != null)
            {
                var extension = t.def.GetModExtension<EBSGExtension>();
                if (extension?.hediffsToApply.NullOrEmpty() == false)
                    t.pawn.RemoveHediffsFromParts(extension.hediffsToApply, degree: t.Degree);
            }
        }

        // Harmony patches for stats

        public static void DeathrestEfficiencyPostfix(ref float __result, Pawn ___pawn)
        {
            if (___pawn != null)
                __result *= ___pawn.StatOrOne(EBSGDefOf.EBSG_DeathrestEfficiency);
        }

        public static void DeathrestNeedIntervalPostfix(ref Need_Deathrest __instance, Pawn ___pawn)
        {
            if (!__instance.Deathresting)
                __instance.CurLevel += -1f / 30f / 400f * (___pawn.StatOrOne(EBSGDefOf.EBSG_DeathrestFallRate) - 1);
            else
                __instance.CurLevel += 1f / 30f / 400f * (___pawn.StatOrOne(EBSGDefOf.EBSG_DeathrestRiseRate) - 1);
        }

        public static void GrowthPointStatPostfix(ref float __result, Pawn ___pawn)
        {
            if (___pawn != null)
                __result *= ___pawn.StatOrOne(EBSGDefOf.EBSG_GrowthPointRate);
        }

        public static void KillThirstPostfix(Pawn ___pawn)
        {
            if (___pawn != null && ModsConfig.BiotechActive)
            {
                Need killThirst = ___pawn.needs.TryGetNeed<Need_KillThirst>();
                if (killThirst != null)
                    ___pawn.needs.TryGetNeed<Need_KillThirst>().CurLevel -= 8.333333E-05f * (___pawn.StatOrOne(EBSGDefOf.EBSG_KillThirstRate) - 1);
            }
        }

        public static void GainJoyPrefix(ref float amount, Pawn ___pawn)
        {
            amount *= ___pawn.StatOrOne(EBSGDefOf.EBSG_JoyRiseRate);
        }

        public static void IndoorsIntervalPostfix(Need __instance, Pawn ___pawn, ref float ___lastEffectiveDelta)
        {
            if (!___pawn.Dead && ___pawn.needs.PrefersIndoors && !___pawn.NeedFrozen(__instance.def))
            {
                var stat = ___lastEffectiveDelta > 0 ? ___pawn.StatOrOne(EBSGDefOf.EBSG_IndoorsRiseRate) : ___pawn.StatOrOne(EBSGDefOf.EBSG_IndoorsFallRate);
                var change = ___lastEffectiveDelta * stat - ___lastEffectiveDelta;
                __instance.CurLevel += change;
                ___lastEffectiveDelta += change;
            }
        }

        public static void OutdoorsIntervalPostfix(Need __instance, Pawn ___pawn, ref float ___lastEffectiveDelta)
        {
            if (!___pawn.Dead && ___pawn.needs.PrefersOutdoors && !___pawn.NeedFrozen(__instance.def))
            {
                var stat = ___lastEffectiveDelta > 0 ? ___pawn.StatOrOne(EBSGDefOf.EBSG_OutdoorsRiseRate) : ___pawn.StatOrOne(EBSGDefOf.EBSG_OutdoorsFallRate);
                var change = ___lastEffectiveDelta * stat - ___lastEffectiveDelta;
                __instance.CurLevel += change;
                ___lastEffectiveDelta += change;
            }
        }

        public static void SeekerNeedMultiplier(NeedDef ___def, Need __instance, Pawn ___pawn)
        {
            if (__instance == null || ___def == null || __instance.CurLevelPercentage <= 0 || __instance.CurLevelPercentage >= 1 || ___pawn?.NeedFrozen(___def) != false) 
                return; // If already at min/max, no need to do anything else
            
            var increase = ___def.seekerRisePerHour * 0.06f;
            var decrease = ___def.seekerFallPerHour * -0.06f;
            var curInstantLevel = __instance.CurInstantLevel;
            var increasing = curInstantLevel > __instance.CurLevel;
            var change = 0f;
            switch (___def.ToString())
            {
                case "Beauty":
                    if (___pawn.needs?.beauty == null) return;
                    if (increasing)
                        change = increase * (___pawn.StatOrOne(EBSGDefOf.EBSG_BeautyRiseRate) - 1);
                    else
                         change = decrease * (___pawn.StatOrOne(EBSGDefOf.EBSG_BeautyFallRate) - 1);
                    break;
                case "Comfort":
                    if (___pawn.needs?.comfort == null) return;
                    if (increasing)
                        change = increase * (___pawn.StatOrOne(EBSGDefOf.EBSG_ComfortRiseRate) - 1);
                    else
                        change = decrease * (___pawn.StatOrOne(EBSGDefOf.EBSG_ComfortFallRate) - 1);
                    break;
                case "Mood":
                    if (___pawn.needs?.mood == null) return;
                    if (increasing)
                        change = increase * (___pawn.StatOrOne(EBSGDefOf.EBSG_MoodRiseRate) - 1);
                    else
                        change = decrease * (___pawn.StatOrOne(EBSGDefOf.EBSG_MoodFallRate) - 1);
                    break;
            }
            
            __instance.CurLevel += change;
            __instance.CurLevel = increasing ? Mathf.Min(__instance.CurLevel, curInstantLevel) : Mathf.Max(__instance.CurLevel, curInstantLevel);
        }

        public static void PregnancySpeedPrefix(ref float value, Hediff_Pregnant __instance)
        {
            if (__instance.pawn.RaceProps.Humanlike)
                value += (value - __instance.Severity) * (__instance.pawn.StatOrOne(EBSGDefOf.EBSG_PawnGestationSpeed, StatRequirement.Always, 10000) - 1);
        }

        public static void PsyfocusFallPerDayPostFix(ref float __result, Pawn ___pawn)
        {

            if (___pawn != null && ___pawn.GetPsylinkLevel() > 0)
                __result = (__result + ___pawn.StatOrOne(EBSGDefOf.EBSG_PsyfocusFallRateOffset)) * ___pawn.StatOrOne(EBSGDefOf.EBSG_PsyfocusFallRateFactor);
        }

        public static void FoodFallRatePostfix(Pawn ___pawn, ref float __result)
        {
            __result *= ___pawn.StatOrOne(EBSGDefOf.EBSG_HungerRateFactor);
        }

        public static void BloodRecoveryPostfix(Pawn pawn)
        {
            var hediffSet = pawn.health.hediffSet;
            if (hediffSet.BleedRateTotal < 0.1f)
                HealthUtility.AdjustSeverity(pawn, HediffDefOf.BloodLoss, (-0.00033333333f * pawn.StatOrOne(EBSGDefOf.EBSG_BloodlossRecoveryBonus)));
        }

        public static bool HasSpecialExplosion(Pawn pawn)
        {
            if (pawn.health != null && !pawn.health.hediffSet.hediffs.NullOrEmpty())
                foreach (var hediff in pawn.health.hediffSet.hediffs)
                {
                    var explodingComp = hediff.TryGetComp<HediffComp_ExplodingAttacks>();
                    if (explodingComp != null && explodingComp.Props.validSeverities.ValidValue(hediff.Severity)) return true;
                    var rangedExplodingComp = hediff.TryGetComp<HediffComp_ExplodingRangedAttacks>();
                    if (rangedExplodingComp != null && rangedExplodingComp.Props.validSeverities.ValidValue(hediff.Severity)) return true;
                    var meleeExplodingComp = hediff.TryGetComp<HediffComp_ExplodingMeleeAttacks>();
                    if (meleeExplodingComp != null && meleeExplodingComp.Props.validSeverities.ValidValue(hediff.Severity)) return true;
                }

            return false;
        }

        public static bool DoingSpecialExplosion(Pawn pawn, DamageInfo dinfo, Thing mainTarget)
        {
            if (pawn.health.hediffSet != null)
                foreach (var hediff in pawn.health.hediffSet.hediffs)
                {
                    var explodingComp = hediff.TryGetComp<HediffComp_ExplodingAttacks>();
                    if (explodingComp != null && explodingComp.CurrentlyExploding) return true;

                    var rangedExplodingComp = hediff.TryGetComp<HediffComp_ExplodingRangedAttacks>();
                    if (rangedExplodingComp != null && rangedExplodingComp.CurrentlyExploding) return true;

                    var meleeExplodingComp = hediff.TryGetComp<HediffComp_ExplodingMeleeAttacks>();
                    if (meleeExplodingComp != null && meleeExplodingComp.CurrentlyExploding) return true;
                }
            return false;
        }

        public static void TakeDamagePrefix(ref DamageInfo dinfo, Thing __instance)
        {
            if (__instance is Corpse corpse && corpse.InnerPawn != null && corpse.PawnHasAnyHediff())
            {
                var multipleLives = Current.Game.GetComponent<MultipleLives_Component>();
                if (multipleLives != null && multipleLives.loaded && !multipleLives.forbiddenCorpses.NullOrEmpty() && multipleLives.forbiddenCorpses.Contains(corpse))
                {
                    dinfo.SetAmount(0);
                    return;
                }
            }

            if (__instance is Mineable)
                return;

            var amount = dinfo.Amount;

            if (dinfo.Weapon != null)
            {
                var weaponModStats = dinfo.Weapon.GetModExtension<DamageModifyingStatsExtension>();

                if (weaponModStats?.Outgoing == true)
                    amount = EBSGUtilities.OutStatModifiedDamage(amount, weaponModStats, __instance, dinfo.Instigator);
            }

            if (dinfo.Instigator != null)
            {
                amount *= dinfo.Instigator.StatOrOne(EBSGDefOf.EBSG_OutgoingDamageFactor);
                var attackerModStats = dinfo.Instigator.def.GetModExtension<DamageModifyingStatsExtension>();

                if (attackerModStats?.Outgoing == true)
                    amount = EBSGUtilities.OutStatModifiedDamage(amount, attackerModStats, __instance, dinfo.Instigator);

                if (dinfo.Instigator is Pawn a)
                {
                    if (Cache?.outgoingDamageStatGenes.NullOrEmpty() == false && a.GetAllGenesOnListFromPawn(Cache.outgoingDamageStatGenes, out var statGenes)) 
                        amount = statGenes.Select(gene => gene.GetModExtension<DamageModifyingStatsExtension>())
                            .Aggregate(amount, (current, extension) => EBSGUtilities.OutStatModifiedDamage(current, extension, __instance, a));

                    var attackerKindModStats = a.kindDef.GetModExtension<DamageModifyingStatsExtension>();

                    if (attackerKindModStats?.Outgoing == true)
                        amount = EBSGUtilities.OutStatModifiedDamage(amount, attackerKindModStats, __instance, a);
                }
            }

            var victimModStats = __instance.def.GetModExtension<DamageModifyingStatsExtension>();

            if (victimModStats?.Incoming == true)
                amount = EBSGUtilities.IncStatModifiedDamage(amount, victimModStats, __instance, dinfo.Instigator);

            if (Cache != null && dinfo.Amount > 0 && __instance is Pawn victim)
            {
                var instigator = dinfo.Instigator;
                if (instigator is Pawn attacker)
                {
                    if (victim.RaceProps.Humanlike)
                    {
                        if (!Cache.humanoidSlayingStats.NullOrEmpty()) 
                            amount = Cache.humanoidSlayingStats.Aggregate(amount, (current, stat) => current * attacker.StatOrOne(stat));
                    }
                    else if (victim.RaceProps.Animal)
                    {
                        if (!Cache.animalSlayingStats.NullOrEmpty())
                            amount = Cache.animalSlayingStats.Aggregate(amount, (current, stat) => current * attacker.StatOrOne(stat));
                    }
                    else if (victim.IsMechanical())
                    {
                        if (!Cache.mechanoidSlayingStats.NullOrEmpty())
                            amount = Cache.mechanoidSlayingStats.Aggregate(amount, (current, stat) => current * attacker.StatOrOne(stat));
                    }
                    else if (victim.RaceProps.Insect)
                    {
                        if (!Cache.insectSlayingStats.NullOrEmpty())
                            amount = Cache.insectSlayingStats.Aggregate(amount, (current, stat) => current * attacker.StatOrOne(stat));
                    }
                    else if (ModsConfig.AnomalyActive && victim.RaceProps.IsAnomalyEntity)
                    {
                        if (!Cache.entitySlayingStats.NullOrEmpty())
                            amount = Cache.entitySlayingStats.Aggregate(amount, (current, stat) => current * attacker.StatOrOne(stat));
                    }
                    else if (victim.RaceProps.Dryad)
                    {
                        if (!Cache.dryadSlayingStats.NullOrEmpty())
                            amount = Cache.dryadSlayingStats.Aggregate(amount, (current, stat) => current * attacker.StatOrOne(stat));
                    }
                }

                if (dinfo.Weapon != null)
                {
                    var weapon = dinfo.Weapon;
                    if (victim.RaceProps.Humanlike)
                    {
                        if (!Cache.humanoidSlayingStats.NullOrEmpty())
                            amount = Cache.humanoidSlayingStats.Aggregate(amount, (current, stat) => current * weapon.statBases.GetStatValueFromList(stat, 1));
                    }
                    else if (victim.RaceProps.Animal)
                    {
                        if (!Cache.animalSlayingStats.NullOrEmpty())
                            amount = Cache.animalSlayingStats.Aggregate(amount, (current, stat) => current * weapon.statBases.GetStatValueFromList(stat, 1));
                    }
                    else if (victim.IsMechanical())
                    {
                        if (!Cache.mechanoidSlayingStats.NullOrEmpty())
                            amount = Cache.mechanoidSlayingStats.Aggregate(amount, (current, stat) => current * weapon.statBases.GetStatValueFromList(stat, 1));
                    }
                    else if (victim.RaceProps.Insect)
                    {
                        if (!Cache.insectSlayingStats.NullOrEmpty())
                            amount = Cache.insectSlayingStats.Aggregate(amount, (current, stat) => current * weapon.statBases.GetStatValueFromList(stat, 1));
                    }
                    else if (ModsConfig.AnomalyActive && victim.RaceProps.IsAnomalyEntity)
                    {
                        if (!Cache.entitySlayingStats.NullOrEmpty())
                            amount = Cache.entitySlayingStats.Aggregate(amount, (current, stat) => current * weapon.statBases.GetStatValueFromList(stat, 1));
                    }
                    else if (victim.RaceProps.Dryad)
                    {
                        if (!Cache.dryadSlayingStats.NullOrEmpty())
                            amount = Cache.dryadSlayingStats.Aggregate(amount, (current, stat) => current * weapon.statBases.GetStatValueFromList(stat, 1));
                    }
                }

                if (!Cache.incomingDamageStatGenes.NullOrEmpty() && victim.GetAllGenesOnListFromPawn(Cache.incomingDamageStatGenes, out var incStatGenes)) 
                    amount = incStatGenes.Select(gene => gene.GetModExtension<DamageModifyingStatsExtension>())
                        .Aggregate(amount, (current, extension) => EBSGUtilities.IncStatModifiedDamage(current, extension, victim, instigator));

                var victimKindModStats = victim.kindDef.GetModExtension<DamageModifyingStatsExtension>();

                if (victimKindModStats?.Incoming == true)
                    amount = EBSGUtilities.IncStatModifiedDamage(amount, victimKindModStats, victim, instigator);
            }
            
            dinfo.SetAmount(amount);
        }

        public static void TakeDamagePostfix(ref DamageInfo dinfo, Thing __instance, DamageWorker.DamageResult __result)
        {
            if (Cache?.explosiveAttackHediffs.NullOrEmpty() == false && __instance.MapHeld != null && dinfo.Instigator is Pawn pawn
                && !pawn.Dead && HasSpecialExplosion(pawn) && !DoingSpecialExplosion(pawn, dinfo, __instance)
                && pawn.GetCurrentTarget(false) == __instance && !pawn.CastingAbility())
            {
                foreach (var hediff in pawn.health.hediffSet.hediffs)
                {
                    if (hediff.def.comps.NullOrEmpty()) continue;
                    var explodingComp = hediff.TryGetComp<HediffComp_ExplodingAttacks>();
                    if (explodingComp != null && !explodingComp.CurrentlyExploding && explodingComp.Props.validSeverities.ValidValue(hediff.Severity))
                    {
                        explodingComp.StartCooldown();
                        explodingComp.Props.explosion.DoExplosion(pawn, __instance.PositionHeld, __instance.MapHeld, hediff.Severity);
                    }
                    if (dinfo.Def == null) continue; // Special catch

                    if (dinfo.Def.isRanged)
                    {
                        var rangedExplodingComp = hediff.TryGetComp<HediffComp_ExplodingRangedAttacks>();
                        if (rangedExplodingComp != null && !rangedExplodingComp.CurrentlyExploding && rangedExplodingComp.Props.validSeverities.ValidValue(hediff.Severity))
                        {
                            rangedExplodingComp.StartCooldown();
                            rangedExplodingComp.Props.explosion.DoExplosion(pawn, __instance.PositionHeld, __instance.MapHeld, hediff.Severity);
                        }
                    }
                    else if (!dinfo.Def.isExplosive)
                    {
                        var meleeExplodingComp = hediff.TryGetComp<HediffComp_ExplodingMeleeAttacks>();
                        if (meleeExplodingComp != null && !meleeExplodingComp.CurrentlyExploding && meleeExplodingComp.Props.validSeverities.ValidValue(hediff.Severity))
                        {
                            meleeExplodingComp.StartCooldown();
                            meleeExplodingComp.Props.explosion.DoExplosion(pawn, __instance.PositionHeld, __instance.MapHeld, hediff.Severity);
                        }
                    }
                }
            }

            if (__instance is Pawn t && t.stances?.curStance is Stance_Warmup warmup && 
                (t.CurJob?.ability?.CompOfType<CompAbilityEffect_InterruptOnDamaged>() != null ||
                 (warmup.verb?.verbTracker?.directOwner is Ability a && 
                  a.CompOfType<CompAbilityEffect_InterruptOnDamaged>() != null)))
                warmup.Interrupt();
        }

        public static void HemogenMaxPostFix(Pawn ___pawn, ref float __result)
        {
            __result += ___pawn.StatOrOne(EBSGDefOf.EBSG_HemogenMaxOffset);
            __result *= ___pawn.StatOrOne(EBSGDefOf.EBSG_HemogenMaxFactor);
        }

        public static void SkillFallPrefix(Pawn ___pawn, ref float xp, bool direct)
        {
            if (xp < 0 && !direct)
                xp *= ___pawn.StatOrOne(EBSGDefOf.EBSG_SkillLossRate);
        }

        public static void MakeRecipeProductsPostfix(ref IEnumerable<Thing> __result, RecipeDef recipeDef, Pawn worker, List<Thing> ingredients, Thing dominantIngredient,
            IBillGiver billGiver, Precept_ThingStyle precept = null, ThingStyleDef style = null, int? overrideGraphicIndex = null)
        {
            if (recipeDef.HasModExtension<EBSGExtension>())
            {
                var extension = recipeDef.GetModExtension<EBSGExtension>();
                if (!extension.thingCountList.NullOrEmpty())
                {
                    var newResult = new List<Thing>(__result);

                    var efficiency = ((recipeDef.efficiencyStat != null) ? worker.StatOrOne(recipeDef.efficiencyStat) : 1f);
                    if (recipeDef.workTableEfficiencyStat != null && billGiver is Building_WorkTable thing)
                        efficiency *= thing.StatOrOne(recipeDef.workTableEfficiencyStat);

                    foreach (var options in extension.thingCountList)
                    {
                        var flag = false;
                        ThingDefCountClass thingClass;

                        if (options.Count() == 1)
                        {
                            thingClass = options[0];
                            if (thingClass.chance != null)
                                flag |= Rand.Chance((float)thingClass.chance);
                            else
                                flag = true;
                        }
                        else
                        {
                            thingClass = options.RandomElementByWeight(arg => arg.chance ?? 0f);
                            flag = true;
                        }

                        if (flag)
                        {
                            var newThing = ThingMaker.MakeThing(thingClass.thingDef, thingClass.thingDef.MadeFromStuff ? thingClass.stuff ?? dominantIngredient.def : null);
                            newThing.stackCount = Mathf.CeilToInt((float)thingClass.count * efficiency);
                            if (dominantIngredient != null && recipeDef.useIngredientsForColor)
                                newThing.SetColor(dominantIngredient.DrawColor, false);

                            var compIngredients = newThing.TryGetComp<CompIngredients>();
                            if (compIngredients != null && !ingredients.NullOrEmpty())
                                foreach (var t in ingredients)
                                    compIngredients.RegisterIngredient(t.def);

                            newThing.Notify_RecipeProduced(worker);

                            // PostProcessProduct Stuff
                            var compQuality = newThing.TryGetComp<CompQuality>();
                            if (compQuality != null)
                            {
                                if (extension.staticQuality)
                                    compQuality.SetQuality(thingClass.quality, ArtGenerationContext.Colony);
                                else
                                {
                                    if (recipeDef.workSkill == null)
                                        Log.Error(string.Concat(recipeDef, " needs workSkill because it creates a product with a quality."));

                                    var q = QualityUtility.GenerateQualityCreatedByPawn(worker, recipeDef.workSkill);
                                    compQuality.SetQuality(q, ArtGenerationContext.Colony);
                                }

                                QualityUtility.SendCraftNotification(newThing, worker);
                            }

                            var compArt = newThing.TryGetComp<CompArt>();
                            compArt?.JustCreatedBy(worker);
                            if (compQuality != null && (int)compQuality.Quality >= 4)
                                TaleRecorder.RecordTale(TaleDefOf.CraftedArt, worker, newThing);

                            if (worker.Ideo != null)
                                newThing.StyleDef = worker.Ideo.GetStyleFor(newThing.def);

                            if (precept != null)
                                newThing.StyleSourcePrecept = precept;
                            else if (style != null)
                                newThing.StyleDef = style;
                            else if (!newThing.def.randomStyle.NullOrEmpty() && Rand.Chance(newThing.def.randomStyleChance))
                                newThing.SetStyleDef(newThing.def.randomStyle.RandomElementByWeight(x => x.Chance).StyleDef);

                            newThing.overrideGraphicIndex = overrideGraphicIndex;
                            if (newThing.def.Minifiable)
                                newThing = newThing.MakeMinified();

                            newResult.Add(newThing);
                        }
                    }

                    __result = newResult.AsEnumerable();
                }
            }
        }

        // Harmony patches for Ideology

        public static void InitiateSlaveRebellionPostfix(ref float __result, Pawn pawn)
        {
            if (__result != -1f && pawn.health?.hediffSet?.hediffs?.NullOrEmpty() == false &&
                pawn.health.hediffSet.hediffs.Any(h => h.TryGetComp<HediffComp_PreventSlaveRebellion>() != null))
                __result = -1f;
        }

        public static void ParticipateInSlaveRebellionPostfix(ref bool __result, Pawn pawn)
        {
            if (__result && pawn.health?.hediffSet?.hediffs?.NullOrEmpty() == false &&
                pawn.health.hediffSet.hediffs.Any(hediff => hediff.TryGetComp<HediffComp_PreventSlaveRebellion>() != null))
                __result = false;
        }

        public static void LaunchProjectileProjectilePostfix(ref ThingDef __result, ref Verb_LaunchProjectile __instance)
        {
            if (Cache?.projectileOverrideTraits.NullOrEmpty() == false)
            {
                var trait = __instance.EquipmentSource?.GetWeaponTrait(null, Cache.projectileOverrideTraits);
                if (trait != null)
                    __result = trait.GetModExtension<WeaponTraitExtension>().projectileOverride;
            }
        }

        public static void DamageInfosToApplyPostfix(LocalTargetInfo target, Verb_MeleeAttackDamage __instance, ref IEnumerable<DamageInfo> __result, Thing ___caster)
        {
            if (Cache?.meleeWeaponTraits.NullOrEmpty() != false || __instance.EquipmentSource == null)
                return;

            if (!(___caster is Pawn casterPawn))
                return;

            var traits = __instance.EquipmentSource.GetWeaponTraits(null, Cache.meleeWeaponTraits);

            if (!traits.NullOrEmpty())
            {
                var result = new List<DamageInfo>(__result);
                var direction = (target.Thing.Position - casterPawn.Position).ToVector3();
                var bodyPartGroupDef = result[0].WeaponBodyPartGroup;
                var hediffDef = result[0].WeaponLinkedHediff;

                foreach (var extension in traits.Select(t => t.GetModExtension<WeaponTraitExtension>()))
                {
                    if (extension.meleeDamageDefOverride != null)
                    {
                        var dmg = new DamageInfo(result.First())
                        {
                            Def = extension.meleeDamageDefOverride
                        };
                        result[0] = dmg;
                    }

                    if (!extension.extraMeleeDamages.NullOrEmpty())
                        foreach (var extraMeleeDamage in extension.extraMeleeDamages)
                        {
                            if (Rand.Chance(extraMeleeDamage.chance))
                            {
                                var num = extraMeleeDamage.amount;
                                num = Rand.Range(num * 0.8f, num * 1.2f);
                                var dmg = new DamageInfo(extraMeleeDamage.def, num, extraMeleeDamage.AdjustedArmorPenetration(__instance, casterPawn), -1f, ___caster, null, __instance.EquipmentSource.def);
                                dmg.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
                                dmg.SetWeaponBodyPartGroup(bodyPartGroupDef);
                                dmg.SetWeaponHediff(hediffDef);
                                dmg.SetAngle(direction);
                                result.Add(dmg);
                            }
                        }
                }
                __result = result.AsEnumerable();
            }
        }

        public static void CombinedDisabledWorkTagsPostfix(Pawn __instance, ref WorkTags __result)
        {
            if (Cache?.workEnablingGenes?.NullOrEmpty() == false)
            {
                if (__instance.GetAllGenesOnListFromPawn(Cache.workEnablingGenes, out var works))
                    foreach (var extension in works.Select(g => g.GetModExtension<EBSGExtension>()))
                        __result &= ~extension.enabledWorkTags;
            }
            else if (__instance.HasAnyGenes())
            {
                var genes = __instance.genes.GenesListForReading.Where(g => g.def.HasModExtension<EBSGExtension>());
                if (!genes.EnumerableNullOrEmpty())
                    foreach (var extension in genes.Select(g => g.def.GetModExtension<EBSGExtension>()))
                        if (extension.enabledWorkTags != WorkTags.None)
                            __result &= ~extension.enabledWorkTags;
            }
        }
    }
}
