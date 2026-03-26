# UnityChan.SpringBone AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Imported third-party-style package for secondary motion / spring bone behavior.

## STRUCTURE
| Area | Notes |
|---|---|
| `Runtime/` | spring bone runtime and utilities |
| `Editor/` | editor tooling and inspectors |
| `Manual/` | package-local documentation |
| `ReadMe/` | package-local overview assets |

## LOCAL RULES
- Treat this package differently from the `com.utj.*` packages; it has its own structure and expectations.
- Read package-local manual/readme material before changing runtime or editor behavior.
- Runtime/editor split is important; avoid assuming TCC package patterns transfer directly.
- When tracing behavior, inspect the editor inspectors/windows together with the runtime SpringBone classes they configure.

## ANTI-PATTERNS
- Do not apply `com.utj` package assumptions blindly here.
- Do not change core spring physics behavior without checking the package-local docs and surrounding runtime/editor hooks.

## DOES NOT COVER
- TCC-specific brain/control/check/effect logic
- project-level sample scene organization
- authoring conventions for the rest of `Packages/com.utj.*`
