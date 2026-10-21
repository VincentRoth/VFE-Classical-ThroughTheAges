using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;

namespace VFEC_ThroughTheAges
{
    // Dev-mode helpers to test the eras without playing through a tech mod.
    public static class DebugActions
    {
        [DebugAction("Through The Ages", "Set player tech level...", allowedGameStates = AllowedGameStates.Playing)]
        private static void SetPlayerTechLevel()
        {
            var options = new List<DebugMenuOption>();
            foreach (var tier in TechTiers.Tiers)
            {
                var captured = tier;
                options.Add(new DebugMenuOption(captured.ToString(), DebugMenuOptionMode.Action, () =>
                {
                    Faction.OfPlayer.def.techLevel = captured;
                    GameComponent_TechSync.Instance?.Sync(true);
                }));
            }
            Find.WindowStack.Add(new Dialog_DebugOptionListLister(options));
        }

        [DebugAction("Through The Ages", "Resync Republics now", allowedGameStates = AllowedGameStates.Playing)]
        private static void ResyncNow() => GameComponent_TechSync.Instance?.Sync(true);

        [DebugAction("Through The Ages", "Spawn Republic soldier...", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void SpawnSoldier()
        {
            var factionOptions = new List<DebugMenuOption>();
            foreach (var faction in TechTiers.Republics())
            {
                var capturedFaction = faction;
                factionOptions.Add(new DebugMenuOption(faction.Name, DebugMenuOptionMode.Action, () =>
                {
                    var kindOptions = new List<DebugMenuOption>();
                    foreach (var kind in TierProfileDef.For(TechLevel.Ultra)?.kinds.ConvertAll(g => g.kind) ?? new List<PawnKindDef>())
                    {
                        var capturedKind = kind;
                        kindOptions.Add(new DebugMenuOption(kind.label, DebugMenuOptionMode.Tool, () =>
                        {
                            var pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(capturedKind, capturedFaction));
                            GenSpawn.Spawn(pawn, UI.MouseCell(), Find.CurrentMap);
                        }));
                    }
                    Find.WindowStack.Add(new Dialog_DebugOptionListLister(kindOptions));
                }));
            }
            Find.WindowStack.Add(new Dialog_DebugOptionListLister(factionOptions));
        }

        [DebugAction("Through The Ages", "Log Republic eras", allowedGameStates = AllowedGameStates.Playing)]
        private static void LogEras()
        {
            var component = GameComponent_TechSync.Instance;
            foreach (var faction in TechTiers.Republics())
                Log.Message($"{faction.Name}: rallied={VfecBridge.IsRallied(faction)}, applied={component?.AppliedTier(faction)}, def.techLevel={faction.def.techLevel}");
        }
    }
}
