# Stop hook: compile and run the Edit Mode tests before the agent may say it is done.
# Also runnable by hand or by a skill:
#   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/run-tests.ps1 -Manual [-Force]
#
# Runs only when Assets/ProjectSettings/Packages differ from main or have uncommitted changes, and the
# exact same files have not already passed. Writes the result to Library/ClaudeHooks/verification.json,
# which the verification gate reads before a commit, push or pull request.
#
# Loop safety: sends the agent back at most once. When stop_hook_active is true (the agent is already
# continuing because of this hook) it lets the agent stop and shows the developer a warning instead.
# Never silent: every outcome is PASSED, FAILED or NOT RUN with a reason.
# Intentional red: failing tests listed under "## Intentional red tests" in the branch's plan file do
# not send the agent back, but verification still counts as FAILED.
# Skipped, ignored or inconclusive tests count as FAILED: CLAUDE.md forbids skipping a test to pass.
# -Manual -Force verifies even when nothing differs from main (the base check before a feature starts).
#
# Time budget, worst case: Editor state 20 s + one 15 s call, recompile 90 s + one 30 s call, test run
# 260 s, plus PowerShell and git (about 10 s) = about 425 s. The Stop hook timeout in settings.json is
# 480 s so this script always gets to report NOT RUN itself. Change both together.

param([switch]$Manual, [switch]$Force)

. "$PSScriptRoot\HookCommon.ps1"

$started = Get-Date

function New-Record([string]$fp) {
    return [ordered]@{
        result = 'not_run'; reason = ''; fingerprint = $fp; branch = (Get-CurrentBranch)
        time = (Get-Date).ToString('s'); seconds = 0; compileErrors = @()
        testsTotal = 0; testsPassed = 0; testsFailed = 0; failedTests = @(); testsSkipped = 0; skippedTests = @()
        declaredRed = @(); intentionalRed = $false
    }
}

function Invoke-Verification([string]$fp) {
    $rec = New-Record $fp
    $state = Get-EditorState 20
    if (-not $state.Ok) { $rec.reason = $state.Reason; return $rec }
    if ($state.PlayMode -and $state.PlayMode -ne 'stopped') { $rec.reason = "the Unity Editor is in Play Mode ($($state.PlayMode)); tests are never run during Play Mode"; return $rec }

    $c = Invoke-Recompile 90
    # Unity creates .meta files for new assets while it imports and compiles them: fingerprint the
    # files as they are now, so the record matches the state that was actually verified.
    $rec.fingerprint = Get-UnityFingerprint
    if ($c.State -eq 'not_run') { $rec.reason = $c.Reason; return $rec }
    if ($c.State -eq 'failed') {
        $rec.result = 'failed'; $rec.compileErrors = @($c.Errors | Select-Object -First 20)
        $rec.reason = "the project does not compile ($(@($c.Errors).Count) error(s))"; return $rec
    }

    $r = Invoke-Unity @('command', 'test', 'run', '--mode', 'editor', '--json', '--timeout', '240') 260
    if ($r.TimedOut) { $rec.reason = 'the Edit Mode test run did not finish within 260 s'; return $rec }
    $results = @()
    foreach ($line in ($r.Out -split "`r?`n")) {
        $t = $line.Trim()
        if (-not $t.StartsWith('{')) { continue }
        try { $o = $t | ConvertFrom-Json } catch { continue }
        if ((Get-Prop $o 'fullName') -and (Get-Prop $o 'status')) { $results += $o }
    }
    $failed = @($results | Where-Object { [string](Get-Prop $_ 'status') -eq 'Failed' })
    $skipped = @($results | Where-Object { [string](Get-Prop $_ 'status') -notin @('Passed', 'Failed') })
    $rec.testsTotal = $results.Count
    $rec.testsPassed = @($results | Where-Object { [string](Get-Prop $_ 'status') -eq 'Passed' }).Count
    $rec.testsFailed = $failed.Count
    $rec.testsSkipped = $skipped.Count
    $rec.skippedTests = @($skipped | Select-Object -First 25 | ForEach-Object { "$(Get-Prop $_ 'fullName') ($(Get-Prop $_ 'status'))" })
    $rec.failedTests = @($failed | Select-Object -First 25 | ForEach-Object {
            $msg = Get-OneLine ([string](Get-Prop $_ 'message')) 200
            if ($msg) { "$(Get-Prop $_ 'fullName'): $msg" } else { [string](Get-Prop $_ 'fullName') }
        })
    $text = "$($r.Err) $($r.Out)"
    if ($failed.Count -eq 0 -and $r.ExitCode -ne 0) {
        if ($text -match 'fail') {
            $rec.result = 'failed'; $rec.reason = "the test run reported failures: $(Get-OneLine $r.Err 600)"
            if (-not $rec.reason.Trim()) { $rec.reason = "the test run reported failures: $(Get-OneLine $text 600)" }
        }
        else { $rec.reason = "the test run did not complete (exit $($r.ExitCode)): $(Get-OneLine $text)" }
        return $rec
    }
    if ($failed.Count -gt 0) {
        $rec.result = 'failed'; $rec.reason = "$($failed.Count) of $($results.Count) Edit Mode tests fail"
        $declared = @(Get-DeclaredRedTests)
        $rec.declaredRed = $declared
        if ($declared.Count -gt 0) {
            $undeclared = @($failed | Where-Object {
                    $full = [string](Get-Prop $_ 'fullName')
                    -not ($declared | Where-Object { $full -like "*$_*" })
                })
            $rec.intentionalRed = ($undeclared.Count -eq 0 -and $skipped.Count -eq 0)
        }
        if ($skipped.Count -gt 0) { $rec.reason += ", and $($skipped.Count) were skipped, ignored or inconclusive" }
        return $rec
    }
    if ($results.Count -eq 0) { $rec.reason = "the test run returned no results: $(Get-OneLine $text)"; return $rec }
    if ($skipped.Count -gt 0) {
        # Never intentional red: a skipped test proves nothing either way.
        $rec.result = 'failed'
        $rec.reason = "$($skipped.Count) of $($results.Count) Edit Mode tests were skipped, ignored or inconclusive instead of passing"
        return $rec
    }
    $rec.result = 'passed'
    return $rec
}

