using System;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace VFEC_ThroughTheAges
{
    // Replaces the generated gear of a Republic's soldiers with the era's equipment.
    // Materials, quality and colours are left to the game's usual rules.
    public static class LoadoutApplier
    {
        public static void Patch(Harmony harmony)
        {
            harmony.Patch(
                AccessTools.Method(typeof(PawnGenerator), nameof(PawnGenerator.GeneratePawn), new[] { typeof(PawnGenerationRequest) }),
                postfix: new HarmonyMethod(typeof(LoadoutApplier), nameof(GeneratePawn_Postfix)));
        }

        private static void GeneratePawn_Postfix(Pawn __result, PawnGenerationRequest request)
        {
            try
            {
                TryApply(__result, request.Faction);
            }
            catch (Exception e)
            {
                Log.Error("[VFEC ThroughTheAges] Failed to equip " + __result + ": " + e);
            }
        }

        private static void TryApply(Pawn pawn, Faction requestFaction)
        {
            if (pawn == null || pawn.apparel == null || pawn.equipment == null) return;
            var faction = pawn.Faction ?? requestFaction;
            if (!VfecBridge.IsRepublic(faction)) return;

            var component = GameComponent_TechSync.Instance;
            if (component == null) return;
            var tier = component.AppliedTier(faction);
            if (tier <= TechLevel.Neolithic)
            {
                DebugLog(pawn, faction, "faction is still " + tier + " (not rallied, or the option for non-rallied Republics is off)");
                return;
            }

            var profile = TierProfileDef.ForGear(tier, pawn.kindDef, out var gear);
            if (profile == null)
            {
                DebugLog(pawn, faction, "no equipment for " + pawn.kindDef.defName + " in the " + tier + " profile");
                return;
            }

            DebugLog(pawn, faction, "equipped with the " + profile.techLevel + " profile (era " + tier + ")");
            Equip(pawn, gear, profile, tier);
        }

        // With "Debug log" on, say why a Republic pawn was or was not equipped.
        private static void DebugLog(Pawn pawn, Faction faction, string message)
        {
            if (TTAMod.Settings.debugLog)
                Log.Message("[VFEC ThroughTheAges] " + pawn.LabelShortCap + " (" + faction.Name + "): " + message);
        }

        private static void Equip(Pawn pawn, TierKindGear gear, TierProfileDef profile, TechLevel tier)
        {
            if (gear.weapon != null)
            {
                pawn.equipment.DestroyAllEquipment();
                if (Make(pawn, gear.weapon, tier) is ThingWithComps weapon) pawn.equipment.AddEquipment(weapon);
            }

            if (gear.clearShield) RemoveWhere(pawn, a => IsShield(a.def));
            Wear(pawn, gear.armor, tier);
            Wear(pawn, gear.helmet, tier);
            Wear(pawn, gear.shield, tier);
            Dress(pawn, profile, tier);
        }

        private static void Wear(Pawn pawn, ThingDef def, TechLevel tier)
        {
            if (def == null) return;
            // Take off everything that cannot be worn with the new piece, so the old one is not dropped on the map.
            RemoveWhere(pawn, a => !ApparelUtility.CanWearTogether(def, a.def, pawn.RaceProps.body));
            if (Make(pawn, def, tier) is Apparel apparel) pawn.apparel.Wear(apparel, false);
        }

        // Everyday clothes wherever the equipment leaves a body part group bare (armour over nothing is not a uniform).
        private static void Dress(Pawn pawn, TierProfileDef profile, TechLevel tier)
        {
            foreach (var def in profile.clothing)
            {
                bool coversBarePart = def.apparel.bodyPartGroups.Any(g => !pawn.apparel.BodyPartGroupIsCovered(g));
                bool fits = pawn.apparel.WornApparel.All(w => ApparelUtility.CanWearTogether(def, w.def, pawn.RaceProps.body));
                if (coversBarePart && fits && Make(pawn, def, tier) is Apparel apparel) pawn.apparel.Wear(apparel, false);
            }
        }

        private static void RemoveWhere(Pawn pawn, Predicate<Apparel> predicate)
        {
            foreach (var worn in pawn.apparel.WornApparel.Where(a => predicate(a)).ToList())
            {
                pawn.apparel.Remove(worn);
                worn.Destroy();
            }
        }

        // A shield is any worn item whose comps include a "shield" comp (VFE Core shields, the Royalty shield belt).
        private static bool IsShield(ThingDef def) =>
            def.comps != null && def.comps.Any(c => c.compClass != null && c.compClass.Name.IndexOf("Shield", StringComparison.OrdinalIgnoreCase) >= 0);

        private static Thing Make(Pawn pawn, ThingDef def, TechLevel tier)
        {
            var stuff = def.MadeFromStuff ? GenStuff.RandomStuffByCommonalityFor(def, tier) : null;
            var thing = ThingMaker.MakeThing(def, stuff);
            thing.TryGetComp<CompQuality>()?.SetQuality(QualityUtility.GenerateQualityGeneratingPawn(pawn.kindDef, def), ArtGenerationContext.Outsider);
            if (thing.def.useHitPoints)
                thing.HitPoints = Mathf.Max(1, Mathf.RoundToInt(thing.MaxHitPoints * pawn.kindDef.gearHealthRange.RandomInRange));
            return thing;
        }
    }
}
