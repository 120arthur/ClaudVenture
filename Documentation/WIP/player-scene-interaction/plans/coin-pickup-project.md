---
date: 2026-12-09T00:40:00-03:00
author: Claude
topic: "Coin pickup: spinning coins the Player collects by walking into them"
tags: [plan, implementation, coin, player, trigger, cityscene, animation]
status: implemented
last_updated: 2026-12-09
last_updated_by: Claude
---

# Coin Pickup Implementation Plan

## Overview

Add the first gameplay interaction to the project: ~8 coins placed in `CityScene` that spin continuously and disappear when the Player touches them. Scope is collection and rotation only.

## Current State Analysis

- The Player interacts with the scene only through `CharacterController.Move`; no script reacts to collisions or triggers (`player-scene-interaction-research.md`).
- `Assets/_Project/Art/Coin/Coin.prefab` is visual only: Transform (rotation `(0,0,90)`, scale `(0.641, 0.061, 0.641)`, position `(3.476, 0.88, 10.81)`), MeshFilter (built-in cylinder), MeshRenderer. No collider, no script, and it is not placed in any scene.
- `PF_MediumDummy_Player.prefab` root has tag `Untagged` (line 16) and a `CharacterController` (height 2.2, radius 0.4, center y 1.1).
- `CityScene` is open-plan: wide streets, 64 non-trigger colliders, no Rigidbody. Ground tops are y=0 (building/base slabs) and y~-0.135 (road tiles).
- The `Player` tag is a Unity built-in tag, so it does not need to be created.

## Desired End State

- `Coin.prefab` has a trigger `SphereCollider`, an `Animator` playing a looping spin, and a `CoinPickup` script.
- `PF_MediumDummy_Player.prefab` root is tagged `Player`.
- `CityScene` contains 8 Coin instances at accessible, collision-free spots.
- In Play Mode, walking into a coin destroys it; the other coins keep spinning.

### Key Discoveries:
- A `CharacterController` fires `OnTriggerEnter` on a trigger collider without needing a Rigidbody on the Player, so the only Player-side requirement is the tag.
- Root rotation is `Rz(90)`. Unity applies Euler as `Ry * Rx * Rz`, so animating Euler `(0, 0..360, 90)` on the root spins the upright coin around the world vertical axis with no hierarchy change.
- `SphereCollider` on a non-uniformly scaled root uses the largest scale axis (0.641). Radius 0.8 gives ~0.51 m in world space, comfortably reachable by the Player capsule (radius 0.4).
- Code standards: regions, no ternary, no magic strings (constant for the tag), no XML docs, no null check on values that cannot be null (`.claude/rules/code-standards.md`).
- Folder rules: feature scripts and animations live in `Modules/<Feature>/`. The prefab stays at `Art/Coin/` because that is the path requested.

## What We're NOT Doing

- No score, counter, inventory, UI, sound, particles or pickup effects.
- No object pooling, no events or interfaces, no `Core/` manager.
- No layers, no changes to `DynamicsManager` or `TagManager`.
- No moving the Coin prefab, no changes to the Player scripts.
- No respawn: a collected coin is destroyed.

## Implementation Approach

One small MonoBehaviour does the whole interaction. The spin is data (an `AnimationClip` in an `AnimatorController`), consistent with how the Player uses an Animator. Prefab edits are made through the Unity MCP tools so GUIDs and references stay valid; the scene is edited only by instantiating the Coin prefab.

## Phase 1: Script and animation assets

### Overview
Create the new `Modules/Coin/` assets. Nothing is wired yet.

### Changes Required:

#### 1. Pickup script
**File**: `Assets/_Project/Modules/Coin/Scripts/CoinPickup.cs`

```csharp
using UnityEngine;

namespace ClaudeVenture.Coin
{
    [RequireComponent(typeof(Collider))]
    public class CoinPickup : MonoBehaviour
    {
        #region Constants

        private const string PLAYER_TAG = "Player";

        #endregion

        #region Lifecycle

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(PLAYER_TAG))
            {
                Destroy(gameObject);
            }
        }

        #endregion
    }
}
```

#### 2. Spin clip
**File**: `Assets/_Project/Modules/Coin/Animations/AC_Coin_Spin.anim` (via `animation_clip_create`, loop = true, 60 fps)
**Curves** (type `Transform`, path empty = root), via `animation_clip_set_curve`:
- `localEulerAnglesRaw.x`: keys `(0s, 0)`, `(2s, 0)`
- `localEulerAnglesRaw.y`: keys `(0s, 0, tangents 180)`, `(2s, 360, tangents 180)`. Equal in/out tangents of 180 deg/s make it linear (omitted tangents default to flat and would ease in/out).
- `localEulerAnglesRaw.z`: keys `(0s, 90)`, `(2s, 90)` (keeps the coin upright)

#### 3. Animator controller
**File**: `Assets/_Project/Modules/Coin/Animations/AC_Coin.controller` (via `animation_animator_create_controller`), with one state `Spin` (motion `AC_Coin_Spin`, default state) via `animation_animator_add_state`.

### Success Criteria:

#### Automated Verification:
- [x] `script_recompile` then `script_recompile_status` reports completed, and `console_get` (level error) shows no compile errors
- [x] The three asset files exist (`asset_find`) and `AC_Coin_Spin.anim` has loop time enabled (`animation_clip_get`)

