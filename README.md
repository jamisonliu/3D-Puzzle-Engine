# 3D Block Puzzle

A Unity/C# falling block puzzle project that explores grid-based gameplay in three dimensions.

## Features

- Configurable 6 × 12 × 6 playfield
- Camera-relative piece movement and rotation
- Collision checks, wall kicks, gravity and lock delay
- Bag-based randomization, hold, five-piece preview and ghost projection
- Soft and hard drops, scoring, selectable line or layer clears
- Settings menu with individual piece toggles
- Free camera mode and game-over screen

## Project structure

- `Assets/Scripts/`: grid logic, piece movement, spawning, scoring and UI
- `Assets/Scenes/`: HomeScreen, Tetris and GameOver
- `Assets/Prefabs/Normal/`: playable piece prefabs
- `Packages/`: Unity package dependencies
- `ProjectSettings/`: editor and build configuration

## Run locally

1. Install Unity **2022.3.62f3** in Unity Hub.
2. Download or clone this repository.
3. In Unity Hub, add the project folder (the folder containing Assets, Packages and ProjectSettings).
4. Let Unity resolve the dependencies and import assets.
5. Open `Assets/Scenes/HomeScreen.unity`, then enter Play mode.

## Controls

| Input | Action |
| --- | --- |
| W, A, S, D | Move a piece relative to the camera |
| Left / Right arrow | Move sideways |
| Z / Up arrow | Rotate |
| Right Shift | Rotate 180 degrees |
| Down arrow | Soft drop |
| Space | Hard drop |
| C | Hold piece |
| R | Restart |
| Left Shift + mouse / movement keys | Free camera (right mouse button to look around) |

## Notes

This is a personal educational project. All original Unity project files are preserved, including the original scripts, scene settings, music and prototype assets. The repository ignore file excludes the original background music from Git pending confirmation of its redistribution rights. A fresh clone may therefore have no background music. Some unused prototype prefabs reference a script that is not included. Unity play mode and standalone builds have not yet been verified. Review permissions for any third-party assets before publishing.
