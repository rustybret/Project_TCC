# Documentations/Components/Runtime AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/Documentations/AGENTS.md`

## COVERAGE
- Bilingual runtime component reference docs.
- Direct doc layer for runtime features shipped in `Packages/com.utj.*`.

## LOCAL RULES
- Keep English and Japanese files in pairs: `*_en.md` and `*_ja.md`.
- Update both language files together when component behavior changes.
- Use these docs as package/component lookup, not as the source of truth for implementation details.

## PACKAGE MAPPING
| Docs here commonly map to | Package |
|---|---|
| Brain / Control / Check / Effect / IK / UI | `com.utj.charactercontroller` |
| Scene loading | `com.utj.sceneloader` |
| save/load containers | `com.utj.savedata` |
| dialogue / scenario import | `com.utj.scenarioimporter` |
| folder-style hierarchy behavior | `com.utj.gameobjectfolder` |

## WHERE TO LOOK
- `GameObjectFolder_en.md` / `GameObjectFolder_ja.md` for folder-style scene hierarchy behavior.
- component names in this directory usually match runtime type names or feature names closely enough for lookup.

## ANTI-PATTERNS
- Do not add a new runtime doc in one language only.
- Do not let `_en` and `_ja` diverge on feature scope or constraints.

## DOES NOT COVER
- install and tutorial docs in `../../`
- editor-only package documentation
