using Verse;

namespace VFEC_ThroughTheAges
{
    public class TTASettings : ModSettings
    {
        // Republics that are not rallied also follow the player's era (for a game where they are opponents).
        public bool progressWithoutAlliance;

        // Write the era into FactionDef.techLevel of the Republics (it filters pawn tech hediffs and other generation).
        public bool modifyFactionTechLevel = true;

        // Let a Republic go back to a lower era when the player's era goes down.
        public bool allowRegression;

        // On a new era, drop the settlements' current stock so the next visit already shows the new goods.
        public bool refreshStockOnEraChange = true;

        public bool debugLog;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref progressWithoutAlliance, "progressWithoutAlliance");
            Scribe_Values.Look(ref modifyFactionTechLevel, "modifyFactionTechLevel", true);
            Scribe_Values.Look(ref allowRegression, "allowRegression");
            Scribe_Values.Look(ref refreshStockOnEraChange, "refreshStockOnEraChange", true);
            Scribe_Values.Look(ref debugLog, "debugLog");
        }
    }
}
