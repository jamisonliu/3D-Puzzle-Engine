# Voxel Puzzle Engine

A 3D falling block puzzle game developed in C# and Unity. The project focuses on modular game architecture, three-dimensional grid management, collision detection, and configurable gameplay mechanics.

## Gameplay

![Gameplay Screenshot](gameplay.png)

## Technical Overview

- **Language:** C#
- **Game Engine:** Unity 2022.3.62f3
- **Playfield:** Configurable 6 × 12 × 6 grid
- **Development Period:** September 2025 to June 2026
- **Tested Platform:** macOS (Apple Silicon)

## Features

- Three-dimensional grid management and collision detection
- Camera-relative movement and piece rotation
- Wall kicks, gravity, and lock delay
- Seven-bag randomization and five-piece preview
- Ghost piece projection and piece holding
- Hard and soft drops
- Scoring and configurable line or layer clearing
- Customizable block sets and gameplay settings
- Free camera mode and game-over interface

## Project Structure

| Directory | Description |
| --- | --- |
| `Assets/Scripts/` | Grid management, movement, spawning, scoring, and UI logic |
| `Assets/Scenes/` | Main menu, gameplay, and game-over scenes |
| `Assets/Prefabs/Normal/` | Playable block prefabs |
| `Packages/` | Unity package dependencies |
| `ProjectSettings/` | Project and editor configuration |

## Getting Started

1. Install Unity 2022.3.62f3 through Unity Hub.
2. Clone or download this repository.
3. Add the project folder to Unity Hub.
4. Allow Unity to resolve dependencies and import assets.
5. Open `Assets/Scenes/HomeScreen.unity`.
6. Enter Play mode.

## Controls

| Input | Action |
| --- | --- |
| W, A, S, D | Move relative to the camera |
| Left / Right Arrow | Move sideways |
| Z / Up Arrow | Rotate piece |
| Right Shift | Rotate 180 degrees |
| Down Arrow | Soft drop |
| Space | Hard drop |
| C | Hold piece |
| R | Restart game |
| Left Shift | Free camera mode |

## Project Status

Originally developed as an educational software project. The original source code and Unity configuration have been preserved.

Gameplay has been tested successfully using Unity 2022.3.62f3 on an Apple Silicon Mac. Standalone builds and fresh repository clones have not yet been tested.

The original background music is excluded pending redistribution permission. Unused prototype assets may contain missing script references.

## Author

**Jamison Liu**

Electrical and Computer Engineering, Rice University

[LinkedIn](https://www.linkedin.com/in/jamisonliu) | [GitHub](https://github.com/jamisonliu)
