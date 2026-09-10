using System;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace TorchesContributeHeat
{
    public class TorchHeatConfig
    {
        /// <summary>
        /// Flat heat strength a lit torch contributes, on the same scale the game
        /// uses for every other heat source (burning firepit = 10, embers = 6,
        /// smouldering firepit = 0.25). The game applies its own distance falloff
        /// on top of this, exactly as it does for firepits.
        /// </summary>
        public float heatStrength = 1.5f;

        /// <summary>
        /// Torches further away than this (in blocks) contribute nothing at all.
        /// Mostly relevant indoors: the game scans the whole room for heat sources
        /// when you are in an enclosed space, but only a 3 block box outdoors.
        /// </summary>
        public float maxDistance = 5f;
    }

    /// <summary>
    /// Registers the torch heat block behavior and reads the (optionally
    /// ConfigLib-patched) config asset during AssetsLoaded, so the behavior always
    /// sees current values without needing a game restart.
    /// </summary>
    public class TorchesContributeHeatMod : ModSystem
    {
        public static TorchHeatConfig Config = new TorchHeatConfig();

        public override void Start(ICoreAPI api)
        {
            api.RegisterBlockBehaviorClass("TorchHeat", typeof(BlockBehaviorTorchHeat));
        }

        public override void AssetsLoaded(ICoreAPI api)
        {
            // ConfigLib applies its patches before AssetsLoaded fires, so this read
            // always picks up the user-configured values from the GUI.
            var asset = api.Assets.TryGet(new AssetLocation("torchesheat", "config/torchescontributeheat.json"));
            if (asset == null) return;

            try
            {
                Config = asset.ToObject<TorchHeatConfig>();
                api.Logger.Notification($"[TorchesContributeHeat] Loaded config: heatStrength={Config.heatStrength}, maxDistance={Config.maxDistance}");
            }
            catch (Exception e)
            {
                api.Logger.Warning($"[TorchesContributeHeat] Config parse failed ({e.Message}), using defaults.");
            }
        }

        /// <summary>
        /// Verifies the JSON patch actually attached the behavior. Version 1.0.0
        /// shipped a patch whose wildcards matched no wall torch variants and failed
        /// silently, so the count is reported explicitly on every start.
        /// </summary>
        public override void AssetsFinalize(ICoreAPI api)
        {
            if (api.Side != EnumAppSide.Server) return;

            int attached = 0;
            int lit = 0;
            foreach (Block block in api.World.Blocks)
            {
                if (block?.Code == null) continue;
                if (block.GetBehavior(typeof(BlockBehaviorTorchHeat), false) is BlockBehaviorTorchHeat beh)
                {
                    attached++;
                    if (beh.EmitsHeat) lit++;
                }
            }

            if (lit == 0)
            {
                api.Logger.Warning("[TorchesContributeHeat] No lit blocks carry the TorchHeat behavior - the patches did not apply and torches will emit no heat. Vanilla torch.json / torchholder.json may have changed shape.");
            }
            else
            {
                api.Logger.Notification($"[TorchesContributeHeat] TorchHeat active on {lit} lit variants ({attached} blocks patched).");
            }
        }
    }

    /// <summary>
    /// Attached to lit torches and to wall torch holders via JSON patch.
    /// Block.GetInterface checks
    /// block behaviors before block entities, so this coexists with the vanilla
    /// "Torch" block entity that handles burnout and rain extinguishing - unlike a
    /// custom block entity, which would have to replace it.
    ///
    /// Heat scale reference (vanilla 1.22):
    ///   Lava                12
    ///   Burning firepit     10
    ///   Embers               6
    ///   Smouldering firepit  0.25
    ///   This mod, default    1.5
    /// </summary>
    public class BlockBehaviorTorchHeat : BlockBehavior, IHeatSource
    {
        public BlockBehaviorTorchHeat(Block block) : base(block) { }

        /// <summary>
        /// True only on variants that are actually alight. Torch holders keep their
        /// empty and filled states in one blocktype with a flat "behaviors" array,
        /// and behaviorsByType would replace that array rather than extend it - so
        /// the behavior has to be attached to every holder variant. Light emission
        /// is what separates a burning torch from a bare bracket.
        /// </summary>
        public bool EmitsHeat => block.LightHsv[2] > 0;

        public float GetHeatStrength(IWorldAccessor world, BlockPos heatSourcePos, BlockPos heatReceiverPos)
        {
            var cfg = TorchesContributeHeatMod.Config;
            if (!EmitsHeat) return 0f;
            if (cfg.heatStrength <= 0f) return 0f;

            float maxDist = cfg.maxDistance;
            if (maxDist > 0f && heatSourcePos.DistanceSqTo(heatReceiverPos.X, heatReceiverPos.Y, heatReceiverPos.Z) > maxDist * maxDist)
            {
                return 0f;
            }

            // Flat, like the firepit: EntityBehaviorBodyTemperature applies the
            // distance falloff for us. Returning a second falloff here would make
            // torches behave unlike every other heat source in the game.
            return cfg.heatStrength;
        }
    }
}
