# Shared helpers for the DASHBLADE Claude Code hooks. Dot-sourced by every hook script.
# Windows PowerShell 5.1. Keep this file ASCII-only: 5.1 reads BOM-less scripts as ANSI.
#
# Nothing here writes into the project except Library/ClaudeHooks/: the verification record and short-lived
# output files of Unity CLI calls (Library/ is git-ignored; the guard hook blocks the agent from editing it).

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[Console]::InputEncoding = $utf8NoBom
[Console]::OutputEncoding = $utf8NoBom
$OutputEncoding = $utf8NoBom

if ($env:CLAUDE_PROJECT_DIR) { $script:ProjectDir = $env:CLAUDE_PROJECT_DIR }
else { $script:ProjectDir = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path }
$script:StateDir = Join-Path $script:ProjectDir 'Library\ClaudeHooks'
$script:RecordPath = Join-Path $script:StateDir 'verification.json'
$script:UnityPaths = @('Assets', 'ProjectSettings', 'Packages')
$script:UnityExe = $null
# Quieter, non-interactive Unity CLI output. Set on this process so cmd.exe and the CLI inherit them.
$env:UNITY_NO_BANNER = '1'; $env:UNITY_NO_PAGER = '1'; $env:UNITY_NON_INTERACTIVE = '1'; $env:NO_COLOR = '1'

function Get-ErrorText($err) { return ([string]$err.Exception.Message).Trim().TrimEnd('.') }

# ---------- hook input and output ----------

function Read-HookInput {
    # Claude Code sends one JSON object on stdin. Returns $null when there is none.
    if (-not [Console]::IsInputRedirected) { return $null }
    $raw = [Console]::In.ReadToEnd()
    if ([string]::IsNullOrWhiteSpace($raw)) { return $null }
    return ($raw | ConvertFrom-Json)
}

function Get-Prop($obj, [string]$name) {
    # Safe property read under StrictMode, for objects and for hashtables (fresh records are ordered hashtables).
    if ($null -eq $obj) { return $null }
    if ($obj -is [System.Collections.IDictionary]) { if ($obj.Contains($name)) { return $obj[$name] }; return $null }
    $p = $obj.PSObject.Properties[$name]
    if ($p) { return $p.Value }
    return $null
}

function Write-HookJson($obj) {
    [Console]::Out.Write(($obj | ConvertTo-Json -Compress -Depth 6))
}

function Exit-Deny([string]$reason) {
    # PreToolUse: refuse the tool call. Claude reads the reason.
    Write-HookJson @{ hookSpecificOutput = @{ hookEventName = 'PreToolUse'; permissionDecision = 'deny'; permissionDecisionReason = $reason } }
    exit 0
}

function Exit-Block([string]$reasonForClaude, [string]$messageForUser) {
    # PostToolUse / Stop: reason goes to Claude, systemMessage is shown to the user.
    Write-HookJson @{ decision = 'block'; reason = $reasonForClaude; systemMessage = $messageForUser }
    exit 0
}

function Exit-Notice([string]$messageForUser) {
    # Let the action continue, but show the user a message.
    Write-HookJson @{ systemMessage = $messageForUser }
    exit 0
}

# ---------- running tools ----------

function Format-Arg([string]$a) {
    if ($a -notmatch '[\s"]') { return $a }
    return '"' + ($a -replace '"', '\"') + '"'
}

