# PreToolUse hook: keep text edits away from Unity's serialized files.
# Trigger: Edit|Write|MultiEdit|NotebookEdit always; Bash|PowerShell only when the command names a
#          protected file type (filtered with `if` in settings.json).
# File tools: a protected path is denied.
# Shell commands that name a protected file (or the verification record) are allowed only when they are
# one plain line that is plainly read-only (an allowlist, so anything unknown is denied):
#   - one line of printable ASCII. Outside quotes only letters, digits, spaces and _ - . / : , @ % + = * ?
#     ~ ' " | & ; > (and \ in PowerShell, for Windows paths); $ only as $null. Inside single quotes any
#     printable ASCII; inside double quotes no $, backtick or (Bash) backslash. So no brackets, blocks,
#     $( ), backticks, # comments, < or here-documents, line continuations or curly quotes;
#   - every part (split on ; | && ||) runs a bare program name from $readOnly, or git with a subcommand
#     from $gitSubs, or `unity` (anything but `asset write_text`), or find without -delete/-exec/-fprint;
#     no leading NAME=value or NAME+=value settings;
#   - git takes only the global options in $gitGlobal before its subcommand, and no option that is
#     (a shortened form of) one that writes a file or runs a program;
#   - redirects only discard output (2>&1, >/dev/null, 2>$null) or write a plain, non-protected path.
# `git restore`/`checkout` of a protected file is allowed: it puts back a committed version.
#
# What this guard is for (Lesson 7): stopping the agent from editing serialized files as text by
# accident, in the forms an agent actually uses. It is not a sandbox against a determined attacker;
# a command that never names a protected file is not checked. Known limits: Docs/Plans/chore-hw03-workflow.md.
# Fails closed: any error, empty or broken input denies the call, and settings.json sets onFailure = block.
#
# Self-contained on purpose (does not load HookCommon.ps1): it runs before every file edit, so it
# stays as close as possible to the bare Windows PowerShell start-up time. ASCII-only file.
# Test inputs and a runner: .claude/hooks/tests/

$ErrorActionPreference = 'Stop'
$utf8 = New-Object System.Text.UTF8Encoding($false)
[Console]::InputEncoding = $utf8
[Console]::OutputEncoding = $utf8

$extPattern = '\.(unity|prefab|asset|meta|mat|anim|controller|overrideController|physicsMaterial2D|physicMaterial|spriteatlas|spriteatlasv2|scenetemplate|mixer|playable|signal|lighting|mask|preset|renderTexture|terrainlayer)\b'
$recordPattern = 'Library[\\/]+ClaudeHooks'
$protected = '(' + $extPattern + '|' + $recordPattern + ')'

# Programs that only read files or print (lower case). PowerShell aliases included. Deliberately absent:
# sort and uniq (they can write an output file), file, xxd, every interpreter and wrapper.
$readOnly = @(
    'cat', 'head', 'tail', 'grep', 'egrep', 'fgrep', 'rg', 'ls', 'wc', 'stat', 'diff', 'cmp', 'md5sum', 'sha1sum',
    'sha256sum', 'od', 'strings', 'echo', 'printf', 'test', 'true', 'false', 'pwd', 'cd', 'basename', 'dirname',
    'realpath', 'readlink', 'jq', 'tree', 'du', 'cut', 'tr', 'nl', 'column',
    'get-content', 'gc', 'type', 'select-string', 'sls', 'select-object', 'select', 'get-childitem', 'gci', 'dir',
    'get-item', 'gi', 'get-itemproperty', 'gp', 'test-path', 'resolve-path', 'rvpa', 'measure-object', 'measure',
    'where-object', 'where', 'sort-object', 'format-list', 'fl', 'format-table', 'ft', 'out-string', 'out-host',
    'write-output', 'write', 'write-host', 'get-filehash', 'compare-object', 'convertfrom-json', 'convertto-json',
    'split-path', 'join-path', 'get-location', 'set-location')
# git subcommands allowed in a command that names a protected file.
$gitSubs = @('status', 'diff', 'log', 'show', 'blame', 'annotate', 'ls-files', 'ls-tree', 'cat-file', 'rev-parse',
    'rev-list', 'merge-base', 'restore', 'checkout', 'switch', 'add', 'commit', 'reset', 'branch',
    'hash-object', 'check-ignore', 'check-attr', 'shortlog', 'describe', 'reflog', 'tag')
