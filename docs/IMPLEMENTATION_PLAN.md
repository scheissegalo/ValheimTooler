# ValheimTooler Fork — Implementation Plan

Status: active
Last updated: 2026-11-26

This document tracks the work on this fork of
[Astropilot/ValheimTooler](https://github.com/Astropilot/ValheimTooler):
merging upstream, setting up a repeatable Linux build, and porting features
found in `ValheimAdminTool.dll`.

## Progress

- [x] **Phase 0.1** Upstream merged and pushed (`v1.11.1`, commit `00c6433`).
- [x] **Phase 0.2** Compatibility fixes for the current Unity 6 game applied.
- [x] **Phase 0.3** Linux build script (`scripts/build.sh`) added and validated,
      including `--install`.
- [x] **Phase 0.4** `docs/AdminTool-comparison.md` written.- [x] **Phase 1** Local cheats and utilities (new **Utilities** tab).
  - Unlimited Eitr, Infinite Jumps, No Structural Damage, Disable Durability
    Loss, Disable Food Degradation, Forge: Always Succeed.
  - Quick Heal, Give 1H Rested, Show World Seed.
  - Local time of day and weather (freeze or one period), local-only.
  - Walk/Run, Swim and Fly speed multipliers (10%–300%).
  - Dungeons ESP category.
- [x] **Phase 2** Movement, camera, fun and UI (new **Fun** tab).
  - NoClip mode, FreeCam mode.
  - Moon Gravity, Bouncy Mode, Super Knockback, Party Hits (confetti).
  - Super Jump (25%–500%) and Giant/Tiny (25%–300%) sliders.
  - Maximum carry weight, pickup radius and inventory rows.
  - Spawn entity as tamed.
  - Basic shortcut rebinding UI, saved cheats and an in-game log window.
- [x] **Phase 3** Client-side batch: ward override and POI reveal.
  - Admin RPC layer and the server-scale features below are **out of scope**
    for this fork by decision (2026-11-26); ValheimTooler stays client-side.

**Load verification:** a headless launch of the installed game on 2026-11-26
reported `[ValheimTooler] Initialized (v1.11.0.0)` with no patch failures and
no exceptions.

### Phase 2 implementation notes

- NoClip uses the game's debug fly and temporarily disables the local
  player's colliders. Liquid/water detachment is not ported yet, so deep water
  can still interfere.
- Size scaling changes the local player's transform scale and patches
  `Character.GetHeight`/`GetRadius`; it is skipped while attached, dead, in a
  cutscene or teleporting.
- Inventory resizing requires the inventory/crafting UI to be closed; the row
  count is saved with the character by the game.
- Party Hits uses a lightweight confetti particle burst rather than copying
  the AdminTool effect verbatim.
- Shortcut rebinding captures the next key press; `Esc` cancels. Saved cheats
  live in `valheimtooler_internal.cfg` and are loaded at startup.
- Creature biome filtering is deferred (the AdminTool ships a large curated
  biome catalogue); the spawn-as-tamed toggle is implemented.

### Building

```bash
# Build both DLLs into dist/
./scripts/build.sh

# Build and install into BepInEx/plugins (backs up the old DLLs)
./scripts/build.sh --install

# Clean build output
./scripts/build.sh --clean-only
```

The script auto-detects the Valheim install. Override it with
`--valheim-dir PATH` or `VALHEIM_DIR`. The WPF launcher is not built on Linux.

---

## Current state

- Fork: `scheissegalo/ValheimTooler`
- Fork `main` was based on upstream commit `932ff0e` (v1.7.0 era) plus two
  CI-only commits (`.github/workflows/dotnet.yml`).
- Upstream `main` is `b04d0c0` (v1.11.1 + maintenance notice).
- A test merge of `upstream/main` into the fork was **clean: zero conflicts**.
- The game is installed at
  `/media/berni/FatExt2TB/SteamLibrary/steamapps/common/Valheim`
  (Unity `6000.0.85f2`, updated 2026-11-26).
- The project targets .NET Framework 4.7.2 and has a WPF launcher, so a plain
  `dotnet build` on Linux does not work. Building with the SDK's Roslyn `csc`
  against the game's own `valheim_Data/Managed` assemblies was validated.

---

## Phase 0 — Foundation

### 0.1 Merge upstream

- Add `upstream` remote.
- `git fetch upstream && git merge upstream/main`.
- Push to `origin/main`.
- Keep the fork's `.github/workflows/dotnet.yml`.

### 0.2 Compatibility fixes for the current game (Unity 6, 2026-11-26)

Required for the source to compile against the installed game:

| File | Change |
|---|---|
| `ValheimTooler/Core/Extensions/PlayerExtensions.cs` | `Inventory.AddItem(...)` now requires the `cheated` bool → pass `cheated: true`. |
| `ValheimTooler/Core/TerrainShaper.cs` | `Heightmap.Poke(bool)` was replaced by `Poke(int delayed, bool paintOnly)` → `Poke(0, true)`. |
| `ValheimTooler/Core/MiscHacks.cs` | `UserInfo.Gamertag`, `UserInfo.NetworkUserId` and `PrivilegeManager.GetNetworkUserId()` were removed. Use `UserInfo.GetLocalUser()` and drop the obsolete network-id argument from the chat RPCs. |
| `ValheimTooler/Patches/DisableInputWhenInterfaceIsShowed.cs` | `InventoryGrid.OnRightClick(UIInputHandler)` was renamed to `OnRightDown(UIInputHandler)`. |
| `ValheimTooler/Loader.cs` | Apply patch classes individually so one missing target cannot abort the whole tool. |
| `ValheimTooler/Core/ItemGiver.cs` | Guard items without `ItemDrop` / `SharedData` / icons; the new game build contains entries that previously caused a `NullReferenceException` in `EntryPoint.Start`. |

### 0.3 Linux build script

`scripts/build.sh`:

- Locate Valheim via `$VALHEIM_DIR`, `--valheim-dir`, or a Steam library scan.
- Verify that the required `valheim_Data/Managed` assemblies exist.
- Restore NuGet packages into `.build/packages` if missing
  (HarmonyX, Mono.Cecil, MonoMod.RuntimeDetour, MonoMod.Utils, SharpConfig).
- Generate a Roslyn response file from the `.csproj` files: all `.cs` files
  plus the embedded PNG / translation resources (and the unused `.resx` is
  skipped).
- Build `ValheimTooler.dll` with `csc -nostdlib+` against the game assemblies.
- Stage `ValheimToolerMod/Libs/` (gitignored) and build
  `ValheimToolerMod.dll`.
- `--install` backs up and copies the built DLLs plus `SharpConfig.dll` into
  `<Valheim>/BepInEx/plugins`.
- `--clean` removes build output.
- Output goes to `dist/`; `.build/` and `dist/` are gitignored.
- The WPF launcher is intentionally not built on Linux (Windows/Visual Studio
  only).

**Exit criteria:** merge pushed; both DLLs build against the installed game;
`--install` works; the game loads the plugin without errors.

---

## Phase 1 — Low-risk local cheats and utilities

Each feature gets a Harmony patch or core helper, a UI entry in the matching
tab, translation keys, and a configurable shortcut where appropriate.

- Unlimited Eitr
- Infinite jumps
- No structural damage
- Disable durability loss
- Disable food degradation
- Unrestricted portals
- Forge always succeeds
- Quick heal, give 1H rested, show world seed (buttons)
- Local time of day + freeze
- Local weather preset + freeze
- Walk / swim / fly speed multipliers
- Dungeons ESP category

### Phase 1 implementation notes

- All Phase 1 controls live in the new **Utilities** tab, except Dungeons ESP,
  which is in the Misc ESP box alongside the other ESP toggles.
- "Unrestricted portals" was already covered by the existing
  *Allow restricted items for teleportation* toggle
  (`Inventory.IsTeleportable` patch), so no duplicate was added.
- Durability protection tops up the local player's inventory every 0.5 s; it
  does not prevent server-side durability writes on other players.
- Local time and weather only affect the local client (`EnvMan.m_debugTimeOfDay`
  / `m_debugEnv` are forced for the duration of `EnvMan.FixedUpdate` and then
  restored).
- Speed multipliers scale the local player's base movement fields directly and
  are restored when all three are set back to 100%. If the feature is untouched
  the fields are never written.

---

## Phase 2 — Movement, camera, fun and UI

- NoClip mode
- FreeCam mode
- Fun toggles: moon gravity, super knockback, bouncy mode, party hits
- Super jump and giant/tiny size sliders
- Inventory rows resize, pickup radius, carry-weight slider
- Creature spawner: tamed toggle + biome filter
- Hotkey rebinding UI
- Saved cheats file
- In-game log/message window

---

## Phase 3 — Host/server-scale features

ValheimTooler is currently a client-side injector, while `ValheimAdminTool`
implements its own network/RPC layer. Phase 3 therefore starts by adding a
small admin RPC protocol to `ValheimToolerMod`.

- [x] **Client-side batch**
  - Ward override (`PrivateArea.HaveLocalAccess`).
  - POI reveal/hide for bosses and traders, using transient minimap pins.
- **Out of scope** — the following require an admin RPC layer and a mod on the
  server, which this fork intentionally does not add:
  - Reset dungeons / resources / regenerate nature.
  - Virtual workbenches.
  - POI prediction for ungenerated locations.
  - Terrain snapshots, ownership and server-synced reset.
  - Invisibility module (the AdminTool uses a separate optional DLL that is
    not part of this repository).
  - Server access policy / permission gating.

### Phase 3 implementation notes

- Ward override is a local client patch. In single-player/host mode it grants
  access immediately; on a remote server the server may still reject actions.
- POI reveal reads `ZoneSystem.GetLocationList()` and adds non-saved minimap
  pins. It requires `LocationsGenerated` and a loaded world; hiding POI removes
  only the pins this tool created.
- The remaining Phase 3 features depend on the admin RPC layer (or, for
  invisibility, on an external module), so they are intentionally not
  approximated with unsafe client-only patches.


---

## Source of the ported features

The reference is the decompiled `ValheimAdminTool 0.5.8` (`icecub`):

- Decompiled with `ilspycmd` into a scratch directory.
- Decompiled sources are **not committed** to this repository.
- Features are re-implemented in ValheimTooler's own
  Harmony-patch/extension style, not copied verbatim.
- The feature matrix lives in `docs/AdminTool-comparison.md`.

---

## Verification per phase

- Rebuild with `scripts/build.sh`.
- Inspect the produced assemblies with `ilspycmd` when a signature matters.
- Launch the game and check `BepInEx/LogOutput.log` for load errors.
- Re-test existing features (terrain shaper, teleport, ESP, item giver) after
  every phase.
