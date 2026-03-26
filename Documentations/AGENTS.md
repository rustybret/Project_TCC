# Documentations AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Docs hub for tutorials, install guidance, and component references.

## START HERE
| Need | File |
|---|---|
| repo overview | `../README.md` |
| component index | `Componentlist_en.md`, `Componentlist_ja.md` |
| installation | `SystemInstallGuide.md` |
| first tutorial | `My_First_TCC.md` |
| scene loading tutorial | `SceneLoader_Tutorial.md` |
| custom control tutorial | `Create_your_own_ctrl.md` |

## LOCAL RULES
- `Componentlist_en.md` and `Componentlist_ja.md` are the real entry indices for runtime component docs.
- Tutorial docs map back to package runtime code and sample scenes; prefer linking, not duplicating, that detail.
- Top-level docs are mixed-language at the repo level, but component coverage is mostly paired English/Japanese.

## ANTI-PATTERNS
- Do not duplicate README or package docs inside AGENTS text.
- Do not assume top-level tutorials are fully bilingual; verify before claiming parity.

## DOES NOT COVER
- runtime component pairing rules inside `Components/Runtime/`
- package-specific implementation details under `Packages/`
