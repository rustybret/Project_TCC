# com.utj.sceneloader AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Scene load/unload package built around Addressables.

## STRUCTURE
| Area | Notes |
|---|---|
| `Runtime/` | public scene loader components and core managers |
| `Runtime/Core/` | lower-level load/ownership/progress handling |
| `Editor/` | editor integration and scene-loader tooling |
| `Tests/` | scene-based package tests |
| `Samples/` | example scenes and sample scripts |
| `UXML/` | editor UI assets |

## CORE FILES
- `Runtime/SceneLoader.cs`
- `Runtime/SceneLoaderManager.cs`
- `Runtime/Core/SceneLoadManager.cs`

## LOCAL RULES
- Addressables setup is a prerequisite for many scene-loader workflows.
- Search both `Runtime/` and `Editor/` when tracing behavior; tooling is part of the package boundary.
- Sample scenes demonstrate intended usage but are not the authoritative runtime implementation.

## ANTI-PATTERNS
- Do not proceed with scene-loader/editor flows without valid scene assets and Addressables initialization.
- Do not bypass package management state with ad hoc manual loading assumptions.

## DOES NOT COVER
- generic sample scene taxonomy under `Assets/TCC/Scenes`
- unrelated save/load behavior outside this package
