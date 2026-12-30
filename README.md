# LAST ONE — Unity rebuild

This branch starts the **realistic, cinematic 3D multiplayer** rebuild. The old browser prototype remains on `main`; this branch does not overwrite it.

## Current status
- Unity project foundation and server-authoritative multiplayer scripts.
- No finished 3D art, animation, matchmaking service, production server, or mobile builds yet.
- The scripts are a foundation, not a playable 50-player release.

## Target
- 50 real players per match; server-authoritative movement and match state.
- Third-person survival race with industrial / naturalistic environments, moving hazards, collapsing platforms and a shrinking safe zone.
- Quick match, tournament and private room modes.
- Cosmetic progression only in the first release; no cash-prize promise.

## Recommended editor
Unity 6 LTS (or the latest supported Unity 6 patch), Universal Render Pipeline (URP).

## Packages
Install through Package Manager:
- Netcode for GameObjects
- Unity Transport
- Cinemachine
- Input System

The initial code uses Netcode for GameObjects and Unity Transport. A 50-player production match needs load testing and a dedicated server; this scaffold does **not** guarantee 50-player performance. Before production, benchmark NGO against Photon Fusion 2 / another authoritative networking stack and select based on measured latency, bandwidth, hosting cost and licensing.

## Open the project
1. Clone/download this branch.
2. Open the folder in Unity Hub using Unity 6.
3. Add the packages listed above.
4. Create a NetworkManager object and configure UnityTransport.
5. Create a player prefab with NetworkObject, NetworkTransform and CharacterController; assign it as the NetworkManager Player Prefab.
6. Add the scripts in `Assets/LastOne/Scripts` to the matching objects.
7. Test with a host and a separate client before building gameplay scenes.

## First arena scene setup\n1. Create an empty scene named `Arena_Prototype`.\n2. Add an empty GameObject named `ArenaBuilder` and attach `ArenaGreyboxBuilder`.\n3. Add a `NetworkManager` object with `UnityTransport`; add `LastOneNetworkBootstrap`, `LastOneMatchManager` and `PlayerSpawnRing`.\n4. Create a player prefab with `NetworkObject`, `NetworkTransform`, `CharacterController`, `NetworkPlayerMotor` and `OwnerCameraBinder`. Assign it in NetworkManager.\n5. Add a `ShrinkingSafeZone` object with `NetworkObject`; optionally assign a visible ring transform.\n6. Add `NetworkObject` and `NetworkTransform` to each moving hazard if they must replicate. For the first local greybox, test arena geometry before enabling network replication.\n7. Note: the current input uses legacy `Input.GetAxisRaw`; enable **Both** input handling in Player Settings or replace it with Input System actions before mobile builds.\n\n## Next production milestones
1. Greybox arena, player rig and third-person camera.
2. Server-side movement validation, spawn system and match lifecycle.
3. Obstacles, elimination, finish/last-survivor rules and shrinking arena.
4. Dedicated-server deployment, matchmaking, reconnect and anti-cheat.
5. Cinematic environment art, lighting, VFX, audio and animation.
6. iOS/Android optimization, store compliance and release builds.
