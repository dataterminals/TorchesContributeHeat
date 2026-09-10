# Torches Contribute Heat

A small [Vintage Story](https://www.vintagestory.at/) mod that makes lit torches act as minor heat sources.

Standing torches, wall-mounted torches and torches sitting in wall holders warm nearby players through the same `IHeatSource` system firepits use — at a small fraction of a firepit's strength. A torch-lit shelter takes the edge off the cold; it is not a substitute for a fire.

**Game version:** 1.22.x

## What it actually does

The mod attaches a `TorchHeat` block behavior to every lit torch variant and to the metal wall torch holders. Vintage Story's body-temperature scanner picks it up automatically, so torches warm you and help you dry off exactly the way firepits and embers do.

Heat strength is on the game's own scale:

| Source | Strength |
| --- | --- |
| Lava | 12 |
| Burning firepit | 10 |
| Embers | 6 |
| **Lit torch (this mod)** | **1.5** |
| Smouldering firepit | 0.25 |

The game applies its own distance falloff on top of that value, so a torch across the room does much less than one at arm's length.

### What it does not do

Vintage Story's *room* temperature — the number that drives cellar food preservation — is derived from room geometry and sunlight, not from `IHeatSource`. Torches therefore do **not** make your cellar warmer or spoil your food faster.

## Installation

Drop the `.zip` into your `Mods` folder.

On a multiplayer server **both the server and every client need the mod**. The heat itself is computed server-side, but the `TorchHeat` behavior is part of the block definitions the server sends to each client on connect, and a client that lacks the class crashes while loading them. The mod is marked as required on the client, so a player without it gets the game's "Missing mods" prompt and can download it from the mod database instead of crashing - provided the exact version the server runs is published there.

## Configuration

Settings are editable in-game via [ConfigLib](https://mods.vintagestory.at/configlib) (optional). Without ConfigLib the defaults apply.

| Setting | Default | Meaning |
| --- | --- | --- |
| `heatStrength` | `1.5` | Warmth one lit torch contributes, on the scale above. `0` disables torch heat. |
| `maxDistance` | `5.0` | Torches beyond this many blocks contribute nothing. |

`maxDistance` mainly matters indoors: the game scans your entire room for heat sources when you are enclosed, but only a 3-block box around you outdoors.

The mod logs what it loaded on startup, so you can confirm your settings took effect:

```
[TorchesContributeHeat] Loaded config: heatStrength=1.5, maxDistance=5
[TorchesContributeHeat] TorchHeat active on 17 lit variants (29 blocks patched).
```

Torch holders keep their empty and filled states in one blocktype, so the behavior is
attached to both and only produces heat on variants that actually emit light — hence the
two numbers. An empty bracket stays cold.

If that second line instead reads `No lit blocks carry the TorchHeat behavior`, the JSON
patches did not apply — most likely the mod needs updating for a newer game version.

Note that a torch in a holder never burns out in vanilla, so holders are a permanent heat
source, unlike a placed torch that expires after a couple of in-game days.

## Building

Requires the .NET 10 SDK and a Vintage Story 1.22 install.

```bash
dotnet build -c Release
```

The install directory is auto-detected from the `VINTAGE_STORY` environment variable or the usual install paths. Override it explicitly if needed:

```bash
dotnet build -c Release -p:VS_PATH="C:\Path\To\Vintagestory"
```

The build writes a ready-to-install `build/torchesheat_<version>.zip`.

## License

See repository.
