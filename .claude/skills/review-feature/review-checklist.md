# Review checklist (DASHBLADE)

Check every section. For each finding give: severity (blocker, should-fix, nit), `path:line`, what is wrong, the evidence (a quote, command output, or reasoning about those exact lines), and a suggested fix. A section with nothing wrong gets "no findings".

**Blocker:** wrong behaviour against the spec, a broken project rule, a failing or weakened test, or a serialized file changed as text. **Should-fix:** a real problem that doesn't break a criterion yet. **Nit:** style or naming.

## 1. Correctness

- Every acceptance criterion in the spec is implemented, with the spec's numbers.
- The spec's edge cases are handled: at full and at zero, two things on the same frame, while dead, paused or between waves.
- Event order and timing: one change, one event; nothing raised twice or missed; state is reset on retry and scene reload.
- Physics: `Rigidbody2D` moves in `FixedUpdate`; `OnTriggerEnter2D` has a `Rigidbody2D` on one side; layers and collision setup match the intent.
- Pausing (`Time.timeScale = 0`) and ending panels freeze what they should.
- Null and missing-reference cases from Inspector wiring fail loudly at start, not silently mid-game.

## 2. Performance

- No `GetComponent`, `Find*`, LINQ, string building, `new` arrays or lists, or boxing in `Update`, `FixedUpdate` or per-frame event handlers. Cache in `Awake` or `Start`.
- No per-frame allocations: physics queries use the non-allocating overloads with a reused buffer.
- `Instantiate` and `Destroy` in hot paths are justified (a pool is not required, but a burst of them per frame is a finding).
- Coroutines and event subscriptions are stopped and unsubscribed in `OnDisable` or `OnDestroy`.
- Any performance claim comes with a before and after measurement taken the same way.

## 3. Security and safety

- No secrets, tokens, absolute personal paths or machine-specific settings in code, configs or docs.
- No changes to `.claude/settings.json`, `.claude/hooks/` or `.github/` unless the plan asks for them.
- No new packages, external downloads, or network calls unless the plan asks for them.
- File and process access in editor tools is limited to the project folder.

## 4. Maintainability

- Rules in plain C# classes, MonoBehaviours thin; namespace `Dashblade.<Area>`, folder `Assets/_Game/Scripts/<Area>/`.
- Names say what things are; no dead code, commented-out code, or debug logs left behind.
- No duplicated logic that already exists in another rule class.
- Public surface is minimal: `[SerializeField] private` over public fields.

## 5. Scope

- Every changed file is in the plan, or listed under "Files outside the plan" with a reason.
- Nothing the spec lists as out of scope, and no extra features. Suggestions belong in the report, not in the code.
- The diff contains no unrelated reformatting or refactors.

## 6. Test quality

- Every rule in the spec has a test; every criterion maps to a test or a Play Mode check.
- Tests were red before the code: the plan's verification log or intentional red list shows it.
- No existing test edited, skipped, deleted, `[Ignore]`d, or loosened (tolerance, removed assertion). Compare with `git diff main...HEAD -- Assets/_Game/Tests`.
- No test traps: repeating the production formula inside the test, asserting on a fake instead of the real rule, a test with no assertion, or tests that depend on each other's order.
- Edge cases from the spec have their own tests.
- `## Intentional red tests` in the plan is empty.

## 7. Project rules (CLAUDE.md)

- Tuning numbers live in ScriptableObject configs in `Assets/_Game/Config/`, not in MonoBehaviour fields.
- Players and enemies found with `TryGetComponent<...>()`, never by tag or name; no singletons; no `Find*` at runtime.
- Game code never references UI; UI listens to C# events.
- Unity 6 APIs: `linearVelocity`, `linearDamping`; Input System only (`Keyboard.current`, `Mouse.current`), never `UnityEngine.Input`.

## 8. Serialized files

- `.unity`, `.prefab`, `.asset` and `.meta` changes come from Unity CLI commands, not text edits. Check that the diff looks like Unity wrote it: consistent `fileID`s, no hand-typed YAML, every new asset has its `.meta`.
- Scene changes are saved, and no unrelated scene or prefab changed.

## 9. Docs

- The spec, HLD and Backlog still match what was built; any change to them is in the plan.
- The plan is up to date: tasks ticked, verification log filled, files outside the plan listed.
- The Dev Log entry for this work exists and doesn't claim checks the developer didn't do.
