---
date: 2026-12-09T00:14:34-03:00
researcher: Claude
topic: "How PF_MediumDummy_Player interacts with scene objects (scripts, components, systems)"
tags: [research, codebase, player, charactercontroller, collision, cityscene, cinemachine, coin]
status: complete
last_updated: 2026-12-09
last_updated_by: Claude
---

# Research: How the Player prefab interacts with scene objects

**Date**: 2026-12-09T00:14:34-03:00
**Researcher**: Claude

## Research Question

Analyze `Assets/_Project/Modules/Player/Prefabs/PF_MediumDummy_Player.prefab` and investigate how it interacts with scene objects. Identify the scripts, components and systems involved.

## Summary

The Player interacts with the scene in exactly one way: **passive physical collision through `CharacterController.Move`**. No code reacts to anything in the scene.

- The only coupling to scene geometry is `CharacterController` (capsule sweep during `Move`, `isGrounded`, `velocity`).
- No script uses `OnControllerColliderHit`, `OnTrigger*`, `OnCollision*`, raycasts/overlaps, layers or tags, and `CollisionFlags` returned by `Move` is discarded.
- `CityScene` has 64 colliders (44 Box, 20 Capsule), all non-trigger, all on layer 0, with no Rigidbody anywhere. They block the Player and nothing else.
- No scene object has a gameplay script. The only MonoBehaviours in the scene are Cinemachine components.
- The `Coin` prefab (latest commit) has no collider, no script and is not placed in any scene, so it cannot interact with the Player yet.
- The only other Player-to-scene link is the camera: Cinemachine tracks the prefab's `CameraTarget`, and `PlayerController` reads the Main Camera transform (injected as a scene override) to make movement camera-relative.

## Detailed Findings

### Player prefab composition
- Root `PF_MediumDummy_Player`: layer 0, tag Untagged, no Rigidbody ([prefab:15-17](../../../../Assets/_Project/Modules/Player/Prefabs/PF_MediumDummy_Player.prefab)).
- `CharacterController`: height 2.2, radius 0.4, center y 1.1, slopeLimit 45, stepOffset 0.3, skinWidth 0.08, minMoveDistance 0 (prefab:57-63). Layer include/exclude masks are 0 (default).
- `PlayerInputReader` (Input System wrapper) and `PlayerController` (host MonoBehaviour), both required together via `[RequireComponent]`.
- Children: `Model` (nested FBX prefab instance with the `Animator`, controller `AC_MediumDummy`, root motion off) and `CameraTarget` at local y=1.7 (prefab:108, 123).
- `_cameraTransform` is null in the prefab (prefab:91); a scene instance must override it.

### How movement meets scene geometry
- `PlayerStateContext` holds the shared references and the five states (Idle, Walk, Run, Jump, Fall). States call `Context.Motor.Move(speed)` every tick.
- `PlayerMotor.Move` (`PlayerMotor.cs:61-86`) builds a camera-relative direction, rotates only `_model`, applies gravity (-20) with a ground stick velocity of -2, then issues a **single** `_controller.Move(velocity * Time.deltaTime)`. The returned `CollisionFlags` is discarded.
- All scene feedback comes from two `CharacterController` properties:
  - `isGrounded` (`PlayerMotor.cs:31-34`, `PlayerController.cs:83`) drives Idle/Walk/Run -> Fall and Fall -> grounded transitions, and the animator `Grounded` bool.
  - `velocity` (`PlayerController.cs:80-82`) feeds the animator `Speed` float (damped 0.1 s).
- Consequence: a ceiling hit does not zero `VerticalVelocity`; the jump only ends when `VerticalVelocity <= 0` (`PlayerJumpState`). Not a bug report, just current behavior.
- Everything runs in `Update`. `StateCore.TickFixedUpdate()` exists but nothing calls it.

### What the Player can collide with in CityScene
(`Assets/_Project/Scenes/CityScene.unity`, instance `&1557647527`, lines 6064-6122, spawn at (0, 0, 9.2).)
- 64 colliders total, all `m_IsTrigger: 0`: 44 BoxCollider, 20 CapsuleCollider. No MeshCollider, SphereCollider or Rigidbody (verified by grep).
- They are overrides on 59 prefab instances, added in commit `a6763eb` ("Ajusta colisores e posição do chão na CityScene").
- Ground: Road tiles Box 10 x 0.365 x 10 (top y~-0.135); Building/Base slabs Box 10 x 0.5 x 10 (top y=0). The Player walks on these tiles.
- Blockers: buildings (tall boxes, h 7.75-14.75), cars (~2.09 x 1.84-2.17 x 4.0-4.7 boxes), benches (2 x 0.5 x 0.75 boxes), capsules for planters, hydrants, streetlights and traffic lights.
- `stepOffset` 0.3 decides whether low props such as benches (h 0.5) are stepped onto or block the Player.
- Road top (-0.135) and slab top (0) differ by ~0.135, below stepOffset, so transitions between them are walkable.
- All 72 scene GameObjects are on layer 0; the only non-default tag is `MainCamera`. `TagManager.asset` has only the built-in layers and `DynamicsManager.asset` has the default all-collide matrix, so layers do not filter anything.

