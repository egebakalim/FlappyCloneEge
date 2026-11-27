
# FlappyCloneEge

![Unity](https://img.shields.io/badge/Unity-6-black)
![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![Android](https://img.shields.io/badge/Platform-Android-green)
![WebGL](https://img.shields.io/badge/Platform-WebGL-blue)
![Version](https://img.shields.io/badge/Version-1.0.0-orange)

A 2D endless arcade game developed with Unity 6 and C#
during a focused two-day game development project.

The project demonstrates modular gameplay architecture,
2D physics, procedural obstacle generation, responsive
mobile UI and cross-platform deployment.


## Download and Play

[Download FlappyCloneEge v1.0.0](https://github.com/egebakalim/FlappyCloneEge/releases/latest)

Available builds:

- Android APK
- WebGL browser build

### Run the Web Build

1. Download and extract the Web ZIP.
2. Open a terminal inside the extracted folder.
3. Run `python -m http.server 8000`.
4. Open http://localhost:8000 in your browser.

Python 3 is required for local hosting.


## Screenshots

<p align="center">
  <img src="docs/ready.png" width="230">
  <img src="docs/gameplay.png" width="230">
  <img src="docs/gameover.png" width="230">
</p>

## Gameplay

Control a bird, navigate incoming obstacles and achieve
the highest possible score. The game becomes progressively
faster as the player's score increases.

### Controls

- Keyboard: Spacebar
- Mouse: Left click
- Mobile: Tap the screen

## Features

- Physics-based player movement
- Cross-platform input handling
- Procedural obstacle generation
- Score-based progressive difficulty
- Distance-based obstacle spawning
- Sprite animation
- Velocity-based character rotation
- Infinite parallax background scrolling
- Event-driven audio and UI
- Persistent high scores
- Responsive mobile interface
- Mobile safe-area support
- Android and WebGL builds

## Technology Stack

| Technology | Purpose |
|---|---|
| Unity 6 | Game engine |
| C# | Gameplay programming |
| URP | 2D rendering |
| Unity Input System | Input handling |
| Rigidbody2D | Physics simulation |
| TextMeshPro | UI typography |
| PlayerPrefs | Persistent storage |
| Unity Profiler | Performance inspection |
| Git | Version control |

## Architecture

The project uses reusable MonoBehaviour components
with clearly separated responsibilities.

| Component | Responsibility |
|---|---|
| GameManager | Game states, scoring and difficulty |
| BirdController | Input, movement and collisions |
| BirdVisuals | Velocity-based sprite rotation |
| PipeSpawner | Procedural obstacle generation |
| PipeMover | Obstacle movement and cleanup |
| ScoreTrigger | Score detection |
| UIManager | Event-driven UI |
| GameAudio | Event-driven sound effects |
| ParallaxLayer | Infinite background scrolling |
| SafeArea | Mobile safe-area handling |

## Design Principles

- Observer pattern through C# events
- Separation of concerns
- Single responsibility principle
- Runtime dependency injection
- Finite game-state management
- Derived state
- Single source of truth
- Reusable components

## Game State Flow

```mermaid
stateDiagram-v2
    [*] --> Ready
    Ready --> Playing: First Input
    Playing --> GameOver: Collision or Out of Bounds
    GameOver --> Ready: Restart
```

## Difficulty System

Obstacle speed increases with the player's score:

    Speed = Min(2.5 + Score * 0.08, 4.5)

All active obstacles share the same movement speed.

Distance-based spawning maintains approximately
4.25 world units between obstacle pairs, ensuring
consistent spacing as difficulty increases.

## Performance Considerations

- Configured 60 FPS mobile rendering target
- Fixed 50 Hz physics timestep
- Rigidbody2D interpolation
- Reusable background tiles
- Off-screen obstacle cleanup
- Event-driven UI updates
- Cached safe-area configuration
- Unity Profiler inspection

Object pooling was not introduced because the number
of active obstacles is small. Further optimizations
would be guided by target-device profiling.

## Running Locally

1. Clone this repository.
2. Install Unity Hub.
3. Install the Unity editor version specified in
   ProjectSettings/ProjectVersion.txt.
4. Open the project through Unity Hub.
5. Open Assets/Scenes/GameScene.unity.
6. Press Play.

## Builds

Android and Web builds have been generated.

| Platform | Status |
|---|---|
| Unity Editor | Tested |
| WebGL | Built and browser-tested |
| Android | APK generated |

Physical Android device testing has not yet been
confirmed. The 60 FPS configuration is a target,
not a measured device benchmark.

## Development Approach

Developed as a two-day portfolio project with
AI-assisted programming and technical guidance.

The objective was to learn Unity fundamentals,
understand gameplay architecture, debug implementation
issues and complete an end-to-end game development
and deployment workflow.

## Asset Credits

- [MegaCrash](https://megacrash.itch.io/flappy-bird-assets)
- [SpritePilot](https://spritepilot.com/free-game-assets/backgrounds)
- [Kenney](https://kenney.nl/assets/interface-sounds)

Third-party assets retain their respective licenses.

## Future Improvements

- Additional environments and character skins
- Automated gameplay tests
- Physical mobile device profiling
- Accessibility settings
- Online leaderboards

## Version

v1.0.0 — Initial release
