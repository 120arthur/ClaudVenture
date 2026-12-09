# Player controller

Third-person character built from `Mannequin_Medium`. Code lives in `Assets/_Project/Modules/Player/Scripts/`, the FSM core in `Assets/_Project/Core/StateMachine/`, the prefab in `Modules/Player/Prefabs/PF_MediumDummy_Player.prefab`.

## Structure

- `PlayerController` (MonoBehaviour host) builds a `StateCore`, a `PlayerMotor`, a shared `PlayerStateContext` and five states (Idle, Walk, Run, Jump, Fall) in `Awake`, then calls `TickUpdate` from `Update`.
- `PlayerStateContext` is a POCO holding the references, tunables and the five state instances. States reach each other only through it.
- `PlayerMotor` does the movement math: camera-relative direction (input clamped to length 1), turn toward movement, gravity with a small ground stick force, jump, a single `CharacterController.Move` per tick.
- `PlayerInputReader` wraps the `Player` map of `Data/Settings/PlayerInputActions.inputactions` (Move, Run, Jump). It also handles cursor lock (Esc unlocks, click locks).
- Every transition names its target state explicitly. `StateCore.PreviousState` exists but is never used for return transitions (the Ants project hit a ping-pong loop with it).
- Jump and Fall keep the ground speed from takeoff, scaled by `AirControl`. Jumping from Idle therefore has no air movement.

## Animation

- The Animator Controller `AC_MediumDummy` owns animation transitions: a `Locomotion` blend tree driven by `Speed`, then `Jump` and `Fall` states.
- Parameters: `Speed` (float), `Jump` (trigger), `Grounded` (bool). The FSM only fires `Jump`; `PlayerController` writes `Speed` (horizontal velocity, damped) and `Grounded` every frame.
- Blend tree thresholds (0, 2, 5) are coupled to `WalkSpeed` and `RunSpeed`. Change both together.

## Camera

- `CM_PlayerCamera` (scene only, not in the prefab): `CinemachineCamera` tracking the prefab's `CameraTarget`, `CinemachineOrbitalFollow` (ThreeRing), `CinemachineRotationComposer`, `CinemachineInputAxisController`. The Main Camera carries the `CinemachineBrain`.
- The two look controllers reference the project's `Look` action. **`Cancel Delta Time` must stay on** for mouse delta: with it off, rotation is scaled by `deltaTime` and becomes nearly imperceptible.
- The camera Transform is assigned on the scene instance of the player (scene override), because the prefab cannot reference scene objects.

## Scene interaction

- The root of `PF_MediumDummy_Player.prefab` is tagged `Player`. Scene triggers (for example `CoinPickup`) filter on that tag, so it must stay.
- `CharacterController` fires `OnTriggerEnter` on trigger colliders without a Rigidbody on the Player.
- Pickups are self-contained prefabs (trigger collider plus a script); the Player scripts know nothing about them.

## Gotchas

- The mannequin is about 2.2 m tall (not 1.8-2.0), so the capsule is 2.2 m high, radius 0.4, center 1.1.
- The model has no Avatar. Clips bind by bone path (`Rig_Medium/root`) and work as is.
- `Rig_Medium_General.fbx` is required for the Idle clip (`Idle_A`).