### Scene scripts and reactions
- Only `Assets/_Project/Core/StateMachine/*` and `Assets/_Project/Modules/Player/Scripts/**` exist as `.cs` files.
- Grep for `OnTrigger|OnCollision|OnControllerColliderHit|Physics.|CompareTag` over `Assets/**/*.cs` returns nothing (re-verified).
- No interactable/pickup interfaces, events, `SendMessage` or UnityEvents. The only interface is `IState`.
- No doors, NPCs, pickups or moving objects in the scene.

### Coin
- `Assets/_Project/Art/Coin/Coin.prefab` (guid `75f2c1fb738850841a2715c045fba283`) has only Transform, MeshFilter (built-in cylinder) and MeshRenderer. No Collider, Rigidbody or script.
- The guid appears in neither scene (re-verified), so no Coin is instanced.
- Important for future work: `CharacterController` does **not** generate `OnTriggerEnter` against a trigger unless the trigger has a collider; a pickup will need a trigger collider on the Coin and an `OnTriggerEnter` receiver on either side (a Rigidbody is not required on the CharacterController side, but the receiving script must exist).

### Camera link (the only other Player-to-scene coupling)
- `Main Camera` (`CityScene.unity:3987-4112`) has the `CinemachineBrain`.
- `CM_PlayerCamera` (CityScene:456+) has `CinemachineCamera`, `CinemachineOrbitalFollow`, `CinemachineRotationComposer`, `CinemachineInputAxisController`. Its `TrackingTarget` (line 640) is the prefab's `CameraTarget`.
- `PlayerController._cameraTransform` is overridden on the scene instance to the Main Camera transform (CityScene:6113-6117). Awake logs an error and disables the component if it is null (`PlayerController.cs:44-49`), so any new scene that places the prefab must wire it.
- `PlayerMotor.GetCameraRelativeDirection` (`PlayerMotor.cs:97-103`) projects camera forward/right onto the horizontal plane; looking exactly straight up/down yields a zero vector (no guard).
- `SampleScene` has no Player instance and no colliders.

## Code References
- `Assets/_Project/Modules/Player/Prefabs/PF_MediumDummy_Player.prefab:57-63` - CharacterController settings
- `Assets/_Project/Modules/Player/Scripts/PlayerController.cs:42-84` - Awake wiring, Update feeding animator from controller
- `Assets/_Project/Modules/Player/Scripts/PlayerMotor.cs:61-86` - gravity and the single `CharacterController.Move`
- `Assets/_Project/Modules/Player/Scripts/PlayerMotor.cs:97-103` - camera-relative direction
- `Assets/_Project/Modules/Player/Scripts/States/` - Idle, Walk, Run, Jump, Fall (all call `Motor.Move`)
- `Assets/_Project/Core/StateMachine/StateCore.cs` - FSM host; `TickFixedUpdate` unused
- `Assets/_Project/Scenes/CityScene.unity:6064-6122` - Player instance and `_cameraTransform` override
- `Assets/_Project/Scenes/CityScene.unity:456-640` - Cinemachine rig tracking `CameraTarget`
- `Assets/_Project/Art/Coin/Coin.prefab` - visual-only coin

## Architecture Insights
- Scene interaction is deliberately minimal: the FSM only needs grounded state and velocity, both read from `CharacterController`.
- Scene geometry is dumb data (static box/capsule colliders on prefab instances), so adding any gameplay interaction (pickups, doors, pushable objects, surface detection) means introducing the first collision-reacting script in the project, plus conventions (layers/tags or interfaces) that do not exist yet.
- The scene-to-prefab camera dependency is handled by a per-scene override, documented in `Documentation/Architecture/player-controller.md`.

## Historical Context (from WIP docs)
- `Documentation/WIP/city-gameplay-scene/notes/task-card.md` - the scene was built to validate movement, camera and visuals; no gameplay objects were requested, which matches the findings.
- `Documentation/Architecture/player-controller.md` - consistent with the code on structure, animator parameters and the camera override. It does not mention scene interaction or the (lack of) collision callbacks.

## Related Research
None yet in `Documentation/WIP/player-scene-interaction/research/`.

## Open Questions
- Is the next step a Coin pickup? That requires a trigger collider on `Coin.prefab`, a receiver script, and a decision between trigger on the Coin vs `OnControllerColliderHit` on the Player.
- Should ceiling hits reset `VerticalVelocity` (read `CollisionFlags.Above` from `Move`)?
- Should layers (e.g. Ground, Interactable) be introduced before more props get colliders? Today the matrix is all-collide and all objects are on layer 0.
- Cinemachine is installed but was not found in `Packages/manifest.json` by grep (the package cache exists). Worth checking how it is resolved (e.g. a different registry entry name) if package management matters.
- The Animator controller asset `AC_MediumDummy` was not inspected here to confirm the `Speed`, `Grounded` and `Jump` parameters; the architecture doc asserts them.
