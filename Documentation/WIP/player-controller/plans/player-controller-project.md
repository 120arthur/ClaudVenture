---
date: 2026-12-08T12:27:24-03:00
author: Claude
topic: "Medium Dummy player character controller"
tags: [plan, implementation, player, fsm, input-system, cinemachine]
status: implemented (manual verification pending)
last_updated: 2026-12-08
last_updated_by: Claude
---

# Medium Dummy Player Controller Implementation Plan

## Overview

Build a playable third-person character from `Mannequin_Medium`: CharacterController, an FSM ported from the Ants project (Idle, Walk, Run, Jump, Fall), New Input System, a Cinemachine orbital camera, a reusable `PF_MediumDummy_Player` prefab, and an instance placed in `CityScene` at the origin.

## Current State Analysis

- Unity 6000.3.25f1, **Built-in render pipeline**, Cinemachine 3.1.8 installed, **Input System not installed** (1.20.2 available in the registry).
- No scripts and no `.inputactions` exist under `Assets/_Project/`. Folders present: `Art/`, `Scenes/`.
- `Assets/_Project/Art/Characters/KayKit_Character_Animations_1.1/` has `Mannequin_Medium.fbx`, `mannequin_texture.png` (palette atlas) and only `Rig_Medium_MovementBasic.fbx`. The Idle clip lived in `Rig_Medium_General.fbx`, which was removed earlier; the original is still in `C:\Users\arthu\Downloads\KayKit_Character_Animations_1.1\Animations\fbx\Rig_Medium\`.
- Clips in MovementBasic: `Walking_A/B/C`, `Running_A/B`, `Jump_Start`, `Jump_Idle`, `Jump_Land`, `Jump_Full_Short/Long`, `T-Pose`. There is no dedicated Fall clip; `Jump_Idle` (loop) is used for Fall.
- Mannequin and animation FBX are Generic, with **no Avatar**, and share the bone path `Rig_Medium/root`, so clips bind by path. Renderer bounds are about 1.98 x 2.33 x 1.01 in T-Pose; the real standing height must be measured before sizing the capsule.
- `CityScene` currently holds only `Main Camera`, `Directional Light` and a `Plane` at (0,0,0), scale 1, with a MeshCollider. The skybox is applied. The KayKit city blocks are no longer in the scene.
- Ants FSM (`E:\Webcore\ants-go-marching\Ants-Go-Marching-Unity-Project\Assets\_Project\Core\StateMachine\`): `IState`, `BaseState<TContext>`, `StateCore` (see `Documentation/WIP/ants-fsm/research/ants-fsm-research.md` in that project).
- Project code standards (`.claude/rules/code-standards.md`): `#region` blocks, no ternary, no XML docs, no `throw`/`try-catch` in gameplay code, no `?.` on Unity objects, `Debug.LogError` + return for missing references, hashed animator IDs, no runtime searches by name/type.

## Desired End State

- `PF_MediumDummy_Player` prefab with all components wired; an instance in `CityScene` at (0,0,0) standing on the Plane.
- WASD moves relative to the camera, diagonals normalized, Left Shift runs, Space jumps once per ground contact, gravity and ground detection work, the mouse orbits the camera.
- States Idle, Walk, Run, Jump, Fall, each with its own animation, all transitions inside the FSM.
- No compile errors, no missing references, no runtime errors in Play Mode.

### Key Discoveries
- `StateCore.SwitchState` runs Exit, assigns, lazy `InitializeState`, Enter (Ants `StateCore.cs:66-89`). `TickUpdate` = `UpdateState` then `CheckSwitchStates` (`:95-104`).
- Ants relies on `Core.PreviousState` as a return state in Stun/Knockback, which caused a ping-pong loop. **This plan never uses `PreviousState`**; every transition names its target explicitly.
- Ants states are plain classes built by the host; the host calls `TickUpdate` from `Update`. Same pattern here.
- `FixedUpdateState` is never driven in Ants; here it stays unused and is not called.

## What We're NOT Doing

