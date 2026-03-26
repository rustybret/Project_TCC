# com.utj.scenarioimporter AGENT GUIDE

**Generated:** 2026-03-25
**Parent:** `/AGENTS.md`

## COVERAGE
- Scenario text import package.
- Smaller package with editor-side parser behavior that deserves local notes.

## STRUCTURE
| Area | Notes |
|---|---|
| `Runtime/` | dialogue and event data surfaces |
| `Editor/` | importer/editor conversion workflow |

## CORE FILES
- `Editor/ScenarioToDialogueConverter.cs`
- `Editor/ScenarioDataImporter.cs`
- `Runtime/DialogueScript.cs`
- `Runtime/DialogueEntry.cs`

## LOCAL RULES
- The editor-side parser is the main risk area.
- Treat text scenario formatting as part of the input contract.
- Prefer re-importing from scenario text over patching generated dialogue/event assets by hand.

## ANTI-PATTERNS
- Do not make casual formatting assumptions around the converter.
- Do not hand-edit generated output when the source scenario should be corrected instead.

## DOES NOT COVER
- scene dialogue setup outside this package
- generic save/load or scene-loader behavior
