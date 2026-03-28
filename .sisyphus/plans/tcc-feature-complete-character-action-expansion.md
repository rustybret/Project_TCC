# TCC Feature-Complete Character Action Expansion

## TL;DR
> **Summary**: Productize Project_TCC into a broad, import-ready 3D character action package by turning sample-proven behaviors into supported runtime modules, adding a small set of high-value missing features, and shipping them with tests, docs, samples, and package-install validation.
> **Deliverables**:
> - Official support envelope and backend matrix for the controller package
> - Productized runtime modules for locomotion, traversal, action-state, aiming, and persistence
> - Reference presets, sample scenes, package docs, and import-ready package surfaces
> - Automated Unity EditMode/PlayMode regression and clean-import smoke validation
> **Effort**: XL
> **Parallel**: YES - 3 waves
> **Critical Path**: 1 → 2 → 3/4/5 → 6-14 → 15 → 16

## Context
### Original Request
Make a plan to extend the feature set of this TCC project with additional character control and movement features commonly found in games so it becomes a more import-ready, feature-complete package and less of a tools demo.

### Interview Summary
- Optimize for a balanced mix of productizing sample-proven behavior and adding selected net-new features.
- Define “feature complete” against a general-purpose 3D baseline, not a shooter-only or platformer-only package.
- Preserve compatibility as much as possible; additive modules are preferred, but small migrations/shims are acceptable if clearly justified.
- Use tests-after, with automated QA required in every slice.
- Officially supported envelope should be a broad character action package, not movement/traversal only.

### Metis Review (gaps addressed)
- Do not treat every sample gimmick as a universal subsystem; first define a supported envelope and a promotion gate.
- Keep `Brain / Check / Control / Effect` composition intact and avoid a monolithic global action-state rewrite.
- Explicitly define backend support per feature; do not promise parity where the underlying brain model is a poor fit.
- “Import-ready” must include packaging/distribution surfaces and a clean-install validation path, not just more runtime modules.

## Work Objectives
### Core Objective
Turn TCC into a supported, additive, general-purpose 3D character action package built on the existing architecture, with officially supported runtime modules, sample-backed usage patterns, automated validation, and import-ready packaging/documentation.

### Deliverables
- Support envelope specification with non-goals, compatibility policy, backend matrix, and feature-promotion gate.
- Scene-to-runtime audit of current SBS action mechanics and a classification of what becomes officially supported.
- Official runtime bundles for: locomotion polish, jump/air polish, dash, roll/dodge, wall-jump + ledge traversal, lock-on/camera/aim, vault/mantle traversal, damage/down/wakeup, and controller-state persistence.
- Reference controller presets for supported backends.
- Package-level import surfaces (`README`, `CHANGELOG`, `Documentation~`, `Samples~`) for `Packages/com.utj.charactercontroller`.
- Bilingual runtime docs, top-level tutorial/index updates, and sample scenes that match the supported envelope.
- Exact Unity CLI validation commands and regression evidence paths.

### Definition of Done (verifiable conditions with commands)
- `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform EditMode -testResults "Logs/editmode-regression.xml" -quit` exits `0` and writes `Logs/editmode-regression.xml`.
- `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testResults "Logs/playmode-regression.xml" -quit` exits `0` and writes `Logs/playmode-regression.xml`.
- `Packages/com.utj.charactercontroller` contains package-level install surfaces and at least one importable `Samples~` entry for each officially supported feature bundle.
- `Documentations/Componentlist_en.md` and `Documentations/Componentlist_ja.md` link to every new public runtime component.
- Top-level docs and sample scenes point to the supported feature set instead of leaving key behaviors as undocumented scene-only logic.
- A clean-import smoke workflow for Unity `2023.2.0f1` succeeds in a blank project without manual editor interaction.

### Must Have
- Additive runtime design built on existing `IMove`, `ITurn`, `IPriorityLifecycle<T>`, `IUpdateComponent`, `IEarlyUpdateComponent`, `ITransform`, and `IWarp` seams.
- Explicit support matrix:
  - `CharacterBrain`: first-class support for all movement/action bundles.
  - `RigidbodyBrain`: first-class support for locomotion, jump/air, dash/roll/dodge, damage/down/wakeup, and lock-on/facing where physically meaningful.
  - `TransformBrain`: limited support only for non-physics features explicitly documented as compatible.
  - `NavmeshBrain`: no new action-feature commitments beyond non-breaking coexistence; keep current pathing behavior intact.
- Feature-promotion gate: no feature is “officially supported” until runtime code, tests, docs, and sample coverage all exist.
- English and Japanese runtime docs for every new public component.
- Package-level docs and sample import flow for import readiness.

### Must NOT Have (guardrails, AI slop patterns, scope boundaries)
- Must NOT replace TCC with a monolithic universal action-state framework in phase 1.
- Must NOT break `IWarp`/normal movement separation or reorder the Brain pipeline casually.
- Must NOT promise backend parity for features that do not fit the underlying brain model.
- Must NOT keep critical behaviors sample-only once they are declared part of the supported package envelope.
- Must NOT expand into unrelated systems such as weapons authoring, full combo design tools, AI, networking, or inventory.
- Must NOT declare “import-ready” without package metadata, docs, sample import surfaces, and blank-project smoke validation.

## Verification Strategy
> ZERO HUMAN INTERVENTION — all verification is agent-executed.
- Test decision: tests-after using Unity Test Runner (`NUnit`, `UnityTest`, scene-backed PlayMode tests).
- QA policy: every task includes deterministic Bash-driven validation using Unity CLI and repo file assertions.
- Evidence: `.sisyphus/evidence/task-{N}-{slug}.{ext}` plus `Logs/*.xml` for Unity test results.

## Execution Strategy
### Parallel Execution Waves
> Target: 5-8 tasks per wave. <3 per wave (except final) = under-splitting.
> Extract shared dependencies as Wave-1 tasks for max parallelism.

Wave 1: product-definition and foundation tasks (`1-5`)
- support envelope and promotion gate
- scene-to-runtime audit
- test harness and regression expansion
- import-ready package surfaces
- reference controller presets and backend baselines

Wave 2: core movement/action productization (`6-10`)
- locomotion polish
- jump/air polish
- dash
- roll/dodge
- wall-jump + ledge traversal

Wave 3: advanced action/integration/productization completion (`11-16`)
- lock-on/camera/aim
- vault/mantle traversal
- damage/down/wakeup
- persistence bridge
- documentation/index/tutorial sweep
- clean-import/release-candidate verification

### Dependency Matrix (full, all tasks)
| Task | Depends On | Notes |
|---|---|---|
| 1 | — | Defines scope, backend matrix, non-goals, and promotion gate |
| 2 | 1 | Audit must use the approved envelope and promotion criteria |
| 3 | 1 | Test harness follows support matrix and QA policy |
| 4 | 1 | Package surfaces must reflect the declared envelope |
| 5 | 1,4 | Reference presets depend on backend policy and package/sample layout |
| 6 | 1,3,5 | Locomotion polish uses agreed backend matrix and baseline presets |
| 7 | 1,3,5 | Jump/air polish uses agreed backend matrix and baseline presets |
| 8 | 1,2,3,5 | Dash productization depends on sample audit and test harness |
| 9 | 1,2,3,5 | Roll/dodge productization depends on sample audit and test harness |
| 10 | 1,2,3,5 | Wall/ledge bundle depends on sample audit and baseline presets |
| 11 | 1,2,3,5 | Lock-on depends on existing aim/facing primitives and presets |
| 12 | 1,3,5 | Vault/mantle is net-new but still needs shared harness and presets |
| 13 | 1,2,3,5 | Damage/down/wakeup depends on sample classification and test harness |
| 14 | 1,3,5 | Persistence bridge depends on supported-state decisions and presets |
| 15 | 1-14 | Docs and tutorials must reflect the final supported runtime surface |
| 16 | 4,5,15 | Clean-import verification needs package surfaces, presets, and docs complete |

