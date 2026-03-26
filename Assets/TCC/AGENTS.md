# Assets/TCC AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Main authored content root.
- Split cleanly into `Contents/` and `Scenes/`.

## START HERE
| Need | Location |
|---|---|
| Shared assets, scripts, UI, shaders | `Contents/` |
| Runnable sample scenes | `Scenes/` |
| Character sample bundles | `Contents/Characters/*/Sample` |

## LOCAL RULES
- Treat `Contents/` as shared resources and `Scenes/` as scenario-specific implementations.
- Large samples commonly split into local `Scenes/`, `UI/`, `Logic/`, `Animations/`, `Subgraph/`, `SaveData/`, `Art/`, and `Materials/` folders.
- Scene data folders usually mirror the scene name with a `Data_UC-*` pattern.
- Prefer local sample data over guessing from README prose when tracing a specific example.

## ANTI-PATTERNS
- Do not let generated Unity trees drive structure decisions from inside this subtree.
- Do not document scene-only rules in `Contents/`, or shared content rules in `Scenes/`.

## DOES NOT COVER
- `Assets/Unity.VisualScripting.Generated`
- `Assets/AddressableAssetsData`
- package internals under `Packages/`
