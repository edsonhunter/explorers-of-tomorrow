# Mandatory Owner Step Report Template

Present this exact 6-section report after **every single completed step** (once both `eot-code-reviewer` approves and `eot-qa-engineer` passes) and **pause for Owner feedback** before starting the next step:

```markdown
## Step <N>: <Concise Step Title>

### 1. What Changed
- Created / Modified / Deleted:
  - [FileName.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/ExplorersOfTomorrow/Scripts/...) — <concise summary of change>
- Tests Added / Updated:
  - [FileNameTests.cs](file:///d:/Trabalho/Projetos/Unity/explorers-of-tomorrow/Assets/ExplorersOfTomorrow/Tests/...) — <scenarios verified>

### 2. Why
- **Architectural & SOLID Rationale:** <how the change respects Domain/Application/Infrastructure/Presentation boundaries and which SOLID principles (SRP, OCP, LSP, ISP, DIP) were applied>
- **Rules & Product Alignment:** <how Unity 6 lifecycle safety, theme/localization, and gameplay design rules were upheld>

### 3. Issues Found & Resolved
- <bugs, architectural drift, review findings, or QA edge cases caught and resolved during this step — or "None beyond planned scope.">

### 4. Considerations for Owner
- <Unity Editor/Inspector actions if any, product/UX trade-offs, or architectural choices needing Owner confirmation>

### 5. Suggested Commit Message
```text
<type>(<scope>): <imperative summary under 72 chars>

- <key change 1>
- <key change 2>
- <verification / tests summary>
```

### 6. Next Step
- **Planned Step <N+1>:** <exact atomic scope of the next step and expected outcome>
- *Awaiting your approval (or adjustments) before starting Step <N+1>.*
```

