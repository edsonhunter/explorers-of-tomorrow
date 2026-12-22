---
name: eot-step-pipeline
description: >-
  Orchestrates the mandatory 4-agent Explorers of Tomorrow engineering pipeline
  (eot-architect -> eot-unity-developer -> eot-code-reviewer -> eot-qa-engineer)
  with strict one-step-at-a-time cadence and the 6-part Owner Step Report.
  Activate whenever planning, implementing, refactoring, or fixing code in the
  Explorers of Tomorrow Unity project.
---

# Explorers of Tomorrow — 4-Agent Step-by-Step Engineering Pipeline

Use this skill whenever the user asks to design, implement, refactor, or fix any feature or bug in `Explorers of Tomorrow`. It enforces **Clean Architecture**, **SOLID**, **Unity 6 (`6000.3.8f1`) best practices**, and a **strict one-step-at-a-time delivery cadence**.

---

## Core Cadence Law: One Atomic Step Per Turn

1. **Never execute a multi-step roadmap in a single turn** unless the Owner explicitly commands batch execution.
2. Slice any request into atomic, independently verifiable steps (`Step 1`, `Step 2`, ...), and execute **ONLY the next single active step** through all four pipeline stages below.
3. After **Stage 4 (QA Gate)** passes for that single step, **STOP** and deliver the **Mandatory 6-Part Owner Step Report**, then wait for the Owner's review/approval before starting the next step.

---

## Pipeline Stages & Handoff Protocol

You can orchestrate the four specialized subagents sequentially via `invoke_subagent` (recommended for interactive control) or execute the automated multi-agent pipeline script [run_step_pipeline.py](./scripts/run_step_pipeline.py) via `run_workflow`.

```text
User Request / Approved Next Step
        │
        ▼
[Stage 1: eot-architect] ──► Single-Step Architecture Blueprint + Step Roadmap
        │
        ▼
[Stage 2: eot-unity-developer] ──► Implements ONLY Active Step + Unit Tests
        │
        ▼
[Stage 3: eot-code-reviewer] ──(CHANGES_REQUIRED)──► Loop back to eot-unity-developer
        │ (APPROVED)
        ▼
[Stage 4: eot-qa-engineer] ────(QA_GATE: FAIL)─────► Loop back to eot-unity-developer -> Reviewer -> QA
        │ (QA_GATE: PASS)
        ▼
[Stage 5: Cadence Controller (You)] ──► Deliver 6-Part Owner Step Report & Await Approval
```

### Stage 1 — Architecture (`eot-architect`)
Invoke `eot-architect` (`TypeName: "eot-architect"`, `Role: "Solution Architect"`):
- Pass the Owner's goal (or the current roadmap step) and ask for the **Full Step Roadmap** + the **Single-Step Architecture Blueprint** for the **single active step only**.
- If an architectural decision has major product/UX ambiguity that requires Owner choice *before* coding, pause here and ask the Owner via `ask_question`.

### Stage 2 — Implementation (`eot-unity-developer`)
Invoke `eot-unity-developer` (`TypeName: "eot-unity-developer"`, `Role: "Senior C# & Unity Developer"`):
- Pass `eot-architect`'s exact **Single-Step Architecture Blueprint** verbatim.
- Require clean SOLID C#, Unity 6 lifecycle safety, intact `.meta`/YAML GUIDs, deterministic NUnit tests under `Assets/ExplorersOfTomorrow/Tests/`, and a passing [verify-architecture.ps1](./scripts/verify-architecture.ps1) check.

### Stage 3 — Code Review Gate (`eot-code-reviewer`)
Invoke `eot-code-reviewer` (`TypeName: "eot-code-reviewer"`, `Role: "Architecture & Design Reviewer"`):
- Pass the active **Single-Step Architecture Blueprint** and `eot-unity-developer`'s summary.
- **Gate Rule:** If verdict is `CHANGES_REQUIRED` (any `BLOCKER` or `MAJOR` finding), send the exact findings back to `eot-unity-developer` (via `send_message` to reuse its context), then re-verify with `eot-code-reviewer` until `APPROVED`. (Max 3 fix iterations; if still blocked, stop and escalate to Owner.)

### Stage 4 — Quality Assurance Gate (`eot-qa-engineer`)
Invoke `eot-qa-engineer` (`TypeName: "eot-qa-engineer"`, `Role: "Unity QA & Regression Engineer"`):
- Have it execute [run-unity-qa.ps1](./scripts/run-unity-qa.ps1), audit Unity scene/prefab/ScriptableObject YAML object structure, test domain & gameplay edge cases, and add any missing regression tests under `Tests/`.
- **Gate Rule:** If verdict is `QA_GATE: FAIL`, route the reproduction details back to `eot-unity-developer` -> re-check `eot-code-reviewer` -> re-run `eot-qa-engineer` until `QA_GATE: PASS`.

### Optional Automated Execution via `run_workflow`
When running the full 4-stage single-step loop automatically via `run_workflow`, invoke:
- `ScriptPath`: `<workspace>/.agents/plugins/eot-engineering-pipeline/skills/eot-step-pipeline/scripts/run_step_pipeline.py`
- `Args`: `{"step_goal": "<exact goal for this single step>", "context": "<optional roadmap context>"}`

---

## Stage 5 — Mandatory 6-Part Owner Step Report

Once `eot-code-reviewer` returns `APPROVED` **and** `eot-qa-engineer` returns `QA_GATE: PASS`, present your response to the Owner using **all six sections** in [owner-step-report-template.md](./references/owner-step-report-template.md):

1. **What Changed** — Clickable `file://` links to every created/modified/deleted file and a concise summary of the implementation.
2. **Why** — Architectural reasoning, SOLID principles applied, and how `AGENTS.md` rules were upheld.
3. **Issues Found & Resolved** — Legacy bugs, architectural drift, review findings, or QA edge cases discovered and resolved during the step.
4. **Considerations for Owner** — Product/UX trade-offs, Unity Editor/Inspector actions (if any), or open choices needing Owner input.
5. **Suggested Commit Message** — Copy-pasteable Conventional Commit subject + bullet body.
6. **Next Step** — Exact scope of the single next step in the roadmap, explicitly pausing for Owner confirmation before proceeding.

