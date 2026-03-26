# com.utj.gameobjectfolder AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Folder-style hierarchy helper package.
- Small package, but behavior differs enough at build/play time to justify local guidance.

## STRUCTURE
| Area | Notes |
|---|---|
| `Runtime/` | folder marker/runtime-facing behavior |
| `Editor/` | editor tooling and build/play processing |
| package root | package manifest plus sample scene |

## LOCAL RULES
- Treat folder objects as editor-organization helpers, not stable runtime hierarchy nodes.
- Build/play processing re-parents children and removes folder wrapper objects.
- Check both runtime and editor code when behavior looks surprising; build-time processing is part of the package contract.

## ANTI-PATTERNS
- Do not assume folder objects survive unchanged into build or play mode.
- Do not debug this package from scene hierarchy assumptions alone; verify the build/play processing path.

## DOES NOT COVER
- scene taxonomy under `Assets/TCC/Scenes`
- save/load, scenario import, or scene-loader package behavior
