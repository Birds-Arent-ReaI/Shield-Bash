# Shield Bash

Shield Bash is a local 1-6 player Unity party arena game inspired by the fast, readable chaos of Boomerang Fu. Players zip around compact arenas, bash rivals with shields, ricochet off walls, throw and recall shields, guard at the last second, and fill empty seats with bots.

## Current Features

- 1-6 local players
- Keyboard support plus PS5, Switch Pro, and Xbox-style controllers through Unity Input System gamepads
- Bot fill for open player slots
- Four selectable arena layouts
- Runtime-generated prototype visuals, so the project opens without imported art
- Pre-match setup screen with character selection, human player count, bot count, bot difficulty, mode, and modifiers
- Random arena selection when the match starts
- Cheerful toy-board 3D presentation with chunky shield fighters, raised arenas, and a smooth action-follow camera
- Full-screen colorful 2D pre-game menu with shield emblems, banners, fighter cards, and a large Start button
- Responsive menu layout that scales and wraps to fit different screen sizes
- Shield Bash abilities:
  - **Bash**: short melee lunge that can hit players or rebound from walls
  - **Guard**: timed shield block that reflects incoming thrown shields
  - **Dash**: quick evasive burst with brief invulnerability
  - **Throw Shield**: ranged offensive throw that can bounce off arena walls
  - **Recall Shield**: pulls a thrown shield back
  - **Shockwave**: close-range defensive/offensive burst

## Controls

Keyboard player:

- Move: WASD or arrow keys
- Bash: Space
- Guard: Left Shift
- Dash: E
- Throw Shield: Q
- Recall Shield: R
- Shockwave: F

Gamepad players:

- Move: left stick or D-pad
- Bash: South button, such as Cross/A/B depending on controller layout
- Guard: East button
- Dash: West button
- Throw Shield: North button
- Recall Shield: left shoulder
- Shockwave: right shoulder or right trigger

## Open In Unity

Open this folder with Unity 2022.3 LTS or newer. The project uses the Input System package and 2D Physics.

Start from `Assets/Scenes/ShieldBash.unity`. The `GameBootstrap` component creates the setup screen first, then builds the selected arena at runtime when Start Match is pressed.

## Pre-Match Setup

Before each match, choose:

- 1-6 human players
- 0-5 bots, up to 6 total fighters
- Easy, Normal, or Hard bot difficulty
- Free For All, Golden Shield, or Team Up match mode
- Quick, Standard, or Long match length
- Kills or Last Standing victory condition
- Warm Up Round, Auto Balance, Pull Back Shield, Homing Throws, and Powerup Rate modifiers
- A character for each active slot

Characters currently use prototype square art with different colors. They start with equal movement, bash strength, cooldowns, and shield behavior so character selection is cosmetic at match start.

## Visual Direction

Shield Bash uses an original bright toy-arena look: rounded shield fighters, chunky raised walls, colorful floor details, soft lighting, and a camera that follows and zooms with the action. It is aiming for the same friendly couch-party readability as modern arena brawlers while keeping the characters, shields, arenas, and menu identity distinct to Shield Bash.

The first screen is now a standalone 2D party lobby, so the arena is not visible until Start is pressed.

## Tuning

Select the `GameBootstrap` object in the scene and adjust:

- `Human Players`
- `Bot Players`
- `Bot Difficulty`
- `Match Mode`
- `Match Length`
- `Victory Condition`
- player speed, bash force, cooldowns, and shield behavior on `ShieldBashPlayer`
