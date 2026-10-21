using RimWorld;
using Verse;
using VFEC.Senators;

namespace VFEC_ThroughTheAges
{
    // Every access to VFE Classical types is here, so the 1.7 adaptation stays in one file.
    internal static class VfecBridge
    {
        public static bool IsRepublic(FactionDef def) => def.HasModExtension<FactionExtension_SenatorInfo>();

        public static bool IsRepublic(Faction faction) =>
            faction != null && !faction.Hidden && !faction.temporary && IsRepublic(faction.def);

        // A Republic is "rallied" once all its senators are favorable (flag set permanently by VFEC).
        public static bool IsRallied(Faction faction) =>
            WorldComponent_Senators.Instance != null
            && WorldComponent_Senators.Instance.Permanent.TryGetValue(faction, out bool permanent)
            && permanent;
    }
}
