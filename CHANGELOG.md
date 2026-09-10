# Changelog

## 2.0.1

### Fixed

- **Clients without the mod crashed on connect** with `Don't know how to instantiate collectible behavior of class 'TorchHeat'`. 2.0.0 declared `requiredOnClient: false` on the theory that server-side heat calculation meant clients could go without the mod. That was wrong: clients do not load block types from their own assets, they receive them from the server, and the server's block data carries the `TorchHeat` behavior regardless of the patch's `side` setting. Because the mod was not marked required, the game never offered the client the "Missing mods" download, and the client then hit an unknown behavior class while reading block types.
- `requiredOnClient` is now `true`. Players missing the mod get the game's download prompt (the mod must be on the mod database at the same version the server runs) instead of a crash.

## 2.0.0 — Vintage Story 1.22

Rebuilt for 1.22. This release changes both how the mod hooks into the game and how strong torches are, so config values do not carry over from 1.0.0.

### Fixed

- **Wall torches emitted no heat at all.** The 1.0.0 patch matched variant codes like `*-lit-wall-north`, but torch orientations are `up`, `north`, `east`, `south` and `west` — there is no `wall` segment. Only floor-standing torches were ever affected, and the failed match was silent.
- **Torches were hotter than a campfire.** The 1.0.0 default of `12` was documented as "~25% of a campfire" on the assumption that a campfire is 40–50. A burning firepit is in fact `10`, and lava is `12` — so a torch was outheating both. The new default is `1.5`.
- The mod no longer fights vanilla for the torch block entity. 1.22 assigns a `Torch` block entity to all lit torches (handling burnout and rain extinguishing); 1.0.0's approach of attaching its own block entity to the same variants would have either lost the wildcard race or clobbered that behavior. Heat is now provided by a block behavior, which `Block.GetInterface` resolves before block entities, so both coexist.

- **Torches in wall holders now give off heat too.** The metal torch holder is a separate
  blocktype from the torch, so it was never covered. Its empty and filled states share one
  flat `behaviors` array and `behaviorsByType` would replace that array rather than extend
  it, so the behavior attaches to every holder variant and gates on light emission — empty
  brackets stay cold. Note that vanilla torch holders never burn out, so unlike a placed
  torch they are a permanent heat source.

### Changed

- Torch heat is now a flat value with the game's standard distance falloff applied by the caller, matching how firepits, embers and lava behave. 1.0.0 applied a second, linear falloff of its own on top of the game's.
- Config keys renamed to match the new semantics: `peakHeatStrength` → `heatStrength`, `scanRadius` → `maxDistance`. The old `scanRadius` was misleading — it suggested the mod controlled how far the game searched, but the game's scan range is fixed (the whole room indoors, 3 blocks outdoors).
- `requiredOnClient` is now `false`. Heat is calculated server-side only, so clients no longer need the mod installed.
- Startup now logs how many block variants received the behavior, so a patch that stops matching a future game version fails loudly instead of silently.
- Corrected the mod description: torches do not affect room/cellar temperature. `IHeatSource` only feeds player body temperature and drying.

### Build

- Retargeted to .NET 10 to match the 1.22 runtime.
- The Vintage Story install path is auto-detected instead of hardcoded, and `dotnet build` now produces an installable mod zip.

## 1.0.0

Initial release for Vintage Story 1.20.
