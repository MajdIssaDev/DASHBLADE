# Plan: [ID] [feature or fix name]

> Written by /plan-feature on the feature branch, before any code. The agent fills it in as the work goes; I approve it before implementation starts. Delete these \> lines when you're done.

- **Status:** Draft | Approved | In progress | Implemented | Reviewed
- **Approved:** [date, and my words quoted exactly, e.g. "approved"]
- **Branch:** `feature/[ID]-[kebab-name]` (fixes: `fix/[kebab-name]`, workflow and docs: `chore/[kebab-name]`)
- **Spec:** `Docs/Specs/[ID]-[kebab-name].md`

## Scope check

[The backlog row and HLD lines this comes from. Anything in an "Out of scope" list that it touches. Conflicts found: none / list.]

## Decisions

[Each decision I made during planning, with the date. Anything still open is marked [?] here and in the spec.]

## Tasks

### Task 1: [short name]

- **Criteria covered:** [spec criterion numbers]
- **Tests first:** [test class and method names; what each asserts; why each is red before the code exists; the compiling stubs they need (types and members with final signatures, no logic)]
- **Files:** [files to create or change]
- **Unity CLI steps:** [scene, prefab and asset changes as `unity command ...` calls, or "none"]
- **Check:** [the command that proves this task, and its expected result]
- **Not in this task:** [what waits for a later task]
- [ ] Done

## Intentional red tests

> Tests written before the code they test, while they are still red. They must compile (against stubs if needed) and fail on their assertions: a compile error is not a red test. One backticked full test name per bullet (for example `Dashblade.Tests.EditMode.DashRulesTests.Dash_StopsAtPillar`). The test hook reads this list: failing tests named here do not send the agent back at the end of a turn, but verification still counts as FAILED, so commit, push and pull request stay blocked. Remove each name as soon as its test passes. Leave the list empty otherwise.

## Verification log

[Filled in by /implement-feature and /debug-feature. First the base check (`run-tests.ps1 -Manual -Force` before any change). Then for each task: the red run (the `Verification FAILED` line and the names of the new tests that failed) and the green run, e.g. `run-tests.ps1 -Manual` → "Verification PASSED: compile clean, 452/452 Edit Mode tests passed". AI Play Mode checks are labelled "AI check". Criteria that need my eyes in Play Mode are listed as "for the developer".]

## Files outside the plan

[Any changed file the tasks don't list, with the reason. None is the goal.]

## Review

[Filled in by /review-feature: date, verification result, criteria coverage table, findings (severity, file:line, evidence, suggested fix), dropped findings with reasons, verdict.]

## Human verification

[Mine to write: what I checked in Play Mode and what I saw.]
