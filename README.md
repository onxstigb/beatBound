# BeatBound

BeatBound is a 3D rhythm-platforming game where the player navigates platforms that react to a repeating musical beat. The goal is to time movement and jumps with the rhythm, avoid enemies, and reach the goal platform.

**Unity Version:** Unity 6000.3.25f1

## How to Play

**Controls**

- **WASD** - Move
- **Space** - Jump
- **Mouse** - Adjust the vertical camera view

**Objective**

Reach the yellow goal platform at the end of the level. Green and red platforms change state according to the beat:

- **Green** - Active and can be landed on
- **Red** - Inactive and cannot be landed on

Watch the **BEAT** indicator in the top-right corner to help time your movement. Jump pads provide extra height, checkpoints update the respawn location, and enemies create additional hazards.

If you fall or collide with an enemy projectile or dashing enemy, you respawn at your most recent checkpoint or the starting respawn point.

## Recent Updates

- Added rhythm-reactive platforms with alternating two-beat active and inactive patterns.
- Added a configurable beat manager running at 90 BPM in the main level.
- Added a visible beat indicator synchronized to the beat event system.
- Added a background music player for the current level.
- Added jump pads that launch the player upward.
- Added checkpoints that update the player's respawn position.
- Added shooting enemies that fire projectiles when the player enters their trigger range.
- Added dashing enemies that switch between patrol positions on beat events.
- Added enemy beat pulsing, active/inactive states, and respawn-on-collision behavior.
- Added a level-complete trigger that displays the completion UI and stops the music.
- Added a respawn message UI and automatic respawning after falling.
- Added mouse-controlled vertical camera tilt and cursor locking.
- Added extra level and team-development scenes for ongoing work.

## Gameplay Features

- Third-person WASD movement and jumping
- Responsive physics-based player controls
- Third-person follow camera
- Beat-driven gameplay and visual feedback
- Alternating rhythm-platform patterns
- Jump pads
- Shooting and dashing enemy hazards
- Checkpoints and respawn points
- Player fall detection
- Visual beat indicator
- Level completion screen
- Background level music
- Basic gameplay instructions

## Current Prototype Scope

This build focuses on testing the core rhythm-platforming interaction. Visual assets, audio, effects, AI, additional physics interactions, and other planned features are still being developed for the full game.

## Next Steps

Future development will include:

- Better music and beat synchronization tuning
- Additional sound effects
- AI companion
- Additional physics-based interactions
- More platform and rhythm patterns
- Meaningful route choices
- Additional levels and sections
- Improved animations and visual effects
- Expanded UI and game flow
- Overall game feel and polish

## Project Setup

To open the project:

- Clone or pull the GitHub repository.
- Open the project using Unity 6000.3.25f1.
- Open `Assets/Scenes/Main Area.unity`.
- Press Play to run the level.

## Itch.io Page
https://beautyhanna.itch.io/beatbound
