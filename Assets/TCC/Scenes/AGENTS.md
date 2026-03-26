# Assets/TCC/Scenes AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/Assets/TCC/AGENTS.md`

## COVERAGE
- Step-By-Step sample scene taxonomy.
- Runnable scene entry points plus their matching `Data_*` folders.

## SBS GROUPS
| Folder | Theme |
|---|---|
| `01_Move` | basic movement |
| `02_Camera` | camera behavior |
| `03_Action` | action mechanics |
| `04_Shooter` | shooting systems |
| `05_Mechanics` | gameplay systems |
| `06_UI` | UI examples |
| `07_Scene` | multi-scene / loader flows |
| `08_Cycle` | save/load and game cycle |
| `09_Additional Samples` | larger showcase samples |

## LOCAL RULES
- Scene files follow `UC-XX-YY_Title.unity`.
- Scene-specific assets usually live beside the scene in `Data_UC-XX-YY...` folders.
- Variant scenes use suffix letters like `01A` / `01B`.
- Large multi-scene samples may use nested numbering in file names such as `1.1`, `1.1.1`, `1.2.1`.
- For scene-loader samples, inspect both top-level `.unity` files and nested `Scenes/` subfolders.

## WHERE TO LOOK
| Goal | Location |
|---|---|
| SceneLoader examples | `07_Scene/` |
| Save/load cycle examples | `08_Cycle/` |
| largest integrated samples | `09_Additional Samples/` |

## DOES NOT COVER
- shared art/script resources under `../Contents`
- package runtime internals under `Packages/`
