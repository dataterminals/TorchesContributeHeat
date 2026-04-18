using System;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace TorchesContributeHeat
{
    public class TorchHeatConfig
    {
        public int scanRadius = 8;
        public float peakHeatStrength = 12f;
    }

    /// <summary>
    /// Registers the block entity class and reads the (ConfigLib-patched) config
    /// asset during AssetsLoaded so block entities always see current values.
    /// </summary>
    public class TorchesContributeHeatMod : ModSystem
    {
        public static TorchHeatConfig Config = new TorchHeatConfig();

        public override void Start(ICoreAPI api)
        {
            api.RegisterBlockEntityClass("TorchHeatSource", typeof(BlockEntityTorchHeatSource));
        }

        public override void AssetsLoaded(ICoreAPI api)
        {
            // ConfigLib applies its patches before AssetsLoaded fires, so this
            // read always picks up the user-configured values from the GUI.
            var asset = api.Assets.TryGet(new AssetLocation("torchesheat", "config/torchescontributeheat.json"));
            if (asset == null) return;

            try
            {
                Config = asset.ToObject<TorchHeatConfig>();
                api.Logger.Notification($"[TorchesContributeHeat] Loaded config: scanRadius={Config.scanRadius}, peakHeatStrength={Config.peakHeatStrength}");
            }
            catch (Exception e)
            {
                api.Logger.Warning($"[TorchesContributeHeat] Config parse failed ({e.Message}), using defaults.");
            }
        }
    }

    /// <summary>
    /// Attached to all lit torch block variants via JSON patch (entityClassByType).
    /// Implements IHeatSource so VS's body-temperature scanner and room registry
    /// find lit torches automatically — no custom tick required.
    ///
    /// Heat reference at distance 0 (approximately):
    ///   Campfire full burn  ≈ 40-50
    ///   This mod default    ≈ 12  (~25% of a campfire)
    /// Falls to zero at scanRadius blocks.
    /// </summary>
    public class BlockEntityTorchHeatSource : BlockEntity, IHeatSource
    {
        public float GetHeatStrength(IWorldAccessor world, BlockPos heatSourcePos, BlockPos heatReceiverPos)
        {
            var cfg = TorchesContributeHeatMod.Config;

            double dx = heatSourcePos.X - heatReceiverPos.X;
            double dy = heatSourcePos.Y - heatReceiverPos.Y;
            double dz = heatSourcePos.Z - heatReceiverPos.Z;
            double dist = Math.Sqrt(dx * dx + dy * dy + dz * dz);

            if (dist >= cfg.scanRadius) return 0f;
            return cfg.peakHeatStrength * (float)(1.0 - dist / cfg.scanRadius);
        }
    }
}