- No Zenject, UniTask or other new frameworks.
- No landing, crouch, dodge, combat or other states beyond the five required.
- No root motion, no IK, no footstep audio.
- No custom camera follow code; Cinemachine handles it.
- Not rebuilding the KayKit city or adding city colliders in this plan.
- No Architecture doc yet (written after the feature ships, per `documentation.md`).
- No gamepad bindings (keyboard and mouse only, as specified).

## Implementation Approach

Port the three core FSM files into `Assets/_Project/Core/StateMachine/`, adapting them to the project standards. Build the player as a thin MonoBehaviour host (`PlayerController`) that owns a `StateCore`, a shared POCO context and five state objects. Input reading, movement math and animation driving are separate small classes. The Animator Controller has no transitions of its own: the FSM calls `CrossFadeInFixedTime` by hashed state name, so the FSM stays the single source of truth.

### Folder layout
```
Assets/_Project/
  Core/StateMachine/            IState.cs, BaseState.cs, StateCore.cs
  Data/Settings/                PlayerInputActions.inputactions
  Art/Characters/Materials/     M_Mannequin.mat
  Modules/Player/
    Scripts/                    PlayerController.cs, PlayerInputReader.cs, PlayerMotor.cs, PlayerStateContext.cs
    Scripts/States/             PlayerIdleState.cs, PlayerWalkState.cs, PlayerRunState.cs, PlayerJumpState.cs, PlayerFallState.cs
    Animations/                 AC_MediumDummy.controller
    Prefabs/                    PF_MediumDummy_Player.prefab
```
Namespaces: `ClaudeVenture.Core.StateMachine` and `ClaudeVenture.Player` (no existing code to match; keep one root namespace).

## Phase 1: Dependencies and assets

### Overview
Install the Input System, restore the Idle clip, create the material and the Input Actions asset.

### Changes Required

#### 1. Input System package
Use MCP `package_add` with `com.unity.inputsystem` (1.20.2, latest compatible); do not edit `manifest.json` by hand. Then set Active Input Handling to **Input System Package (New)** (`activeInputHandler: 1` in `ProjectSettings/ProjectSettings.asset`, via `settings_player_set` if it supports it, otherwise through a `SerializedObject` on the ProjectSettings asset from `script_eval`). The Editor restarts; wait for `editor_status` to return `ready`.

