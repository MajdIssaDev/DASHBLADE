# PreToolUse hook: no commit, push or pull request while verification has not passed.
# Trigger: Bash|PowerShell, filtered in settings.json to commands containing git...commit, git...push or
#          gh...pr...create anywhere (so `git -C . commit` and `git add -A && git commit` are caught);
#          the regex below decides whether the command really is one of those operations.
# Allows the command when nothing under Assets/ProjectSettings/Packages differs from main (docs and
# workflow changes need no Unity verification), or when the test hook recorded PASSED for exactly the
# current files. Otherwise denies it with the recorded state. The developer's own approval of the
# operation is still required afterwards: this gate only adds a condition, it never approves anything.
# Fails closed: any error denies the call.

. "$PSScriptRoot\HookCommon.ps1"

$op = 'this operation'
try {
    $in = Read-HookInput
    $cmd = [string](Get-Prop (Get-Prop $in 'tool_input') 'command')
    $op = $null
    # git's own options may come before the subcommand: -C <path>, -c <key=value>, --no-pager, --git-dir=<dir> ...
    $gitOpts = '(\s+(-C|-c)\s+("[^"]*"|''[^'']*''|\S+)|\s+--?[A-Za-z][\w-]*(=("[^"]*"|\S+))?)*'
    if ($cmd -match '\bgh(\.exe)?(\s+(-R|--repo)\s+\S+)?\s+pr\s+create(?![\w-])') { $op = 'creating a pull request' }
    elseif ($cmd -match ('\bgit(\.exe)?' + $gitOpts + '\s+push(?![\w-])')) { $op = 'pushing' }
    elseif ($cmd -match ('\bgit(\.exe)?' + $gitOpts + '\s+commit(?![\w-])')) { $op = 'committing' }
    if (-not $op) { exit 0 }

    if (-not (Test-UnityChanges)) { exit 0 }

    $fp = Get-UnityFingerprint
    $rec = Read-VerificationRecord
    if ($rec -and [string](Get-Prop $rec 'result') -eq 'passed' -and [string](Get-Prop $rec 'fingerprint') -eq $fp) { exit 0 }

    $state = 'no verification has been recorded for these changes'
    if ($rec) {
        $r = [string](Get-Prop $rec 'result')
        if ([string](Get-Prop $rec 'fingerprint') -ne $fp) { $state = "the last recorded result ($r, $(Get-Prop $rec 'time')) is for different files: something changed since" }
        elseif ($r -eq 'failed') { $state = "verification FAILED: $(Get-Prop $rec 'reason')" }
        else { $state = "verification did NOT RUN: $(Get-Prop $rec 'reason')" }
    }
    Exit-Deny ("Blocked by the verification gate: $op is not allowed until compile and Edit Mode tests have passed for the current files ($state). " +
        'Run: powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/run-tests.ps1 -Manual , fix what fails (the code, not the tests), then ask the developer again.')
}
catch {
    Exit-Deny "Verification gate error ($(Get-ErrorText $_)); $op was blocked to be safe. Tell the developer the gate hook needs checking."
}
