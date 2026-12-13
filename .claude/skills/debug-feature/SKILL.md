---
name: debug-feature
description: Find and fix one DASHBLADE bug with the Lesson 6 method (reproduce, isolate, hypothesize, fix, verify), with evidence before any fix and a failing test before any code change. Use when the developer runs /debug-feature with a description of what goes wrong.
argument-hint: <what goes wrong, e.g. "dash passes through pillars">
disable-model-invocation: true
---

# /debug-feature $ARGUMENTS

## Responsibility

Turn one reported problem into a cause proven by evidence and the smallest fix, guarded by a test that failed before the fix.

## Inputs

- `$ARGUMENTS`: the developer's description of the problem.
- Any evidence they give (steps, console output, screenshots), the spec that defines the expected behaviour, and `CLAUDE.md`.

Verification command: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/run-tests.ps1 -Manual` (prints `Verification PASSED`, `FAILED` or `NOT RUN`).

## Procedure

1. **Reproduce.**
   1. Write the bug report: steps; expected (quote the spec line); actual; how often (always, or 1 in N).
   2. Collect evidence: the first error in full (`unity command console get --level error --tail 50`), related log lines, the state the developer saw.
   3. Reproduce it yourself without changing any file, where a command can: the steps in Play Mode through the Unity CLI (stop Play Mode after).
   4. Before writing any file: on `main`, ⏸ ask to create `fix/<kebab-name>` from an up-to-date `main` (as in /plan-feature step 3). Then record the bug report in `Docs/Plans/fix-<kebab-name>.md` from `Docs/Plans/PLAN-template.md`.
   5. If Play Mode can't show it, reproduce it on the fix branch with a minimal Edit Mode test of the rule.
   6. Not reproduced and no evidence: stop. Ask for exact steps or console output. Propose no fix.
2. **Isolate (read only).** Narrow it to the smallest piece: which rule class, wrapper, config value or frame. Read the code paths involved and their recent history (`git log -p -- <file>`). Change nothing in this step.
3. **Hypothesize.** List up to 3 possible causes, most likely first. For each, give the evidence for and against it and the quickest check that would confirm or rule it out (a log line, a field read, a small test). ⏸ The developer picks the check. Run it and show the output. Repeat until evidence confirms one cause.
4. **Fix.**
   1. Write an Edit Mode test that fails because of the confirmed cause. It must compile against the existing code and fail on its assertion; if it needs a member that doesn't exist yet, add a compiling stub first (final signature, no logic). Run it, show it red for the right reason, list it under `## Intentional red tests` in the plan, and copy the `Verification FAILED` line and the test name into the plan's verification log. ⏸ Show the red result before changing any code.
   2. Make the smallest change that turns it green.
   3. Remove the test from `## Intentional red tests`.
5. **Verify.**
   1. Run the verification command. It must print `Verification PASSED`; show the line and copy it into the plan's verification log.
   2. Repeat the original reproduction and show the result.
   3. List Play Mode checks for the developer: the original steps, plus nearby behaviour the change could affect.
   4. Name other symptoms the same cause could produce, and whether this fix covers them.
   5. Performance bugs: measure before and after the same way (same scene, steps and tool) and show both numbers.
6. **Stop rule.** Two fixes in a row didn't work: stop. Report what was tried and what was learned. ⏸ Recommend undoing the attempts (`git restore`, only with the developer's yes) and a fresh session that starts from the bug report.
7. Update the Dev Log entry (/devlog), then recommend /review-feature for the fix.

## Outputs

- The bug report, the confirmed cause with its evidence, the red-then-green test, the fix, and the verification line, recorded in the fix plan.
- A list of Play Mode checks for the developer.

## Don't

- Propose or write a fix before evidence confirms the cause.
- Change game code while reproducing, isolating or hypothesizing. (A reproduction test on the fix branch is allowed.)
- Edit, skip or weaken an existing test.
- Fix several things at once, or refactor "while I'm here".
- Hide the symptom (catch-all, extra null guard, clamp) instead of fixing the cause.
- Commit, push or open a pull request.

## Human checkpoints

- ⏸ Creating the fix branch.
- ⏸ Which check to run for the hypotheses.
- ⏸ The red test, before any code changes.
- ⏸ Undoing failed attempts after the stop rule.
