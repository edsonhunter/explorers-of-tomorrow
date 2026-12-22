"""
Explorers of Tomorrow — 4-Agent Single-Step Engineering Pipeline (`run_workflow` script)

Executes strictly ONE atomic step through:
  1. eot-architect       (Single-Step Architecture Blueprint)
  2. eot-unity-developer (SOLID C# & Unity 6 Implementation + NUnit Tests)
  3. eot-code-reviewer   (Architecture, SOLID & Product Design Review Gate + Fix Loop)
  4. eot-qa-engineer     (Compilation, Object Structure, Domain & Regression QA Gate + Fix Loop)

Usage via `run_workflow`:
  run_workflow(
      ScriptPath="<workspace>/.agents/plugins/eot-engineering-pipeline/skills/eot-step-pipeline/scripts/run_step_pipeline.py",
      Description="Execute one gated step of the Explorers of Tomorrow pipeline",
      Args={"step_goal": "...", "context": "..."}
  )
"""

import json

step_goal = (args.get("step_goal") or "").strip() if isinstance(args, dict) else ""
extra_context = (args.get("context") or "").strip() if isinstance(args, dict) else ""

if not step_goal:
    raise ValueError("Missing required Args['step_goal'] describing the single step to execute.")

BLUEPRINT_SCHEMA = {
    "type": "object",
    "properties": {
        "step_title": {"type": "string"},
        "roadmap_overview": {"type": "array", "items": {"type": "string"}},
        "architectural_rationale": {"type": "string"},
        "files_to_touch": {"type": "array", "items": {"type": "string"}},
        "contracts_and_design": {"type": "string"},
        "forbidden_shortcuts": {"type": "array", "items": {"type": "string"}},
        "acceptance_and_qa_criteria": {"type": "array", "items": {"type": "string"}},
        "owner_considerations": {"type": "array", "items": {"type": "string"}},
        "next_planned_step": {"type": "string"},
    },
    "required": [
        "step_title",
        "architectural_rationale",
        "files_to_touch",
        "contracts_and_design",
        "forbidden_shortcuts",
        "acceptance_and_qa_criteria",
        "owner_considerations",
        "next_planned_step",
    ],
}

IMPL_SCHEMA = {
    "type": "object",
    "properties": {
        "changed_files": {"type": "array", "items": {"type": "string"}},
        "tests_added_or_updated": {"type": "array", "items": {"type": "string"}},
        "implementation_summary": {"type": "string"},
        "issues_encountered": {"type": "array", "items": {"type": "string"}},
        "verify_architecture_passed": {"type": "boolean"},
    },
    "required": [
        "changed_files",
        "tests_added_or_updated",
        "implementation_summary",
        "issues_encountered",
        "verify_architecture_passed",
    ],
}

REVIEW_SCHEMA = {
    "type": "object",
    "properties": {
        "verdict": {"type": "string", "enum": ["APPROVED", "CHANGES_REQUIRED"]},
        "blocking_and_major_findings": {"type": "array", "items": {"type": "string"}},
        "minor_notes": {"type": "array", "items": {"type": "string"}},
        "review_summary": {"type": "string"},
    },
    "required": ["verdict", "blocking_and_major_findings", "minor_notes", "review_summary"],
}

QA_SCHEMA = {
    "type": "object",
    "properties": {
        "qa_gate": {"type": "string", "enum": ["PASS", "FAIL"]},
        "verification_summary": {"type": "string"},
        "added_regression_tests": {"type": "array", "items": {"type": "string"}},
        "defects_found": {"type": "array", "items": {"type": "string"}},
        "suggested_commit_message": {"type": "string"},
    },
    "required": [
        "qa_gate",
        "verification_summary",
        "added_regression_tests",
        "defects_found",
        "suggested_commit_message",
    ],
}

phase("1. Architecture Blueprint")
log(f"Architecting single step: {step_goal}")
blueprint = await agent(
    prompt=(
        f"Read AGENTS.md and produce the Single-Step Architecture Blueprint for ONLY this active step:\n"
        f"STEP GOAL: {step_goal}\n"
        f"ADDITIONAL CONTEXT: {extra_context or 'None'}\n\n"
        f"Ensure strict Clean Architecture (.asmdef boundaries), SOLID compliance, Unity 6 best practices, "
        f"and atomic scope."
    ),
    schema=BLUEPRINT_SCHEMA,
    role="Lead Solution Architect",
    type_name="eot-architect",
)
log(f"Blueprint ready: {blueprint['step_title']} ({len(blueprint['files_to_touch'])} target files)")

