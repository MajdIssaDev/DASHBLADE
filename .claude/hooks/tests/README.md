# Hook tests

Recorded inputs for the hooks in `.claude/hooks/`, so anyone can re-check them after a change.

## Without the Editor (about 1.7 s per case)

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/tests/run-hook-tests.ps1
```

Runs every guard case (file tools and shell commands, allowed and blocked) and the compile hook's skip and "Editor not reachable" cases. The guard's rule for shell commands is an allowlist: when a command names a protected file, only plain read-only commands are allowed (see the top of `guard-unity-files.ps1`), so a new case for a harmless command that the guard refuses is a reason to extend the list on purpose, not a bug in the case. Exit code 0 means every case gave the expected answer. Add `-Filter <text>` to run only the cases whose label contains the text.

## Gate cases (need an unverified change under Assets)

The gate allows everything when nothing under `Assets/`, `ProjectSettings/` or `Packages/` differs from `main`, so its cases only mean something while such a change exists and has not passed verification:

1. With the Editor open, create a throwaway test file through Unity, for example `Assets/_Game/Tests/EditMode/HookProbeTests.cs`.
2. Run `.claude/hooks/run-tests.ps1 -Manual` once (or don't run it at all) so no PASSED record matches the files.
3. Run the cases:
   ```
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/tests/run-hook-tests.ps1 -State unverified-unity-change
   ```
4. Delete the throwaway file with `unity command asset delete --asset <path> --confirm true`.

## Checks that need the Editor and a live session

These were run by the agent in the session that built the hooks, and are listed here to repeat after a change to the hooks or to `settings.json`:

| Check | How | Expected |
|---|---|---|
| Compile error | Add a type error to a throwaway `.cs` file with the Edit tool, then again by rewriting it with the Write tool | The edit is followed by "Compile check FAILED" with file, line and CS code |
| Compile clean | Fix it | No message |
| Play Mode | `unity command editor.playmode start`, then edit a `.cs` file | "Compile check NOT run"; stop Play Mode afterwards |
| Failing test | Add a test that fails, then end the turn | The Stop hook sends the agent back once, naming the test; a second stop shows a WARNING and lets it stop |
| Skipped test | Add `[Ignore("probe")]` to a test, then `run-tests.ps1 -Manual` | "Verification FAILED: ... skipped, ignored or inconclusive", exit code 1 |
| Intentional red | List the failing test under `## Intentional red tests` in the branch's plan | Stop shows a notice instead of blocking; the gate still denies commit, push and PR |
| Guard, live | `(rm Assets/_Game/NoSuchFile.unity)` in Bash and `... -Filter NoSuchFile.meta \| ForEach-Object { Remove-Item $_.FullName }` in PowerShell; then `grep -c m_Name Assets/_Game/Scenes/Arena.unity` | The first two blocked (targets that don't exist, so nothing is lost if a hook fails); the read runs |
| Gate, live | `git add --dry-run . && git commit --dry-run -m x` and `git -C . push --dry-run` while verification has not passed | Both denied by the gate |
| Base check | On a branch with no Unity changes: `run-tests.ps1 -Manual -Force` | Compiles and runs every test; PASSED with the count |

Remove every throwaway file through the Unity CLI afterwards, then confirm `run-tests.ps1 -Manual` says there is nothing to verify.