function Invoke-Tool([string]$FilePath, [string[]]$Arguments, [int]$TimeoutSec = 30) {
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = $FilePath
    $psi.Arguments = (($Arguments | ForEach-Object { Format-Arg $_ }) -join ' ')
    $psi.UseShellExecute = $false
    # Measured on this machine (2026-12-13), two Unity CLI behaviours that each cost seconds per call:
    # 1. It reads stdin until EOF, so an inherited open pipe stalls it. Children get an empty, closed stdin.
    # 2. A helper process it starts keeps the stdout pipe open ~2 s after the CLI itself exits, so
    #    reading to EOF waits for that helper. Output is read while the CLI runs, and reading stops
    #    once the CLI has exited and the pipes have gone quiet (everything it wrote is already there).
    $psi.RedirectStandardInput = $true
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    $psi.CreateNoWindow = $true
    $psi.WorkingDirectory = $script:ProjectDir
    $psi.EnvironmentVariables['UNITY_NO_BANNER'] = '1'
    $psi.EnvironmentVariables['UNITY_NO_PAGER'] = '1'
    $psi.EnvironmentVariables['UNITY_NON_INTERACTIVE'] = '1'
    $psi.EnvironmentVariables['NO_COLOR'] = '1'
    try { $p = [System.Diagnostics.Process]::Start($psi) }
    catch { return [pscustomobject]@{ ExitCode = -2; Out = ''; Err = "could not start ${FilePath}: $($_.Exception.Message)"; TimedOut = $false } }
    $p.StandardInput.Close()

    $streams = @($p.StandardOutput.BaseStream, $p.StandardError.BaseStream)
    $bufs = @((New-Object byte[] 65536), (New-Object byte[] 65536))
    $data = @((New-Object System.IO.MemoryStream), (New-Object System.IO.MemoryStream))
    $tasks = @($streams[0].ReadAsync($bufs[0], 0, 65536), $streams[1].ReadAsync($bufs[1], 0, 65536))
    $deadline = (Get-Date).AddSeconds($TimeoutSec)
    $timedOut = $false
    while ($true) {
        $progress = $false
        for ($i = 0; $i -lt 2; $i++) {
            $t = $tasks[$i]
            if ($null -eq $t -or -not $t.IsCompleted) { continue }
            $n = 0
            if (-not $t.IsFaulted -and -not $t.IsCanceled) { $n = $t.Result }
            if ($n -gt 0) { $data[$i].Write($bufs[$i], 0, $n); $tasks[$i] = $streams[$i].ReadAsync($bufs[$i], 0, 65536); $progress = $true }
            else { $tasks[$i] = $null }
        }
        $pending = [System.Threading.Tasks.Task[]]@($tasks | Where-Object { $null -ne $_ })
        if ($pending.Count -eq 0) { break }
        if ($progress) { continue }
        $exited = $p.HasExited
        if (-not $exited -and (Get-Date) -gt $deadline) { $timedOut = $true; break }
        # Once the CLI has exited, 150 ms with nothing new means the rest of the pipe belongs to a helper.
        $wait = 50; if ($exited) { $wait = 150 }
        if ([System.Threading.Tasks.Task]::WaitAny($pending, $wait) -lt 0 -and $exited) { break }
    }
    if ($timedOut) {
        try { $p.Kill() } catch { }
        return [pscustomobject]@{ ExitCode = -1; Out = ''; Err = "timed out after $TimeoutSec s"; TimedOut = $true }
    }
    $p.WaitForExit()
    $utf8 = New-Object System.Text.UTF8Encoding($false)
    return [pscustomobject]@{ ExitCode = $p.ExitCode; Out = $utf8.GetString($data[0].ToArray()); Err = $utf8.GetString($data[1].ToArray()); TimedOut = $false }
}

function Get-UnityExe {
    if (-not $script:UnityExe) {
        $cmd = Get-Command unity -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($cmd) { $script:UnityExe = $cmd.Source } else { $script:UnityExe = 'unity' }
    }
    return $script:UnityExe
}

function Invoke-Detached([string]$FilePath, [string[]]$Arguments, [int]$TimeoutSec) {
    # Runs a program through cmd.exe started with ShellExecute, which passes on no handles, with stdin
    # from NUL and stdout/stderr redirected to files. Why: a helper process that the Unity CLI starts
    # outlives the CLI by about 2 s. Started with Process.Start (which hands every inheritable handle to
    # the child), that helper also holds this hook's own stdout open after the hook exits, and Claude
    # Code then refuses the hook's output as a suspect capture (seen live on 2026-12-13).
    $runDir = Join-Path $script:StateDir 'run'
    New-Item -ItemType Directory -Force -Path $runDir | Out-Null
    # Files a lingering helper still held when an earlier hook ended: remove them once they are old.
    Get-ChildItem -LiteralPath $runDir -File -ErrorAction SilentlyContinue |
        Where-Object { $_.LastWriteTime -lt (Get-Date).AddHours(-1) } |
        Remove-Item -Force -ErrorAction SilentlyContinue
    $id = [guid]::NewGuid().ToString('N')
    $outFile = Join-Path $runDir "$id.out"
    $errFile = Join-Path $runDir "$id.err"
    $line = '"' + $FilePath + '" ' + (($Arguments | ForEach-Object { Format-Arg $_ }) -join ' ')
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = Join-Path $env:SystemRoot 'System32\cmd.exe'
    $psi.Arguments = '/d /s /c "' + $line + ' <NUL >"' + $outFile + '" 2>"' + $errFile + '""'
    $psi.UseShellExecute = $true
    $psi.WindowStyle = [System.Diagnostics.ProcessWindowStyle]::Hidden
    $psi.WorkingDirectory = $script:ProjectDir
    try { $p = [System.Diagnostics.Process]::Start($psi) }
    catch { return [pscustomobject]@{ ExitCode = -2; Out = ''; Err = "could not start ${FilePath}: $($_.Exception.Message)"; TimedOut = $false } }
    if (-not $p.WaitForExit($TimeoutSec * 1000)) {
        try { & "$env:SystemRoot\System32\taskkill.exe" /T /F /PID $p.Id 2>&1 | Out-Null } catch { }
        return [pscustomobject]@{ ExitCode = -1; Out = ''; Err = "timed out after $TimeoutSec s"; TimedOut = $true }
    }
    $p.WaitForExit()
    $result = [pscustomobject]@{ ExitCode = $p.ExitCode; Out = (Read-SharedText $outFile); Err = (Read-SharedText $errFile); TimedOut = $false }
    Remove-Item -LiteralPath $outFile, $errFile -Force -ErrorAction SilentlyContinue
    return $result
}

