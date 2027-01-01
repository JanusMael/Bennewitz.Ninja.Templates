<#
.SYNOPSIS
    Checks a repository's PowerShell scripts for the traps that reading a script can show, and changes nothing.

.DESCRIPTION
    Reads each .ps1 and .psm1 file that git tracks, or would if it were added, with PowerShell's own parser. It runs
    none of them. The numbers are those of the family's list of PowerShell traps, POWERSHELL-TRAPS.md.

    A breach of these fails:

      The script parses.
      18  A colon after a variable's name in a string, as in "$drive: full", names a variable on a drive.
      23  An automatic variable such as $PID is assigned, or is a parameter when it can't be set. Assigning $null is no
          breach, and neither is $LASTEXITCODE, which a test's stand-in for a program sets on purpose.
      59  A question mark after a variable's name in a string, as in "Copy $file?", is part of the name.
      61  A member such as [Math]::PI as a command's argument is that text, not the member.
      69  A -f among a method's arguments ends at the first comma, and its text asks for more than one value.
      72  A typographic quote stands where code has a quote.
      It starts neither Windows PowerShell nor cmd, unless a reason is recorded for the script.
      It says #Requires -Version 7 or later. Scripts that don't may be recorded as a count, which only goes down.

    These are only mentioned: a mandatory parameter of a script (26), a function named as a built-in alias (64),
    Read-Host -MaskInput (83), a -f whose text is not written there (69), and a type, module or assembly that the script
    names and this machine lacks.

    What a repository records is under "powershell" in its .github/repository.json, each entry with its reason:

      "withoutRequires": { "count": 11, "reason": "..." }    how many scripts may lack #Requires -Version 7
      "otherShells": { "<script>": "<reason>" }              scripts that may start Windows PowerShell or cmd
      "skip": { "<script or folder>": "<reason>" }           what is not read at all, such as a test's samples

    Only the maintainer records or raises one. Lowering one needs no permission.

    Exits 0 when nothing is found; 1 when the command line or the settings are wrong; 3 when it cannot run here, as
    without git; 4 when something is found; and 5 when nothing is, but a script could not be checked. Nothing is
    changed in any of them.

.PARAMETER Root
    The repository to check. The one that holds the current folder, when left out.

.PARAMETER Rest
    Any argument the other parameters don't take, which is an error.

.EXAMPLE
    pwsh -NoProfile -File scripts/Test-PowerShell.ps1

.EXAMPLE
    pwsh -NoProfile -File scripts/Test-PowerShell.ps1 -Root ../another-repository
#>

#Requires -Version 7.4
[CmdletBinding(PositionalBinding = $false)]
param(
    [string] $Root,
    [Parameter(ValueFromRemainingArguments)] [string[]] $Rest
)

# A copy, in every repository but Bennewitz.Ninja.Templates, whose scripts/Test-PowerShell.ps1 is the original
# (plans/00018 there): change it there. That repository's `repo-conventions check` reports a copy that is behind.

function Test-OutputRedirected {
    # Whether this process's output goes somewhere other than a terminal; a seam for a test to redefine.
    [Console]::IsOutputRedirected
}

function Write-Tag([string] $Tag, [string] $Text) {
    $line = '{0,-5} {1}' -f $Tag, $Text
    if ($Tag -eq 'FAIL' -and $env:GITHUB_ACTIONS -eq 'true') { $line = '::error::' + $line }
    if ($Host.Name -eq 'ConsoleHost' -and (Test-OutputRedirected)) {
        Write-Host $line
    } else {
        $colour = @{ 'ok' = 'Green'; '..' = 'DarkGray'; 'FAIL' = 'Red' }[$Tag]
        Write-Host $line -ForegroundColor $colour
    }
}

function Stop-Check([int] $Code, [string] $Why) {
    # Ends the check with an exit code of its own; Invoke-Check reads it back from the exception.
    $problem = [InvalidOperationException]::new($Why)
    $problem.Data['ExitCode'] = $Code
    throw $problem
}

