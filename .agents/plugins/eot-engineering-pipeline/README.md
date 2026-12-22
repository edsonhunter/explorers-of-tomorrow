# Explorers of Tomorrow — Engineering Pipeline Plugin

Workspace plugin enforcing **Clean Architecture**, **SOLID principles**, **Unity 6 (`6000.3.8f1`) best practices**, and a **strict one-step-at-a-time delivery cadence** for *Explorers of Tomorrow*.

## Included Components

### 1. Specialized Subagents (`agents/`)
- **`eot-architect`** (*read-only*): Audits architectural impact against `AGENTS.md` and `.asmdef` boundaries, slices requests into atomic steps, and produces the **Single-Step Architecture Blueprint**.
- **`eot-unity-developer`** (*Senior C# & Unity 6 Engineer*): Implements strictly one approved step at a time with OOP/SOLID craftsmanship, DOTween/lifecycle safety, bilingual localization (PT-BR & EN), intact `.meta`/YAML GUIDs, and deterministic NUnit unit tests.
- **`eot-code-reviewer`** (*read-only gate*): Independently reviews `git diff` across 5 pillars (Clean Architecture, SOLID/C#, Unity Lifecycle/Performance, Product Design/UX, and Scope/Tests). Blocks on any `BLOCKER` or `MAJOR` finding.
- **`eot-qa-engineer`** (*QA & Regression Gate*): Executes static architecture checks, MSBuild/Unity C# compilation, NUnit EditMode/PlayMode suites, YAML GUID/object-structure checks, and domain/gameplay edge-case regression tests.

### 2. Orchestration Skill (`skills/eot-step-pipeline/`)
- **`SKILL.md`**: Coordinates the 4-stage gated loop (`eot-architect` -> `eot-unity-developer` -> `eot-code-reviewer` -> `eot-qa-engineer`) and stops after **each single step** to present the 6-part Owner Step Report.
- **`scripts/verify-architecture.ps1`**: Fast static verifier checking `.asmdef` layer contracts, zero Unity leaks in `Domain`/`Application`, `Presentation -> Infrastructure` freeze, banned legacy anti-patterns, DOTween `.SetLink` safety, SRP class-size ceilings, and `.meta` parity.
- **`scripts/run-unity-qa.ps1`**: Automated QA gate running `verify-architecture.ps1`, compiling all 5 C# assemblies via Visual Studio `MSBuild.exe`, and executing headless Unity NUnit tests (or live `Editor.log` compiler verification when Unity Editor holds `Temp/UnityLockfile`).
- **`scripts/run_step_pipeline.py`**: Python workflow script for `run_workflow` automating the full 4-agent single-step execution loop with review and QA fix retries.

