---
name: review-feature
description: Independently review a finished DASHBLADE branch against its spec, plan and CLAUDE.md, using a fresh reviewer that has not seen the implementation conversation. Verification must pass before the verdict can be positive. Use when the developer runs /review-feature after /implement-feature or /debug-feature.
argument-hint: <plan ID, e.g. F09>
disable-model-invocation: true
---

# /review-feature $ARGUMENTS

## Responsibility

Find what is wrong with the branch before the developer spends Play Mode time or a pull request on it. Report only; never fix during the review.

## Inputs

- `$ARGUMENTS`: the plan ID. The plan (status `Implemented`), its spec, `CLAUDE.md`, and the checklist `${CLAUDE_SKILL_DIR}/review-checklist.md`.
- The change: `git diff main...HEAD`, plus uncommitted and untracked files.

## Procedure

1. **Collect.** Record the branch, `git log main..HEAD --oneline`, `git status --porcelain` and `git diff main...HEAD --stat`. No changes: stop.
2. **Verify first.** Run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/run-tests.ps1 -Manual` and keep its output: exit 0 = PASSED, 1 = FAILED, 2 = NOT RUN. Any test still listed under `## Intentional red tests` also means FAILED.
3. **Independent reviewer.** Start one subagent (general-purpose, Opus). Give it only:
   - the paths of the spec, the plan, `CLAUDE.md` and the checklist;
   - how to see the change: `git diff main...HEAD`, `git status --porcelain`, and reading untracked files;
   - these instructions: review against every checklist section; every finding needs evidence (a quote from the code, command output, or reasoning about specific lines) and `path:line`; rate each one blocker, should-fix or nit; write "no findings" for a section with none; do not edit any file.

   Give it no chat history, no implementer report and no opinion of your own.
4. **Check every finding** against the code. Keep the confirmed ones. Drop false positives with a one-line reason; the report shows them. Add anything the reviewer missed, labelled as your own finding.
5. **Coverage table.** Map every acceptance criterion to the tests or Play Mode check that cover it, with the result (test output, an "AI check" from the plan, or "for the developer"). A criterion nothing covers is a should-fix finding.
6. **Break it on purpose (optional).** ⏸ Offer to break one rule the tests should guard (for example, invert one condition), run the tests, show them turn red, then restore the code exactly. Only with the developer's yes.
7. **Write the review** into the plan's `## Review` section: date, verification line, coverage table, findings (severity, `path:line`, finding, evidence, suggested fix), dropped findings with reasons, verdict.
8. **Verdict.**
   - `Ready for human verification`: verification PASSED for the current files and no blockers remain.
   - `Changes needed`: a blocker, or should-fix items the developer wants fixed first.
   - `Not verifiable`: verification FAILED or NOT RUN. Never `Ready` in this case.
9. ⏸ **Present** the verdict and findings. The developer chooses what to fix. Fixes follow /implement-feature's steps (tests first) or /debug-feature, then a new review of the changed parts. Set the plan to `Status: Reviewed` once the verdict is `Ready`.
10. Update the Dev Log entry (/devlog).

## Outputs

- The plan's `## Review` section, filled in.
- A short report: verdict, verification line, findings by severity with `path:line`, coverage gaps, and the decisions the developer needs to make.

## Don't

- Fix anything during the review, or let the reviewer edit files.
- Report a finding without evidence and `path:line`.
- Give a `Ready` verdict while verification is FAILED or NOT RUN.
- Treat the implementer's report as evidence.
- Review code outside the branch diff, except to check how the change uses existing code.
- Commit, push or open a pull request.

## Human checkpoints

- ⏸ Break it on purpose, only with a yes.
- ⏸ Which findings to fix.
- ⏸ After `Ready`: the developer's own Play Mode check, then a separate yes for each of commit, push and pull request. The pull request body is `.github/pull_request_template.md`, filled from the plan (criteria, verification log, review) with the developer's own Play Mode results left for them.
