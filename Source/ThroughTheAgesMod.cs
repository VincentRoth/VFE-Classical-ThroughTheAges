using HarmonyLib;
using Verse;

namespace VFEC_ThroughTheAges
{
    // Skeleton: tech sync, tier profiles, loadout patch and Arsenal panel are added in later steps (see DESIGN.md).
    [StaticConstructorOnStartup]
    public static class ThroughTheAgesMod
    {
        public const string HarmonyId = "dibolic.vfec.throughtheages";

        private static readonly Harmony Harm = new Harmony(HarmonyId);

        static ThroughTheAgesMod()
        {
            Log.Message("[VFEC ThroughTheAges] Loaded (skeleton).");
        }
    }
}
