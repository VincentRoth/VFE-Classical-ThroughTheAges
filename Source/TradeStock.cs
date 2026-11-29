using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace VFEC_ThroughTheAges
{
    // Makes a Republic's traders (settlements, caravans, visitors) sell what its era allows.
    //
    // The game never looks at a faction's tech level when it generates trade stock: each TraderKindDef
    // carries its own filters (maxTechLevelGenerate) and explicit goods. The Republics' trader kinds are
    // shared by the three factions, so instead of editing them for good they are adjusted only while one
    // stock is generated for a faction that has reached a later era, then put back. Nothing is saved
    // and no def is added.
    public static class TradeStock
    {
        private class Restore
        {
            public TraderKindDef trader;
            public List<StockGenerator> generators;
            public readonly List<KeyValuePair<StockGenerator, TechLevel>> caps = new List<KeyValuePair<StockGenerator, TechLevel>>();
        }

        public static void Patch(Harmony harmony)
        {
            var generate = AccessTools.Method(typeof(ThingSetMaker_TraderStock), "Generate",
                new[] { typeof(ThingSetMakerParams), typeof(List<Thing>) });
            if (generate == null)
            {
                Log.Warning("[VFEC ThroughTheAges] Could not find ThingSetMaker_TraderStock.Generate: Republic traders will not follow the eras.");
                return;
            }
            harmony.Patch(generate,
                prefix: new HarmonyMethod(typeof(TradeStock), nameof(Prefix)),
                finalizer: new HarmonyMethod(typeof(TradeStock), nameof(Finalizer)));
        }

        private static void Prefix(ThingSetMakerParams parms, out object __state)
        {
            __state = null;
            try
            {
                var faction = parms.makingFaction;
                var trader = parms.traderDef;
                if (trader == null || !VfecBridge.IsRepublic(faction)) return;

                var component = GameComponent_TechSync.Instance;
                if (component == null) return;
                var tier = component.AppliedTier(faction);
                if (tier <= TechLevel.Neolithic) return;

                var restore = new Restore { trader = trader, generators = trader.stockGenerators };
                var extended = new List<StockGenerator>(trader.stockGenerators);

                foreach (var profile in TierProfileDef.UpTo(tier))
                    foreach (var entry in profile.stock)
                    {
                        if (!entry.traderKinds.Contains(trader)) continue;
                        foreach (var generator in entry.generators)
                        {
                            generator.ResolveReferences(trader);
                            extended.Add(generator);
                        }
                    }

                // Vanilla filters (drugs, weapons, clothing...) are capped at the era the Republics start in.
                foreach (var generator in extended)
                    if (generator.maxTechLevelGenerate < tier)
                    {
                        restore.caps.Add(new KeyValuePair<StockGenerator, TechLevel>(generator, generator.maxTechLevelGenerate));
                        generator.maxTechLevelGenerate = tier;
                    }

                trader.stockGenerators = extended;
                __state = restore;
            }
            catch (Exception e)
            {
                Log.Error("[VFEC ThroughTheAges] Could not prepare the trader stock: " + e);
            }
        }

        private static Exception Finalizer(Exception __exception, object __state)
        {
            if (__state is Restore restore)
            {
                restore.trader.stockGenerators = restore.generators;
                foreach (var cap in restore.caps) cap.Key.maxTechLevelGenerate = cap.Value;
            }
            return __exception;
        }

        // Settlement stock is renewed every 30 days; drop it so the next visit uses the new era.
        public static void RefreshSettlements(Faction faction)
        {
            foreach (var settlement in Find.WorldObjects.Settlements)
                if (settlement.Faction == faction) settlement.trader?.TryDestroyStock();
        }
    }
}