function Get-Summary($rec) {
    switch ([string]$rec.result) {
        'passed' { return "Verification PASSED: compile clean, $($rec.testsPassed)/$($rec.testsTotal) Edit Mode tests passed ($($rec.seconds) s)." }
        'failed' {
            $s = "Verification FAILED: $($rec.reason)."
            if (@($rec.compileErrors).Count -gt 0) { $s += "`n" + (@($rec.compileErrors) -join "`n") }
            if (@($rec.failedTests).Count -gt 0) { $s += "`n" + ((@($rec.failedTests) | ForEach-Object { "- $_" }) -join "`n") }
            $sk = @(Get-Prop $rec 'skippedTests' | Where-Object { $_ })
            if ($sk.Count -gt 0) { $s += "`n" + (($sk | ForEach-Object { "- skipped: $_" }) -join "`n") }
            return $s
        }
        default { return "Verification NOT RUN: $($rec.reason)." }
    }
}

try {
    $stopActive = $false
    if (-not $Manual) { $in = Read-HookInput; $stopActive = [bool](Get-Prop $in 'stop_hook_active') }

    if (-not (Test-UnityChanges) -and -not ($Manual -and $Force)) {
        if ($Manual) { Write-Output 'No changes under Assets, ProjectSettings or Packages compared with main: nothing to verify. (Add -Force to verify the current files anyway.)'; exit 0 }
        exit 0
    }

    $fp = Get-UnityFingerprint
    $prev = Read-VerificationRecord
    $same = ($prev -and [string](Get-Prop $prev 'fingerprint') -eq $fp)

    if ($same -and [string](Get-Prop $prev 'result') -eq 'passed' -and -not $Force) {
        if ($Manual) { Write-Output "$(Get-Summary $prev) (Recorded $(Get-Prop $prev 'time') for exactly these files.)"; exit 0 }
        exit 0
    }
    if ($stopActive -and $same) {
        # Already sent back once for this exact state: let the agent stop, but never hide the result.
        Exit-Notice ("WARNING - " + (Get-Summary $prev) + "`nThe agent was allowed to stop after one retry. Commit, push and PR stay blocked until verification passes.")
    }

    $rec = Invoke-Verification $fp
    $rec.seconds = [math]::Round(((Get-Date) - $started).TotalSeconds, 1)
    Write-VerificationRecord $rec
    $summary = Get-Summary $rec

    if ($Manual) {
        Write-Output $summary
        if ($rec.intentionalRed) { Write-Output 'All failing tests are declared as intentional red in the plan.' }
        if ($rec.result -eq 'passed') { exit 0 } elseif ($rec.result -eq 'failed') { exit 1 } else { exit 2 }
    }

    if ($rec.result -eq 'passed') { Exit-Notice $summary }
    if ($rec.result -eq 'failed' -and $rec.intentionalRed) {
        Exit-Notice ("$summary`nAll failing tests are declared under 'Intentional red tests' in the plan (test-first). Verification stays FAILED; commit, push and PR stay blocked until it passes.")
    }
    if ($stopActive) {
        Exit-Notice ("WARNING - $summary`nThe agent was allowed to stop after one retry. Commit, push and PR stay blocked until verification passes.")
    }
    if ($rec.result -eq 'failed') {
        $plan = Get-PlanPath
        $where = 'the plan file for this branch'
        if ($plan) { $where = $plan.Substring($script:ProjectDir.Length).TrimStart('\') }
        Exit-Block ("$summary`nFix the code, not the tests. Until this passes, report verification as FAILED, not done. If this red is intentional (tests written before the code they test), list each of those tests as a backticked name under '## Intentional red tests' in $where and say so in your reply.") $summary
    }
    Exit-Block ("$summary`nReport verification as INCOMPLETE and never say the tests pass. If the Editor is closed, in Play Mode or showing a dialog, ask the developer to fix that, then verify again.") $summary
}
catch {
    $msg = "Verification NOT RUN: test hook error ($(Get-ErrorText $_))."
    if ($Manual) { Write-Output $msg; exit 2 }
    if ($stopActive) { Exit-Notice "WARNING - $msg Tell the developer the test hook needs checking." }
    Exit-Block "$msg Report verification as INCOMPLETE and tell the developer the test hook needs checking." $msg
}
