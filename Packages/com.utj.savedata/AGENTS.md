# com.utj.savedata AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Save/load package centered on data containers plus save/load control surfaces.

## STRUCTURE
| Area | Notes |
|---|---|
| `Runtime/Core/` | save/load orchestration, file management, container manager |
| `Runtime/Components/` | container components used on scene objects |
| `Editor/` | drawers and save-data editor helpers |
| `Tests/` | package tests and scene fixtures |
| `Samples/` | example usage |

## CORE FILES
- `Runtime/Core/DataContainerManager.cs`
- `Runtime/Core/SaveDataControl.cs`

## LOCAL RULES
- Save file names must not be empty.
- Container conventions are part of the package contract; prefer existing container shapes over ad hoc persistence logic.
- Tests are integration-oriented and useful when changing save/load flow.

## ANTI-PATTERNS
- Do not allow empty save names.
- Do not bypass the package’s central save/load path with unrelated direct file I/O assumptions.

## DOES NOT COVER
- broader scene-cycle examples under `Assets/TCC/Scenes/08_Cycle`
- docs-only runtime references in `Documentations/Components/Runtime`