function Read-SharedText([string]$path) {
    # Opens the file even while another process still has it open for writing.
    if (-not (Test-Path -LiteralPath $path)) { return '' }
    $fs = [System.IO.File]::Open($path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::ReadWrite -bor [System.IO.FileShare]::Delete)
    try { $sr = New-Object System.IO.StreamReader($fs, $utf8NoBom); return $sr.ReadToEnd() } finally { $fs.Dispose() }
}

function Invoke-Unity([string[]]$Arguments, [int]$TimeoutSec = 30) {
    # Test seam: DASHBLADE_HOOKS_UNITY_PORT points every call at another port (e.g. 1) to exercise the
    # "Editor not reachable" path with the real CLI.
    $all = @($Arguments)
    if ($env:DASHBLADE_HOOKS_UNITY_PORT) { $all += @('--port', $env:DASHBLADE_HOOKS_UNITY_PORT) }
    $r = Invoke-Detached (Get-UnityExe) $all $TimeoutSec
    # The CLI reports some failures (e.g. EDITOR_NOT_RUNNING) with exit code 0 and an envelope:
    # {"success": false, "errors": [{"code": ..., "message": ...}]}. Turn that into a failure.
    $t = $r.Out.Trim()
    if ($t.StartsWith('{') -and $t -match '"success"\s*:\s*false') {
        $envelope = $null
        try { $envelope = $t | ConvertFrom-Json } catch { }
        if ($envelope -and (Get-Prop $envelope 'success') -eq $false) {
            $first = @(Get-Prop $envelope 'errors') | Select-Object -First 1
            $code = [string](Get-Prop $first 'code')
            $msg = ([string](Get-Prop $first 'message') -split "`r?`n")[0]
            if ($r.ExitCode -eq 0) { $r.ExitCode = 1 }
            $r.Err = (("$code $msg").Trim() + ' ' + $r.Err).Trim()
            $r.Out = ''
        }
    }
    return $r
}

function Test-Transient([string]$text) {
    # Unity stops answering for a moment while it reloads scripts.
    return ($text -match "isn't reachable|is not reachable|not reachable|ECONNREFUSED|ECONNRESET|domain reload|socket hang up")
}

function Get-OneLine([string]$text, [int]$max = 300) {
    $t = (($text -split "`r?`n") | Where-Object { $_.Trim() } | Select-Object -First 3) -join ' | '
    if ($t.Length -gt $max) { $t = $t.Substring(0, $max) + '...' }
    return $t.Trim().TrimEnd('.')
}

# ---------- Unity Editor state and compilation ----------

function Get-EditorState([int]$BudgetSec = 20) {
    $deadline = (Get-Date).AddSeconds($BudgetSec)
    $last = $null
    do {
        $r = Invoke-Unity @('command', 'editor', 'status', '--json') 15
        $last = $r
        if ($r.ExitCode -eq 0) {
            $s = $null
            try { $s = $r.Out | ConvertFrom-Json } catch { }
            if ($s -and (Get-Prop $s 'status')) {
                return [pscustomobject]@{
                    Ok = $true; Status = [string](Get-Prop $s 'status'); PlayMode = [string](Get-Prop $s 'playMode')
                    Compiling = [bool](Get-Prop $s 'compiling'); Reloading = [bool](Get-Prop $s 'domainReloadInProgress'); Reason = ''
                }
            }
        }
        if ($r.TimedOut) { break }
        if (-not (Test-Transient "$($r.Err) $($r.Out)")) { break }
        Start-Sleep -Milliseconds 1000
    } while ((Get-Date) -lt $deadline)
    $why = Get-OneLine "$($last.Err) $($last.Out)"
    if ($last.TimedOut) { $why = 'the Editor did not answer in time (a dialog may be open in Unity)' }
    if (-not $why) { $why = "unity exited with code $($last.ExitCode)" }
    return [pscustomobject]@{ Ok = $false; Status = ''; PlayMode = ''; Compiling = $false; Reloading = $false; Reason = "Unity Editor not reachable: $why" }
}

