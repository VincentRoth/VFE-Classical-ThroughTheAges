using RimWorld;
using Verse;

namespace VFEC_ThroughTheAges
{
    // Applies an era to a Republic by rewriting its (already loaded) defs. No new FactionDef is created.
    public static class TierApplier
    {
        public static void Apply(Faction faction, TechLevel tier)
        {
            if (TTAMod.Settings.modifyFactionTechLevel) faction.def.techLevel = tier;
            // Tier profiles (traders, pawn groups) are applied here in a later step.

            if (TTAMod.Settings.debugLog)
                Log.Message($"[VFEC ThroughTheAges] {faction.Name} -> {tier}");
        }
    }
}
