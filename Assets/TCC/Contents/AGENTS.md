# Assets/TCC/Contents AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/Assets/TCC/AGENTS.md`

## COVERAGE
- Shared project assets and non-scene content used across samples.

## DIRECTORY MAP
| Folder | Role |
|---|---|
| `Characters/` | character assets, rigs, sample character bundles |
| `Environment/` | environment assets |
| `Logic/` | shared gameplay logic |
| `Profiles/` | profile/config groupings |
| `Props/` | reusable props |
| `Scripts/` | small shared authored scripts |
| `Settings/` | project/package-facing settings |
| `Shader/` | custom shader assets and samples |
| `Sounds/` | audio assets |
| `TextMesh Pro/` | TMP resources |
| `UI/` | shared UI assets |

## LOCAL RULES
- This subtree is mostly shared content, not the primary source of system ownership.
- Use it to resolve asset provenance for a sample, not to infer package architecture.
- Character sample folders under `Characters/*/Sample` can act as self-contained playable bundles.

## ANTI-PATTERNS
- Do not treat imported art volume as complexity signal.
- Do not infer runtime package boundaries from shared content folders.

## DOES NOT COVER
- SBS scene taxonomy under `../Scenes`
- generated assets outside `Assets/TCC`