### Agent Dispatch Summary (wave → task count → categories)
| Wave | Task Count | Categories |
|---|---:|---|
| Wave 1 | 5 | `deep`, `unspecified-high`, `writing` |
| Wave 2 | 5 | `unspecified-high`, `deep` |
| Wave 3 | 6 | `unspecified-high`, `deep`, `writing` |

## TODOs
> Implementation + Test = ONE task. Never separate.
> EVERY task MUST have: Agent Profile + Parallelization + QA Scenarios.

- [ ] 1. Define the official support envelope and feature-promotion gate

  **What to do**: Create `Packages/com.utj.charactercontroller/Documentation~/SupportEnvelope.md` as the canonical package-facing support specification. It must define the officially supported controller envelope, explicit non-goals, backend support matrix, import-ready definition, deprecation policy, and the promotion gate from “sample behavior” to “supported package feature.”
  **Must NOT do**: Do not invent a new architecture, do not promise parity for every brain backend, and do not use vague labels like “works on all controllers.”

  **Recommended Agent Profile**:
  - Category: `deep` — Reason: this task fixes the roadmap’s scope and compatibility rules for every later slice.
  - Skills: `[]` — No special skill beyond repo-grounded architectural reasoning.
  - Omitted: `["coplay-unity-mcp"]` — Scene editing is not the primary work in this specification task.

  **Parallelization**: Can Parallel: NO | Wave 1 | Blocks: 2, 3, 4, 5, 6-16 | Blocked By: —

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.charactercontroller/AGENTS.md` — package-level rules and anti-patterns for movement/control changes.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Core/BrainBase.cs` — central aggregation pipeline that the supported envelope must preserve.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IMove.cs` — public movement contract.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/ITurn.cs` — public turn/orientation contract.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IPriorityLifecycle.cs` — lifecycle contract for highest-priority acquisition/loss.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Components/IWarp.cs` — explicit warp boundary that must remain separate from normal movement.
  - Pattern: `Documentations/Create_your_own_ctrl.md` — canonical extension guidance for custom controls.
  - Pattern: `README.md` — current top-level promise surface and sample taxonomy.
  - External: none — decisions are repo-specific.

  **Acceptance Criteria** (agent-executable only):
  - [ ] A package-facing support-spec document exists and explicitly lists supported bundles, non-goals, backend matrix, and the promotion gate.
  - [ ] The document states `CharacterBrain` and `RigidbodyBrain` as first-class targets, limits `TransformBrain`, and excludes new `NavmeshBrain` action commitments.
  - [ ] The document defines “import-ready” as package docs + samples + clean-import smoke validation, not runtime code alone.
  - [ ] `grep -n "promotion gate\|backend matrix\|import-ready" Packages/com.utj.charactercontroller/Documentation~/SupportEnvelope.md` returns matches for all three concepts.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Support envelope spec is complete
    Tool: Bash
    Steps: Run `grep -n "supported bundles\|non-goals\|CharacterBrain\|RigidbodyBrain\|TransformBrain\|NavmeshBrain\|promotion gate" Packages/com.utj.charactercontroller/Documentation~/SupportEnvelope.md`.
    Expected: All required sections appear in one canonical package-facing document.
    Evidence: .sisyphus/evidence/task-1-support-envelope.txt

  Scenario: Import-ready definition is explicit
    Tool: Bash
    Steps: Run `grep -n "Documentation~\|Samples~\|clean-import\|CHANGELOG" Packages/com.utj.charactercontroller/Documentation~/SupportEnvelope.md`.
    Expected: The doc explicitly ties import readiness to package surfaces and smoke validation.
    Evidence: .sisyphus/evidence/task-1-support-envelope-import.txt
  ```

  **Commit**: YES | Message: `docs(charactercontroller): define supported action-package envelope` | Files: support-spec doc under `Packages/com.utj.charactercontroller`

- [ ] 2. Audit SBS action scenes and classify every showcased mechanic

  **What to do**: Audit `Assets/TCC/Scenes/03_Action/UC-03-*` and any directly related scenes/docs, then write the results to `Packages/com.utj.charactercontroller/Documentation~/ActionSceneAudit.md`. Classify each showcased behavior as (a) already productized runtime feature, (b) runtime exists but is under-documented/under-tested, or (c) truly sample-only/net-new. This audit becomes the canonical feature matrix for later tasks.
  **Must NOT do**: Do not promote every scene mechanic automatically, do not mix audit results with implementation, and do not treat scene behavior as proof of package-quality APIs.

  **Recommended Agent Profile**:
  - Category: `deep` — Reason: this task converts sample taxonomy into an actionable supported-feature backlog.
  - Skills: `[]` — No special skill required beyond repo analysis.
  - Omitted: `["coplay-unity-mcp"]` — The task is classification and documentation, not live scene authoring.

  **Parallelization**: Can Parallel: NO | Wave 1 | Blocks: 8, 9, 10, 11, 13 | Blocked By: 1

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Assets/TCC/Scenes/AGENTS.md` — SBS scene taxonomy and naming rules.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-01_Dash.unity` — dash sample.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-02_Rolling(TPS).unity` — rolling sample.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-04_Damage_and_Dodge.unity` — survivability/action sample.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-05_Down_and_Wakeup.unity` — down/wakeup sample.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-06_Sliding.unity` — slide sample.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-08_WallJump.unity` — wall-jump sample.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-09_Elude_and_Climb.unity` — ledge/climb sample.
  - Pattern: `README.md` — current public list of SBS action capabilities.
  - Pattern: `Documentations/Create_your_own_ctrl.md` — existing extension guidance that may already expose reusable patterns.

  **Acceptance Criteria** (agent-executable only):
  - [ ] The audit matrix lists every `UC-03-*` action scene and assigns exactly one classification: productized, hidden-runtime, or sample-only/net-new.
  - [ ] The matrix links each classification to proof files or explicit “no runtime type found” notes.
  - [ ] Later roadmap tasks reference this matrix instead of restating unsupported assumptions.
  - [ ] `grep -n "UC-03-01\|UC-03-02\|UC-03-04\|UC-03-05\|UC-03-06\|UC-03-08\|UC-03-09" Packages/com.utj.charactercontroller/Documentation~/ActionSceneAudit.md` returns entries for all required scenes.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Every action scene is classified once
    Tool: Bash
    Steps: Run `grep -n "UC-03-" Packages/com.utj.charactercontroller/Documentation~/ActionSceneAudit.md` and count the resulting scene entries against the audited `03_Action` list.
    Expected: Every targeted scene appears exactly once with a classification label.
    Evidence: .sisyphus/evidence/task-2-scene-audit.txt

  Scenario: No scene is promoted without proof
    Tool: Bash
    Steps: Run `grep -n "productized\|hidden-runtime\|sample-only" Packages/com.utj.charactercontroller/Documentation~/ActionSceneAudit.md` and inspect adjacent proof-path lines.
    Expected: Each classification is accompanied by a referenced scene/doc/runtime proof path.
    Evidence: .sisyphus/evidence/task-2-scene-audit-proof.txt
  ```

  **Commit**: YES | Message: `docs(charactercontroller): audit action scenes for package promotion` | Files: audit matrix doc and related package docs/index references

