# Runs the recorded hook cases in hook-cases.json and compares each result with what it should be.
#   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/tests/run-hook-tests.ps1 [-Filter <text>] [-State <name>]
# Cases marked with a "state" only give a meaningful answer in that repository state, so they run only
# when -State names it (see README.md: the gate cases need an unverified change under Assets).
# Exit code 0 = every case as expected, 1 = at least one case wrong.
# These cases need no Unity Editor, except that the "not reachable" case needs the unity CLI installed.
# The checks that need the Editor and a planted test are listed in README.md next to this file.
# ASCII-only file (Windows PowerShell 5.1).

param([string]$Filter = '', [string]$State = '')

$ErrorActionPreference = 'Stop'
$hooksDir = Split-Path -Parent $PSScriptRoot
$cases = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'hook-cases.json') -Raw | ConvertFrom-Json
$failed = 0; $ran = 0; $skipped = 0

foreach ($case in $cases) {
    if ($Filter -and $case.label -notlike "*$Filter*") { continue }
    $needs = ''; if ($case.PSObject.Properties['state']) { $needs = [string]$case.state }
    if ($needs -ne $State) { if ($needs) { $skipped++ }; continue }
    $ran++
    $stdin = ''
    if ($case.PSObject.Properties['raw']) { $stdin = [string]$case.raw }
    elseif ($null -ne $case.input) { $stdin = $case.input | ConvertTo-Json -Compress -Depth 8 }

    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = 'powershell.exe'
    $psi.Arguments = '-NoProfile -NonInteractive -ExecutionPolicy Bypass -File "' + (Join-Path $hooksDir $case.hook) + '"'
    $psi.UseShellExecute = $false
    $psi.RedirectStandardInput = $true; $psi.RedirectStandardOutput = $true; $psi.RedirectStandardError = $true
    $psi.CreateNoWindow = $true
    if ($case.PSObject.Properties['env']) { foreach ($p in $case.env.PSObject.Properties) { $psi.EnvironmentVariables[$p.Name] = [string]$p.Value } }
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $proc = [System.Diagnostics.Process]::Start($psi)
    $proc.StandardInput.Write($stdin); $proc.StandardInput.Close()
    $outTask = $proc.StandardOutput.ReadToEndAsync()
    $null = $proc.StandardError.ReadToEndAsync()
    [void]$proc.WaitForExit(120000)
    # The compile hook's Unity CLI calls can leave a helper holding these pipes briefly; don't wait for it.
    [void]$outTask.Wait(3000)
    $out = ''; if ($outTask.IsCompleted) { $out = $outTask.Result.Trim() }
    $ms = $sw.ElapsedMilliseconds

    $expect = [string]$case.expect
    $ok = $false
    switch -Regex ($expect) {
        '^deny$' { $ok = ($out -match '"permissionDecision"\s*:\s*"deny"') }
        '^(allow|silent)$' { $ok = ($out -eq '') }
        '^contains:(.+)$' { $ok = $out.Contains($Matches[1]) }
    }
    $mark = 'ok  '; if (-not $ok) { $mark = 'FAIL'; $failed++ }
    $got = 'no output'; if ($out) { $got = $out; if ($got.Length -gt 110) { $got = $got.Substring(0, 110) + '...' } }
    Write-Output ('{0} {1,-46} expect {2,-30} {3,6} ms' -f $mark, $case.label, $expect, $ms)
    if (-not $ok) { Write-Output "     got: $got" }
}

Write-Output ''
Write-Output "$($ran - $failed) of $ran cases as expected."
if ($skipped -gt 0) { Write-Output "$skipped case(s) not run: they need a repository state given with -State (see README.md)." }
if ($failed -gt 0) { exit 1 }
exit 0
