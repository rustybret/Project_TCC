# com.utj.charactercontroller AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Largest and most complex package in the repo.
- Core TCC runtime plus editor hooks, tests, resources, and extensions.

## STRUCTURE
| Area | Notes |
|---|---|
| `Runtime/Components/Brain` | brain implementations such as `CharacterBrain`, `RigidbodyBrain`, `NavmeshBrain`, `TransformBrain` |
| `Runtime/Components/Control` | movement and input-facing controls |
| `Runtime/Components/Check` | collision, ground, sight, range, and hit detection |
| `Runtime/Components/Effect` | gravity and extra movement effects |
| `Runtime/Components/IK` | IK rigs and brain support |
| `Runtime/Components/UI` | indicator and pin systems |
| `Runtime/BatchProcessor` | central batched update pipeline |
| `Runtime/Extensions` | Visual Scripting and Input System support |
| `Editor/` | custom editors, overlays, drawers, build/editor processing |
| `Tests/` | scene and integration-style tests |

## HOTSPOTS
- `Runtime/Components/Manager/IndicatorSystem.cs`
- `Runtime/Components/Check/SwingHitDetector.cs`
- `Runtime/BatchProcessor/GameControllerManager.cs`
- `Runtime/BatchProcessor/SystemBase.cs`
- `Editor/Process/EditorProcess.cs`

## LOCAL RULES
- Runtime, Editor, Tests, resources, and icons are intentionally separated.
- This package uses multiple asmdefs; respect assembly boundaries before moving code.
- Treat warp behavior as separate from normal movement / velocity flows.
- Burst/jobs-oriented paths and batch processor code are the densest runtime paths in this package.

## ANTI-PATTERNS
- Do not mix warp logic with ordinary move/update logic.
- Do not use interface-only pooled-object destruction checks when the component is authoritative.
- Do not flatten batch processor, component, and editor concerns into one layer.

## DOES NOT COVER
- package samples in other packages
- third-party SpringBone behavior