# Not listed on purpose: grep (-O/--open-files-in-pager runs a program), fetch, pull, push (--upload-pack,
# --receive-pack, --exec), remote, stash (-u removes untracked files). They still work in any command
# that names no protected file.
# git options allowed before the subcommand (-C takes a value).
$gitGlobal = @('-C', '--no-pager', '-P', '--no-optional-locks', '--literal-pathspecs', '--no-replace-objects')
# git long options that write a file or run a program; git also accepts any unambiguous prefix of them.
$gitDangerous = @('output', 'open-files-in-pager', 'upload-pack', 'receive-pack', 'exec', 'exec-path', 'config-env', 'namespace')

$cliHint = 'Unity serializes these files itself, so a text edit is lost or corrupts the asset when the open Editor saves. Use Unity CLI commands so the Editor makes the change (for example: unity command component set_field --target <asset path or object> --field <name> --value <json>; unity command asset move; unity command scene save). If no command fits, stop and ask the developer.'
$ruleHint = 'When a command names a Unity serialized file or the verification record, the guard allows only one line of plain read-only commands (cat, grep, rg, ls, find, Get-Content, Select-String, Get-ChildItem, git diff/log/show/restore, unity command ...) joined with |, &&, || or ;, using plain ASCII characters: no brackets or braces outside quotes, $ (except $null), backticks, #, <, here-documents, settings before the program, inline scripts, or redirects other than discarding output or writing a non-protected file. To read the file, use one simple read command or the Read tool; run anything else as a separate command that does not name the file. For a commit message or pull request body that names such a file, write the text to a file and use git commit -F <file> or gh pr create --body-file <file> (or several -m options).'

function Exit-Deny([string]$reason) {
    $out = @{ hookSpecificOutput = @{ hookEventName = 'PreToolUse'; permissionDecision = 'deny'; permissionDecisionReason = $reason } }
    [Console]::Out.Write(($out | ConvertTo-Json -Compress -Depth 4))
    exit 0
}

function Get-Field($obj, [string]$name) {
    if ($null -eq $obj) { return $null }
    $p = $obj.PSObject.Properties[$name]
    if ($p) { return $p.Value }
    return $null
}

function Test-ProtectedPath([string]$path) {
    if (-not $path) { return $false }
    return (($path -match ($extPattern + '\s*$')) -or ($path -match $recordPattern))
}

# ---- A small shell reader: splits a command into parts and words, collects redirect targets, and
# ---- flags constructs that can hide what runs. Not a full shell parser; anything odd is "danger".

function New-ParseState {
    return @{
        Segs = New-Object System.Collections.Generic.List[object]
        Words = New-Object System.Collections.Generic.List[string]
        Redirs = New-Object System.Collections.Generic.List[string]
        Sb = New-Object System.Text.StringBuilder
        InWord = $false; Redirect = $false; Danger = ''
    }
}

function Close-Word($st) {
    if (-not $st.InWord) { return }
    if ($st.Redirect) { $st.Redirs.Add($st.Sb.ToString()); $st.Redirect = $false }
    else { $st.Words.Add($st.Sb.ToString()) }
    [void]$st.Sb.Clear(); $st.InWord = $false
}

function Close-Segment($st) {
    Close-Word $st
    if ($st.Redirect) { if (-not $st.Danger) { $st.Danger = 'a redirect without a target' }; $st.Redirect = $false }
    if ($st.Words.Count -gt 0) { $st.Segs.Add([string[]]$st.Words.ToArray()) }
    $st.Words.Clear()
}

function Set-Danger($st, [string]$what) { if (-not $st.Danger) { $st.Danger = $what } }

