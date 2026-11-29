using UnityEngine;
using Verse;

namespace VFEC_ThroughTheAges
{
    public class TTAMod : Mod
    {
        public static TTASettings Settings;

        public TTAMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<TTASettings>();
        }

        public override string SettingsCategory() => "TTA.Settings.Category".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled("TTA.Settings.ProgressWithoutAlliance".Translate(), ref Settings.progressWithoutAlliance,
                "TTA.Settings.ProgressWithoutAlliance.Desc".Translate());
            listing.CheckboxLabeled("TTA.Settings.ModifyFactionTechLevel".Translate(), ref Settings.modifyFactionTechLevel,
                "TTA.Settings.ModifyFactionTechLevel.Desc".Translate());
            listing.CheckboxLabeled("TTA.Settings.AllowRegression".Translate(), ref Settings.allowRegression,
                "TTA.Settings.AllowRegression.Desc".Translate());
            listing.CheckboxLabeled("TTA.Settings.RefreshStock".Translate(), ref Settings.refreshStockOnEraChange,
                "TTA.Settings.RefreshStock.Desc".Translate());
            listing.CheckboxLabeled("TTA.Settings.DebugLog".Translate(), ref Settings.debugLog);
            listing.End();
        }
    }
}
