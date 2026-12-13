---
name: implement-feature
description: Build one approved DASHBLADE plan task by task, tests first, on its feature branch, with compile and Edit Mode test evidence for every task. Use when the developer runs /implement-feature with the ID of a plan whose status is Approved.
argument-hint: <plan ID, e.g. F09>
disable-model-invocation: true
---

# /implement-feature $ARGUMENTS

## Responsibility

Implement the approved plan for `$ARGUMENTS` and prove that it compiles and passes its tests. Nothing beyond the plan.

## Inputs

- `$ARGUMENTS`: the ID in the plan's file name.
- `Docs/Plans/<ID>-*.md` with `Status: Approved`, its spec, and `CLAUDE.md`.

Verification command (used below): `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/run-tests.ps1 -Manual`. It compiles, runs every Edit Mode test, records the result, and prints `Verification PASSED`, `FAILED` or `NOT RUN` with the reason (exit code 0, 1 or 2). While nothing under `Assets/`, `ProjectSettings/` or `Packages/` differs from `main` it only prints "nothing to verify"; add `-Force` to verify anyway.

## Procedure

1. **Preflight.** Stop and report if any check fails.
   1. The plan says `Status: Approved` with the developer's words. Not approved: tell them to finish /plan-feature.
   2. The current branch is the plan's branch, not `main`.
   3. `unity command editor status --json` shows `"status":"ready"` and `"playMode":"stopped"`.
   4. Run the verification command with `-Force` (a new branch has no Unity changes yet, so without it nothing is checked). Not `Verification PASSED`: stop. Don't build on a broken base; suggest /debug-feature. Copy the result line into the plan's verification log as the base check.
2. Set the plan to `Status: In progress`.
3. **For each task, in order:**
   1. **Tests first.** Start with compiling stubs for anything the tests use that doesn't exist yet: the new types and members with their final signatures, bodies that only return a default or do nothing, and no logic. A test that doesn't compile is not a red test: the whole project stops compiling and no test runs. Then write the task's Edit Mode tests and run them. They must compile and fail on their assertions, for the reason the plan gives. List each red test as a backticked full name under `## Intentional red tests` in the plan, copy the `Verification FAILED` line and the red test names into the plan's verification log (the reviewer checks red before green there), and say in your reply that they are intentionally red.
   2. **Rules.** Replace the stubs with the plain C# rule code (namespace `Dashblade.<Area>`) until those tests pass. Never change a test to make it pass. If a test looks wrong, stop and ask.
   3. **Wrapper.** Keep the MonoBehaviour thin: it reads its ScriptableObject config, passes Unity events to the rule, and raises C# events for the UI.
   4. **Config.** New tuning numbers go into the config class. Set asset values with `unity command component set_field`, never by editing the `.asset` file.
   5. **Scenes and prefabs** change through `unity command` only (create objects, add components, set fields, save the scene). If no command fits, stop and list the manual steps for the developer.
   6. **Compile.** The compile hook runs after every C# edit. Fix each error it reports before moving on (this includes step 1: stubs keep the tests compiling).
   7. **Green.** Remove the task's names from `## Intentional red tests`, then run the verification command. It must print `Verification PASSED`. Copy that line into the plan's verification log.
   8. Tick the task in the plan, and update the Dev Log (/devlog).
4. **Delegating (optional, for large tasks).** Give a task to one subagent (Opus, high effort) with the plan path, the task number and this skill's rules. Only one agent works in the Unity Editor at a time. When it returns, read its whole diff and run step 3.7 yourself: its report is not evidence.
5. **AI Play Mode checks.** Where a command can check a criterion (enter Play Mode, read fields, read console errors), do it, then stop Play Mode. Log the result in the plan as "AI check". Never claim that a feel or visual criterion passed: list it for the developer.
6. **Scope check.** Compare `git status --porcelain` and `git diff main...HEAD --stat` with the plan. Every changed file must be in the plan. Revert anything else, or list it under `## Files outside the plan` with the reason.
7. Set the plan to `Status: Implemented`. Report as `CLAUDE.md` asks (files, scene objects and assets, how each criterion is met, what to test in Play Mode), with the verification line. Recommend /review-feature.

## Outputs

- Code, tests and Unity changes for every task, uncommitted, on the feature branch.
- The plan with tasks ticked, verification log filled, status `Implemented`.
- The final report, including the exact verification result.

## Don't

- Start without an approved plan, or on `main`.
- Edit, skip, delete, `[Ignore]` or weaken a test (looser tolerance, removed assertion) to make it pass.
- Edit `.unity`, `.prefab`, `.asset`, `.meta` or other serialized files as text. The guard hook blocks it; never work around it.
- Put tuning numbers in MonoBehaviour fields, use `Find*`, singletons, tags or names to find objects, or reference UI from game code.
- Use legacy `UnityEngine.Input`, `Rigidbody2D.velocity` or `drag`.
- Recompile or run tests while the Editor is in Play Mode.
- Add anything the plan doesn't list. Suggest it at the end instead.
- Call the work done while verification is FAILED or NOT RUN. Say which, and why.
- Commit, push or open a pull request.

## Human checkpoints

- ⏸ Any design question or gap in the plan: stop, offer options, wait.
- ⏸ Any test that looks wrong.
- ⏸ Unity steps no CLI command can do.
- ⏸ The final report: the developer checks the feature in Play Mode.