function Read-ShellCommand([string]$text, [bool]$bash) {
    # $bash: backslash escapes (Bash); otherwise backslashes are literal (PowerShell paths).
    $st = New-ParseState
    $q = ''
    $n = $text.Length
    for ($i = 0; $i -lt $n; $i++) {
        $c = $text.Substring($i, 1)
        $next = ''; if ($i + 1 -lt $n) { $next = $text.Substring($i + 1, 1) }

        # One plain line: no line breaks, tabs or non-ASCII characters anywhere (curly quotes count as
        # quotes in PowerShell; a line break can hide behind a quote the reader misjudges).
        $code = [int][char]$c
        if ($code -lt 32 -or $code -gt 126) { Set-Danger $st 'a line break, tab or non-ASCII character (one plain line only)'; continue }

        if ($q -eq "'") {
            if ($c -eq "'") { $q = '' } else { [void]$st.Sb.Append($c) }
            continue
        }
        if ($q -eq '"') {
            if ($c -eq '"') { $q = ''; continue }
            if ($c -eq '$' -or $c -eq '`') { Set-Danger $st 'a $ or backtick inside double quotes (use single quotes)' }
            if ($bash -and $c -eq '\') { Set-Danger $st 'a backslash inside double quotes (use single quotes)' }
            [void]$st.Sb.Append($c); continue
        }

        if ($c -eq "'" -or $c -eq '"') { $q = $c; $st.InWord = $true; continue }
        if ($c -eq '$') {
            $isNull = ($i + 5 -le $n) -and ($text.Substring($i, 5) -eq '$null') -and ($i + 5 -ge $n -or $text.Substring($i + 5, 1) -notmatch '[A-Za-z0-9_]')
            if ($isNull) { [void]$st.Sb.Append('$null'); $st.InWord = $true; $i += 4; continue }
            Set-Danger $st 'a $ outside quotes (only $null is allowed)'; continue
        }
        if ($c -eq '\' -and -not $bash) { [void]$st.Sb.Append($c); $st.InWord = $true; continue }   # Windows paths
        if ($c -cnotmatch '^[A-Za-z0-9 _./:,@%+=*?~|&;>-]$') { Set-Danger $st "the character '$c' outside quotes"; continue }
        if ($c -eq ';') { Close-Segment $st; continue }
        if ($c -eq '|') { Close-Segment $st; if ($next -eq '|') { $i++ }; continue }
        if ($c -eq '&') {
            if ($next -eq '&') { Close-Segment $st; $i++; continue }
            if ($next -eq '>') { Close-Word $st; $i++; if ($i + 1 -lt $n -and $text[$i + 1] -eq '>') { $i++ }; $st.Redirect = $true; continue }
            Set-Danger $st 'a single & (a background job or a call operator)'; continue
        }
        if ($c -eq '>') {
            # A file-descriptor number or PowerShell's * stream right before > belongs to the redirect.
            if ($st.InWord -and -not $st.Redirect -and ($st.Sb.ToString() -match '^(\d|\*)$')) { [void]$st.Sb.Clear(); $st.InWord = $false }
            else { Close-Word $st }
            if ($next -eq '>' -or $next -eq '|') { $i++ }
            if ($i + 1 -lt $n -and $text[$i + 1] -eq '&') {
                # Duplicating a stream (2>&1, >&2, >&-) writes no file; Bash >&name writes the file "name".
                $j = $i + 2
                while ($j -lt $n -and ($text.Substring($j, 1) -match '[0-9-]')) { $j++ }
                if ($j -gt $i + 2 -and ($j -ge $n -or $text.Substring($j, 1) -match '[ ;|&]')) { $i = $j - 1; continue }
                $i++
            }
            $st.Redirect = $true; continue
        }
        if ($c -eq ' ') { Close-Word $st; continue }
        [void]$st.Sb.Append($c); $st.InWord = $true
    }
    if ($q) { Set-Danger $st 'an unclosed quote' }
    Close-Segment $st
    return $st
}

function Test-GitArgs([string[]]$a) {
    $sub = ''
    for ($j = 0; $j -lt $a.Count; $j++) {
        if ($a[$j] -ceq '-c') { return 'uses git -c (a config override can run a program)' }
        if ($a[$j] -ceq '-C') { $j++; continue }
        if ($a[$j].StartsWith('-')) {
            if ($gitGlobal -ccontains $a[$j]) { continue }
            return "uses git option $($a[$j]) before the subcommand, which is not on the guard's list"
        }
        $sub = $a[$j]; break
    }
    if ($gitSubs -notcontains $sub.ToLowerInvariant()) { return "runs git $sub, which is not on the guard's list of git subcommands" }
    foreach ($w in $a) {
        if ($w -cmatch '^-O') { return "uses git option $w, which runs a program" }
        if ($w -match '^--([A-Za-z][\w-]*)') {
            $name = $Matches[1].ToLowerInvariant()
            foreach ($d in $gitDangerous) {
                if ($d.StartsWith($name)) { return "uses git option $w (git reads it as --$d, which writes a file or runs a program)" }
            }
        }
    }
    return $null
}

function Find-ShellProblem([string]$tool, [string]$command) {
    # Returns why the command is refused, or $null when it may run.
    if ($command -notmatch $protected) { return $null }
    $p = Read-ShellCommand $command ($tool -eq 'Bash')
    if ($p.Danger) { return "contains $($p.Danger)" }

    foreach ($t in $p.Redirs) {
        $target = $t.Trim()
        if ($target -match '^(\$null|/dev/null|nul)$') { continue }
        if ($target -notmatch '^[A-Za-z0-9_./:\\ -]+$') { return "redirects output into '$target' (only a plain path without wildcards or variables may be written)" }
        if ($target -match $protected) { return "redirects output into a protected file ($target)" }
    }

    foreach ($words in $p.Segs) {
        $i = 0
        # NAME=value settings (GIT_EXTERNAL_DIFF, GIT_CONFIG_*, LD_PRELOAD, ...) can make a listed program
        # run another one, and a variable can carry a protected path: refuse them all here.
        if ($words[0] -match '^[A-Za-z_][A-Za-z0-9_]*\+?=') { return "sets $($words[0] -replace '\+?=.*$', '=...'), and a setting can change what a program runs" }
        # A bare name only: a path or variable as the program could be anything, whatever its last part says.
        if ($words[0] -notmatch '^[A-Za-z][A-Za-z0-9_-]*(\.exe)?$') { return "runs '$($words[0])', which is not a plain program name" }
        $prog = ($words[0] -replace '\.exe$', '').ToLowerInvariant()
        $rest = [string[]]@()
        if ($i + 1 -lt $words.Count) { $rest = [string[]]$words[($i + 1)..($words.Count - 1)] }

        if ($prog -eq 'git') { $why = Test-GitArgs $rest; if ($why) { return $why }; continue }
        if ($prog -eq 'unity') {
            if ($rest -contains 'write_text') { return 'writes raw text into an asset (unity command asset write_text)' }
            continue
        }
        if ($prog -eq 'find') {
            foreach ($w in $rest) { if ($w -match '^-(delete|exec|execdir|ok|okdir|fprint|fprint0|fprintf|fls)$') { return "uses find $w, which deletes, writes or runs a program" } }
            continue
        }
        if ($readOnly -notcontains $prog) { return "runs $($words[$i]), which is not on the guard's list of read-only commands" }
        foreach ($w in $rest) { if ($w -match '^--pre(=|$)') { return "uses $w, which runs a program on each file" } }
    }
    return $null
}

try {
    $raw = [Console]::In.ReadToEnd()
    if ([string]::IsNullOrWhiteSpace($raw)) { Exit-Deny 'Guard hook received no input, so it blocked this call to be safe. Tell the developer the guard hook needs checking.' }
    $in = $raw | ConvertFrom-Json
    $tool = [string](Get-Field $in 'tool_name')
    $ti = Get-Field $in 'tool_input'

    if ($tool -in @('Edit', 'Write', 'MultiEdit', 'NotebookEdit')) {
        $path = Get-Field $ti 'file_path'
        if (-not $path) { $path = Get-Field $ti 'notebook_path' }
        if (Test-ProtectedPath ([string]$path)) {
            $name = Split-Path -Leaf ([string]$path)
            if ([string]$path -match $recordPattern) {
                Exit-Deny "Blocked by a project hook: $name is the hooks' verification record. Only the test hook writes it; never edit it by hand."
            }
            Exit-Deny "Blocked by a project hook: $name is a Unity scene, prefab or serialized asset file. Don't edit it as text. $cliHint"
        }
        exit 0
    }

    if ($tool -in @('Bash', 'PowerShell')) {
        $why = Find-ShellProblem $tool ([string](Get-Field $ti 'command'))
        if ($why) { Exit-Deny "Blocked by a project hook: this command names a protected file and $why. $ruleHint $cliHint" }
        exit 0
    }
    exit 0
}
catch {
    Exit-Deny "Guard hook error ($(([string]$_.Exception.Message).Trim().TrimEnd('.'))); the call was blocked to be safe. Tell the developer the guard hook needs checking."
}
