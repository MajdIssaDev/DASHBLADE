# Plan: HW03 Phase 1 · Agentic development workflow

- **Status:** Merged (PR #1, merged by me on 2026-12-13, merge commit `70a161f`). Committed with my approval on 2026-12-13 ("Commit the working tree changes with a sensible message."); push and pull request each had their own yes
- **Approved:** 2026-12-13, "With those corrections, proceed with Phase 1 on chore/hw03-workflow."
- **Branch:** `chore/hw03-workflow` (from `main` at `c700e25`)
- **Spec:** none. Workflow work for Home Assignment 03, defined by the approved Phase 1 proposal and my five final corrections (quoted in `Docs/DevLog.md`, Session 4).

## Scope check

Home Assignment 03 asks for a fixed workflow in CLAUDE.md (plan → implement → review → pull request), three reusable skills (plan, implement, review), one more custom skill or project tool, and human approval of every commit and merge. Phase 1 builds the workflow only. F09 Dash Impact Polish and run-length tuning come after Phase 1 and are not part of this branch.

Conflict found: `Docs/HLD.md` and `Docs/Backlog.md` use "F11" for "Excluded expansions", while `Docs/Specs/F11-pause-menu.md` uses it for the pause menu. Decision below.

## Decisions

All from my messages on 2026-12-13:

- Workflow: Planning → Human approval → Feature branch → Implementation → Verification → Independent review → Human verification → Approved commit → Pull request → Human merge.
- Skills: /plan-feature, /implement-feature, /review-feature, and /debug-feature as the custom skill (Lesson 6 method). /devlog is a convenience skill and is not counted.
- The four development skills keep `disable-model-invocation: true`; /devlog may be invoked automatically.
- The feature branch is created before the spec and plan files are written; implementation waits for my explicit plan approval.
- Hooks: protect Unity serialized files (PreToolUse), check compilation after code changes (PostToolUse), run tests before the work counts as complete (Stop). No infinite Stop loops; failed or skipped checks are never silent.
- Verification that fails or can't run is marked FAILED or NOT RUN, and the feature can't advance to a positive review or a pull request until it passes. Intentional red tests are allowed but must be named. The AI added a fourth hook for this: a gate that blocks commit, push and pull request creation while verification has not passed (my correction 3: "Do not allow the feature to advance to a successful review or pull request until the required verification passes").
- Separate explicit approval for every commit, push and pull request creation; I perform all merges.
- Keep F11 as the pause menu and fix the HLD and Backlog instead of the spec.

## Acceptance criteria

1. Branch `chore/hw03-workflow` starts at `c700e25`; `main` is unchanged.
2. Only Phase 1 files change: nothing under `Assets/`, `ProjectSettings/` or `Packages/`. All Edit Mode tests pass (444/444).
3. CLAUDE.md states the 10-step workflow, the permanent Dev Log rule, the verification gate, separate approvals for commit, push and pull request, and that I merge. Existing rules stay, except the old git rule it replaces.
4. Five skills exist. The four development skills set `disable-model-invocation: true`; /devlog doesn't. Each has Responsibility, Inputs, Procedure, Outputs, Don't and Human checkpoints. /plan-feature creates the branch before writing files; /implement-feature refuses an unapproved plan; /debug-feature requires evidence before a fix and a red test before code changes; /review-feature uses a fresh reviewer, covers correctness, performance, security, maintainability, scope and test quality, and requires evidence and `path:line` for every finding.
5. The plan template and the pull request template exist, and the skills point to them.
6. Guard hook: blocks Edit and Write on Unity serialized files and the verification record; allows `.cs` and docs; blocks shell commands that write, copy, move or delete those files; allows reads, git and `unity command` calls; blocks the call when its input is missing or broken.
7. Compile hook: a compile error comes back to the agent with file, line and CS code; a clean compile is silent; non-C# edits are skipped; Editor closed or in Play Mode is reported as NOT RUN.
8. Test hook: a failing test stops the agent once, naming the test; the retry ends with a visible warning instead of a loop; no Unity changes exits quickly; Editor closed or in Play Mode is reported as NOT RUN; failing tests listed as intentional red don't stop the agent, but verification stays FAILED.
9. Verification gate: commit, push and pull request creation are blocked while verification has not PASSED for the current files; docs-only changes are not blocked.
10. No hook can loop forever or pass silently.
11. Hook timings and the `if` filter behaviour are measured and reported.
12. `.claude/settings.json` is valid JSON, keeps the 49 existing permission rules, and adds exactly the listed rules and hooks.
13. The F11 conflict is fixed in the HLD and Backlog; no spec file changes.
14. Throwaway test files are removed; the final `git status` shows only Phase 1 files.
15. The Dev Log entry is truthful, and my own fields stay TODO.
16. No commit, push or pull request without my separate yes for each; no merge by the agent.

## Tasks

### Task 1: Hooks

- **Criteria covered:** 6–11
- **Tests first:** hook scripts are tested by piping recorded JSON inputs into them (allowed and blocked cases, Editor closed, Play Mode), then live in this session after `settings.json` is updated.
- **Files:** `.claude/hooks/HookCommon.ps1`, `guard-unity-files.ps1`, `check-compile.ps1`, `run-tests.ps1`, `gate-verification.ps1`; after the review (T1): `.claude/hooks/tests/hook-cases.json`, `run-hook-tests.ps1`, `README.md`
- **Unity CLI steps:** none (a throwaway test file is created and then deleted with `unity command asset delete`)
- **Check:** every recorded case gives the expected decision; timings recorded below.
- **Not in this task:** permission rules (Task 4).
- [x] Done

### Task 2: Skills and templates

- **Criteria covered:** 4, 5
- **Tests first:** none (documents).
- **Files:** `.claude/skills/{plan-feature,implement-feature,review-feature,debug-feature,devlog}/SKILL.md`, `.claude/skills/review-feature/review-checklist.md`, `Docs/Plans/PLAN-template.md`, `.github/pull_request_template.md`, this plan.
- **Unity CLI steps:** none
- **Check:** frontmatter and section review; the skills appear in the slash-command menu of a new session.
- **Not in this task:** using the skills on a feature (F09, after Phase 1).
- [x] Done

### Task 3: CLAUDE.md and docs

- **Criteria covered:** 3, 13, 15
- **Tests first:** none (documents).
- **Files:** `CLAUDE.md`, `Docs/HLD.md`, `Docs/Backlog.md`, `Docs/DevLog.md`
- **Unity CLI steps:** none
- **Check:** read-through; `git diff` shows only the intended lines.
- **Not in this task:** other documentation drift (suggested at the end).
- [x] Done

### Task 4: Permissions and hook registration

- **Criteria covered:** 9, 11, 12, 16
- **Tests first:** none (configuration).
- **Files:** `.claude/settings.json`
- **Unity CLI steps:** none
- **Check:** JSON parses; rule counts; live hook checks in this session.
- **Not in this task:** GitHub branch protection (my setting to change).
- [x] Done

### Task 5: Verification and independent review

- **Criteria covered:** 1, 2, 10, 14, 16
- **Tests first:** none.
- **Files:** this plan (verification log, review).
- **Unity CLI steps:** none
- **Check:** full verification, live hook checks, review by a fresh subagent.
- **Not in this task:** commit, push, pull request (each needs my yes).
- [x] Done

## Intentional red tests

## Verification log

AI checks, 2026-12-13, hook scripts run directly with recorded JSON inputs (Unity Editor open on port 7800, Play Mode stopped unless stated):

- Guard: 24 of 24 cases gave the expected decision, including blocked edits to `.unity`, `.prefab`, `.asset`, `.meta`, `.scenetemplate` and the verification record; blocked `sed -i`, `Set-Content`, `tee`, redirects, `rm`, `asset write_text`, Python `os.remove`; allowed `.cs`, `.md`, `git diff`, `git restore`, `grep`, `Get-Content`, `component set_field`; denied empty and malformed input. About 1.6 s per call, of which about 1.1 s is Windows PowerShell 5.1 starting.
- Compile hook: clean C# and asmdef edits silent (about 6.4 s); planted error reported as `Assets\_Game\Tests\EditMode\HookProbeTests.cs(9,59): error CS0029: ...`; an unchanged broken state still reported as FAILED; the fix after a failed compile passes (about 15.9 s including Unity's reload); Markdown and `.asset` edits skipped (about 1.8 s); Editor unreachable (test port 1) reported as NOT RUN (about 7.6 s, about 4 s of it the CLI's own search for an Editor); Play Mode reported as NOT RUN without recompiling.
- Test hook: no Unity changes exits in about 2 s; planted passing test gives "Verification PASSED: compile clean, 445/445 Edit Mode tests passed" (33.7 s with import and reload, 11.2 s after); repeat with the same files reuses the record (2.3 s); planted failing test stops the agent with the test name and message; the retry (`stop_hook_active` true) ends with a WARNING instead of a block; the same failing test listed under "Intentional red tests" gives a notice without a block, and the gate still refuses a commit; compile error gives FAILED with the error line; Play Mode gives NOT RUN (exit 2).
- Gate: with no Unity changes, commit, push and `gh pr create` are allowed; with unverified or failed Unity changes all three are blocked with the recorded state; after PASSED for the same files all three are allowed.
- Problems found and fixed during these checks: the Unity CLI waits for stdin to close; a helper process the CLI starts outlives it by about 2 s and holds every pipe it inherited, which first made each call take about 2.7 s instead of about 0.9 s; the CLI reports "Editor not running" with exit code 0 (the JSON envelope is now read); after a failed compile Unity briefly reports a stale `compilationFailed: true`, which first produced a false FAILED (a result now counts only when the flags agree); the fingerprint is taken after compiling so Unity's new `.meta` files are included.

AI checks, 2026-12-13, live in this session after `settings.json` registered the hooks (the hooks firing on the agent's own tool calls):

- Guard: Write to `Docs/_hookprobe/probe.unity` blocked; Bash `sed -i ... probe.unity` blocked; PowerShell `Set-Content ... probe.prefab` blocked; no probe file was created; an unrelated `echo` ran normally. This confirms that the mid-pattern `if` filters `Bash(*.unity*)` and `PowerShell(*.prefab*)` work.
- Compile hook: the first live run was refused by Claude Code ("stdio went quiet before end-of-stream ... refusing to honor the suspect capture") and, with `onFailure: block`, became a block. Cause: the Unity CLI helper had inherited the hook's own stdout and kept it open after the hook exited. Fix: the hooks now start the Unity CLI through `cmd.exe` launched with ShellExecute (no handles passed on), with stdin from NUL and output to files in `Library/ClaudeHooks/run/`. After the fix: a compile error came back as `Assets\_Game\Tests\EditMode\HookProbeTests.cs(8,41): error CS0029: ...`, and removing it passed silently.
- Gate: `git commit --dry-run` (Bash) and `git push --dry-run` (PowerShell) were both blocked while the probe test failed.
- Test hook: ending a turn with the failing probe test sent the agent back once with "Verification FAILED: 1 of 445 Edit Mode tests fail" and the test's name and message.
- Clean-up: the probe test was deleted with `unity command asset delete` (file and `.meta`). Then `unity command test run --mode editor --json`: 444 passed, 0 failed, exit 0, 9 s; `run-tests.ps1 -Manual`: no Unity changes compared with `main`; `git status` lists only Phase 1 files.
- Known limits of the guard (final, accepted by my decision on 2026-12-13: "This is the final guard-hardening iteration. Evaluate it against the original Lesson 7 objectives rather than adversarial shell security."):
  - What it is for: stopping the agent from editing serialized files and the verification record as text, in the forms an agent uses in normal work, and pointing it to the Unity CLI. It is one layer next to the CLAUDE.md rule, Claude Code's permission prompts and my review; it is not a sandbox against deliberate bypasses.
  - Not checked, because the command names no protected file (the `if` filters only run the guard for `.unity`, `.prefab`, `.asset`, `.meta` or `ClaudeHooks`): deleting or moving a whole folder (`rm -rf Assets/_Game/Prefabs/Old`, `Remove-Item -Recurse ...`), a glob without an extension (`sed -i ... Config/*`), a script written to disk and then run (`python tools/fix_assets.py`), and shell commands on the other serialized types (`.mat`, `.anim`, ...), which are blocked only for the Edit and Write tools.
  - Refused although harmless, when the command names a protected file: anything on more than one line (here-documents, PowerShell here-strings, so multi-line commit messages: use `git commit -F <file>`, several `-m`, or `gh pr create --body-file <file>`, as the block message says); non-ASCII characters (an em dash or emoji in a message); `$` other than `$null`, backticks, `#`, `<`, brackets and braces outside quotes (`(gci ...).Count`, `[ -f x ]`, `$p = ...`); programs not on the read-only list (`sed -n`, `awk`, `sort`, `uniq`, `xargs`, `less`, `sleep`, `timeout`, `python`, `node`, `gh`, `ForEach-Object`, `Group-Object`); `git -c`, `git grep`, `git stash`, `git rm --cached`, `git fetch`/`pull`/`push`; a redirect into a temporary file with a protected extension; and `com.unity.` package names, which look like `.unity`. Each has a working form: the Read or Grep tool, a simple read command, or running the rest separately.
  - The gate's fingerprint covers the working tree, not exactly what is staged (review nit C5, not fixed). The gate's `if` filters also fire on read-only commands that merely contain the text `git ... commit`, `git ... push` or `gh ... pr ... create` (for example a `grep` for that text) and deny them while Unity changes are unverified. Under heavy parallel load the gate once failed closed (its error branch) on such read-only commands; rerunning works.

AI checks, 2026-12-13, after the review fixes:

- Recorded cases (`.claude/hooks/tests/run-hook-tests.ps1`): 48 of 48 as expected (45 guard cases, 3 compile-hook cases), about 1.7 s per guard case. The first run found 2 misses in the new guard (a redirect with a space before the path); fixed, then 48 of 48.
- The reviewer's own 17 guard inputs (kept outside the repository), run against the new guard: all 7 former bypasses blocked, the `rg -n "move"` read allowed, every other answer unchanged.
- Base check: `run-tests.ps1 -Manual -Force` on this branch with no Unity changes: "Verification PASSED: compile clean, 444/444 Edit Mode tests passed (12.2 s)". Without `-Force` it still says there is nothing to verify.
- Skipped test: a throwaway `HookProbeTests.cs` with one passing and one `[Ignore]`d test (compile hook silent); `run-tests.ps1 -Manual` gave "Verification FAILED: 1 of 446 Edit Mode tests were skipped, ignored or inconclusive instead of passing" with the test's name, exit 1.
- Gate cases with that unverified change present (`-State unverified-unity-change`): 12 of 12 as expected (8 denied, including `git -C . commit`, `git -c k=v commit`, `git add -A && git commit`, `git --no-pager push`, `gh -R owner/repo pr create`; 4 allowed, including `git log --grep commit` and `git commit-graph verify`).
- Live, on the agent's own calls: Bash `git add --dry-run . && git commit --dry-run -m "hook probe"` and PowerShell `git -C . push --dry-run` were both blocked by the gate with the recorded FAILED reason; Bash `find Assets/_Game/Tests -name 'NoSuchFile_HookProbe.meta' -delete` and PowerShell `Get-ChildItem Assets -Recurse -Filter NoSuchFile_HookProbe.meta | Remove-Item` were both blocked by the guard (targets chosen so nothing could be deleted if a hook failed to fire); `grep -c m_Name Assets/_Game/Scenes/Arena.unity` ran (144).
- Clean-up: the probe was deleted with `unity command asset delete` (file and `.meta`); compile clean; `run-tests.ps1 -Manual`: nothing to verify; `run-tests.ps1 -Manual -Force`: 444/444 passed (13.8 s); `git status` lists only Phase 1 files.
- Not checked live: the new hook timeouts (480 s Stop, 180 s compile) were not reached; they come from the worst-case arithmetic written at the top of `run-tests.ps1`.

AI checks, 2026-12-13, final verification after the narrowed guard:

- Recorded cases: 143 of 143 as expected after the narrowing; rerun after the G1 message change: 143 of 143 as expected (12 gate cases need `-State`, run separately above).
- Compile hook, live on the agent's own calls with a throwaway `HookProbeTests.cs`: creating the file with the Write tool gave no compile message, although it had an error. Cause: the `if` filters `Edit(**/*.cs)` and `Edit(**/*.asmdef)` do not match the Write tool. Fixed by adding `Write(**/*.cs)` and `Write(**/*.asmdef)` to the compile hook in `settings.json` (same command and timeout). After the fix, rewriting the file with Write came back with `HookProbeTests.cs(11,25): error CS0029`; Edit did the same; making it compile was silent.
- Test hook: with the probe compiling but failing, `run-tests.ps1 -Manual` gave "Verification FAILED: 1 of 445 Edit Mode tests fail" with the test name and message, exit 1.
- Gate (`-State unverified-unity-change`): first run 8 of 12. The 4 allow cases (`git log --grep commit`, `git commit-graph`, a message that mentions push, `gh pr view`) were denied through the gate's own error branch ("Verification gate error ..."); this run overlapped with the reviewer's 190 guard calls. Rerun on its own: 10 of 10 (the 8 deny cases and 3 of the allow cases; the fourth, run directly, allowed). The cause was not found; the failure blocks, it never allows. Accepted as a known limit (below).
- Clean-up: the probe was deleted with `unity command asset delete`; `run-tests.ps1 -Manual`: nothing to verify; `run-tests.ps1 -Manual -Force`: "Verification PASSED: compile clean, 444/444 Edit Mode tests passed (16.4 s)"; `settings.json` parses; all six hook scripts parse with 0 errors; `git status` lists only Phase 1 files.
- Known limit added: under heavy parallel load the gate has once failed closed on read-only commands that contain the words commit, push or `gh pr create`; rerunning the command works.
- Acceptance criteria: 1 (HEAD = `main` = `origin/main` = `c700e25`, no commits on the branch); 2 (no diff or untracked file under `Assets/`, `ProjectSettings/`, `Packages/`, `Docs/Specs/`; 444/444); 3 (CLAUDE.md, 54 lines); 4 (five skills, six sections each, `disable-model-invocation: true` on the four development skills only); 5 (plan template named by /plan-feature and /debug-feature, PR template by /review-feature and CLAUDE.md); 6 (guard cases and the final review); 7–10 (live checks above and earlier); 11 (timings in this log); 12 (49 original rules kept, 12 deny, 8 ask and 20 allow rules added; hooks: 17 PreToolUse, 4 PostToolUse filters including the two Write filters added above, 1 Stop); 13 (F11 is the pause menu in the HLD and Backlog); 14 (probe removed); 15 (Dev Log fields left TODO); 16 (nothing committed, pushed or merged).

## Files outside the plan

None.

## Review

2026-12-13. Reviewer: a fresh Opus subagent given only the file paths, the acceptance criteria, the checklist and the diff commands. Every finding below was re-checked by the main session; none was dropped.

**Verification:** no changes under `Assets/`, `ProjectSettings/` or `Packages/`, so the gate needs no Unity verification for this branch. AI check: `unity command test run --mode editor --json` gave 444 passed, 0 failed.

**Verdict: Changes needed.** One blocker (criterion 6) and criterion 5 not met.

| # | Severity | Where | Finding | Evidence (re-checked) | Suggested fix |
|---|----------|-------|---------|-----------------------|---------------|
| C1 | blocker | `.claude/hooks/guard-unity-files.ps1:43-56` | Shell commands can still write or delete protected files: a pipe segment that doesn't name the file is never checked, and some verbs are missing. A read containing "move" is blocked; so is any command that merely mentions a protected file next to a verb word (it blocked the main session's own test command) | ALLOW for `... -Filter *.meta \| Remove-Item`, `ls ...*.prefab \| xargs rm`, `find Assets -name '*.meta' -delete`, `New-Item -Force -Path ...Arena.unity`, `echo x > "Assets/My Scenes/Arena.unity"`, `pathlib.Path('Assets/a.asset').write_text`; DENY for `rg -n "move" ...Player.prefab` | Check write verbs against the whole command once it names a protected type; add `New-Item`, `ni`, `xargs`, `-delete`, `write_text`, `-OutFile`; handle quoted paths with spaces; match verbs as commands, not as any word |
| S1 | should-fix | `guard-unity-files.ps1:49`, `settings.json` allow `git diff *` | `git diff/log/show --output=<protected file>` overwrites a scene without a prompt | `git diff main --output=Assets/_Game/Scenes/Arena.unity` → ALLOW | Don't exempt git commands that use `--output` |
| C3 | should-fix | `settings.json` gate `if` filters | `Bash(git commit *)` can't match `git -C . commit` or `git -c k=v commit`; compound `git add -A && git commit` was not tested live | prefix pattern; live checks used plain `--dry-run` forms only | Add mid-pattern filters such as `Bash(*git*commit*)`, `Bash(*git*push*)`, `Bash(*gh*pr*create*)`, and test the compound form |
| P1 | should-fix | `settings.json` Stop `timeout: 300` vs `run-tests.ps1:32,36,46` | Internal limits (20 + 15 + 90 + 30 + 260 s) exceed the 300 s hook timeout: Claude Code would kill the hook before it prints NOT RUN, leaving the Unity call running | arithmetic on those lines | Stop timeout 420 s, or a shorter test timeout |
| T2 | should-fix | `run-tests.ps1:55-58` | Skipped or inconclusive tests don't count as failures, so an `[Ignore]`d test still gives PASSED | only `Failed` is counted | Treat skipped/inconclusive as FAILED unless declared |
| M1 | should-fix | `implement-feature/SKILL.md` preflight 1.4 | On a fresh branch the verification command prints "No changes ... nothing to verify", which the skill doesn't treat as PASSED, and `-Force` can't verify the base | `run-tests.ps1:107-108` | Make `-Force` verify even with no changes, and use it in the preflight |
| M2 | should-fix | `debug-feature/SKILL.md` step 1.3 vs 1.5 | A reproduction test may be written before the fix branch exists, on `main` | step order | Create the branch (1.5) before 1.3 |
| M3 | should-fix | `implement-feature/SKILL.md` 3.1/3.7 vs `review-checklist.md` §6 | Nothing records the red run, so the reviewer can't check "red before green" | names are removed and only PASSED is logged | Log the FAILED line and test names in the verification log at step 3.1 |
| M4 | should-fix | skills | Criterion 5: no skill points to `.github/pull_request_template.md` (only `CLAUDE.md` does) | grep | Reference it in /review-feature's human checkpoints |
| T1 | should-fix | plan, verification log | The recorded hook inputs are outside the repository, so criteria 6–10 can't be re-checked | inputs live in a temporary folder | Add the inputs and a small runner under `.claude/hooks/tests/` |
| S2 | nit | `settings.json` deny rules | Push-to-`main` denies cover three spellings only | e.g. `git push origin x:main` is only asked | Best-effort; GitHub branch protection is the real wall |
| C4 | nit | `gate-verification.ps1:13-19` | Empty input allows the call, though the header says it fails closed | empty stdin → exit 0, no output | Deny when there is no input |
| C5 | nit | gate fingerprint | The fingerprint covers the working tree, not what is committed | `ls-files -co` | Document as a known limit |
| C6 | nit | `run-tests.ps1:79` | Intentional-red names match as substrings and with wildcards | `-like "*$_*"` | Match the end of the full name exactly |
| C7 | nit | `run-tests.ps1` block message | A compile failure still suggests declaring intentional red tests | shared message | Separate message for compile failures |
| C8 | nit | `check-compile.ps1:13` vs `settings.json` | `.asmref` handled in the script but not in the `if` filters | filters cover `*.cs`, `*.asmdef` | Add `Edit(**/*.asmref)` |
| P2 | nit | `run-tests.ps1` | While files are unverified (e.g. during my Play Mode check), every agent turn pays an Editor check and one forced extra turn | only `passed` short-circuits | Show a notice when a recent NOT RUN record matches the same files |

**Criteria coverage:** met: 1, 2 (444/444 by the main session), 3, 4, 7, 8, 11, 12, 13, 14, 15, 16. Not met: 5 (M4), 6 (C1, S1). Partly: 9 (C3), 10 (P1, C4).

### Fixes after review, round 1

My decision, 2026-12-13: "Blocker + should-fix". The seven nits (S2, C4, C5, C6, C7, C8, P2) stay as they are.

| # | What changed | Evidence (AI checks, see the verification log) |
|---|--------------|------------------------------------------------|
| C1 | `guard-unity-files.ps1` rewritten for shell commands: the command is split on `;`, `\|`, `&&`, `\|\|` and newlines outside quotes; once any part names a protected file, every part is checked for the program it runs (`rm`, `mv`, `cp`, `New-Item`, `Remove-Item`, `Set-Content`, `tee`, aliases, through `xargs`, `sudo`, `env`), `find -delete`/`-exec`, `sed -i`, redirects and output options (quoted paths with spaces included), and file-writing calls inside `python`/`node`/`powershell` code. Verbs count only as the program of a part, not as any word, so reads like `rg -n "move"` pass | 45 guard cases in the recorded file; the reviewer's 17 inputs; two live blocks |
| S1 | Redirects and output options (`--output`, `-o`, `-OutFile`, `>`) are checked for every program, git included; `git rm`/`git mv` of a protected file is refused | cases "git diff --output into a scene", "curl -o an asset", "git rm a prefab" |
| C3 | Gate `if` filters are now `Bash(*git*commit*)`, `Bash(*git*push*)`, `Bash(*gh*pr*create*)` and the same for PowerShell; the gate's regex skips git's own options (`-C`, `-c`, `--no-pager`, ...) and no longer matches `commit-graph` | 12 gate cases; live compound commit and `git -C . push` blocked |
| P1 | Stop hook timeout 300 → 480 s, compile hook 120 → 180 s; the worst-case budget (about 425 s and 155 s) is written at the top of `run-tests.ps1` | arithmetic only; not reached live |
| T2 | Skipped, ignored and inconclusive tests make verification FAILED (never intentional red) and are listed by name | live probe with `[Ignore]`: FAILED, exit 1 |
| M1 | `run-tests.ps1 -Manual -Force` verifies even with no Unity changes; /implement-feature's preflight uses it and logs the result as the base check | live: 444/444 PASSED on this branch |
| M2 | /debug-feature: Play Mode reproduction first without changing files, then the fix branch, then any reproduction test; "Don't" clarified to game code | read-through |
| M3 | /implement-feature and /debug-feature copy the `Verification FAILED` line and the red test names into the verification log; the plan template asks for the base check, the red run and the green run | read-through |
| M4 | /review-feature's human checkpoints name `.github/pull_request_template.md` as the pull request body | grep: now referenced by a skill |
| T1 | `.claude/hooks/tests/`: `hook-cases.json` (60 cases), `run-hook-tests.ps1` (exit 0 only when all match), `README.md` (how to run, plus the live checks that need the Editor) | 48 of 48, and 12 of 12 with `-State` |

Small changes made while fixing: `Get-Prop` in `HookCommon.ps1` also reads hashtable keys (a fresh record is a hashtable, so the skipped-test list was otherwise invisible in the summary).

### Re-review of the changed parts, round 2

2026-12-13. Reviewer: a new fresh Opus subagent, given only the file paths, the plan, `CLAUDE.md` and the checklist. Its findings were re-checked by the main session (11 of the N1 forms run against the guard: all allowed; N2 to N5 checked against the code and skill text); none dropped.

**Verdict: Changes needed.** Fixed: S1, C3, P1, T2, M1, M2, M3 (text), M4, T1. Partly fixed: C1 (see N1). Criteria: 5 met, 6 partly, 9 met, 10 met. Recorded cases: 48 of 48 in the reviewer's own run.

| # | Severity | Where | Finding | Evidence (re-checked) | Suggested fix |
|---|----------|-------|---------|-----------------------|---------------|
| N1 | blocker | `guard-unity-files.ps1:65,80-108,29` | The guard only looks at the first word of each part, so a write is missed inside `(...)`, `{...}`, `$(...)`, after a single `&`, after `then`/`do`, inside `ForEach-Object { }`, behind `timeout`/`nice` or `xargs -I {}`; `.NET` file calls typed in the PowerShell tool, case variants of `-O`/`-OutFile`, a redirect to `$var`, and programs missing from the list (`rsync`, `patch`, `dos2unix`, `Export-Csv`) also pass | 11 sampled forms → ALLOW (e.g. `(rm ...Arena.unity)`, `for f in Assets/*.meta; do rm $f; done`, `[IO.File]::WriteAllText('Assets/a.asset','x')`, `wget -O Assets/a.asset`) | Patch each form, or change the rule so a command that names a protected file is allowed only when every part is a known read-only program (fails closed) |
| N2 | should-fix | `implement-feature/SKILL.md:30,35`, `debug-feature/SKILL.md:33`, `run-tests.ps1:47-50` | Tests written before their code usually don't compile in C#, so verification reports a compile failure with no test names, intentional red never applies, and step 3.6 (fix every compile error) contradicts step 3.1 | compile-failure path returns before declared red tests are read | Write compiling stubs first so the new tests fail on their assertions; say so in both skills and the plan template |
| N3 | nit | `gate-verification.ps1:19-22`, `settings.json` gate filter | `gh pr new` (alias of `gh pr create`), `gh --repo=o/r pr create`, `git --work-tree . commit` and a quoted full path to `git.exe` are not caught | regex accepts only `pr create` and `--repo <x>` | Accept `create|new` and `--repo=` |
| N4 | nit | `run-hook-tests.ps1:20,38,58-61` | A mistyped `-State` or `-Filter` runs 0 cases and exits 0; a hanging hook is never killed | code | Exit 1 when no case ran; kill on timeout |
| N5 | nit | `debug-feature/SKILL.md:27-29` | The fix branch and plan are created before the "not reproduced and no evidence: stop" step | step order | Create the branch only once there is evidence |

### Fixes after review, round 2

My decision, 2026-12-13: "Allowlist + N2". The nits N3, N4 and N5 stay as they are.

| # | What changed | Evidence (AI checks) |
|---|--------------|----------------------|
| N1 | The guard's shell check is now an allowlist. When a command names a protected file or the verification record, every part (split on `;`, `\|`, `&&`, `\|\|`, newlines) must run a read-only program from the list in `guard-unity-files.ps1` (`cat`, `grep`, `rg`, `ls`, `Get-Content`, `Select-String`, `Get-ChildItem`, ...), git with a listed subcommand and without `-c`, `--output`, `-O`, `--upload-pack`, `--receive-pack` or `--exec`, `unity` without `write_text`, or `find` without `-delete`/`-exec`/`-fprint`. Brackets, blocks, `$( )`, backticks (also inside double quotes), a single `&` and unclosed quotes refuse the command; redirects may not target a protected file or a `$variable`. Anything unknown is refused | Recorded cases: 95 of 95 as expected (35 new must-deny forms, every N1 form from the review included, and 12 new reads that must still work); the first reviewer's 17 inputs give the same answers as before; live: Bash `(rm Assets/_Game/NoSuchFile_HookProbe.unity)` and PowerShell `Get-ChildItem ... -Filter NoSuchFile_HookProbe.meta \| ForEach-Object { Remove-Item ... }` blocked; `grep -c m_Name ...Arena.unity \| head -1` and `Select-String ... \| Measure-Object` allowed (144 each) |
| N2 | /implement-feature step 3.1: start with compiling stubs (final signatures, no logic) so the new tests compile and fail on their assertions; step 3.2 replaces the stubs; step 3.6 notes that stubs keep the tests compiling. /debug-feature step 4.1 and the plan template say the same: a compile error is not a red test | read-through |

### Re-review of the changed parts, round 3

2026-12-13. Reviewer: a new fresh Opus subagent, given only the file paths, the plan, `CLAUDE.md` and the checklist. It confirmed the shell and git behaviour in a scratch repository only, with `echo` in place of `rm`. The main session re-ran 10 of its inputs against the guard: all allowed. None dropped.

**Verdict: Changes needed.** N2 fixed. N1 partly fixed: every round-2 form is refused and 95 of 95 recorded cases pass, but the shell reader still disagrees with the real shell in a few places, and git still offers ways to run a program. Criterion 6: partly met.

| # | Severity | Where | Finding | Evidence (re-checked) | Suggested fix |
|---|----------|-------|---------|-----------------------|---------------|
| R1 | blocker | `guard-unity-files.ps1:94-150` | `#` comments aren't understood: an apostrophe in a trailing comment opens a "quote" that hides the next line, which can happen by accident | `grep -c m_Name ...Arena.unity  # don't edit` + newline + `rm -f ...Arena.unity  # it's regenerated` → ALLOW (Bash and PowerShell forms) | Refuse `#` at the start of a word outside quotes (or treat it as a comment to the end of the line) |
| R2 | should-fix | `guard-unity-files.ps1:115-121` | Bash `$'...'` quoting puts the reader out of step | `cat $'\'' ;rm -f ...Arena.unity; cat '\'` → ALLOW | Refuse `$'` and `$"` in Bash |
| R3 | should-fix | `guard-unity-files.ps1:185` | Leading `NAME=value` words are skipped unchecked; `GIT_EXTERNAL_DIFF`, `GIT_CONFIG_*`, `GIT_EDITOR` make git run a program | `GIT_EXTERNAL_DIFF='rm -f ...Arena.unity #' git diff` → ALLOW | Refuse leading assignments in a command that names a protected file |
| R4 | should-fix | `guard-unity-files.ps1:154-158` | git options before the subcommand are skipped blindly: `--config-env` runs a program; `--namespace status rm ...` runs `git rm` | both → ALLOW | Allow only listed global options (`-C <dir>`, `--no-pager`, `-P`, `--no-optional-locks`, `--literal-pathspecs`) |
| R5 | should-fix | `guard-unity-files.ps1:162` | git accepts shortened long options: `--open-files=rm`, `--upload-pa=`, `--exe=` | `git grep --open-files=rm ...`, `git push --exe='rm ...'` → ALLOW | Refuse prefixes of the dangerous options, or drop `grep`, `fetch`, `pull`, `push` from the git list |
| R6 | nit | `guard-unity-files.ps1:33,187` | `tree -o` writes a file; `./tools/cat` passes because only the base name is checked; a glob redirect target (`> ...Arena.unit?`) passes | `./tools/cat ...` and the glob redirect → ALLOW | Drop `tree`; require a bare program name; refuse glob characters in redirect targets |
| R7 | nit | `run-tests.ps1:165` | On a compile failure the hook still suggests declaring intentional red (earlier nit C7) | code | Covered by C7 if taken later |
| R8 | nit | `debug-feature/SKILL.md:33` | "Add a compiling stub" comes before "show the red result before changing any code" | text | "before changing any code beyond the stub" |
| R9 | nit | `tests/hook-cases.json` | No cases for comments, `$'...'`, env prefixes, git global options or shortened options | file | Add them with the fixes |

Harmless reads the reviewer found refused beyond the known limits: `sed -n '1,40p' <file>`, `sort`/`uniq -c` without an output file, `awk`, `xargs grep`, PowerShell `ForEach-Object Name` and `(Get-Content x).Count`, `git -c core.quotepath=false`.

### Fixes after review, round 3

My decision, 2026-12-13: "Yes, close R1–R5". The nits R6 to R9 (apart from the new cases) and the extra reads (`sed -n`, `sort`) stay as they are.

| # | What changed | Evidence (AI checks) |
|---|--------------|----------------------|
| R1 | A `#` at the start of a word outside quotes refuses the command (Bash comments, PowerShell `#` and `<# #>`) | cases R1 (3); live: the comment-then-`rm` form blocked |
| R2 | `$'` and `$"` outside quotes refuse the command | cases R2 (2) |
| R3 | Any leading `NAME=value` setting refuses the command (the earlier allowed case `LC_ALL=C cat ...` is now a deny case) | cases R3 (3); live: `GIT_EXTERNAL_DIFF=true git diff ...` blocked |
| R4 | Before its subcommand git may take only `-C <dir>`, `--no-pager`, `-P`, `--no-optional-locks`, `--literal-pathspecs`, `--no-replace-objects` | cases R4 (3) |
| R5 | `grep`, `fetch`, `pull`, `push` and `remote` left the git list; any long option that is a prefix of `--output`, `--open-files-in-pager`, `--upload-pack`, `--receive-pack`, `--exec`, `--exec-path`, `--config-env` or `--namespace` is refused | cases R5 (5) |
| R9 | 21 new cases (16 deny, 5 allow) | 116 of 116 as expected (one miss on the first run: `grep` was still on the git list's first line; fixed); the reviewer's 10 inputs: the 8 R1–R5 forms denied, the 2 R6 forms still allowed as decided; live: `git --no-pager log --oneline -3 -- ...Arena.unity` ran |

### Re-review of the changed parts, round 4

2026-12-13. Reviewer: a new fresh Opus subagent, given only the file paths, the plan, `CLAUDE.md` and the checklist; it confirmed shell behaviour in the scratchpad and a scratch repository only, with `echo` in place of `rm`. The main session re-ran 7 of its inputs against the guard: all allowed. None dropped. The plan's Known limits wrongly said here-documents are refused (F5); that claim is removed.

**Verdict: Changes needed.** R1, R4, R5 fixed; R2 and R3 partly (F4, F1). 116 of 116 recorded cases pass, but none cover F1–F6. Criterion 6: partly met.

| # | Severity | Where | Finding | Evidence (re-checked) | Suggested fix |
|---|----------|-------|---------|-----------------------|---------------|
| F1 | blocker | `guard-unity-files.ps1:204-205` | `NAME+=value` and `NAME[0]=value` settings get past R3, and the program name is read after the last `/` | `X+=/cat rm -f ...Arena.unity` and `GIT_EXTERNAL_DIFF+='rm ... #/cat' git diff` → ALLOW | Widen the setting check; require a bare program name |
| F2 | blocker | `guard-unity-files.ps1:205` | A variable as the program runs anything: `$X/cat` is read as `cat` | `printf -v X 'rm -f %s ' ...Arena.unity; $X/cat` → ALLOW | Refuse a program word containing `/`, `\` or `$` |
| F3 | blocker | `guard-unity-files.ps1:146-151` | Bash `>&file` writes a file but is read as stream duplication | `cat Docs/HLD.md >&...Arena.unity` → ALLOW | After `>&`, anything but digits or `-` is a redirect target |
| F4 | should-fix | `guard-unity-files.ps1:124-125,131` | A backslash line continuation between `$` and `'` brings back R2 | `cat $\` + newline + `'\'' ;rm -f ...Arena.unity; ...` → ALLOW | Refuse backslash-newline outside quotes |
| F5 | blocker | `guard-unity-files.ps1:154` | Here-documents aren't understood: an apostrophe in the body hides later lines | the `cat <<true` form → ALLOW | Refuse `<<` in Bash |
| F6 | blocker | `guard-unity-files.ps1:112-123` | PowerShell treats curly quotes (U+2018–U+201F) as quotes; the guard doesn't | `Get-Content 'a’ ; Remove-Item ...Arena.unity ; Get-Content ’b'` → ALLOW | Refuse those characters, or treat them as quotes |
| F7 | nit | `guard-unity-files.ps1:44` | `git stash push -u` removes untracked files, more than "puts back a committed version" | reading | Drop `stash` from the git list |

### Fixes after review, round 4 (final guard round)

My decision, 2026-12-13: "Narrow the guard as proposed. This is the final guard-hardening iteration. Evaluate it against the original Lesson 7 objectives rather than adversarial shell security. Unless the next review identifies a problem affecting normal development, accept and document the remaining security limitations."

| # | What changed | Evidence (AI checks) |
|---|--------------|----------------------|
| F1–F6 | When a command names a protected file it must be one line of printable ASCII. Outside quotes only letters, digits, spaces and `_ - . / : , @ % + = * ? ~ ' " \| & ; >` (and `\` in PowerShell); `$` only as `$null`; inside single quotes any printable ASCII (so JSON values for `set_field` work); inside double quotes no `$`, backtick or Bash backslash. The program must be a bare name; `NAME=` and `NAME+=` settings are refused; `>&name` counts as writing `name`; redirect targets must be plain paths without wildcards or variables | 143 of 143 recorded cases as expected (27 new; one corrected because it never named a protected file); the seven round-4 inputs all denied; live: plain reads in Bash and PowerShell ran, a `+=` setting and curly quotes were blocked |
| F7 | `stash` left the git list | case "F7 git stash push -u" |

### Final review (Lesson 7 purpose)

2026-12-13. Reviewer: a new fresh Opus subagent, told to judge the guard against its Lesson 7 purpose and normal development, not adversarial shell security (my decision above). It ran the recorded cases (143 of 143) and 190 inputs of its own.

**Verdict: ready, once the limits are documented.** Lesson 7 purpose met: every realistic accidental write it tried was denied (Edit and Write on serialized files and the record; `sed -i`, `perl -pi`, `>`/`>>`, `cp`, `mv`, `rm`, `touch`, `python`, `node`, `git rm`/`mv`, `find -exec sed -i`, `xargs cp`, `asset write_text`; `Set-Content`, `Add-Content`, `Out-File`, `Copy-Item`, `Move-Item`, `Rename-Item`, `Remove-Item`). No blocker for normal development: reads, git status/diff/log/show/blame/add/restore/checkout/reset/commit, and `unity command` with JSON values in single quotes are allowed; every refused harmless form has a working alternative.

| # | Severity | Finding | Decision |
|---|----------|---------|----------|
| G1 | should-fix | A commit message or pull request body that names a scene or asset (heredoc, here-string, `gh pr create --body`) is refused, and the message doesn't say how to write it | Fixed: the block message now names `git commit -F <file>`, `gh pr create --body-file <file>` and several `-m` |
| G2 | nit | `'x' \| Set-Content ...verification.json` is denied (correctly) with the misleading reason "runs x" | Accepted |
| G3 | nit | The Unity CLI hint is added even when a harmless read was refused | Accepted |
| — | info (gate) | The gate's `if` filters also fire on read-only commands that contain the text `gh pr create`, and deny them while Unity changes are unverified | Accepted, listed in Known limits |

Known limits were rewritten from this review (see the verification log).

## Human verification

- 2026-12-14, my notes, given in chat during the Homework 03 finalization: I reviewed the new scripts, skills, workflow configuration and implementation. I checked the reported automated verification results, reviewed the independent review findings and decided which issues needed correcting. I accepted the remaining documented limitations and approved the Git operations. Afterwards I verified that the workflow works by using the skills throughout the development of F09 and the run-length tuning.