function Format-CompileError($e) {
    if ($e -is [string]) { return $e }
    $file = Get-Prop $e 'file'; if (-not $file) { $file = Get-Prop $e 'path' }
    $line = Get-Prop $e 'line'; $col = Get-Prop $e 'column'
    $msg = Get-Prop $e 'message'; if (-not $msg) { $msg = ($e | ConvertTo-Json -Compress) }
    if ($file) { return "${file}(${line},${col}): $msg" }
    return [string]$msg
}

function Invoke-Recompile([int]$BudgetSec = 90) {
    # Returns State = passed | failed | not_run, Errors = string[], Reason.
    $deadline = (Get-Date).AddSeconds($BudgetSec)
    $triggered = $false
    $immediate = ''
    while ((Get-Date) -lt $deadline) {
        $r = Invoke-Unity @('command', 'script', 'recompile', '--json') 30
        if ($r.ExitCode -eq 0) {
            $triggered = $true
            try { $immediate = [string](Get-Prop ($r.Out | ConvertFrom-Json) 'status') } catch { }
            break
        }
        if ("$($r.Out) $($r.Err)" -match 'still have compile errors|"status"\s*:\s*"failed"') {
            # Nothing changed since a failed compile (exit 6): the errors are still current, read them below.
            $triggered = $true; $immediate = 'failed'
            break
        }
        if ($r.TimedOut -or -not (Test-Transient "$($r.Err) $($r.Out)")) {
            return [pscustomobject]@{ State = 'not_run'; Errors = @(); Reason = "recompile request failed: $(Get-OneLine "$($r.Err) $($r.Out)")" }
        }
        Start-Sleep -Milliseconds 1000
    }
    if (-not $triggered) { return [pscustomobject]@{ State = 'not_run'; Errors = @(); Reason = "Unity did not accept a recompile within $BudgetSec s" } }
    if ($immediate -ne 'up_to_date') { Start-Sleep -Milliseconds 700 }
    # Measured 2026-12-13: right after a fixed compile Unity can briefly report
    # {"status":"completed","failed":false,"errors":[],"compilationFailed":true} - the last flag is
    # left over from the previous compile and clears ~3 s later. A result only counts once the two
    # flags agree, or once errors are listed; a state that never settles is reported as NOT RUN.
    $unsettledSince = $null
    $lastState = ''
    while ((Get-Date) -lt $deadline) {
        $r = Invoke-Unity @('command', 'script', 'recompile_status', '--json') 15
        if ($r.ExitCode -eq 0) {
            $s = $null
            try { $s = $r.Out | ConvertFrom-Json } catch { }
            if ($s) {
                $status = [string](Get-Prop $s 'status')
                $failedFlag = [bool](Get-Prop $s 'failed')
                $compileFailedFlag = [bool](Get-Prop $s 'compilationFailed')
                $errs = @(@(Get-Prop $s 'errors') | Where-Object { $null -ne $_ } | ForEach-Object { Format-CompileError $_ })
                $lastState = "status=$status failed=$failedFlag compilationFailed=$compileFailedFlag errors=$($errs.Count)"
                if ($status -eq 'completed' -or $status -eq 'up_to_date') {
                    if ($errs.Count -gt 0) { return [pscustomobject]@{ State = 'failed'; Errors = $errs; Reason = '' } }
                    if (-not $failedFlag -and -not $compileFailedFlag) { return [pscustomobject]@{ State = 'passed'; Errors = @(); Reason = '' } }
                    if ($null -eq $unsettledSince) { $unsettledSince = Get-Date }
                    elseif (((Get-Date) - $unsettledSince).TotalSeconds -gt 15) {
                        return [pscustomobject]@{ State = 'not_run'; Errors = @(); Reason = "Unity's compile status did not settle ($lastState); read errors with: unity command console get --level error" }
                    }
                }
                else { $unsettledSince = $null }
            }
        }
        elseif ($r.TimedOut -or -not (Test-Transient "$($r.Err) $($r.Out)")) {
            return [pscustomobject]@{ State = 'not_run'; Errors = @(); Reason = "recompile status failed: $(Get-OneLine "$($r.Err) $($r.Out)")" }
        }
        Start-Sleep -Milliseconds 1000
    }
    return [pscustomobject]@{ State = 'not_run'; Errors = @(); Reason = "compilation did not finish within $BudgetSec s ($lastState)" }
}

