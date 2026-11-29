using HarmonyLib;
using Verse;

namespace VFEC_ThroughTheAges
{
    [StaticConstructorOnStartup]
    public static class ThroughTheAgesMod
    {
        public const string HarmonyId = "dibolic.vfec.throughtheages";

        private static readonly Harmony Harm = new Harmony(HarmonyId);

        static ThroughTheAgesMod()
        {
            TechTiers.BaselineSnapshot.Capture();
            LoadoutApplier.Patch(Harm);
            TradeStock.Patch(Harm);
            Log.Message("[VFEC ThroughTheAges] Loaded.");
        }
    }
}