#### 2. Idle clip
Copy `Rig_Medium_General.fbx` from `C:\Users\arthu\Downloads\KayKit_Character_Animations_1.1\Animations\fbx\Rig_Medium\` to `Assets/_Project/Art/Characters/KayKit_Character_Animations_1.1/Animations/fbx/Rig_Medium/`, refresh, then list its clips to pick the Idle clip name (expected `Idle_A`; confirm). Set loop on for Idle, Walking_A, Running_A and Jump_Idle in the importer clip settings (`loopTime`), and leave `Jump_Start` non-looping.

#### 3. Material
`Assets/_Project/Art/Characters/Materials/M_Mannequin.mat`: shader `Standard`, `_MainTex` = `mannequin_texture.png`, smoothness lowered (about 0.2) so the atlas reads cleanly. Assign it to the five body-part renderers of the model in the prefab (Phase 3). The FBX is not modified.

#### 4. Input Actions
`Assets/_Project/Data/Settings/PlayerInputActions.inputactions`, map `Player`:

| Action | Type | Binding |
|---|---|---|
| Move | Value / Vector2 | 2D composite W/S/A/D (up=W, down=S, left=A, right=D) |
| Run | Button | Left Shift |
| Jump | Button | Space |
| Look | Value / Vector2 | Mouse delta |

Create it by writing the JSON through `asset_write_text` (or `script_eval`), then import and verify it loads as `InputActionAsset`.

### Success Criteria

#### Automated Verification
- [ ] `package_list` shows `com.unity.inputsystem` installed; `console_get` shows no errors after restart.
- [ ] `asset_find` returns `Rig_Medium_General.fbx`, `M_Mannequin.mat` and `PlayerInputActions.inputactions`.
- [ ] A `script_eval` loads the actions asset and reports four actions with the expected bindings.

#### Manual Verification
- [ ] Material preview shows the palette atlas correctly (not pink, not flat white).

**Implementation Note**: after this phase and its automated checks pass, pause for confirmation before continuing.

---

## Phase 2: FSM core and player scripts

### Overview
Port the FSM core and implement the player host, input reader, motor, context and five states.

### Changes Required

#### 1. FSM core port
**Files**: `Core/StateMachine/IState.cs`, `BaseState.cs`, `StateCore.cs`
**Changes**: copy the Ants API unchanged (same six methods, `Begin`, `SwitchState`, `TickUpdate`, `TickFixedUpdate`, `CurrentState`, `PreviousState`), then adapt to the standards: namespace `ClaudeVenture.Core.StateMachine`, remove all XML `<summary>`/`<typeparam>`/`<seealso>` comments, replace `throw new ArgumentNullException` with `Debug.LogError(...)` and `return`.

```csharp
public void SwitchState(IState newState)
{
    if (newState == null)
    {
        Debug.LogError("StateCore.SwitchState called with a null state.");
        return;
    }
    // PreviousState / Exit / assign / lazy InitializeState / Enter, same order as Ants
}
```

#### 2. Input reader
**File**: `Modules/Player/Scripts/PlayerInputReader.cs` (MonoBehaviour)
- `[SerializeField] InputActionAsset _actions`; caches `Move`, `Run`, `Jump` actions in `Awake` by constant names.
- Properties: `Vector2 Move`, `bool IsRunHeld`, `bool ConsumeJump()` (returns true once per press, using `WasPressedThisFrame`).
- `OnEnable` enables the map and locks the cursor; `OnDisable` disables and unlocks. Esc unlocks the cursor (checked in `Update` via the Keyboard device). Input collection only; no movement.

#### 3. Context
**File**: `Modules/Player/Scripts/PlayerStateContext.cs` (sealed POCO)
- References: `CharacterController`, `Animator`, `PlayerInputReader`, `PlayerMotor`, camera `Transform`, the five states (`IdleState`, `WalkState`, `RunState`, `JumpState`, `FallState`), and `Transform` of the model for facing.
- Tunables copied from the controller: `WalkSpeed`, `RunSpeed`, `JumpHeight`, `Gravity`, `RotationSpeed`, `AirControl`.

#### 4. Motor
**File**: `Modules/Player/Scripts/PlayerMotor.cs` (POCO)
- `Move(float speed)`: reads `Input.Move`, builds a camera-relative direction (`camera forward/right` flattened on Y, normalized; the input vector is clamped to length 1 so diagonals are not faster), rotates the model toward it with `RotateTowards`/`Slerp`, adds vertical velocity, calls `controller.Move` **once per tick**.
- Gravity: `VerticalVelocity += Gravity * dt`; when grounded and falling, `VerticalVelocity = -2f` (small stick force that prevents floating and sliding down slopes).
- `StartJump()`: `VerticalVelocity = sqrt(JumpHeight * -2 * Gravity)`.
- `IsGrounded` => `controller.isGrounded` (updated by the previous `Move`).
- `HasMoveInput` => input magnitude above a small dead zone.

#### 5. States
**Files**: `Modules/Player/Scripts/States/Player*State.cs` (all `sealed`, `BaseState<PlayerStateContext>`, constructor `(PlayerStateContext, StateCore)`)

| State | Enter | UpdateState | Transitions in `CheckSwitchStates` |
|---|---|---|---|
| Idle | CrossFade `Idle` | `Motor.Move(0)` | not grounded → Fall; jump pressed → Jump; move input → Run if Shift held else Walk |
| Walk | CrossFade `Walk` | `Motor.Move(WalkSpeed)` | not grounded → Fall; jump → Jump; no input → Idle; Shift held → Run |
| Run | CrossFade `Run` | `Motor.Move(RunSpeed)` | not grounded → Fall; jump → Jump; no input → Idle; Shift released → Walk |
| Jump | CrossFade `Jump`, `Motor.StartJump()`, remember takeoff speed | `Motor.Move(takeoff speed * AirControl)` | `VerticalVelocity <= 0` → Fall |
| Fall | CrossFade `Fall` | `Motor.Move(takeoff speed * AirControl)` | grounded → Idle if no input, else Run if Shift held, else Walk |

- The jump press is consumed only in Idle/Walk/Run while grounded, so there is no repeated jump while airborne.
- Walk-off-a-ledge enters Fall with the speed the player had (Walk or Run speed) so air movement is continuous.
- States reference each other only through the context fields, never through `Core.PreviousState`.
- The animator hashes (`Animator.StringToHash`) are constants on a small static class or on `PlayerStateContext`.

#### 6. Controller host
**File**: `Modules/Player/Scripts/PlayerController.cs` (MonoBehaviour, `[RequireComponent(typeof(CharacterController))]`)
- Serialized fields: `Animator`, `PlayerInputReader`, camera `Transform` (assigned on the scene instance), model `Transform`, tunables with `[Min]`/`[Range]`/`[Tooltip]`.
- `Awake`: validates required references (`Debug.LogError` and return if missing), builds `StateCore`, motor, context and states, then `Begin(IdleState)`.
- `Update`: `_stateCore.TickUpdate()`.

### Success Criteria

#### Automated Verification
- [ ] `console_get` reports no compile errors or warnings after `script_recompile`.
- [ ] `editor_status` is `ready` and not compiling.

#### Manual Verification
- [ ] Code review against `code-standards.md` (regions, no ternary, no XML docs, no `throw`).

**Implementation Note**: pause for confirmation before the next phase.

---

## Phase 3: Animator and prefab

### Overview
Create the animator driven by the FSM and assemble the prefab.

### Changes Required

#### 1. Animator Controller
**File**: `Modules/Player/Animations/AC_MediumDummy.controller`
- States named exactly `Idle`, `Walk`, `Run`, `Jump`, `Fall`, with default state `Idle`, **no transitions and no parameters**.
- Clips: Idle = the General Idle clip, Walk = `Walking_A`, Run = `Running_A`, Jump = `Jump_Start`, Fall = `Jump_Idle` (loop).
- Build with the `animation_animator_*` MCP tools (`create_controller`, `add_state`).

#### 2. Prefab
**File**: `Modules/Player/Prefabs/PF_MediumDummy_Player.prefab`
- Root `PF_MediumDummy_Player` at (0,0,0): `CharacterController`, `PlayerController`, `PlayerInputReader`.
- Child `Model`: an instance of `Mannequin_Medium.fbx` (hierarchy and scale untouched), `Animator` with `AC_MediumDummy`, `applyRootMotion` off, M_Mannequin assigned to the five body renderers, `Update When Offscreen` on the skinned mesh renderers (T-Pose bounds can be off).
- Child `CameraTarget` at head height (about 1.6 m above the root; confirm from the measured height).
- CharacterController: `height`, `radius` and `center` from the measured standing body (expected height about 1.8-2.0 m, radius about 0.3-0.4, center at height/2), `slopeLimit` 45, `stepOffset` 0.3, `skinWidth` 0.08, `minMoveDistance` 0.
- Assign the `PlayerInputActions` asset to the reader and the Animator/Model references to the controller. The camera reference stays empty in the prefab (scene-specific).

### Success Criteria

#### Automated Verification
- [ ] `script_eval` loads the prefab, finds all components, and reports no null serialized references except the camera `Transform`.
- [ ] `console_get` shows no errors.

#### Manual Verification
- [ ] Prefab opens in the Prefab editor and the model renders with the palette texture.

**Implementation Note**: pause for confirmation before the next phase.

---

## Phase 4: Scene integration

### Overview
Put the player and the Cinemachine rig in `CityScene`.

### Changes Required

#### 1. Player instance
Instantiate `PF_MediumDummy_Player` into `CityScene` as a **prefab instance** (not a runtime spawn) at (0,0,0). If the capsule bottom does not touch the Plane (feet floating or buried), adjust only the instance's Y. Assign the Main Camera `Transform` to the instance's camera field (scene override).

#### 2. Cinemachine rig
- Add `CinemachineBrain` to `Main Camera` (Cinemachine 3.x: add the component, default blend settings).
- New GameObject `CM_PlayerCamera` with `CinemachineCamera`, `Tracking Target` = the player's `CameraTarget`, plus `CinemachineOrbitalFollow` (Third Person mode, radius about 4, a vertical axis range suitable for third person, damping enabled), `CinemachineRotationComposer` (target offset slightly above center) and `CinemachineInputAxisController` mapping the horizontal/vertical axes to the `Look` action (from `PlayerInputActions`, via an `InputActionReference` or the controller's built-in Input System mapping).
- Optionally add `CinemachineDeoccluder` only if the camera clips the Plane edge; not required.

#### 3. Save
`scene_save`; confirm no missing references.

### Success Criteria

#### Automated Verification
- [ ] `scene_get_hierarchy` shows the player instance at (0,0,0), `CM_PlayerCamera`, and the Brain on Main Camera.
- [ ] A `script_eval` confirms the instance is a prefab instance (`PrefabUtility.IsPartOfPrefabInstance`) and its camera reference is not null.
- [ ] `console_get` has no errors.

#### Manual Verification
- [ ] The camera frames the character from behind and above at game start.

**Implementation Note**: pause for confirmation before validation.

---

## Phase 5: Validation

### Overview
Prove the feature works in Play Mode and report.

### Steps
1. `editor_playmode_start`; `runtime_simulate_key` for W, A, S, D (and combinations), Left Shift, Space; read the player's position, `CharacterController.isGrounded`, `StateCore.CurrentState` type name and the Animator's current state through `script_eval` (editor-side reflection on the instance's controller is acceptable for validation only).
2. Check: Idle on start; W → Walk; W + Shift → Run; Space on ground → Jump → Fall → landing back to Idle/Walk/Run; Space while airborne does nothing; diagonal speed equals straight speed (compare displacement per second); no sliding after release; stays on the Plane.
3. `capture_game_view` for camera framing and texture check; `console_get` for runtime errors; `editor_playmode_stop`.
4. Write the final report (files, architecture, FSM adaptation, components, input and camera config, validation, limitations).

### Success Criteria

#### Automated Verification
- [ ] No console errors or warnings during the Play Mode run.
- [ ] The state sequence observed matches the checks above.
- [ ] Diagonal speed within 2% of straight speed.

#### Manual Verification
- [ ] The user plays it: movement feels right, camera is smooth without jitter, mouse orbit works, Esc releases the cursor.

---

## Risks and mitigations

- **Generic clips without Avatar may not bind** if bone paths differ. Both FBX share `Rig_Medium/root`; verify in Phase 3 by playing the controller on the model. Fallback: set the mannequin FBX Animation Type to Generic with "Create From This Model" and use the same avatar on the clip FBX (Copy From Other Avatar).
- **`isGrounded` flicker on the Plane edge.** Mitigated by the -2 stick force and skin width; validated in Phase 5.
- **Input System restart.** The Editor restarts after the handler change; Phase 1 waits for `ready` before continuing.
- **Camera jitter.** Cinemachine Brain runs in LateUpdate by default and the player moves in `Update`; if jitter appears, set the Brain update method to Smart Update (default) and confirm the CharacterController is the only mover.
- **MCP simulated keys may not reach the Input System.** If `runtime_simulate_key` does not drive the new Input System, fall back to a temporary editor script that injects input with `InputSystem.QueueStateEvent` on a test keyboard device, removed after validation.

## Research

- Original reference: user spec (pasted requirements) and clarify-requirements answers in this thread.
- Related research: `E:\Webcore\ants-go-marching\Ants-Go-Marching-Unity-Project\Documentation\WIP\ants-fsm\research\ants-fsm-research.md`
- Similar implementation: Ants `Core/StateMachine/StateCore.cs:66-89` (SwitchState order), `Modules/Ants/Scripts/Ant.cs:975-1000` (host builds core, context, states), `Ant.cs:423` (`TickUpdate` from `Update`).