phase("2. Senior C# & Unity Implementation")
developer = agent(
    "You are the Senior C# & Unity 6 Developer for Explorers of Tomorrow. Obey AGENTS.md and .agents/rules/.",
    role="Senior Unity C# Developer",
    type_name="eot-unity-developer",
)
impl = await developer(
    prompt=(
        f"Implement ONLY this approved Single-Step Architecture Blueprint:\n"
        f"{json.dumps(blueprint, indent=2)}\n\n"
        f"Write clean SOLID C#, preserve Unity .meta/YAML GUIDs, include deterministic NUnit tests under Tests/EditMode, "
        f"and run verify-architecture.ps1 before finishing."
    ),
    schema=IMPL_SCHEMA,
)
log(f"Implementation complete: {len(impl['changed_files'])} files touched.")

phase("3. Code Review Gate")
reviewer = agent(
    "You are the independent Principal Code Reviewer for Explorers of Tomorrow.",
    role="Principal Code Reviewer",
    type_name="eot-code-reviewer",
)

max_review_rounds = 3
review = None
for attempt in range(1, max_review_rounds + 1):
    review = await reviewer(
        prompt=(
            f"Review round {attempt}/{max_review_rounds}.\n"
            f"Blueprint:\n{json.dumps(blueprint, indent=2)}\n\n"
            f"Developer summary:\n{json.dumps(impl, indent=2)}\n\n"
            f"Inspect git diff, newly created files, and run verify-architecture.ps1. "
            f"Return CHANGES_REQUIRED if ANY BLOCKER or MAJOR issue exists."
        ),
        schema=REVIEW_SCHEMA,
    )
    log(f"Review round {attempt} verdict: {review['verdict']}")
    if review["verdict"] == "APPROVED":
        break
    if attempt == max_review_rounds:
        raise RuntimeError(
            "Code Review Gate blocked after 3 iterations: "
            + "; ".join(review["blocking_and_major_findings"])
        )
    impl = await developer(
        prompt=(
            f"Address ALL BLOCKER and MAJOR findings from eot-code-reviewer without expanding step scope:\n"
            f"{json.dumps(review['blocking_and_major_findings'], indent=2)}"
        ),
        schema=IMPL_SCHEMA,
    )

phase("4. Quality Assurance & Regression Gate")
qa_agent = agent(
    "You are the Unity 6 Quality Assurance & Regression Engineer for Explorers of Tomorrow.",
    role="Unity QA Engineer",
    type_name="eot-qa-engineer",
)

max_qa_rounds = 2
qa_result = None
for qa_attempt in range(1, max_qa_rounds + 1):
    qa_result = await qa_agent(
        prompt=(
            f"QA round {qa_attempt}/{max_qa_rounds} for step '{blueprint['step_title']}'.\n"
            f"Acceptance criteria:\n{json.dumps(blueprint['acceptance_and_qa_criteria'], indent=2)}\n"
            f"Changed files:\n{json.dumps(impl['changed_files'], indent=2)}\n\n"
            f"Run run-unity-qa.ps1, inspect Unity scene/prefab/ScriptableObject YAML wiring, check domain & gameplay "
            f"edge cases, add missing NUnit regression tests under Tests/ if needed, and return PASS or FAIL."
        ),
        schema=QA_SCHEMA,
    )
    log(f"QA round {qa_attempt} gate: {qa_result['qa_gate']}")
    if qa_result["qa_gate"] == "PASS":
        break
    if qa_attempt == max_qa_rounds:
        raise RuntimeError("QA Gate FAILED after 2 iterations: " + "; ".join(qa_result["defects_found"]))

    impl = await developer(
        prompt=(
            f"Fix ALL defects/regressions reported by eot-qa-engineer:\n"
            f"{json.dumps(qa_result['defects_found'], indent=2)}"
        ),
        schema=IMPL_SCHEMA,
    )
    review = await reviewer(
        prompt=(
            f"Re-verify developer fixes for QA defects:\n{json.dumps(qa_result['defects_found'], indent=2)}\n"
            f"Updated developer summary:\n{json.dumps(impl, indent=2)}"
        ),
        schema=REVIEW_SCHEMA,
    )
    if review["verdict"] != "APPROVED":
        raise RuntimeError(
            "Post-QA fix failed Code Review Gate: " + "; ".join(review["blocking_and_major_findings"])
        )

del reviewer
del qa_agent
del developer

phase("5. Step Complete — Owner Cadence Report Payload")
final_payload = {
    "step_title": blueprint["step_title"],
    "what_changed": {
        "files": impl["changed_files"],
        "tests": list(dict.fromkeys(impl["tests_added_or_updated"] + qa_result["added_regression_tests"])),
        "summary": impl["implementation_summary"],
    },
    "why": blueprint["architectural_rationale"],
    "issues_found_and_resolved": impl["issues_encountered"] + review["minor_notes"] + qa_result["defects_found"],
    "considerations_for_owner": blueprint["owner_considerations"],
    "suggested_commit_message": qa_result["suggested_commit_message"],
    "next_step": blueprint["next_planned_step"],
    "qa_verification": qa_result["verification_summary"],
    "tokens_spent": tokens_used(),
}
print(json.dumps(final_payload, indent=2))

