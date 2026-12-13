# PostToolUse hook: recompile in the open Editor after a C# or assembly-definition edit and send any
# compile errors straight back to the agent.
# Trigger: Edit|Write|MultiEdit, filtered in settings.json to *.cs and *.asmdef files.
# Never silent: if the Editor is closed, busy behind a dialog or in Play Mode, the agent and the
# developer are both told that the compile check did NOT run. It never recompiles during Play Mode.

. "$PSScriptRoot\HookCommon.ps1"

$started = Get-Date
try {
    $in = Read-HookInput
    $path = [string](Get-Prop (Get-Prop $in 'tool_input') 'file_path')
    if ($path -notmatch '\.(cs|asmdef|asmref)\s*$') { exit 0 }
    $name = Split-Path -Leaf $path

    $state = Get-EditorState 20
    if (-not $state.Ok) {
        Exit-Block "Compile check NOT run after your edit to ${name}: $($state.Reason). The change is unverified: say so in your report and do not claim it compiles." "Compile check NOT run ($name): $($state.Reason)"
    }
    if ($state.PlayMode -and $state.PlayMode -ne 'stopped') {
        Exit-Block "Compile check NOT run after your edit to ${name}: the Unity Editor is in Play Mode ($($state.PlayMode)). Ask the developer to stop Play Mode; until then the change is unverified." "Compile check NOT run ($name): the Editor is in Play Mode"
    }

    $c = Invoke-Recompile 90
    $secs = [math]::Round(((Get-Date) - $started).TotalSeconds, 1)
    if ($c.State -eq 'passed') { exit 0 }
    if ($c.State -eq 'failed') {
        $list = @($c.Errors | Select-Object -First 20)
        $more = ''
        if (@($c.Errors).Count -gt 20) { $more = "`n(and $(@($c.Errors).Count - 20) more)" }
        $body = ($list -join "`n")
        if (-not $body) { $body = '(Unity reported a failed compilation but listed no errors; read them with: unity command console get --level error)' }
        Exit-Block ("Your edit to $name leaves the project NOT compiling ($(@($c.Errors).Count) error(s)):`n$body$more`nFix these before anything else. If they are expected only because the change spans files you have not written yet, write those files next and make sure this check passes.") "Compile check FAILED after $name ($(@($c.Errors).Count) error(s), $secs s)"
    }
    Exit-Block "Compile check NOT run after your edit to ${name}: $($c.Reason). The change is unverified: say so in your report." "Compile check NOT run ($name): $($c.Reason)"
}
catch {
    Exit-Block "Compile check hook error: $(Get-ErrorText $_). The compile check was NOT done; report the change as unverified and tell the developer the hook needs checking." "Compile check hook error: $(Get-ErrorText $_)"
}
