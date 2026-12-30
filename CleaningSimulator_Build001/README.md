# Cleaning Simulator — Build 001 (Unity URP source)

A starter first-person cleaning simulator prototype for Windows 10/11.
This is Unity source code, not a compiled `.exe`.

## Requirements
- Unity 2022.3 LTS or newer
- A new **Universal 3D (URP)** project
- Windows 10/11 target
- 8 GB RAM minimum recommended for this prototype

## Install
1. Open Unity Hub and create a **Universal 3D (URP)** project.
2. Close the Unity Editor.
3. Copy the `Assets/CleaningSimulator` folder from this package into your project's `Assets` folder.
4. Reopen the project.
5. Create an empty GameObject in the scene named `GameBootstrap`.
6. Add the `CleaningSimulatorBootstrap` component to it.
7. Press Play.

The bootstrap creates a simple apartment test environment, first-person player, four dirt patches, and a HUD at runtime.

## Controls
- WASD: move
- Mouse: look
- Left Shift: sprint
- Space: jump
- Hold E while aiming at a dirt patch: clean
- Escape: release / relock mouse cursor

## Notes
- The prototype uses Unity's built-in legacy Input API for straightforward setup. In **Edit > Project Settings > Player > Active Input Handling**, choose **Both** or **Input Manager (Old)** if input is disabled.
- The generated environment uses primitive meshes, so no third-party art assets are required.
- Settings include resolution, fullscreen, and quality controls.
- This is an early gameplay prototype. It does not include a save system, audio, animations, missions, or a production-ready build pipeline.
