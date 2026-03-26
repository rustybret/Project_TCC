# PROJECT KNOWLEDGE BASE

**Generated:** 2026-03-25
**Branch:** oldVersion
**Commit:** 02e3eca
**Unity:** 2023.2.0f1

## OVERVIEW
- Project_TCC is a Unity workspace for Tiny Character Controller packages plus sample scenes and docs.
- Upstream marks the repo effectively unmaintained; fork-based work is the expected path.

## STRUCTURE
```text
.
├── Assets/TCC/                # authored project content
│   ├── Contents/              # shared assets, scripts, settings, UI
│   └── Scenes/                # SBS sample scenes and per-scene data
├── Documentations/            # tutorials, install guides, component docs
├── Packages/                  # embedded Unity packages
│   ├── com.utj.charactercontroller/
│   ├── com.utj.sceneloader/
│   ├── com.utj.savedata/
│   ├── com.utj.scenarioimporter/
│   ├── com.utj.gameobjectfolder/
│   └── UnityChan.SpringBone/
└── ProjectSettings/           # Unity editor and player settings
```

## WHERE TO LOOK
| Task | Location | Notes |
|---|---|---|
| Sample scene behavior | `Assets/TCC/Scenes` | Numbered SBS groups, `UC-*` scenes, matching `Data_*` folders |
| Shared project assets | `Assets/TCC/Contents` | Characters, environment, UI, shaders, scripts |
| Package runtime logic | `Packages/com.utj.*` | Many packages split work across Runtime, Editor, Tests, and sometimes Samples |
| Character control core | `Packages/com.utj.charactercontroller` | Largest package; most runtime complexity |
| Scene loading | `Packages/com.utj.sceneloader` | Addressables-backed scene management |
| Save and load | `Packages/com.utj.savedata` | Data containers plus save/load facade |
| Scenario text import | `Packages/com.utj.scenarioimporter` | Smaller package; parser-heavy editor logic |
| Secondary motion package | `Packages/UnityChan.SpringBone` | Imported third-party-style package |
| Component docs | `Documentations/Components/Runtime` | Bilingual `_en.md` / `_ja.md` runtime docs |
| Install / tutorial docs | `Documentations/*.md` | `SystemInstallGuide`, `My_First_TCC`, `SceneLoader_Tutorial` |
| Project-wide Unity settings | `ProjectSettings` | Editor serialization, play mode settings, version pin |

## PACKAGE MAP
| Package | Purpose |
|---|---|
| `com.utj.charactercontroller` | Core TCC runtime: brain, control, check, effect, IK, UI, batch processing |
| `com.utj.sceneloader` | Scene load/unload workflow built around Addressables |
| `com.utj.savedata` | Game-object-oriented save/load containers and control surface |
| `com.utj.scenarioimporter` | Scenario text to dialogue/event import pipeline |
| `com.utj.gameobjectfolder` | Folder-like hierarchy helper that unwraps at build/play |
| `UnityChan.SpringBone` | Secondary motion package with runtime/editor/manual split |

## CONVENTIONS
- Unity version is pinned in `ProjectSettings/ProjectVersion.txt`.
- `ProjectSettings/EditorSettings.asset` uses text serialization.
- Generated project files include `asmdef` support in project generation.
- Enter Play Mode options are enabled with both reloads disabled.
- No checked-in repo CLI, package scripts, Makefile, or GitHub workflows were found.
- Contributions are subject to the Unity Contribution Agreement in `CONTRIBUTING.md`.

## ANTI-PATTERNS (THIS REPO)
- Do not mix warp logic with normal movement or velocity updates.
- Do not check pooled-object destruction state through an interface when the component is the authoritative signal.
- Clamp math inputs before trig-heavy operations; SpringBone and related runtime paths rely on this.
- Do not assume SceneLoader/editor flows work without valid scene assets and Addressables setup.
- Do not use empty save file names.
- Do not treat `GameObjectFolder` hierarchy objects as build-stable scene objects; build/play re-parenting is part of the package behavior.

## EXCLUSIONS
Down-rank these during exploration and ownership scoring:
- `Library/`
- `Temp/`
- `Logs/`
- `UserSettings/`
- generated solution / project files (`*.sln`, `*.csproj`)
- packed Addressables bins under `Assets/AddressableAssetsData`
- `Assets/Unity.VisualScripting.Generated`
- package `Samples/` and `Tests/` when the question is about authored runtime ownership

## COMMANDS
```text
Builds and tests run from the Unity Editor / Unity Test Runner.
No checked-in shell command, package.json script, Makefile, or CI workflow was found.
```

## CHILD GUIDES
- `Assets/TCC/AGENTS.md` for project content layout
- `Assets/TCC/Scenes/AGENTS.md` for SBS scene taxonomy and naming
- `Assets/TCC/Contents/AGENTS.md` for shared content directories
- `Documentations/AGENTS.md` for docs entry points
- `Documentations/Components/Runtime/AGENTS.md` for bilingual runtime docs rules
- package-local guides under `Packages/`

## NOTES
- README mixes English project status/license text with a longer Japanese system overview.
- Sample scenes are runnable entry surfaces; this repo does not have a single CLI or app bootstrap.
- The strongest authored complexity lives in `com.utj.charactercontroller`, then `com.utj.sceneloader` and `com.utj.savedata`.