- [ ] 3. Expand the automated regression harness for new action features

  **What to do**: Add shared EditMode/PlayMode test infrastructure for action-feature slices, including common scene loading, deterministic assertions, feature-filter naming, and regression command documentation. Standardize future test class names and result paths so every later runtime slice plugs into the same validation pattern.
  **Must NOT do**: Do not implement feature behavior here, do not leave test naming ad hoc, and do not depend on manual “play the scene” validation.

  **Recommended Agent Profile**:
  - Category: `unspecified-high` — Reason: this is test-infrastructure work with strong repo-pattern alignment.
  - Skills: `[]` — Existing Unity test patterns in the repo are sufficient.
  - Omitted: `["coplay-unity-mcp"]` — Live editor control is unnecessary for CLI-driven test harness work.

  **Parallelization**: Can Parallel: YES | Wave 1 | Blocks: 6-16 | Blocked By: 1

  **References** (executor has NO interview context — be exhaustive):
  - Test: `Packages/com.utj.charactercontroller/Tests/Utj.TinyCharacterController.Test.asmdef` — main character-controller test assembly.
  - Test: `Packages/com.utj.charactercontroller/Tests/Core/SceneTestBase.cs` — scene-based PlayMode test harness pattern.
  - Test: `Packages/com.utj.charactercontroller/Tests/Scripts/BrainTest.cs` — regression style for core behavior.
  - Test: `Packages/com.utj.charactercontroller/Tests/Scripts/BrainBasePriorityTest.cs` — priority-resolution regression pattern.
  - Test: `Packages/com.utj.charactercontroller/Tests/Scripts/LadderMoveTest.cs` — movement-feature PlayMode pattern.
  - Test: `Packages/com.utj.charactercontroller/Tests/Scripts/MoveWithPlatformTest.cs` — moving-platform edge-case pattern.
  - Pattern: `Packages/com.utj.sceneloader/Tests/SceneLoaderTest.cs` — package test naming and scene assertions.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Shared action-feature test base/helpers exist and are referenced by at least one new smoke test class.
  - [ ] The plan’s future test filters are standardized as exact class names, not vague placeholders.
  - [ ] Running the repo-wide EditMode and PlayMode commands still produces XML result files.
  - [ ] A documented mapping exists from feature slices to exact test result file paths under `Logs/`.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: EditMode harness remains green
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform EditMode -testResults "Logs/editmode-action-harness.xml" -quit`.
    Expected: Exit code 0 and `Logs/editmode-action-harness.xml` exists.
    Evidence: .sisyphus/evidence/task-3-editmode-harness.txt

  Scenario: PlayMode harness can load deterministic scenes
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testResults "Logs/playmode-action-harness.xml" -quit`.
    Expected: Exit code 0 and `Logs/playmode-action-harness.xml` exists.
    Evidence: .sisyphus/evidence/task-3-playmode-harness.txt
  ```

  **Commit**: YES | Message: `test(charactercontroller): add action feature regression harness` | Files: `Packages/com.utj.charactercontroller/Tests/**/*`

- [ ] 4. Build the import-ready package surfaces for com.utj.charactercontroller

  **What to do**: Add the package-facing distribution surfaces under `Packages/com.utj.charactercontroller`: `README.md`, `CHANGELOG.md`, `Documentation~/QuickStart.md`, `Documentation~/SupportEnvelope.md`, and `Samples~/ReferenceControllers/`. These must define the clean-install quickstart for the officially supported controller envelope and stay scoped to `com.utj.charactercontroller`, not the whole workspace.
  **Must NOT do**: Do not reframe the whole workspace as a UPM package, do not claim import-ready without a package sample entry, and do not bury setup instructions only in top-level docs.

  **Recommended Agent Profile**:
  - Category: `writing` — Reason: most work is package-surface documentation and import-facing structure.
  - Skills: `[]` — No extra skill is required.
  - Omitted: `["coplay-unity-mcp"]` — This is package-surface/documentation work, not live Unity editing.

  **Parallelization**: Can Parallel: YES | Wave 1 | Blocks: 5, 15, 16 | Blocked By: 1

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.charactercontroller/package.json` — existing package identity and dependency surface.
  - Pattern: `Packages/com.utj.sceneloader/package.json` — adjacent package pattern and packaging boundary.
  - Pattern: `Packages/com.utj.savedata/package.json` — adjacent package packaging pattern.
  - Pattern: `Documentations/SystemInstallGuide.md` — installation/setup language and expectations.
  - Pattern: `README.md` — current top-level description of capabilities and sample taxonomy.

  **Acceptance Criteria** (agent-executable only):
  - [ ] `Packages/com.utj.charactercontroller` contains package-facing install/readme/change documentation rather than relying only on workspace docs.
  - [ ] `Samples~` contains at least the starter presets/sample content needed to exercise the supported envelope.
  - [ ] `Documentation~` or equivalent package-facing docs point to the supported feature matrix and quickstart flow.
  - [ ] `grep -n "Samples~\|Documentation~\|CHANGELOG\|Quick Start" -R "Packages/com.utj.charactercontroller"` returns package-local hits.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Package surfaces exist in the character controller package
    Tool: Bash
    Steps: Run `python - <<'PY'
from pathlib import Path
base = Path('/Users/brethoffman/Git/Project_TCC/Packages/com.utj.charactercontroller')
for rel in ['README.md','CHANGELOG.md','Documentation~','Samples~']:
    p = base / rel
    print(rel, p.exists())
PY`.
    Expected: All listed paths print `True`.
    Evidence: .sisyphus/evidence/task-4-package-surfaces.txt

  Scenario: Quickstart mentions the supported controller envelope
    Tool: Bash
    Steps: Run `grep -n "CharacterBrain\|RigidbodyBrain\|supported envelope\|Quick Start" Packages/com.utj.charactercontroller/README.md Packages/com.utj.charactercontroller/Documentation~/*`.
    Expected: Package-local docs explicitly mention the approved baseline and quickstart.
    Evidence: .sisyphus/evidence/task-4-package-surfaces-quickstart.txt
  ```

  **Commit**: YES | Message: `docs(charactercontroller): add import-ready package surfaces` | Files: `Packages/com.utj.charactercontroller/README.md`, `CHANGELOG.md`, `Documentation~/**`, `Samples~/**`

- [ ] 5. Ship official reference controller presets for supported backends

  **What to do**: Create the official starter configurations that make the package importable and immediately usable: one `CharacterBrain` preset and one `RigidbodyBrain` preset, each with the supported baseline component stack, sample scene entry, and package-facing setup guidance. Explicitly document `TransformBrain` and `NavmeshBrain` as limited/out-of-scope for the new action bundles.
  **Must NOT do**: Do not leave “assemble components yourself” as the only onboarding path, and do not fake parity by exposing unsupported action stacks on `TransformBrain` or `NavmeshBrain`.

  **Recommended Agent Profile**:
  - Category: `unspecified-high` — Reason: this spans runtime configuration, samples, and docs without introducing net-new architecture.
  - Skills: `["coplay-unity-mcp"]` — Helpful for authoring and verifying sample/preset scene assets in Unity.
  - Omitted: `[]` — No omitted skill is more relevant than live Unity scene manipulation here.

  **Parallelization**: Can Parallel: YES | Wave 1 | Blocks: 6-14, 16 | Blocked By: 1, 4

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Documentations/My_First_TCC.md` — current onboarding flow for a manual CharacterBrain setup.
  - Pattern: `Documentations/Components/Runtime/CharacterBrain_en.md` — expected runtime doc style for brain components.
  - Pattern: `Documentations/Components/Runtime/RigidbodyBrain_en.md` — supported Rigidbody brain behavior surface.
  - Pattern: `Assets/TCC/Scenes/01_Move/UC-01-01_Walk.unity` — baseline movement sample.
  - Pattern: `Assets/TCC/Scenes/02_Camera/UC-02-03_Cinemachine_TPS_Control.unity` — reference camera-facing/TPS sample.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Brain/CharacterBrain.cs` — CharacterController runtime assumptions.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Brain/RigidbodyBrain.cs` — Rigidbody runtime assumptions.

  **Acceptance Criteria** (agent-executable only):
  - [ ] One official starter preset/sample exists for `CharacterBrain` and one for `RigidbodyBrain`.
  - [ ] Package-facing docs point to both presets and state their supported feature bundles.
  - [ ] `TransformBrain` and `NavmeshBrain` limitations are documented explicitly, not implied.
  - [ ] PlayMode smoke tests exist for each preset and pass via exact class-filter commands.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: CharacterBrain preset boots with supported baseline stack
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "CharacterBrainReferencePresetPlayModeTests" -testResults "Logs/characterbrain-preset.xml" -quit`.
    Expected: Exit code 0 and `Logs/characterbrain-preset.xml` exists.
    Evidence: .sisyphus/evidence/task-5-characterbrain-preset.txt

  Scenario: RigidbodyBrain preset boots with supported baseline stack
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "RigidbodyBrainReferencePresetPlayModeTests" -testResults "Logs/rigidbodybrain-preset.xml" -quit`.
    Expected: Exit code 0 and `Logs/rigidbodybrain-preset.xml` exists.
    Evidence: .sisyphus/evidence/task-5-rigidbodybrain-preset.txt
  ```

  **Commit**: YES | Message: `feat(charactercontroller): add official controller reference presets` | Files: package samples/presets, related docs, and preset smoke tests

- [ ] 6. Productize a locomotion polish bundle with sprint, crouch, and slide

  **What to do**: Add an officially supported locomotion-polish bundle that covers sprint, crouch, and grounded slide behavior for the supported backends. Reuse `MoveControl`, `CharacterSettings`, `GroundCheck`, `Gravity`, and existing priority/update seams instead of inventing a separate locomotion stack. Include the runtime modules, regression tests, docs, and at least one sample/preset demonstration.
  **Must NOT do**: Do not fork ground locomotion into a second movement architecture, do not make slide independent of ground/ceiling checks, and do not add prone or stamina systems in this slice.

  **Recommended Agent Profile**:
  - Category: `unspecified-high` — Reason: additive runtime feature work with test/docs/sample coverage.
  - Skills: `["coplay-unity-mcp"]` — Useful for verifying the sample/preset scene behavior after component integration.
  - Omitted: `[]` — No more relevant omission.

  **Parallelization**: Can Parallel: YES | Wave 2 | Blocks: 15 | Blocked By: 1, 3, 5

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/MoveControl.cs` — base ground locomotion contract to extend, not replace.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/GroundCheck.cs` — grounded/slope state for sprint/slide gating.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/HeadContactCheck.cs` — crouch stand-up safety check.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Effect/Gravity.cs` — grounded/air interplay.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IPriorityLifecycle.cs` — controlled entry/exit state transitions.
  - Test: `Packages/com.utj.charactercontroller/Tests/Scripts/MoveWithPlatformTest.cs` — moving-platform edge-case test style.
  - Doc: `Documentations/Components/Runtime/MoveControl_en.md` — target runtime-doc pattern.
  - Sample: `Assets/TCC/Scenes/01_Move/UC-01-05_Move_Jump_Crouch.unity` — current crouch-oriented SBS reference.
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-06_Sliding.unity` — current slide-oriented SBS reference.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Public runtime modules exist for sprint, crouch, and slide behavior, or the supported equivalent is explicitly documented as a bundled public surface.
  - [ ] CharacterBrain and RigidbodyBrain are covered by deterministic PlayMode tests for sprint, crouch-under-clearance, and slide start/stop behavior.
  - [ ] Runtime docs/index entries exist in English and Japanese for all new public components.
  - [ ] A reference sample/preset demonstrates the bundle end-to-end.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Sprint/crouch/slide happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "SprintCrouchSlidePlayModeTests" -testResults "Logs/sprint-crouch-slide-playmode.xml" -quit`.
    Expected: Exit code 0 and XML contains passing tests for sprint acceleration, crouch entry, and slide deceleration.
    Evidence: .sisyphus/evidence/task-6-sprint-crouch-slide.xml

  Scenario: Crouch stand-up failure case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "SprintCrouchSlideEdgeCasePlayModeTests" -testResults "Logs/sprint-crouch-slide-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove stand-up is blocked while overhead clearance is invalid.
    Evidence: .sisyphus/evidence/task-6-sprint-crouch-slide-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): add sprint crouch and slide bundle` | Files: runtime control/check docs, tests, and reference sample/preset assets

- [ ] 7. Enhance jump and air control into a production-ready jump/air bundle

  **What to do**: Extend the supported jump/air surface with coyote time, variable jump cut, apex hang/tuning, and documented air-control behavior while preserving existing `JumpControl` capabilities such as buffering and air-jump count. Keep the implementation additive and configuration-driven so existing jump setups keep working unless new options are enabled.
  **Must NOT do**: Do not split jump behavior across multiple competing controllers unnecessarily, do not regress existing jump buffering/double-jump behavior, and do not promise support for `NavmeshBrain` action jumping.

  **Recommended Agent Profile**:
  - Category: `unspecified-high` — Reason: this is a targeted enhancement of an existing core runtime component.
  - Skills: `[]` — Existing repo patterns are sufficient.
  - Omitted: `["coplay-unity-mcp"]` — Scene editing is secondary to runtime/test work here.

  **Parallelization**: Can Parallel: YES | Wave 2 | Blocks: 15 | Blocked By: 1, 3, 5

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/JumpControl.cs` — base jump behavior and public API surface.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Effect/Gravity.cs` — gravity integration behavior.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/GroundCheck.cs` — grounded timing.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/HeadContactCheck.cs` — jump cut / ceiling edge handling.
  - Doc: `Documentations/Components/Runtime/JumpControl_en.md` — runtime-doc style and existing semantics.
  - Sample: `Assets/TCC/Scenes/01_Move/UC-01-03_Move_and_Jump.unity` — baseline jump sample.
  - Sample: `Assets/TCC/Scenes/01_Move/UC-01-04_Move_and_DoubleJump.unity` — air-jump reference.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Jump/air bundle exposes optional configuration for coyote time, variable jump cut, and apex tuning without breaking default behavior.
  - [ ] Existing jump and double-jump scenarios still pass regression tests.
  - [ ] New deterministic tests cover coyote jump success and jump-cut early release.
  - [ ] Docs/index entries are updated in both English and Japanese.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Jump assist happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "JumpAirPolishPlayModeTests" -testResults "Logs/jump-air-polish-playmode.xml" -quit`.
    Expected: Exit code 0 and tests pass for buffered jump, coyote jump, and configured apex behavior.
    Evidence: .sisyphus/evidence/task-7-jump-air-polish.xml

  Scenario: Early-release jump cut edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "JumpAirPolishEdgeCasePlayModeTests" -testResults "Logs/jump-air-polish-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove early release lowers final jump height without breaking grounded recovery.
    Evidence: .sisyphus/evidence/task-7-jump-air-polish-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): enhance jump and air control bundle` | Files: `JumpControl`, related docs, tests, and sample updates

- [ ] 8. Productize dash as an official runtime action module

  **What to do**: Turn the current dash behavior from sample/tutorial knowledge into a supported runtime module with stable configuration, exact interruption rules, wall-stop handling, docs, tests, and SBS/sample coverage. Follow the `DashControl` pattern already described in the custom-control documentation rather than inventing a different priority model.
  **Must NOT do**: Do not hide dash logic only inside sample graphs, do not bypass `IMove`/`ITurn` priority contracts, and do not mix dash transport with `IWarp`.

  **Recommended Agent Profile**:
  - Category: `unspecified-high` — Reason: a self-contained runtime feature slice built directly on existing control patterns.
  - Skills: `["coplay-unity-mcp"]` — Helpful for verifying the promoted SBS scene and sample wiring.
  - Omitted: `[]` — No more relevant omission.

  **Parallelization**: Can Parallel: YES | Wave 2 | Blocks: 15 | Blocked By: 1, 2, 3, 5

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Documentations/Create_your_own_ctrl.md` — contains the repo’s canonical `DashControl` implementation sketch using `IMove`, `ITurn`, and `IUpdateComponent`.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/MoveControl.cs` — base movement pattern and priority conventions.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/WallCheck.cs` — dash-stop wall detection.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IUpdateComponent.cs` — timing/order contract for dash decay.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IPriorityLifecycle.cs` — priority-driven activation semantics.
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-01_Dash.unity` — current dash behavior source of truth.

  **Acceptance Criteria** (agent-executable only):
  - [ ] A public dash runtime module exists with explicit move priority, turn priority, duration/speed config, and wall interruption behavior.
  - [ ] CharacterBrain and RigidbodyBrain dash behavior is covered by deterministic PlayMode tests.
  - [ ] Docs/index entries exist in English and Japanese and point to the promoted runtime module.
  - [ ] The SBS dash sample uses the official runtime module rather than scene-only behavior.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Dash happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "DashControlPlayModeTests" -testResults "Logs/dash-control-playmode.xml" -quit`.
    Expected: Exit code 0 and tests pass for dash start, duration, turn-facing, and end-state recovery.
    Evidence: .sisyphus/evidence/task-8-dash-playmode.xml

  Scenario: Wall-stop edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "DashControlEdgeCasePlayModeTests" -testResults "Logs/dash-control-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove dash terminates cleanly on wall contact without leaving stale priority state.
    Evidence: .sisyphus/evidence/task-8-dash-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): productize dash control` | Files: dash runtime module, tests, docs, and sample updates

- [ ] 9. Productize roll and dodge as reusable action-state modules

  **What to do**: Convert rolling/dodge behavior from sample-driven logic into reusable runtime modules with explicit startup, active, recovery, interruption, and invulnerability-window hooks suitable for a broad character action package. Keep this combat-adjacent, not a full combat framework: the module should expose reusable motion/state hooks without introducing weapons/combo systems.
  **Must NOT do**: Do not merge this into a giant all-purpose action state machine, do not hardcode combat semantics beyond motion/invulnerability hooks, and do not ship scene-only graph logic as the public surface.

  **Recommended Agent Profile**:
  - Category: `deep` — Reason: this task introduces reusable action-state semantics while staying additive.
  - Skills: `["coplay-unity-mcp"]` — Useful for validating promoted dodge/roll scenes.
  - Omitted: `[]` — No more relevant omission.

  **Parallelization**: Can Parallel: YES | Wave 2 | Blocks: 13, 15 | Blocked By: 1, 2, 3, 5

  **References** (executor has NO interview context — be exhaustive):
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-02_Rolling(TPS).unity` — rolling behavior reference.
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-04_Damage_and_Dodge.unity` — dodge behavior and survivability crossover.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IPriorityLifecycle.cs` — action enter/exit hooks.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IUpdateComponent.cs` — time-sliced recovery/interrupt logic.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/MoveControl.cs` — baseline locomotion coexistence.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/WallCheck.cs` — interruption and blocked-movement conditions.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Public roll and dodge runtime modules exist with explicit configuration for startup/active/recovery timings and invulnerability-window hooks.
  - [ ] Modules coexist deterministically with baseline locomotion and dash without leaving stale priority ownership.
  - [ ] Docs/index entries exist in English and Japanese.
  - [ ] Sample scenes use the official runtime modules, not hidden scene-only logic.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Roll/dodge happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "RollDodgePlayModeTests" -testResults "Logs/roll-dodge-playmode.xml" -quit`.
    Expected: Exit code 0 and tests pass for startup, active motion, recovery, and locomotion re-entry.
    Evidence: .sisyphus/evidence/task-9-roll-dodge-playmode.xml

  Scenario: Interrupt/invulnerability edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "RollDodgeEdgeCasePlayModeTests" -testResults "Logs/roll-dodge-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove invulnerability window boundaries and interruption behavior are deterministic.
    Evidence: .sisyphus/evidence/task-9-roll-dodge-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): productize roll and dodge controls` | Files: runtime modules, tests, docs, and promoted sample updates

- [ ] 10. Productize wall-jump and ledge traversal into supported traversal modules

  **What to do**: Turn wall-jump and ledge-hang/climb behavior into supported traversal modules with explicit acquisition, traversal, cancellation, and recovery rules. Reuse `WallCheck`, `HeadContactCheck`, `LadderMoveControl` patterns, and movement priority semantics; do not introduce a generic parkour graph system.
  **Must NOT do**: Do not broaden this into arbitrary free-climb, do not make ledge traversal depend on hidden scene-specific geometry assumptions, and do not use `IWarp` as a substitute for ordinary action motion except where explicitly documented and justified.

  **Recommended Agent Profile**:
  - Category: `deep` — Reason: traversal transitions are architecture-sensitive and edge-case heavy.
  - Skills: `["coplay-unity-mcp"]` — Helpful for sample-scene setup and traversal verification.
  - Omitted: `[]` — No more relevant omission.

  **Parallelization**: Can Parallel: YES | Wave 2 | Blocks: 12, 15 | Blocked By: 1, 2, 3, 5

  **References** (executor has NO interview context — be exhaustive):
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-08_WallJump.unity` — wall-jump behavior reference.
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-09_Elude_and_Climb.unity` — ledge traversal behavior reference.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/WallCheck.cs` — wall acquisition data.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/HeadContactCheck.cs` — climb clearance validation.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/LadderMoveControl.cs` — stateful traversal-control pattern.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Modifier/Ladder.cs` — traversal data-component pattern.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Components/IWarp.cs` — explicit warning boundary for teleport-style moves.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Public runtime modules exist for wall-jump and ledge traversal, each with explicit entry/exit and cancellation semantics.
  - [ ] CharacterBrain and RigidbodyBrain deterministic PlayMode tests cover acquisition, traversal, and recovery.
  - [ ] Docs/index entries exist in English and Japanese.
  - [ ] The promoted sample scenes reference the supported modules and documented setup data.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Wall-jump and ledge traversal happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "WallJumpLedgeTraversalPlayModeTests" -testResults "Logs/wall-jump-ledge-playmode.xml" -quit`.
    Expected: Exit code 0 and tests pass for wall acquisition, jump launch, ledge hang, and climb completion.
    Evidence: .sisyphus/evidence/task-10-wall-jump-ledge.xml

  Scenario: Traversal interruption edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "WallJumpLedgeTraversalEdgeCasePlayModeTests" -testResults "Logs/wall-jump-ledge-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove blocked climb, lost wall contact, and recovery state transitions behave deterministically.
    Evidence: .sisyphus/evidence/task-10-wall-jump-ledge-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): add wall jump and ledge traversal modules` | Files: runtime traversal modules, tests, docs, and sample updates

- [ ] 11. Productize lock-on targeting, combat-facing aim, and camera coordination

  **What to do**: Build an officially supported lock-on/targeting bundle that composes existing `AimCheck`, `HighPriorityTargetSearch`, `LookTargetControl`, `CursorPositionControl`, and `TpsCameraControl` into a stable runtime package surface. Support target acquisition, retention, loss, cycling, facing, and camera coordination suitable for a broad action package.
  **Must NOT do**: Do not turn this into a shooter-only camera stack, do not rewrite existing camera controls wholesale, and do not embed combat systems beyond targeting/facing/camera coordination.

  **Recommended Agent Profile**:
  - Category: `deep` — Reason: this is a multi-component composition task with significant interaction rules.
  - Skills: `["coplay-unity-mcp"]` — Helpful for camera/sample validation in Unity.
  - Omitted: `[]` — No more relevant omission.

  **Parallelization**: Can Parallel: YES | Wave 3 | Blocks: 15 | Blocked By: 1, 2, 3, 5

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/AimCheck.cs` — targeting query primitive.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Core/HighPriorityTargetSearch.cs` — candidate ranking/search primitive.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/LookTargetControl.cs` — target-facing control.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/CursorPositionControl.cs` — cursor/facing control for aiming.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/TpsCameraControl.cs` — TPS camera/facing integration.
  - Doc: `Documentations/Components/Runtime/AimCheck_en.md` — targeting doc pattern.
  - Sample: `Assets/TCC/Scenes/04_Shooter/UC-04-01_RifleControl(IK Brain).unity` — current aiming/facing sample reference.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Public runtime modules or documented bundle components exist for lock-on acquire/lose/cycle behavior.
  - [ ] CharacterBrain and RigidbodyBrain tests cover target acquisition, target loss, and facing/camera alignment.
  - [ ] Docs/index entries exist in English and Japanese and define supported/non-supported camera behaviors.
  - [ ] A reference sample or preset demonstrates target cycling and clean fallback when lock is lost.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Lock-on happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "LockOnCameraAimPlayModeTests" -testResults "Logs/lock-on-camera-aim.xml" -quit`.
    Expected: Exit code 0 and tests pass for acquire, retain, cycle, and release transitions.
    Evidence: .sisyphus/evidence/task-11-lock-on-camera-aim.xml

  Scenario: Target-loss edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "LockOnCameraAimEdgeCasePlayModeTests" -testResults "Logs/lock-on-camera-aim-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove clean unlock behavior when the target leaves range/LOS or is destroyed.
    Evidence: .sisyphus/evidence/task-11-lock-on-camera-aim-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): add lock-on targeting and action camera bundle` | Files: runtime targeting/camera modules, tests, docs, and sample updates

- [ ] 12. Add a net-new vault and mantle traversal bundle

  **What to do**: Introduce a net-new general-purpose 3D traversal bundle for short vaults and mantles, built on the existing movement/check architecture rather than on scene-only animation graphs. The bundle must define clear eligibility rules, traversal paths, cancellation behavior, and backend support limits, and it must integrate cleanly with locomotion and ledge traversal.
  **Must NOT do**: Do not turn this into a full parkour route solver, do not require bespoke animation authoring to function at baseline, and do not promise unsupported behavior on `NavmeshBrain`.

  **Recommended Agent Profile**:
  - Category: `deep` — Reason: this is the largest net-new capability in the roadmap and needs careful scope control.
  - Skills: `["coplay-unity-mcp"]` — Useful for authoring/validating traversal sample geometry.
  - Omitted: `[]` — No more relevant omission.

  **Parallelization**: Can Parallel: YES | Wave 3 | Blocks: 15 | Blocked By: 1, 3, 5, 10

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/MovePositionControl.cs` — target-driven motion pattern.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Control/LerpMoveControl.cs` — match-target/motion interpolation pattern.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/GroundCheck.cs` — landing/ground acquisition.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Check/WallCheck.cs` — obstacle/proximity acquisition.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Components/IWarp.cs` — explicit distinction between traversal motion and teleportation.
  - Pattern: `Assets/TCC/Scenes/03_Action/UC-03-09_Elude_and_Climb.unity` — nearest existing traversal sample reference.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Public runtime vault/mantle modules exist with documented acquisition rules and supported backends.
  - [ ] CharacterBrain and RigidbodyBrain tests cover successful short vault and mantle completion.
  - [ ] Edge-case tests cover invalid height, blocked landing, and interrupted traversal.
  - [ ] Docs/index entries and a sample scene demonstrate the feature end-to-end.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Vault/mantle happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "VaultMantleTraversalPlayModeTests" -testResults "Logs/vault-mantle-playmode.xml" -quit`.
    Expected: Exit code 0 and tests pass for vault and mantle completion on supported backends.
    Evidence: .sisyphus/evidence/task-12-vault-mantle.xml

  Scenario: Invalid traversal edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "VaultMantleTraversalEdgeCasePlayModeTests" -testResults "Logs/vault-mantle-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove invalid obstacle geometry cleanly rejects traversal without state corruption.
    Evidence: .sisyphus/evidence/task-12-vault-mantle-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): add vault and mantle traversal bundle` | Files: runtime traversal modules, tests, docs, and traversal sample assets

- [ ] 13. Productize damage reaction, down, and wakeup as supported action-state survivability modules

  **What to do**: Convert damage reaction, downed state, and wakeup flow from sample-driven logic into supported runtime modules with explicit entry, active, recovery, and locomotion re-entry semantics. This is a survivability/state bundle for a broad action package; it should support motion interruption and knockback/state gating without introducing a full combat rules engine.
  **Must NOT do**: Do not add HP/stats/gameplay systems, do not bake weapon/combo assumptions into the modules, and do not hide critical transitions in scene-only scripts.

  **Recommended Agent Profile**:
  - Category: `deep` — Reason: this slice adds the broadest action-state coordination without crossing into full combat systems.
  - Skills: `["coplay-unity-mcp"]` — Helpful for promoted sample-state verification in Unity.
  - Omitted: `[]` — No more relevant omission.

  **Parallelization**: Can Parallel: YES | Wave 3 | Blocks: 14, 15 | Blocked By: 1, 2, 3, 5, 9

  **References** (executor has NO interview context — be exhaustive):
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-04_Damage_and_Dodge.unity` — damage/dodge reference.
  - Sample: `Assets/TCC/Scenes/03_Action/UC-03-05_Down_and_Wakeup.unity` — down/wakeup reference.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IPriorityLifecycle.cs` — action enter/exit ownership.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Interfaces/Core/IUpdateComponent.cs` — time-sliced recovery updates.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Effect/AdditionalVelocity.cs` — knockback-like additive movement pattern.
  - Pattern: `Packages/com.utj.charactercontroller/Runtime/Components/Effect/Gravity.cs` — grounded/air interplay during state recovery.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Public runtime modules exist for damage reaction, downed state, and wakeup recovery.
  - [ ] Deterministic tests cover hit reaction entry, downed-state persistence, wakeup completion, and locomotion re-entry.
  - [ ] Docs/index entries exist in English and Japanese.
  - [ ] Promoted SBS samples use the supported modules and documented configuration.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Damage/down/wakeup happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "DamageDownWakeupPlayModeTests" -testResults "Logs/damage-down-wakeup-playmode.xml" -quit`.
    Expected: Exit code 0 and tests pass for hit reaction, downed-state timing, wakeup, and locomotion recovery.
    Evidence: .sisyphus/evidence/task-13-damage-down-wakeup.xml

  Scenario: Interrupted recovery edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "DamageDownWakeupEdgeCasePlayModeTests" -testResults "Logs/damage-down-wakeup-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove repeated hit/recovery transitions do not leave the controller in an invalid priority/state combination.
    Evidence: .sisyphus/evidence/task-13-damage-down-wakeup-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): add damage down and wakeup modules` | Files: runtime modules, tests, docs, and promoted sample updates

- [ ] 14. Add a persistence bridge for supported controller and action state

  **What to do**: Build the ready-made persistence bridge that the package currently lacks: serializable support for the officially supported controller/action state needed for save/load and respawn flows. Cover transform, facing, active traversal/action state where supported, jump counters, and camera-facing state only where the support envelope explicitly promises it. Use `SaveDataControl`/`IDataContainer` patterns rather than ad hoc JSON.
  **Must NOT do**: Do not promise persistence for unsupported transient internals, do not use empty save identifiers, and do not serialize scene-specific sample-only state.

  **Recommended Agent Profile**:
  - Category: `unspecified-high` — Reason: this is an integration slice spanning character controller and save-data package conventions.
  - Skills: `[]` — Existing repo patterns are sufficient.
  - Omitted: `["coplay-unity-mcp"]` — Runtime/data work dominates over scene editing.

  **Parallelization**: Can Parallel: YES | Wave 3 | Blocks: 15, 16 | Blocked By: 1, 3, 5, 13

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.savedata/AGENTS.md` — save-system rules and file-name constraints.
  - Pattern: `Packages/com.utj.savedata/Runtime/Core/SaveDataControl.cs` — orchestrator for collecting containers.
  - Pattern: `Packages/com.utj.savedata/Runtime/Core/IDataContainer.cs` — container contract.
  - Pattern: `Packages/com.utj.savedata/Runtime/Core/DataContainerBase.cs` — container base pattern.
  - Pattern: `Packages/com.utj.savedata/Runtime/Components/Vector3Container.cs` — representative container implementation.
  - Doc: `Documentations/Components/Runtime/SaveDataControl_en.md` — save/load public surface documentation.
  - Sample: `Assets/TCC/Scenes/08_Cycle/UC-08-01A_Save_and_Load_Basic.unity` — baseline save/load validation surface.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Supported controller state has documented, ready-made save/load components or containers.
  - [ ] Save/load tests cover position/facing restoration and at least one supported transient state boundary.
  - [ ] Unsupported transient fields are explicitly documented as unsupported rather than silently ignored.
  - [ ] Package docs/sample coverage shows how to wire the persistence bridge into a supported controller preset.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Save/load happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "ControllerStatePersistencePlayModeTests" -testResults "Logs/controller-state-persistence.xml" -quit`.
    Expected: Exit code 0 and tests pass for saving and restoring supported controller state.
    Evidence: .sisyphus/evidence/task-14-controller-state-persistence.xml

  Scenario: Unsupported state edge case
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testFilter "ControllerStatePersistenceEdgeCasePlayModeTests" -testResults "Logs/controller-state-persistence-edge.xml" -quit`.
    Expected: Exit code 0 and tests prove unsupported transient state is rejected or normalized according to documented rules.
    Evidence: .sisyphus/evidence/task-14-controller-state-persistence-edge.xml
  ```

  **Commit**: YES | Message: `feat(charactercontroller): add controller state persistence bridge` | Files: save-data integration runtime code, docs, tests, and sample wiring

- [ ] 15. Complete the documentation, index, tutorial, and sample-promotion sweep

  **What to do**: Update all public-facing documentation surfaces so the newly supported package surface is discoverable and consistent: component index, per-component runtime docs, top-level tutorials/install docs, README links, and SBS/sample references. Ensure English/Japanese runtime-doc parity and remove any remaining contradiction where a feature is “supported” in code but still presented only as a sample trick.
  **Must NOT do**: Do not leave new public modules undocumented, do not update only one language file for runtime component docs, and do not keep top-level docs pointing at obsolete sample-only setup guidance.

  **Recommended Agent Profile**:
  - Category: `writing` — Reason: this is a repository-wide documentation consistency sweep grounded in completed runtime surfaces.
  - Skills: `[]` — No additional skill is necessary.
  - Omitted: `["coplay-unity-mcp"]` — This is doc/index work, not scene authoring.

  **Parallelization**: Can Parallel: NO | Wave 3 | Blocks: 16 | Blocked By: 4, 6-14

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Documentations/AGENTS.md` — top-level docs hub and entry points.
  - Pattern: `Documentations/Componentlist_en.md` and `Documentations/Componentlist_ja.md` — runtime component index format.
  - Pattern: `Documentations/Components/Runtime/*_en.md` and `*_ja.md` — bilingual per-component runtime-doc pattern.
  - Pattern: `Documentations/My_First_TCC.md` — top-level tutorial style.
  - Pattern: `Documentations/Create_your_own_ctrl.md` — custom-control extension tutorial that must reflect the official supported envelope.
  - Pattern: `README.md` — top-level package promise surface and supported-feature index.

  **Acceptance Criteria** (agent-executable only):
  - [ ] Every new public runtime module is present in `Componentlist_en.md` and `Componentlist_ja.md`.
  - [ ] Every new public runtime module has paired English/Japanese component docs.
  - [ ] Top-level docs and README reference the new supported package surface, not just legacy sample scenes.
  - [ ] `grep -n "SprintControl\|CrouchControl\|SlideControl\|DashControl\|RollControl\|DodgeControl\|WallJumpControl\|LedgeTraversalControl\|LockOnTargetControl\|VaultMantleControl\|DamageReactionControl\|WakeupControl" Documentations/Componentlist_en.md Documentations/Componentlist_ja.md` returns entries for every new public type.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Runtime doc parity exists for all new public modules
    Tool: Bash
    Steps: Run `python - <<'PY'
from pathlib import Path
docs = Path('/Users/brethoffman/Git/Project_TCC/Documentations/Components/Runtime')
targets = ['SprintControl','CrouchControl','SlideControl','DashControl','RollControl','DodgeControl','WallJumpControl','LedgeTraversalControl','LockOnTargetControl','VaultMantleControl','DamageReactionControl','WakeupControl']
for name in targets:
    print(name, (docs/f'{name}_en.md').exists(), (docs/f'{name}_ja.md').exists())
PY`.
    Expected: Every listed public type prints `True True`, or the final public naming set is updated in the script and all printed pairs exist.
    Evidence: .sisyphus/evidence/task-15-doc-parity.txt

  Scenario: Index/tutorial references updated
    Tool: Bash
    Steps: Run `grep -n "DashControl\|LockOn\|Vault\|Wakeup" README.md Documentations/Componentlist_en.md Documentations/Componentlist_ja.md Documentations/*.md`.
    Expected: The new supported modules appear in indexes/tutorials, not only in runtime code.
    Evidence: .sisyphus/evidence/task-15-doc-index.txt
  ```

  **Commit**: YES | Message: `docs(charactercontroller): document supported action package surface` | Files: `README.md`, `Documentations/**`, package docs/index files

- [ ] 16. Run clean-import and release-candidate verification for the package surface

  **What to do**: Add the final import-readiness verification slice: blank-project package import smoke validation, regression command documentation, release-candidate checklist, and packaging sanity checks for the supported controller presets and samples. This task is the gatekeeper for using the phrase “import-ready.”
  **Must NOT do**: Do not call the package import-ready without a blank-project smoke run, do not skip package sample import validation, and do not rely only on the workspace project being healthy.

  **Recommended Agent Profile**:
  - Category: `unspecified-high` — Reason: this is an integration/release-verification slice spanning package metadata, samples, tests, and docs.
  - Skills: `[]` — No extra skill required; this is command-driven validation.
  - Omitted: `["coplay-unity-mcp"]` — CLI validation is the primary verification mechanism.

  **Parallelization**: Can Parallel: NO | Wave 3 | Blocks: Final Verification Wave | Blocked By: 4, 5, 14, 15

  **References** (executor has NO interview context — be exhaustive):
  - Pattern: `Packages/com.utj.charactercontroller/package.json` — package entry point for import.
  - Pattern: `Packages/com.utj.sceneloader/Samples/Menu-Sample.unity` — adjacent package sample layout reference.
  - Pattern: `Packages/com.utj.savedata/Samples/UISample.unity` — adjacent package sample/import surface reference.
  - Pattern: `Documentations/SystemInstallGuide.md` — install/setup expectations.
  - Test: `Packages/com.utj.charactercontroller/Tests/Utj.TinyCharacterController.Test.asmdef` — baseline assembly for full regression.

  **Acceptance Criteria** (agent-executable only):
  - [ ] A documented clean-import smoke scenario exists for Unity `2023.2.0f1` and uses `Packages/com.utj.charactercontroller` directly.
  - [ ] Repo-wide EditMode and PlayMode regressions pass after all supported-feature work is complete.
  - [ ] Blank-project smoke evidence is captured and linked from the package-facing verification doc/checklist.
  - [ ] The release-candidate checklist explicitly requires package surfaces, docs parity, sample import, and regression XML evidence.

  **QA Scenarios** (MANDATORY — task incomplete without these):
  ```
  Scenario: Full regression happy path
    Tool: Bash
    Steps: Run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform EditMode -testResults "Logs/editmode-regression.xml" -quit` and then `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/brethoffman/Git/Project_TCC" -runTests -testPlatform PlayMode -testResults "Logs/playmode-regression.xml" -quit`.
    Expected: Both commands exit 0 and produce XML result files with no new failures.
    Evidence: .sisyphus/evidence/task-16-full-regression.txt

  Scenario: Blank-project import smoke
    Tool: Bash
    Steps: Run `rm -rf /tmp/Project_TCC_import_smoke && "/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -createProject "/tmp/Project_TCC_import_smoke" -quit`; then write a `Packages/manifest.json` entry that points `com.utj.charactercontroller` to `file:/Users/brethoffman/Git/Project_TCC/Packages/com.utj.charactercontroller`; then run `"/Applications/Unity/Hub/Editor/2023.2.0f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/tmp/Project_TCC_import_smoke" -runTests -testPlatform PlayMode -testFilter "CharacterControllerImportSmokePlayModeTests" -testResults "/tmp/Project_TCC_import_smoke/Logs/import-smoke.xml" -quit`.
    Expected: Package imports successfully, the sample smoke tests pass, and `Logs/import-smoke.xml` exists.
    Evidence: .sisyphus/evidence/task-16-import-smoke.txt
  ```

  **Commit**: YES | Message: `test(charactercontroller): add import-ready release candidate verification` | Files: package verification docs/checklist, smoke tests, and related package sample validation files

## Final Verification Wave (MANDATORY — after ALL implementation tasks)
> 4 review agents run in PARALLEL. ALL must APPROVE. Present consolidated results to user and get explicit "okay" before completing.
> **Do NOT auto-proceed after verification. Wait for user's explicit approval before marking work complete.**
> **Never mark F1-F4 as checked before getting user's okay.** Rejection or user feedback -> fix -> re-run -> present again -> wait for okay.
- [ ] F1. Plan Compliance Audit — oracle
- [ ] F2. Code Quality Review — unspecified-high
- [ ] F3. Real Manual QA — unspecified-high (+ playwright if UI)
- [ ] F4. Scope Fidelity Check — deep

## Commit Strategy
- Use one commit per completed task slice.
- Foundation tasks (`1-5`) may be combined into two commits maximum if they touch the same package/docs surfaces.
- Runtime feature tasks (`6-14`) must each land as isolated commits with matching tests/docs/sample changes.
- Docs-only sweep (`15`) and release-candidate/import validation (`16`) should be separate final commits.
- Prefer `feat(charactercontroller): ...` for new runtime/public-package capabilities, `docs(charactercontroller): ...` for doc-only sweeps, and `test(charactercontroller): ...` only when a commit is exclusively test infrastructure.

## Success Criteria
- TCC exposes an explicitly documented, additive broad-action controller envelope rather than relying on implicit scene composition.
- Core sample-proven action features are available as reusable runtime modules with stable docs/tests/sample coverage.
- Net-new additions are limited to high-value general-purpose 3D capabilities that fit the current architecture.
- Importing `com.utj.charactercontroller` into a clean Unity `2023.2.0f1` project has a documented, agent-verifiable success path.
