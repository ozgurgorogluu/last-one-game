# LAST ONE — Unity multiplayer survival game

This branch is the Unity rebuild. The older browser prototype remains on `main`.

## Current implementation
- Unity 6 project foundation with URP, Netcode for GameObjects and Unity Transport.
- Server-owned match phases: waiting, countdown, running and finished.
- Replicated match clock, alive-player count and winner client ID.
- Last-player-standing match completion check.
- Server-side placement assignment when a contestant is eliminated; winner receives place 1. Add `PlayerPlacement` to the player prefab for replicated placement values.
- Third-person player movement, gravity and jump.
- Server-issued knockback signal and owner-side CharacterController impulse response for moving-hazard impacts.
- Basic client spectator camera that activates after the local player has spawned and is later eliminated; can cycle through remaining players.
- Smoothed third-person camera with sphere-cast wall avoidance; configure its collision mask to exclude the player layer.
- Match HUD controller for phase, timer, alive count, winner text, elimination panel, plus optional waiting and match-finished panels.
- Mobile virtual joystick input component.
- Runtime industrial arena greybox, raised platforms, moving hazards and shrinking safe zone.
- Networked collapsing-platform component with warning, fall, hide and respawn cycle.
- Player spawn ring and owner-only follow camera.
- Main-menu controller with screen navigation, prototype Quick Match client join and local Host test entry point; private rooms and tournaments are clearly marked as not yet available.

## Open in Unity
1. Install Unity 6 (project version: 6000.0.40f1) with Android or iOS Build Support and Universal RP.
2. Open this folder in Unity Hub and let Package Manager resolve `Packages/manifest.json`.
3. Wait for script compilation to finish. In the Unity top menu, choose **Last One → Build Complete Prototype**. This editor command creates and saves `Assets/Scenes/Arena_Prototype.unity`, a procedural industrial arena, a basic network player prefab, NetworkManager + UnityTransport, match manager, spawn ring, spectator camera, and adds the scene to Build Settings.
4. Open `Assets/Scenes/Arena_Prototype.unity` and press Play. The transport is configured for local host testing on port 7777; this is not public matchmaking and a second remote device cannot connect over the internet without a reachable server endpoint.
5. The generated player prefab is saved at `Assets/LastOne/Prefabs/LastOnePlayer.prefab`. Its character is procedural prototype art, not a final character model.

The editor command builds the first connected prototype scene from the existing gameplay scripts. It does not create the final mobile HUD, production matchmaking, dedicated server, or release-ready multiplayer configuration. Validate the scene in Unity Editor before attempting a device build.

## Main menu setup
- Create a Canvas with Main, Modes and Private Room panels.
- Attach `MainMenuController` to a scene object; assign the three panels, a status TMP label, optional room-code TMP input, and the scene `LastOneNetworkBootstrap`.
- Wire buttons to `ShowModes()`, `ShowPrivateRoom()`, `StartQuickMatch()`, `StartHostTest()`, `RequestTournament()` and `BackToMain()` as appropriate.
- Quick Match currently calls `StartClient()` using the configured Unity Transport endpoint. It is not a public matchmaking service. Host Test is for local development only. Private room codes and tournament registration are UI placeholders.

## Input
- With the Input System package enabled, keyboard WASD/arrows and Space are supported.
- `MobileGameInput` provides a shared virtual joystick vector for touch UI.
- The jump button should call `NetworkPlayerMotor.QueueJump()` on the local owned player.

## Honest release status
This is a code foundation, **not yet a finished store-ready game**. No Unity Editor compilation or device build has been run in this environment. A player prefab, authored scene, final character model/rig/animations, audio/VFX, production matchmaking, dedicated server, anti-cheat, reconnect flow, spectator mode, load tests and iOS/Android release signing remain.

The current Netcode setup is a prototype. Do not claim 50-player stability until dedicated-server load tests prove it. Evaluate Photon Fusion 2 or another authoritative networking stack against NGO before production based on measured latency, bandwidth, hosting cost and licensing.

## Planned release milestones
1. Finish a complete playable Unity scene and validate compilation in Unity 6.
2. Validate player movement, hazard knockback, spectator camera and match HUD in a host/client session; add polished character animation and camera collision.
3. Validate collapsing platforms and obstacle physics; add a proper replicated health/damage system and safe-zone elimination.
4. Deploy dedicated authoritative servers, matchmaking, private rooms, reconnect and moderation.
5. Create cinematic environment/character art, sound, VFX and UI.
6. Profile 50-player sessions, optimize mobile devices, then prepare store builds.