#### Manual Verification:
- [ ] None needed yet; this phase has no visible effect.

**Implementation Note**: After this phase and its automated checks pass, pause for confirmation before continuing.

---

## Phase 2: Prefabs

### Overview
Make the Coin a trigger that spins and can be collected, and tag the Player.

### Changes Required:

#### 1. Coin prefab
**File**: `Assets/_Project/Art/Coin/Coin.prefab`
**Changes**: open the prefab contents (isolated stage) and set:
- Add `SphereCollider`: `isTrigger = true`, `radius = 0.8`, center `(0,0,0)`
- Add `Animator` with controller `AC_Coin`, root motion off
- Add `CoinPickup`
- Leave Transform, mesh and material untouched

Prefab YAML cannot reference the new script GUID without Unity, so these are added with `component_add` / `component_set_properties` (or `script_eval` using `PrefabUtility.LoadPrefabContents` / `SaveAsPrefabAsset` if the prefab stage is not reachable from the MCP tools).

#### 2. Player prefab tag
**File**: `Assets/_Project/Modules/Player/Prefabs/PF_MediumDummy_Player.prefab:16`
**Changes**: `m_TagString: Untagged` -> `m_TagString: Player` on the root GameObject only. `CityScene` does not override the tag on its instance, so it inherits.

### Success Criteria:

#### Automated Verification:
- [x] `component_get_properties` on the saved Coin prefab shows `SphereCollider.isTrigger = true`, an `Animator` with `AC_Coin`, and `CoinPickup`
- [x] `gameobject_find` with tag `Player` in `CityScene` returns the Player instance
- [x] `console_get` (level error) is clean

#### Manual Verification:
- [ ] Coin prefab in the prefab stage shows a sphere trigger gizmo around the disc

**Implementation Note**: Pause for confirmation before placing coins.

---

## Phase 3: Place coins in CityScene

### Overview
Instantiate 8 coins at the corners and edges of the walkable area, with the Player's spawn at `(0, 0, 9.2)` as reference.

### Changes Required:

#### 1. Coin instances
**File**: `Assets/_Project/Scenes/CityScene.unity`
**Changes**: `prefab_instantiate` `Assets/_Project/Art/Coin/Coin.prefab` 8 times, named `Coin_01`..`Coin_08`, rotation `(0,0,90)` (the animator overrides it at runtime), scale unchanged.

Candidate positions (x, z), chosen from a 2 m grid scan of free ground in a 3x3 neighborhood:

| Coin | x | z | Area |
|------|----|----|------|
| 01 | -24 | 5 | south-west corner |
| 02 | 32 | 5 | south-east corner |
| 03 | -22 | 13 | west side |
| 04 | 4 | 25 | center |
| 05 | -22 | 33 | west-north |
| 06 | 32 | 31 | east-north |
| 07 | -22 | 43 | north-west corner |
| 08 | 20 | 43 | north edge |

Height: `y = ground top + 0.88`, where ground top comes from a downward `Physics.Raycast` at each (x, z) (0 on slabs, ~-0.135 on road tiles). The 0.88 matches the prefab's original height and sits inside the Player capsule (0 to 2.2).

Each position is validated before saving with `script_eval`: `Physics.CheckCapsule` (radius 0.4, from ground+0.45 to ground+1.75) must be false, and `Physics.Raycast` down must hit ground. A position that fails is shifted 2 m toward the street center and re-checked. Save with `scene_save`.

### Success Criteria:

#### Automated Verification:
- [x] `gameobject_find` by component `CoinPickup` returns 8 objects
- [x] The capsule/raycast validation passes for all 8
- [x] `console_get` (level error) is clean after `scene_save`

#### Manual Verification:
- [ ] `capture_scene_view` shows the coins standing on streets, none inside a building, car or prop

**Implementation Note**: Pause for confirmation before the Play Mode test.

---

## Phase 4: Play Mode verification

### Overview
Prove the pickup works at runtime.

### Changes Required:
No file changes. Steps:
1. `editor_playmode_start` and watch `console_get` for errors (in particular the Player's camera-wiring `LogError`).
2. Walk the Player into a coin with `runtime_simulate_key` (Move action), or, if the Input System does not take simulated keys, teleport the Player next to a coin with `script_eval` and let the controller walk into it.
3. Confirm with `gameobject_find` that the touched coin is gone and 7 remain.
4. `editor_playmode_stop`, and confirm the scene is not left dirty by the test (`scene_list_open` isDirty false, or revert).

### Success Criteria:

#### Automated Verification:
- [x] After touching one coin, `CoinPickup` count in the scene goes from 8 to 7
- [x] The Player object is not destroyed and no console errors appear

#### Manual Verification:
- [ ] Coins visibly spin continuously and smoothly, without easing or stutter at the loop point
- [ ] Walking into a coin collects it with no noticeable need to be dead-center
- [ ] Jumping through a coin also collects it

---

## Research

- Original reference: `Documentation/WIP/player-scene-interaction/research/player-scene-interaction-research.md`
- Related research: same file (Coin section and Architecture Insights)
- Similar implementation: none; this is the first trigger-based interaction (Player structure in `Documentation/Architecture/player-controller.md`)
