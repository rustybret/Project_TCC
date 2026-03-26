# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Project_TCC** is a Unity 2023.2.0f1 workspace for **Tiny Character Controller (TCC)** — a modular, component-based character control framework. The upstream repository has no active maintenance; fork-based development is the expected path. License: Unity Companion License v.1.3.

## Building and Testing

All builds and tests run from the **Unity Editor** — there are no CLI scripts, Makefile, or CI workflows checked into this repo.

- **Build**: Use Unity Editor menu `File > Build Settings`
- **Run tests**: `Window > General > Test Runner` (Unity Test Framework / NUnit)
  - Test suites live under `Packages/com.utj.*/Tests/`
- **Play testing**: Enter Play Mode directly in the Editor (configured with both Domain Reload and Scene Reload disabled for faster iteration)

## Architecture: The 4-Component System

The core abstraction is a **Brain + Control + Check + Effect** composition, all coordinated through a central manager.

```
Input → Control Components (34 variants)
              ↓ (priority-ranked aggregation via MoveManager / TurnManager)
         Effect Components (Gravity, Platform, ExtraForce, AdditionalVelocity)
              ↓ (aggregated via EffectManager)
         Check Components (16 variants — cache environment state for others)
              ↓
         Brain (authoritative position/rotation write)
              ↓
         Transform / CharacterController / Rigidbody / NavMeshAgent
```

**Brain** (`Packages/com.utj.charactercontroller/Runtime/Components/Brain/`): Four variants — `CharacterBrain` (CharacterController, action games), `RigidbodyBrain` (physics), `NavmeshBrain` (NavMesh agent), `TransformBrain` (direct). Each aggregates velocity from Controls/Effects and applies it.

**Control** (`Runtime/Components/Control/`): Converts player input into movement vectors and rotation. Each implements `IPriority` — higher priority overrides lower. This enables behavior switching (e.g., combat mode vs. normal move) without removing components.

**Check** (`Runtime/Components/Check/`): Senses the environment (ground, walls, targets, sight lines) and **caches results**. Controls and Effects consume these cached results rather than doing their own queries.

**Effect** (`Runtime/Components/Effect/`): Applies passive forces (gravity, platform movement, extra forces) to the character's velocity each frame.

**Core managers** (`Runtime/Components/Core/`): `MoveManager`, `TurnManager`, `EffectManager`, `WarpManager`, `CameraManager` — internal aggregators that collect from all components each frame.

## Package Map

| Package | Purpose |
|---|---|
| `com.utj.charactercontroller` | Core TCC runtime: brain, control, check, effect, IK, UI managers, batch processing |
| `com.utj.sceneloader` | Addressables-backed scene load/unload workflow |
| `com.utj.savedata` | JSON persistence via `IDataContainer` components auto-discovered by `DataContainerManager` |
| `com.utj.scenarioimporter` | Parses scenario text files into `DialogueScript`/`DialogueEntry` assets |
| `com.utj.gameobjectfolder` | Hierarchy folder helper — **unwraps at build/play time** (children promoted, folder removed) |
| `UnityChan.SpringBone` | Third-party secondary motion (hair/cloth); has its own independent conventions |

## Key Interfaces

Defined in `Runtime/Components/Interfaces/`:

- `IMove` / `ITurn` — velocity and rotation providers (implemented by Control components)
- `IEffect` — passive force applier
- `IBrain` — authoritative position/rotation write
- `IPriority` — control priority ordering
- `IWarp` — teleportation (handled separately from normal movement via `WarpManager`)
- `IDataContainer` — save/load contract for `com.utj.savedata`
- `IGameObjectPool` / `IPooledObject` — pooling contract (bullets, particles)

## Important Conventions

- Unity version is pinned in `ProjectSettings/ProjectVersion.txt` (2023.2.0f1).
- `ProjectSettings/EditorSettings.asset` uses **text serialization** (YAML, human-readable).
- Rendering pipeline: **URP 16.0.4**. Input: **Unity Input System 1.7.0**. Scenes: **Addressables 1.21.19**.
- Assembly definitions (`.asmdef`) enforce package boundaries — respect them.
- Sample scenes are in `Assets/TCC/Scenes/` grouped as `01_Move` through `09_Additional Samples` (UC-01-xx through UC-09-xx naming).
- Documentation is bilingual; runtime component docs are in `Documentations/Components/Runtime/` with `_en.md` / `_ja.md` pairs.

## Anti-Patterns

- **Do not mix warp logic with normal velocity** — warp is handled exclusively through `WarpManager`.
- **Do not assume `GameObjectFolder` objects persist** — they are removed and their children re-parented at build/play time.
- **Do not bypass `SceneLoader`** with manual `SceneManager.LoadScene` calls; the managed API owns scene lifecycle.
- **Do not use empty save file names** — `com.utj.savedata` will reject them.
- **Do not apply TCC conventions to `UnityChan.SpringBone`** — it is a separate package with its own patterns.
- **Clamp math inputs before trig operations** — SpringBone and related paths depend on this to avoid NaN.
- **Do not hand-edit scenario importer output assets** — fix the source text files and re-import.
