using System.Collections.Generic;
using RimWorld;
using Verse;

namespace VFEC_ThroughTheAges
{
    // Keeps each Republic's era in step with the player's.
    public class GameComponent_TechSync : GameComponent
    {
        private const int SyncInterval = 2500;

        public static GameComponent_TechSync Instance => Current.Game?.GetComponent<GameComponent_TechSync>();

        // Era applied to each Republic. A Republic not in here is still in VFEC's own state.
        private Dictionary<Faction, TechLevel> applied = new Dictionary<Faction, TechLevel>();
        private List<Faction> tmpKeys;
        private List<TechLevel> tmpValues;

        public GameComponent_TechSync(Game game) { }

        public TechLevel AppliedTier(Faction faction) =>
            applied.TryGetValue(faction, out var tier) ? tier : TechTiers.BaselineSnapshot.TechLevelOf(faction.def);

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref applied, "applied", LookMode.Reference, LookMode.Value, ref tmpKeys, ref tmpValues);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                applied = applied ?? new Dictionary<Faction, TechLevel>();
                var gone = new List<Faction>();
                foreach (var faction in applied.Keys)
                    if (faction == null) gone.Add(faction);
                foreach (var faction in gone) applied.Remove(faction);
            }
        }

        public override void FinalizeInit()
        {
            // Defs are not saved: back to VFEC's state, then this game's own.
            TechTiers.BaselineSnapshot.RestoreAll();
            foreach (var kv in applied) TierApplier.Apply(kv.Key, kv.Value);
            Sync(false);
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % SyncInterval == 0) Sync(true);
        }

        public void Sync(bool notify)
        {
            var player = TechTiers.PlayerTier();
            if (player == null) return;

            foreach (var faction in TechTiers.Republics())
            {
                if (!TTAMod.Settings.progressWithoutAlliance && !VfecBridge.IsRallied(faction)) continue;

                var current = AppliedTier(faction);
                var target = player.Value;
                if (target == current) continue;
                if (target < current && !TTAMod.Settings.allowRegression) continue;

                applied[faction] = target;
                TierApplier.Apply(faction, target);
                if (notify && TTAMod.Settings.refreshStockOnEraChange) TradeStock.RefreshSettlements(faction);
                if (notify && target > current) Notify(faction, target);
            }
        }

        private static void Notify(Faction faction, TechLevel tier)
        {
            Find.LetterStack.ReceiveLetter(
                "TTA.Letter.Label".Translate(faction.Name),
                "TTA.Letter.Text".Translate(faction.Name, tier.ToStringHuman()),
                LetterDefOf.PositiveEvent);
        }
    }
}
