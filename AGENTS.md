# Shield Bash Agent Progress

## Current State

Shield Bash is a Unity local multiplayer party arena prototype in `Birds-Arent-ReaI/Shield-Bash`.

Latest saved commit before this note:

- `7a2dff9` - Make party lobby responsive

## Built So Far

- Unity project scaffold with `Assets/Scenes/ShieldBash.unity`.
- Runtime-generated game scene from `GameBootstrap`.
- 1-6 total fighters with human players and optional bots.
- Keyboard and controller-oriented input through Unity Input System.
- Shield-based combat:
  - bash
  - wall rebound from bash
  - guard
  - dash
  - throw shield
  - recall shield
  - shockwave
- Bot AI with `Easy`, `Normal`, and `Hard` difficulty.
- Pre-game setup flow with:
  - human player count
  - bot count
  - bot difficulty
  - match mode
  - match length
  - victory condition
  - powerup rate
  - modifiers
  - cosmetic character selection
- Characters currently start with equal stats and differ only by color/name.
- Maps are chosen randomly when the match starts.
- Cheerful original toy-board visual direction:
  - colorful 2D party lobby
  - responsive menu scaling/wrapping
  - big Start button
  - 3D-looking shield fighters
  - 3D thrown shields
  - raised toy-board arenas
  - arena confetti, banners, bumpers, and corner decorations
  - smooth action-follow camera

## Important Files

- `Assets/Scripts/GameBootstrap.cs` - menu, setup, match start, HUD, camera setup.
- `Assets/Scripts/ShieldBashPlayer.cs` - player movement, abilities, knockouts.
- `Assets/Scripts/ShieldProjectile.cs` - thrown shield behavior.
- `Assets/Scripts/BotBrain.cs` - bot behavior and difficulty tuning.
- `Assets/Scripts/ArenaBuilder.cs` - runtime map and decoration construction.
- `Assets/Scripts/ShieldBashMap.cs` - map definitions.
- `Assets/Scripts/ShieldFighterVisual.cs` - toy-like player visuals.
- `Assets/Scripts/PartyCameraRig.cs` - camera follow/zoom.

## Constraints And Direction

- Do not copy Boomerang Fu assets, exact menu layout, exact maps, or exact character designs.
- Keep the game inspired by cheerful couch-party arena brawlers, but make Shield Bash original.
- Keep shield mechanics central.
- Keep character choices fair at match start unless the user explicitly asks for character-specific stats.
- Menu must auto-fit different screen sizes.

## Recommended Next Steps

- Test in Unity Play mode and fix any Console errors.
- Replace IMGUI menu with proper Unity UI Toolkit or Canvas UI when moving past prototype.
- Add real game mode logic for `GoldenShield`, `TeamUp`, `LastStanding`, modifiers, and powerup rate.
- Add shield powerups and pickups.
- Add audio feedback, hit sparks, screen shake, and round transitions.
- Add more original character silhouettes and arenas.
- Add a real build settings profile for Windows first, then console-readiness notes later.
