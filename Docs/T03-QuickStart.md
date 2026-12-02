# T03 — Top-down player movement

Target: **Unity 6000.3.17f1 + URP + Input System**.

## Quick start

1. Open the project in Unity Hub (the existing cloned repository folder).
2. In Rider, **Fetch/Pull** `feature/programming` to obtain the newly committed files.
3. Allow Unity to import/recompile.
4. Choose **Civilization Exchange > Create T03 Test Scene** in Unity's top menu.
5. Open `Assets/Scenes/Battle_T03.unity` (the tool opens it automatically).
6. Press Play. Click the Game view if keyboard input is not focused.
7. Use **WASD or arrow keys** to move and **mouse position** to face a direction.

## What was added

- `TopDownPlayerController.cs`: CharacterController movement on XZ and mouse aiming, using Unity's Input System (no legacy Input API).
- `TopDownCameraFollow.cs`: smooth camera follow with a tilted top-down offset.
- `CEQuickStartScene.cs`: editor menu creates a complete **test scene**, without editing `SampleScene.unity`.

## Important

- The scripts are source code only until Unity imports them. The editor scene generator must be run locally.
- The new scene is not automatically added to Build Profiles.
- No combat/projectile system is included yet.
- No existing `SampleScene` or project settings have been overwritten.
- Test scene intentionally uses Unity primitives so it requires no art assets.
- If the editor reports `Input System` unavailable, check Package Manager: `com.unity.inputsystem` is listed in this repository's manifest.
- If a file already exists in the scene generator's target path, it requests confirmation before replacing it.
