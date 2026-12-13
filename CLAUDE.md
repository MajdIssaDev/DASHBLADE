# DASHBLADE: notes for the agent

## Project
- Unity 6.3 LTS (6000.3.29f1), Universal 2D template (URP 17.3.0), Input System only (`activeInputHandler: 1`, `com.unity.inputsystem 1.20.1`, legacy Input Manager is off).
- Solo student project. The agent writes all the code; I make the design decisions, review the changes, verify gameplay in Play Mode, approve every commit, push and pull request, and do all merges.
- Design: `Docs/HLD.md`. Backlog: `Docs/Backlog.md`. Feature specs: `Docs/Specs/`. Plans: `Docs/Plans/`. Dev Log: `Docs/DevLog.md`.

## Workflow (every feature and fix)
| # | Step | How | ⏸ |
|---|------|-----|---|
| 1 | Plan | `/plan-feature <ID>`: creates the branch first, then the spec and the plan | |
| 2 | Plan approval | I say "approved"; the plan records my words | ⏸ |
| 3 | Feature branch | `feature/<ID>-<name>`, `fix/<name>` or `chore/<name>`. Never work on `main` | |
| 4 | Implementation | `/implement-feature <ID>`: tests first, then code. Design questions come to me | ⏸ |
| 5 | Verification | Hooks compile after each C# edit and run the Edit Mode tests before you stop. Label your Play Mode checks as yours | |
| 6 | Independent review | `/review-feature <ID>`: a fresh reviewer. I choose which findings get fixed | ⏸ |
| 7 | Human verification | I test it in Play Mode | ⏸ |
| 8 | Approved commit | Only after my yes for that commit | ⏸ |
| 9 | Pull request | Push and PR each need their own yes. Body from `.github/pull_request_template.md` | ⏸ |
| 10 | Human merge | On GitHub, by me only | ⏸ |

- Bugs: `/debug-feature "<problem>"` (reproduce, isolate, hypothesize, fix, verify). No fix without evidence.
- Approval is per operation and only from my own words in chat. One yes never covers the next operation.
- Verification gate: compile and all Edit Mode tests must pass for the current files (`.claude/hooks/run-tests.ps1 -Manual`) before a positive review, a commit, a push or a PR. A check that fails or can't run is reported as FAILED or NOT RUN with the reason, never as done.
- Tests written before their code stay listed under "Intentional red tests" in the plan until they pass.
- Hooks in `.claude/hooks/` guard serialized files, check compilation, run tests and gate commits. When one blocks you, fix the cause; never work around it.

## Dev Log
- Every substantive session (audit, planning, implementation, debugging, review) gets an entry in `Docs/DevLog.md`: start it early, update it at each milestone, finish it before the session ends (`/devlog`).
- Quote my prompts exactly, name the real models, label your checks as yours. Never write "How I verified it" or "Time spent": those are mine.

## Architecture
- Game code lives in `Assets/_Game/Scripts/<Area>/` with namespace `Dashblade.<Area>`.
- Gameplay tuning numbers live in ScriptableObject configs in `Assets/_Game/Config/` (e.g., `PlayerConfig`, `DashConfig`, `HealthConfig`). MonoBehaviours reference their config instead of storing tuning numbers in `[SerializeField]` fields.
- Core game rules (health/damage, dash recharge/cooldown, wave state) live in plain C# classes so Edit Mode tests can run fast; MonoBehaviours are thin scene wrappers.
- Game code never references UI. UI listens to C# events.

## Conventions
- Identify the player and enemies by component (`TryGetComponent<...>()`), never by tag or GameObject name.
- No singletons and no `Find*` calls at runtime. Wire references via Inspector or collision.

## Verified API notes (Unity 6.3 LTS, 6000.3.29f1, checked 2026-11-24)
- `Rigidbody2D.linearVelocity`, not `velocity`. `linearDamping`, not `drag`.
- Input: `UnityEngine.InputSystem` (`Keyboard.current`, `Mouse.current`). Legacy `UnityEngine.Input` (e.g., `Input.GetAxis`) throws `InvalidOperationException` in this project.
- `OnTriggerEnter2D` requires a `Rigidbody2D` on at least one of the two colliding objects.

## Never do
- Never edit `.unity`, `.prefab`, or `.asset` files as text. Scene and asset changes go through Unity CLI commands (`unity command ...`). No Editor connection? List the steps for me instead.
- Never add features that aren't in the spec or my request. Suggest them at the end instead.
- Never commit, push or open a PR without my yes for that operation. Never merge, push to `main`, or approve a PR.
- Never edit, skip or weaken a test to make it pass.

## When you finish a task
Report: the files you changed, the scene objects and assets you created, how each acceptance criterion is met, the verification commands you ran with their results, and what I should test in Play Mode.
