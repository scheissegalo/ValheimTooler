# ValheimAdminTool vs ValheimTooler — feature comparison

Reference artifact: `ValheimAdminTool.dll` 0.5.8
(`com.icecub.valheimadmintool`, by `icecub`), decompiled with
`ilspycmd` 10.1.0 (143 source files, ~15.8k lines, 12 menu tabs).

The decompiled sources are kept outside this repository. Features listed here
are re-implemented in ValheimTooler's own style; see
`docs/IMPLEMENTATION_PLAN.md` for the phase mapping.

ValheimTooler baseline: upstream `v1.11.1` (`b04d0c0`).

---

## Feature matrix

Legend: **VT** = ValheimTooler v1.11.x, **AT** = ValheimAdminTool 0.5.8.

### Cheats / player

| Feature | VT | AT | Notes |
|---|---|---|---|
| God mode | yes | yes | |
| Debug mode | no | yes | game debug flags |
| Unlimited stamina | yes (self + others) | yes | VT also has "no stamina (others)" |
| Unlimited Eitr | no | yes | easy, mirrors stamina patch |
| Fly mode | yes | yes | |
| Infinite jumps | no | yes | easy patch |
| NoClip mode | no | yes | detaches colliders + debug fly |
| FreeCam mode | no | yes | detaches game camera |
| Ghost mode | yes | yes | |
| No carry limit | yes (infinite weight) | yes | |
| No build/placement cost | yes | yes | |
| Build everywhere | no | yes | |
| No structural damage | no | yes | easy `WearNTear.ApplyDamage` patch |
| Disable food degradation | no | yes | easy patch |
| Disable durability loss | no | yes | multiple durability patches in AT |
| Unrestricted portals | partial | yes | VT only allows restricted items when teleporting |
| Instant crafting | yes | yes | |
| Forge always succeeds | no | yes | |
| Map teleport (click map) | partial | yes | VT teleports to pins/coords, AT adds click-to-teleport |
| Quick heal | yes (heal manager) | yes | |
| Give 1H rested | no | yes | |
| Explore map | yes | yes | |
| Reset map | yes | yes | |
| Show world seed | no | yes | |
| Reveal / hide POI | no | yes | AT POI system |
| Death protection: item/food/status/skill loss | no | yes | AT snapshots player state |
| Guardian powers | yes (7 bosses) | yes (7 bosses) | |
| Skill manager | yes | yes (sliders) | |
| Wind in back / ship speed | no | yes | ship patches |
| Chat spoofing / event messages | yes | no | VT-only |
| Tame nearby creatures | yes | no | VT-only |
| Remove own tombstones | yes | no | VT-only |
| Interaction distance | yes | no | VT-only |
| Inventory infinite weight | yes | no (carry limit only) | VT-only |

### Movement and character

| Feature | VT | AT |
|---|---|---|
| Walk / swim / fly speed multipliers | no | yes |
| Super jump slider | no | yes |
| Giant / tiny size slider | no | yes |
| Moon gravity | no | yes |
| Super knockback | no | yes |
| Bouncy mode | no | yes |
| Party hits (confetti) | no | yes |

### World / environment

| Feature | VT | AT |
|---|---|---|
| Local time of day + freeze | no | yes |
| Global time (server) | no | yes |
| Local weather preset + freeze | no | yes |
| Reset dungeons | no | yes |
| Reset resources (nearby / global) | no | yes |
| Regenerate nature (nearby) | no | yes |
| Remove drops | yes | yes |
| Terrain shaper (raise/lower/smooth/paint) | yes | no |
| Terrain reset / snapshots / ownership | partial (reset) | yes |
| Terrain preview overlay | no | yes |
| Pickup radius | no | yes |

### Entities and items

| Feature | VT | AT |
|---|---|---|
| Item spawner / giver | yes | yes |
| Item categories, icons, search | partial | yes |
| Item quality / amount | yes | yes |
| Creature spawner | yes | yes |
| Creature biome filter | no | yes |
| Spawn creature tamed | no | yes |
| Spawn overlay / geometry helpers | no | yes |
| Virtual workbenches (craft/repair anywhere) | no | yes |
| Workbench catalog / level control | no | yes |

### ESP / map