function Read-Git([string] $Folder, [string[]] $Words) {
    # What a git command prints, in UTF-8 whatever this console's code page is, or nothing when it fails.
    $saved = [Console]::OutputEncoding
    try {
        [Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
        $printed = (& git -C $Folder @Words 2>$null) -join "`n"
        if ($LASTEXITCODE -eq 0) { $printed }
    } finally {
        [Console]::OutputEncoding = $saved
    }
}

function Resolve-Repository([string] $Folder) {
    if (-not (Get-Command git -CommandType Application -ErrorAction Ignore)) { Stop-Check 3 'git is not installed.' }
    $here = (Get-Location -PSProvider FileSystem).ProviderPath
    $full = if ($Folder) { [IO.Path]::GetFullPath($Folder, $here) } else { $here }
    if (-not [IO.Directory]::Exists($full)) { Stop-Check 1 "-Root names '$Folder', which is no folder." }
    $top = Read-Git $full @('rev-parse', '--show-toplevel')
    if (-not $top) { Stop-Check 1 "'$full' is in no git repository." }
    $top
}

function Read-Reason($Value, [string] $What) {
    if ($Value -isnot [string] -or [string]::IsNullOrWhiteSpace($Value)) {
        Stop-Check 1 "$What in .github/repository.json has no reason."
    }
    $Value.Trim()
}

function Read-Setting([string] $Repository) {
    # What repository.json records under "powershell", or the family's standard where it records nothing.
    $setting = @{ Count = 0; Source = "the family's standard"; OtherShells = @{}; Skip = @{} }
    $path = [IO.Path]::Combine($Repository, '.github', 'repository.json')
    if (-not [IO.File]::Exists($path)) { return $setting }
    try {
        $json = [IO.File]::ReadAllText($path) | ConvertFrom-Json -AsHashtable -ErrorAction Stop
    } catch {
        Stop-Check 1 ".github/repository.json is not valid JSON: $($_.Exception.Message)"
    }
    if ($json -isnot [System.Collections.IDictionary] -or -not $json.Contains('powershell')) { return $setting }
    $recorded = $json['powershell']
    if ($recorded -isnot [System.Collections.IDictionary]) { Stop-Check 1 '"powershell" in .github/repository.json is not an object.' }
    foreach ($name in $recorded.get_Keys()) {
        $value = $recorded[$name]
        if ($name -cnotin 'withoutRequires', 'otherShells', 'skip') {
            Stop-Check 1 "`"powershell`" in .github/repository.json has `"$name`", which is none of withoutRequires, otherShells and skip."
        }
        if ($value -isnot [System.Collections.IDictionary]) { Stop-Check 1 "`"$name`" in .github/repository.json is not an object." }
        if ($name -ceq 'withoutRequires') {
            if ($value['count'] -isnot [long] -or $value['count'] -lt 1) {
                Stop-Check 1 '"withoutRequires" in .github/repository.json needs a "count" of 1 or more; none at all is the standard.'
            }
            $setting.Source = '.github/repository.json: ' + (Read-Reason $value['reason'] '"withoutRequires"')
            $setting.Count = [int] $value['count']
            continue
        }
        $kept = $name -ceq 'skip' ? $setting.Skip : $setting.OtherShells
        foreach ($entry in $value.get_Keys()) { $kept[$entry.TrimEnd('/')] = Read-Reason $value[$entry] "`"$entry`" under `"$name`"" }
    }
    $setting
}

function Test-Under([string] $Path, [string] $Folder) {
    $Path -ceq $Folder -or $Path.StartsWith($Folder + '/', [StringComparison]::Ordinal)
}

function Get-ScriptPath([string] $Repository) {
    # The scripts git tracks or would add, relative to the repository, those it still lists but are gone left out.
    # git lists a file once for each side of a conflict, and two files may differ in case alone.
    $listed = Read-Git $Repository @('ls-files', '-z', '--cached', '--others', '--exclude-standard', '--', ':(icase)*.ps1', ':(icase)*.psm1')
    if ($null -eq $listed) { Stop-Check 5 "git could not list the files of '$Repository', so nothing was checked." }
    $paths = [System.Collections.Generic.SortedSet[string]]::new([StringComparer]::Ordinal)
    foreach ($path in $listed.Split([char] 0)) {
        if ($path -and [IO.File]::Exists([IO.Path]::Combine($Repository, $path))) { [void] $paths.Add($path) }
    }
    $paths
}

function Get-AssignedVariable([System.Management.Automation.Language.Ast] $Target) {
    # The variables an assignment's left side names, through a type in front and a list: [int] $a, $b = 1, 2.
    if ($Target -is [System.Management.Automation.Language.VariableExpressionAst]) { $Target }
    elseif ($Target -is [System.Management.Automation.Language.AttributedExpressionAst]) { Get-AssignedVariable $Target.Child }
    elseif ($Target -is [System.Management.Automation.Language.ArrayLiteralAst]) { foreach ($part in $Target.Elements) { Get-AssignedVariable $part } }
}

function Get-StartedProgram([System.Management.Automation.Language.CommandAst] $Command) {
    # The program a Start-Process names: what follows -FilePath, or else the first word that is no parameter's value.
    $switches = 'NoNewWindow', 'Wait', 'PassThru', 'LoadUserProfile', 'UseNewEnvironment', 'WhatIf', 'Confirm', 'Verbose', 'Debug'
    $first = $null
    $next = 'a word'
    foreach ($word in $Command.CommandElements | Select-Object -Skip 1) {
        if ($word -is [System.Management.Automation.Language.CommandParameterAst]) {
            $name = $word.ParameterName
            if ('FilePath' -like "$name*" -or $name -in 'Path', 'PSPath') {
                if ($word.Argument) { return $word.Argument }
                $next = 'the path'
            } else {
                $next = $word.Argument -or ($switches -like "$name*") ? 'a word' : 'a value'
            }
        } elseif ($next -eq 'the path') {
            return $word
        } elseif ($next -eq 'a value') {
            $next = 'a word'
        } elseif ($null -eq $first) {
            $first = $word
        }
    }
    $first
}

function Get-Finding([string] $Path, [hashtable] $Known) {
    # Each breach and mention in one script: its rule, whether it only is a mention, its line, and what to say.
    $tokens = $null
    $problems = $null
    $ast = [System.Management.Automation.Language.Parser]::ParseFile($Path, [ref] $tokens, [ref] $problems)
    $say = { param($Rule, $Extent, $Text, [switch] $Mention) [pscustomobject]@{ Rule = $Rule; Line = $Extent.StartLineNumber; Text = $Text; Mention = [bool] $Mention } }

    # The parser also looks up types and modules, and one that is missing here may be there where the script runs.
    $broken = $false
    foreach ($problem in $problems) {
        $missing = $problem.ErrorId -in 'TypeNotFound', 'CustomAttributeTypeNotFound', 'ModuleNotFoundDuringParse', 'ErrorLoadingAssembly'
        if (-not $missing) { $broken = $true }
        & $say 'parse' $problem.Extent ($missing ? "names what this machine does not have: $($problem.Message)" : "does not parse: $($problem.Message)") -Mention:$missing
    }

    # Most scripts hold no such character, and a look at every token of every script takes longer than all the rest.
    foreach ($token in $ast.Extent.Text -match '[\u2018-\u201E]' ? $tokens : @()) {
        # The closing quote too: one that opens with ' may be closed by a typographic one.
        if ($token.Kind -in 'StringLiteral', 'StringExpandable' -and $token.Text -match '^[\u2018-\u201E]|[\u2018-\u201E]\z') {
            & $say '72' $token.Extent 'a typographic quote stands where code has a quote; write a straight one.'
        }
    }

    foreach ($string in $ast.FindAll($Known.Kinds.ExpandableString, $true)) {
        foreach ($variable in $string.NestedExpressions) {
            if ($variable -isnot [System.Management.Automation.Language.VariableExpressionAst]) { continue }
            # In braces the name ends where it was meant to.
            if ($variable.Extent.Text.StartsWith('${')) { continue }
            $name = $variable.VariablePath.UserPath
            if ($variable.VariablePath.IsDriveQualified -and $variable.VariablePath.DriveName -notin $Known.Drives) {
                & $say '18' $variable.Extent "$($variable.Extent.Text) in a string is a variable on a drive called $($variable.VariablePath.DriveName); write `${name}: to end the name."
            } elseif ($name.Length -gt 1 -and $name.EndsWith('?')) {
                & $say '59' $variable.Extent "in a string the ? in $($variable.Extent.Text) is part of the name; write `${name}? to end it."
            }
        }
    }

    # A large repository has tens of thousands of commands, so no pipeline and no call for each of them.
    foreach ($command in $ast.FindAll($Known.Kinds.Command, $true)) {
        $called = $null
        foreach ($word in $command.CommandElements) {
            if ($null -eq $called) {
                # A variable or another expression: what it starts is not known here.
                $called = $word -is [System.Management.Automation.Language.StringConstantExpressionAst] -or $word -is [System.Management.Automation.Language.ExpandableStringExpressionAst] ? $word.Value : ''
                continue
            }
            # An argument stands alone, in a list, or joined to its parameter: -Name:value.
            $parts = $word
            if ($word -is [System.Management.Automation.Language.ArrayLiteralAst]) {
                $parts = $word.Elements
            } elseif ($word -is [System.Management.Automation.Language.CommandParameterAst]) {
                $parts = $word.Argument
                if ($called -eq 'Read-Host' -and 'MaskInput' -like "$($word.ParameterName)*") {
                    & $say '83' $word.Extent 'Read-Host -MaskInput never reads redirected input: Windows waits for ever, Linux ends the script.' -Mention
                }
            }
            foreach ($part in $parts) {
                if ($part -is [System.Management.Automation.Language.StringConstantExpressionAst] -and $part.StringConstantType -eq 'BareWord' -and $part.Value -match '^\[[\w.]+(?:\[[\w.,\[\] ]*\])?\]::\w') {
                    & $say '61' $part.Extent "$($part.Extent.Text) as an argument is that text, not the member; put it in parentheses."
                }
            }
        }
        if ($called -in 'Start-Process', 'saps', 'start') {
            $program = Get-StartedProgram $command
            $called = $program -is [System.Management.Automation.Language.StringConstantExpressionAst] -or $program -is [System.Management.Automation.Language.ExpandableStringExpressionAst] ? $program.Value : ''
        }
        if ($called -match '^(?:.*[\\/])?(powershell|cmd)(?:\.exe)?$') {
            & $say 'shell' $command.Extent "starts $($Matches[1]); use pwsh, or record the script's reason under `"otherShells`"."
        }
    }

    $assigned = @(
        foreach ($assignment in $ast.FindAll($Known.Kinds.Assignment, $true)) {
            $left = $assignment.Left
            if ($left -is [System.Management.Automation.Language.VariableExpressionAst]) { $left } else { Get-AssignedVariable $left }
        }
        foreach ($loop in $ast.FindAll($Known.Kinds.ForEach, $true)) { $loop.Variable }
        foreach ($sum in $ast.FindAll($Known.Kinds.Unary, $true)) {
            if ($sum.TokenKind -in 'PlusPlus', 'MinusMinus', 'PostfixPlusPlus', 'PostfixMinusMinus') { Get-AssignedVariable $sum.Child }
        }
    )
    foreach ($variable in $assigned) {
        # $global:PID is $PID.
        if ($Known.Automatic.Contains(($variable.VariablePath.UserPath -replace '^(?:global|script|local|private|variable):'))) {
            & $say '23' $variable.Extent "$($variable.Extent.Text) is an automatic variable, and is assigned; use another name."
        }
    }
    foreach ($parameter in $ast.FindAll($Known.Kinds.Parameter, $true)) {
        if ($Known.ReadOnly.Contains($parameter.Name.VariablePath.UserPath)) {
            & $say '23' $parameter.Extent "$($parameter.Name.Extent.Text) is an automatic variable that can't be set, so no call can give this parameter; use another name."
        }
    }

    foreach ($function in $ast.FindAll($Known.Kinds.Function, $true)) {
        if ($Known.Aliases.Contains($function.Name)) {
            & $say '64' $function.Extent "$($function.Name) is a built-in alias, which is run in place of this function." -Mention
        }
    }

    foreach ($parameter in $ast.ParamBlock ? $ast.ParamBlock.Parameters : @()) {
        foreach ($argument in $parameter.Attributes | Where-Object { $_ -is [System.Management.Automation.Language.AttributeAst] } | ForEach-Object NamedArguments) {
            if ($argument.ArgumentName -eq 'Mandatory' -and $argument.Argument.Extent.Text -ne '$false') {
                & $say '26' $argument.Extent "$($parameter.Name.Extent.Text) is mandatory, so without a console a run that lacks it fails before the script's first line." -Mention
            }
        }
    }

    foreach ($call in $ast.FindAll($Known.Kinds.Method, $true)) {
        # The last argument has no comma after it, so its -f ends where it was meant to.
        for ($i = 0; $null -ne $call.Arguments -and $i -lt $call.Arguments.Count - 1; $i++) {
            $argument = $call.Arguments[$i]
            if ($argument -isnot [System.Management.Automation.Language.BinaryExpressionAst] -or $argument.Operator -ne 'Format') { continue }
            # It is meant to end there too, where one value is all the text asks for, or the values are in parentheses.
            if ($argument.Right -is [System.Management.Automation.Language.ParenExpressionAst] -or $argument.Right -is [System.Management.Automation.Language.ArrayExpressionAst]) { continue }
            $text = $argument.Left -is [System.Management.Automation.Language.StringConstantExpressionAst] -or $argument.Left -is [System.Management.Automation.Language.ExpandableStringExpressionAst] ? $argument.Left.Value : $null
            if ($null -ne $text -and $text -notmatch '(?<!\{)(?:\{\{)*\{0*[1-9]') { continue }
            & $say '69' $argument.Extent "-f among a method's arguments ends at the first comma; put $($argument.Left.Extent.Text) -f and its values in parentheses." -Mention:($null -eq $text)
        }
    }

    $version = if ($ast.ScriptRequirements) { $ast.ScriptRequirements.RequiredPSVersion }
    if (-not $broken -and ($null -eq $version -or $version.Major -lt 7)) {
        & $say 'requires' $ast.Extent 'has no #Requires -Version 7.'
    }
}

function Format-Count([int] $Number) {
    "$Number script" + ($Number -eq 1 ? '' : 's')
}

function Get-Known {
    # What every script is read with. Each kind of node is found by .NET itself, by a delegate on its type: a
    # script block in its place would run once for every node of every script, which takes minutes.
    $is = [type].GetMethod('IsInstanceOfType')
    $kind = { param($Type) [Delegate]::CreateDelegate([Func[System.Management.Automation.Language.Ast, bool]], $Type, $is) }
    $aliases = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in [System.Management.Automation.Runspaces.InitialSessionState]::CreateDefault2().Commands) {
        if ($entry -is [System.Management.Automation.Runspaces.SessionStateAliasEntry]) { [void] $aliases.Add($entry.Name) }
    }
    @{
        Aliases   = $aliases
        Drives    = 'env', 'script', 'global', 'local', 'private', 'using', 'function', 'variable', 'alias', 'workflow'
        # about_Automatic_Variables, with $null and $LASTEXITCODE left out.
        Automatic = [System.Collections.Generic.HashSet[string]]::new([string[]] @('args', 'ConsoleFileName', 'EnabledExperimentalFeatures', 'Error', 'Event', 'EventArgs', 'EventSubscriber',
                    'ExecutionContext', 'false', 'foreach', 'HOME', 'Host', 'input', 'IsCoreCLR', 'IsLinux', 'IsMacOS', 'IsWindows',
                    'Matches', 'MyInvocation', 'NestedPromptLevel', 'PID', 'PROFILE', 'PSBoundParameters', 'PSCmdlet', 'PSCommandPath',
                    'PSCulture', 'PSDebugContext', 'PSEdition', 'PSHOME', 'PSItem', 'PSScriptRoot', 'PSSenderInfo', 'PSUICulture',
                    'PSVersionTable', 'PWD', 'Sender', 'ShellId', 'StackTrace', 'switch', 'this', 'true', '_', '?', '^', '$'), [StringComparer]::OrdinalIgnoreCase)
        # Measured in PowerShell 7.7.1: a call that gives a parameter of this name a value fails.
        ReadOnly  = [System.Collections.Generic.HashSet[string]]::new([string[]] @('EnabledExperimentalFeatures', 'ExecutionContext', 'false', 'HOME', 'Host', 'IsCoreCLR', 'IsLinux',
                    'IsMacOS', 'IsWindows', 'MyInvocation', 'null', 'PID', 'PSCulture', 'PSEdition', 'PSHOME', 'PSUICulture', 'PSVersionTable', 'ShellId',
                    'true'), [StringComparer]::OrdinalIgnoreCase)
        Kinds     = @{
            Unary            = & $kind ([System.Management.Automation.Language.UnaryExpressionAst])
            Parameter        = & $kind ([System.Management.Automation.Language.ParameterAst])
            ExpandableString = & $kind ([System.Management.Automation.Language.ExpandableStringExpressionAst])
            Command          = & $kind ([System.Management.Automation.Language.CommandAst])
            Assignment       = & $kind ([System.Management.Automation.Language.AssignmentStatementAst])
            ForEach          = & $kind ([System.Management.Automation.Language.ForEachStatementAst])
            Function         = & $kind ([System.Management.Automation.Language.FunctionDefinitionAst])
            Method           = & $kind ([System.Management.Automation.Language.InvokeMemberExpressionAst])
        }
    }
}

function Invoke-Check {
    # Does the work and returns the exit code; the help above says what each means.
    [CmdletBinding()]
    param([string] $Folder, [string[]] $Strays)
    Set-StrictMode -Version Latest
    $ErrorActionPreference = 'Stop'
    try {
        if ($null -ne $Strays -and $Strays.Count) { Stop-Check 1 "'$($Strays[0])' is not a parameter Test-PowerShell takes; -? lists them." }
        $repository = Resolve-Repository $Folder
        $setting = Read-Setting $repository
        $scripts = @(Get-ScriptPath $repository)
    } catch [InvalidOperationException] {
        if (-not $_.Exception.Data.Contains('ExitCode')) { throw }
        Write-Tag 'FAIL' $_.Exception.Message
        return $_.Exception.Data['ExitCode']
    }

    $unused = [System.Collections.Generic.HashSet[string]]::new([string[]] @(@($setting.Skip.get_Keys()) + @($setting.OtherShells.get_Keys())))
    $known = Get-Known
    $breaches = 0
    $read = 0
    $unread = 0
    $lacking = [System.Collections.Generic.List[string]]::new()
    foreach ($path in $scripts) {
        $skipped = @($setting.Skip.get_Keys() | Where-Object { Test-Under $path $_ })
        if ($skipped.Count) {
            foreach ($entry in $skipped) { [void] $unused.Remove($entry) }
            continue
        }
        $read++
        try {
            $findings = @(Get-Finding ([IO.Path]::Combine($repository, $path)) $known)
        } catch {
            Write-Tag 'FAIL' "${path}: not checked: $($_.Exception.GetBaseException().Message)"
            $unread++
            continue
        }
        foreach ($finding in $findings) {
            if ($finding.Rule -eq 'requires') { $lacking.Add($path); continue }
            if ($finding.Rule -eq 'shell' -and $setting.OtherShells.Contains($path)) { [void] $unused.Remove($path); continue }
            $trap = $finding.Rule -match '^\d' ? "trap $($finding.Rule): " : ''
            Write-Tag ($finding.Mention ? '..' : 'FAIL') "${path}:$($finding.Line) $trap$($finding.Text)"
            if (-not $finding.Mention) { $breaches++ }
        }
    }

    $have = (Format-Count $lacking.Count) + ($lacking.Count -eq 1 ? ' has' : ' have')
    if ($lacking.Count -gt $setting.Count) {
        Write-Tag 'FAIL' "$have no #Requires -Version 7, and $($setting.Count) may ($($setting.Source)): $($lacking -join ', ')"
        $breaches++
    } elseif ($setting.Count) {
        Write-Tag '..' "$have no #Requires -Version 7, and $($setting.Count) may ($($setting.Source))"
        if ($lacking.Count -lt $setting.Count) { Write-Tag '..' "`"withoutRequires`" can be lowered to $($lacking.Count); that needs no permission." }
    }
    foreach ($entry in $unused | Sort-Object) { Write-Tag '..' "`"$entry`" is recorded in .github/repository.json and no longer needed; remove it." }

    if ($breaches) {
        Write-Tag 'FAIL' "$breaches found in $(Format-Count $read)"
        return 4
    }
    if ($unread) {
        Write-Tag 'FAIL' "$(Format-Count $unread) of $read could not be checked, and nothing was found in the others"
        return 5
    }
    Write-Tag 'ok' "nothing found in $(Format-Count $read)"
    0
}

function Exit-Script([int] $Code) {
    # A bare exit would close an editor's host that dot-sourced this file; there a failure throws instead.
    if ($Host.Name -ne 'ConsoleHost') {
        if ($Code -ne 0) { throw "Test-PowerShell finished with exit code $Code" }
        return
    }
    exit $Code
}

if ($env:TEST_POWERSHELL_NOEXEC) {
    Write-Host 'Test-PowerShell: TEST_POWERSHELL_NOEXEC is set, so nothing runs.'
} else {
    Exit-Script (Invoke-Check -Folder $Root -Strays $Rest)
}
