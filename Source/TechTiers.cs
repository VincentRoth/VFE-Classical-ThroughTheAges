using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace VFEC_ThroughTheAges
{
    // The eras the Republics go through. Neolithic is VFE Classical's own state (no profile),
    // the four others each get a tier profile.
    public static class TechTiers
    {
        public static readonly TechLevel[] Tiers =
            { TechLevel.Neolithic, TechLevel.Medieval, TechLevel.Industrial, TechLevel.Spacer, TechLevel.Ultra };

        // Animal is treated as Neolithic; Undefined and Archotech are ignored (null).
        public static TechLevel? Normalize(TechLevel level)
        {
            switch (level)
            {
                case TechLevel.Animal:
                case TechLevel.Neolithic: return TechLevel.Neolithic;
                case TechLevel.Medieval: return TechLevel.Medieval;
                case TechLevel.Industrial: return TechLevel.Industrial;
                case TechLevel.Spacer: return TechLevel.Spacer;
                case TechLevel.Ultra: return TechLevel.Ultra;
                default: return null;
            }
        }

        // The player's era as written by VFE Tribals / Tech Advancing in Faction.OfPlayer.def.techLevel.
        public static TechLevel? PlayerTier() =>
            Faction.OfPlayer == null ? null : Normalize(Faction.OfPlayer.def.techLevel);

        public static IEnumerable<Faction> Republics() =>
            Find.FactionManager == null
                ? Enumerable.Empty<Faction>()
                : Find.FactionManager.AllFactions.Where(VfecBridge.IsRepublic);

        // Original state of the Republic defs, taken at startup before anything modifies them.
        // The defs live in memory only, so every game load restores them then re-applies its own state.
        public static class BaselineSnapshot
        {
            private static readonly Dictionary<FactionDef, TechLevel> techLevels = new Dictionary<FactionDef, TechLevel>();

            public static void Capture()
            {
                foreach (var def in DefDatabase<FactionDef>.AllDefsListForReading)
                    if (VfecBridge.IsRepublic(def)) techLevels[def] = def.techLevel;
            }

            public static TechLevel TechLevelOf(FactionDef def) =>
                techLevels.TryGetValue(def, out var level) ? level : def.techLevel;

            public static void RestoreAll()
            {
                foreach (var kv in techLevels) kv.Key.techLevel = kv.Value;
            }
        }
    }
}