| Feature | VT | AT |
|---|---|---|
| Players | yes | yes |
| Creatures / monsters | yes | yes |
| Dropped items | yes | yes |
| Deposits / resources | yes | yes |
| Pickables | yes | yes |
| Dungeons | no | yes |
| Radius / max distance | yes | yes |
| Name/prefab search filter | no | yes |
| Autopin deposits | yes | no (POI reveal instead) |
| POI reveal / prediction | no | yes |

### UI / configuration

| Feature | VT | AT |
|---|---|---|
| Custom in-game menu | yes (IMGUI) | yes (uGUI, Auga theme support) |
| Hotkeys in config file | yes | yes |
| Hotkey rebinding UI | no | yes |
| Saved cheats file | no | yes |
| In-game log/message window | no | yes |
| Localization | yes (many languages) | English (labels hardcoded) |
| Server access policy / permissions | no | yes |
| Network RPC layer | no | yes |
| Invisibility module | no | yes |
| Ward override | no | yes |
| Inventory rows resize | no | yes |
| Equipment slots | no | yes |

---

## Architecture difference

ValheimAdminTool is a BepInEx plugin with its own server-authoritative RPC
layer (`AdminNetworkAccess`, `AdminToolRpcs`, `AdminEnvironmentNetwork`,
`AdminPoiNetwork`, `AdminTerrainServer`). ValheimTooler is primarily a
client-side injector with a thin BepInEx loader. Consequently:

- Local effects (cheats, ESP, local time/weather, local resets, item/creature
  spawning) port directly.
- Server/global effects (global time, resets for everyone, virtual workbenches
  for clients, POI sync, terrain ownership) need a new RPC layer in
  `ValheimToolerMod` first. This is Phase 3 of the plan.

## Phase mapping

- **Phase 1:** unlimited Eitr, infinite jumps, no structural damage, disable
  durability loss, disable food degradation, unrestricted portals, forge always
  succeeds, quick heal / 1H rested / show seed, local time and weather, speed
  multipliers, dungeons ESP.
- **Phase 2:** NoClip, FreeCam, fun toggles and sliders, inventory rows /
  pickup radius / carry weight, creature tamed + biome filter, hotkey
  rebinding UI, saved cheats, log window.
- **Phase 3:** admin RPC layer, world resets, virtual workbenches, POI system,
  terrain snapshots/ownership, invisibility, ward override, access policy.

## Features ValheimTooler has that AdminTool lacks

- Chat message spoofing (username/message/shout) and event messages
- Guardian power activation per player / all players
- Heal manager with target selection
- Terrain shaper with raise/lower/smooth/reset and paint brushes
- Autopin deposits (including permanent pins)
- Tame nearby creatures, remove own tombstones, interaction distance
- Broad localization coverage

---

## Implementation status in this fork

### Implemented

- Unlimited Eitr, Infinite Jumps, No Structural Damage, Disable Durability
  Loss, Disable Food Degradation, Forge: Always Succeed.
- Quick Heal, Give 1H Rested, Show World Seed.
- Local time of day and weather.
- Walk/Run, Swim and Fly speed multipliers.
- Dungeons ESP.
- NoClip, FreeCam, Moon Gravity, Bouncy Mode, Super Knockback, Party Hits.
- Super Jump and Giant/Tiny sliders.
- Maximum carry weight, pickup radius and inventory rows.
- Spawn entity as tamed.
- Saved cheats, shortcut rebinding and an in-game log window.
- Ward override (client-side).
- POI reveal/hide for bosses and traders (client-side, transient pins).

### Deferred pending the admin RPC layer

The server-scale features below are **out of scope** for this fork by
decision (2026-11-26). ValheimTooler remains a client-side tool.

- Reset dungeons / resources / regenerate nature.
- Virtual workbenches.
- POI prediction for ungenerated locations.
- Terrain snapshots, ownership and server-synced reset.
- Server access policy / permission gating.

### Not portable as-is

- Invisibility: the AdminTool loads a separate optional `VAT.Invisibility.dll`
  which is not part of the provided artifact or this repository.
- Creature biome filtering: the AdminTool ships a large curated biome
  catalogue; the spawn-as-tamed toggle is implemented instead.

