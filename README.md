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
1. Install Unity 6 with Android or iOS Build Support and Universal RP.
2. Open this folder in Unity Hub.
3. Let Package Manager resolve `Packages/manifest.json`.
4. Create a scene named `Arena_Prototype`.
5. Add an empty GameObject named `ArenaBuilder`; attach `ArenaGreyboxBuilder`.
6. Add `CinematicArenaDressing` and `CinematicObstacleCourse` to the arena scene object. They generate the lighting, perimeter structures, 50 spawn markers, sweeper gates, jump lane, bridge and suspended obstacle gate. These are procedural prototypes; online obstacle synchronization still requires validation.
7. Add a `NetworkManager` GameObject and `UnityTransport`; attach `LastOneNetworkBootstrap`, `LastOneMatchManager` and `PlayerSpawnRing`.
8. Create a player prefab with `NetworkObject`, `NetworkTransform`, `CharacterController`, `NetworkPlayerMotor`, `NetworkKnockbackReceiver`, `OwnerCameraBinder`, `ContestantCharacterVisual` and `PlayerPlacement`. The visual component generates a modular armored sci-fi contestant with a palette variation per network owner and simple run-cycle limb motion; it is prototype procedural art, not a final scanned/animated character asset. Assign it as the NetworkManager Player Prefab.
9. Add a scene-level spectator camera object with a Camera and `SpectatorCameraController`; assign the camera if it is not found automatically. A UI button can call `CycleTarget()` to switch between remaining players. This is a basic follow-camera foundation and still needs multiplayer/device validation.
10. Add `EliminationEffects` to the player prefab. Assign a particle prefab and optional elimination audio clip; each connected client plays the effect when the server eliminates that player. This is a prototype RPC effect and must be verified before release.
11. Add `WinnerPresentationController` to a scene UI object. Assign the owner camera rig, winner banner, optional celebration particle prefab and victory sound. It focuses the camera on the winner after the match ends; this presentation needs a host/client test.
12. Add a Canvas with TextMeshPro labels and an elimination panel. Attach `MatchHudController` to a scene object and assign the phase, timer, alive, result and elimination UI references. Optionally assign separate waiting and match-finished panels; the controller toggles them from the replicated match phase. Connect the spectator-next button to `CycleSpectatorTarget()`.
13. For mobile UI, create a Canvas with a circular joystick background and handle. Attach `MobileGameInput` to the background and assign its handle. Add a jump button and attach `MobileJumpButton` to it. It forwards the touch press only to the local player's motor.
14. Add a `NetworkObject` and `ShrinkingSafeZone` to the safe-zone object. Assign a ring visual if desired. The current boundary rule eliminates players who are outside it; it is not a health/damage system yet.
15. For each collapsing platform, add `NetworkObject`, `NetworkTransform` and `CollapsingPlatform` to the root. Assign that platform's renderers and colliders in the inspector. Use a non-trigger collider so the player can activate it. Ensure the platform prefab is registered with the NetworkManager if it is spawned dynamically.
16. Add a non-trigger collider, `NetworkObject` and `NetworkTransform` to each moving hazard. Add `MovingHazard` and tune its knockback strength. Collision-based knockback must be verified in a host/client test because physics authority depends on the final player and network-transform setup.
17. Test using a host and at least one separate client before making mobile builds.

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