# ---------- git: what changed, and a fingerprint of it ----------

function Invoke-Git([string[]]$Arguments) {
    $r = Invoke-Tool 'git' (@('-c', 'core.quotepath=false') + $Arguments) 30
    if ($r.ExitCode -ne 0) { throw "git $($Arguments -join ' ') failed: $(Get-OneLine $r.Err)" }
    return @(($r.Out -split "`r?`n") | Where-Object { $_ -ne '' })
}

function Get-CurrentBranch { return @(Invoke-Git @('rev-parse', '--abbrev-ref', 'HEAD'))[0] }

function Test-UnityChanges {
    # True when Assets/ProjectSettings/Packages have uncommitted changes, or differ between main and this branch.
    $dirty = @(Invoke-Git (@('status', '--porcelain', '--') + $script:UnityPaths))
    if ($dirty.Count -gt 0) { return $true }
    $branch = Get-CurrentBranch
    if ($branch -eq 'main' -or $branch -eq 'HEAD') { return $false }
    $base = $null
    try { $base = @(Invoke-Git @('merge-base', 'HEAD', 'main'))[0] } catch { return $true }
    $diff = @(Invoke-Git (@('diff', '--name-only', $base, 'HEAD', '--') + $script:UnityPaths))
    return ($diff.Count -gt 0)
}

function Get-UnityFingerprint {
    # Content hash of every tracked or untracked (not ignored) file under Assets, ProjectSettings and Packages.
    # Independent of commits: the same files give the same fingerprint before and after a commit.
    $files = @(@(Invoke-Git (@('ls-files', '-co', '--exclude-standard', '--') + $script:UnityPaths)) |
        Where-Object { Test-Path -LiteralPath (Join-Path $script:ProjectDir $_) -PathType Leaf } | Sort-Object -Unique)
    if ($files.Count -eq 0) { return 'empty' }
    $hashes = @($files | & git -C $script:ProjectDir -c core.quotepath=false hash-object --stdin-paths)
    if ($LASTEXITCODE -ne 0 -or $hashes.Count -ne $files.Count) { throw 'git hash-object failed while fingerprinting' }
    $sb = New-Object System.Text.StringBuilder
    for ($i = 0; $i -lt $hashes.Count; $i++) { [void]$sb.Append($files[$i]).Append(' ').Append($hashes[$i]).Append("`n") }
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $bytes = $sha.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($sb.ToString()))
    return (-join ($bytes | ForEach-Object { $_.ToString('x2') }))
}

# ---------- verification record ----------

function Read-VerificationRecord {
    if (-not (Test-Path -LiteralPath $script:RecordPath)) { return $null }
    try { return (Get-Content -LiteralPath $script:RecordPath -Raw | ConvertFrom-Json) } catch { return $null }
}

function Write-VerificationRecord($record) {
    New-Item -ItemType Directory -Force -Path $script:StateDir | Out-Null
    [System.IO.File]::WriteAllText($script:RecordPath, ($record | ConvertTo-Json -Depth 6), $utf8NoBom)
}

# ---------- plan file and declared intentional red tests ----------

function Get-PlanPath {
    # feature/F09-dash-impact-polish -> Docs/Plans/F09-dash-impact-polish.md ; fix/x -> fix-x.md ; chore/x -> chore-x.md
    $branch = Get-CurrentBranch
    $name = $null
    if ($branch -match '^feature/(.+)$') { $name = $Matches[1] }
    elseif ($branch -match '^(fix|chore)/(.+)$') { $name = "$($Matches[1])-$($Matches[2])" }
    if (-not $name) { return $null }
    $p = Join-Path $script:ProjectDir ("Docs\Plans\" + $name + '.md')
    if (Test-Path -LiteralPath $p) { return $p }
    return $null
}

function Get-DeclaredRedTests {
    # Bullets with a backticked test name under "## Intentional red tests" in the current branch's plan.
    $plan = Get-PlanPath
    if (-not $plan) { return @() }
    $inSection = $false
    $names = @()
    foreach ($line in (Get-Content -LiteralPath $plan)) {
        if ($line -match '^##\s') { $inSection = ($line -match '^##\s+Intentional red tests') ; continue }
        if ($inSection -and $line -match '^\s*[-*]\s+`([^`]+)`') { $names += $Matches[1].Trim() }
    }
    return $names
}
