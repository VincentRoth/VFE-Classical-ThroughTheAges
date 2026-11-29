using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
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
                    var kinds = new List<PawnKindDef>();
                    foreach (var profile in TierProfileDef.UpTo(TechLevel.Ultra))
                        foreach (var gear in profile.kinds)
                            if (!kinds.Contains(gear.kind)) kinds.Add(gear.kind);
                    foreach (var kind in kinds)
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

        [DebugAction("Through The Ages", "Log Republic trader stock...", allowedGameStates = AllowedGameStates.Playing)]
        private static void LogTraderStock()
        {
            var factionOptions = new List<DebugMenuOption>();
            foreach (var faction in TechTiers.Republics())
            {
                var capturedFaction = faction;
                factionOptions.Add(new DebugMenuOption(faction.Name, DebugMenuOptionMode.Action, () =>
                {
                    var traders = new List<TraderKindDef>();
                    traders.AddRange(capturedFaction.def.baseTraderKinds ?? new List<TraderKindDef>());
                    traders.AddRange(capturedFaction.def.caravanTraderKinds ?? new List<TraderKindDef>());
                    traders.AddRange(capturedFaction.def.visitorTraderKinds ?? new List<TraderKindDef>());
                    var traderOptions = new List<DebugMenuOption>();
                    foreach (var trader in traders)
                    {
                        var capturedTrader = trader;
                        traderOptions.Add(new DebugMenuOption(trader.defName, DebugMenuOptionMode.Action, () =>
                        {
                            var parms = new ThingSetMakerParams { traderDef = capturedTrader, makingFaction = capturedFaction, tile = Find.AnyPlayerHomeMap?.Tile ?? PlanetTile.Invalid };
                            var things = ThingSetMakerDefOf.TraderStock.root.Generate(parms);
                            var text = new System.Text.StringBuilder();
                            text.AppendLine($"{capturedFaction.Name} / {capturedTrader.defName} (era {GameComponent_TechSync.Instance?.AppliedTier(capturedFaction)}): {things.Count} stacks");
                            foreach (var thing in things.OrderBy(t => t.def.techLevel).ThenBy(t => t.def.defName))
                                text.AppendLine($"  {thing.def.techLevel,-10} {thing.def.defName} x{thing.stackCount}");
                            Log.Message(text.ToString());
                            foreach (var thing in things) thing.Destroy();
                        }));
                    }
                    Find.WindowStack.Add(new Dialog_DebugOptionListLister(traderOptions));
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
