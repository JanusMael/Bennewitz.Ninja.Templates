using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Templates.Tests.PowerShell;

/// <summary>
/// <c>scripts/Test-PowerShell.ps1</c> (plans/00018 decision 7), run as CI and the commit hook run it, over
/// repositories of its own: for each rule a script that breaks it and one that looks alike and does not.
/// </summary>
/// <remarks>
/// ⓘ pwsh takes a second to start, so all the breaches are in one repository and all the clean scripts in
/// another, each read once. A finding is told by its file, so one rule's cannot pass for another's.
/// </remarks>
public sealed class TestPowerShellTests
{
    private const string Requires = "#Requires -Version 7.4\n";

    /// <summary>A file's name, its text without <c>#Requires</c>, and what is said of it: the line, then the words.</summary>
    private static readonly (string File, string Text, string[] Says)[] Breaches =
    [
        ("parse.ps1", "if (1) {\n", ["FAIL 2 does not parse: Missing closing '}' in statement block or type definition."]),
        ("class.ps1", "class A : No.Such.Type { }\nclass B { [No.Such.Other] $P }\n",
            [".. 2 names what this machine does not have: ", ".. 3 names what this machine does not have: "]),
        ("18.ps1", "$drive = 1; $d2 = 2\n\"at $drive:full\"\n\"at ${d2}: and $d2:x\"\n", ["FAIL 3 trap 18: $drive:full ", "FAIL 4 trap 18: $d2:x "]),
        ("23.ps1", "$pid = 3\nforeach ($home in 1, 2) { }\n[int] $PSHOME = 1\n$a, $Matches = 1, 2\n",
            ["FAIL 2 trap 23: $pid ", "FAIL 3 trap 23: $home ", "FAIL 4 trap 23: $PSHOME ", "FAIL 5 trap 23: $Matches "]),
        ("23b.ps1", "$global:PID = 3\n$script:HOME = 1\n$pid++\n--$pid\nfunction Get-It([string] $Host) { }\n",
            ["FAIL 2 trap 23: $global:PID ", "FAIL 3 trap 23: $script:HOME ", "FAIL 4 trap 23: $pid ", "FAIL 5 trap 23: $pid ", "FAIL 6 trap 23: $Host is an automatic variable that can't be set"]),
        ("26.ps1", "param([Parameter(Mandatory)] $Path, [Parameter(Mandatory = $true)] $Other)\n", [".. 2 trap 26: $Path ", ".. 2 trap 26: $Other "]),
        ("59.ps1", "$file = 1\n\"Copy $file?\"\n", ["FAIL 3 trap 59: in a string the ? in $file? "]),
        ("61.ps1", "Show-Thing [Math]::PI\nShow-Thing -Value [System.Math]::PI\n", ["FAIL 2 trap 61: [Math]::PI ", "FAIL 3 trap 61: [System.Math]::PI "]),
        ("61b.ps1", "Show-Thing [Math]::PI, 2\nShow-Thing -Value:[Math]::PI\nShow-Thing [Collections.Generic.List[int]]::Empty\n",
            ["FAIL 2 trap 61: [Math]::PI ", "FAIL 3 trap 61: [Math]::PI ", "FAIL 4 trap 61: [Collections.Generic.List[int]]::Empty "]),
        ("64.ps1", "function rd { }\nfunction H { }\n", [".. 2 trap 64: rd ", ".. 3 trap 64: H "]),
        ("69.ps1", "$w = 1\n$w.WriteLine('{0} {1}' -f 1, 2)\n[IO.Path]::Combine('a', \"{0} {1}\" -f 1, 2)\n$w.WriteLine($format -f 1, 2)\n",
            ["FAIL 3 trap 69: ", "FAIL 4 trap 69: ", ".. 5 trap 69: "]),
        ("72.ps1", "$a = \u2018x\u2019\n$b = 'x\u2019\n$c = \u201Cx\u201D\n", ["FAIL 2 trap 72: ", "FAIL 3 trap 72: ", "FAIL 4 trap 72: "]),
        ("83.ps1", "Read-Host 'x' -MaskInput\nRead-Host 'x' -Mask\n", [".. 2 trap 83: ", ".. 3 trap 83: "]),
        ("shell.ps1", "powershell.exe -File x.ps1\n& 'C:\\Windows\\System32\\cmd.exe' /c dir\nStart-Process cmd -Wait\nStart-Process -FilePath powershell\n",
            ["FAIL 2 starts powershell; ", "FAIL 3 starts cmd; ", "FAIL 4 starts cmd; ", "FAIL 5 starts powershell; "]),
        ("shell2.ps1", "Start-Process -Verb RunAs -FilePath powershell.exe\nStart-Process -WindowStyle Hidden cmd.exe\n& \"$env:SystemRoot\\System32\\cmd.exe\" /c dir\nStart-Process -File:cmd\n",
            ["FAIL 2 starts powershell; ", "FAIL 3 starts cmd; ", "FAIL 4 starts cmd; ", "FAIL 5 starts cmd; "]),
        ("UPPER.PS1", "$pid = 3\n", ["FAIL 2 trap 23: $pid "]),
        ("module.psm1", "$pid = 3\n", ["FAIL 2 trap 23: $pid "]),
        ("with space/é.ps1", "$pid = 3\n", ["FAIL 2 trap 23: $pid "]),
    ];

    /// <summary>What is close to a breach and is none.</summary>
    private static readonly (string File, string Text)[] Clean =
    [
        ("18.ps1", "$d = 1\n\"at ${d}: full $env:TEMP $script:x $($d): x\"\n'at $d:full'\n\"${C:\\temp\\x.txt}\"\n"),
        ("23.ps1", "$processId = $PID\n$null = 1\n$LASTEXITCODE = 0\n$a.Home = 1\n$map['home'] = 2\n$global:LASTEXITCODE = 0\n$n++\n-$PID\nfunction Get-It($Sender, $EventArgs) { }\n"),
        ("26.ps1", "param([Parameter(Mandatory = $false)] $Path)\nfunction Get-It { param([Parameter(Mandatory)] $Path) }\n"),
        ("59.ps1", "$file = 1\n\"Copy ${file}? or $($file)?\"\n'Copy $file?'\n${file?} = 2\n\"named so: ${file?}\"\n"),
        ("61.ps1", "Show-Thing ([Math]::PI) '[Math]::PI' \"\" -Value:'[Math]::PI' 1, '[Math]::PI'\n$x.Show([Math]::PI)\n"),
        ("64.ps1", "function Read-Doc { }\n"),
        ("69.ps1", "$w.WriteLine(('{0} {1}' -f 1, 2))\n$w.WriteLine('{0}' -f 1)\n'{0} {1}' -f 1, 2\n"
            + "[IO.File]::WriteAllText('{0}.txt' -f $n, $t)\n$t.Replace('{{1}} {0}' -f $n, $v)\n$w.Show('{0} {1}' -f ($a, $b), 1)\n$w.Show(1, '{0} {1}' -f $pair)\n"),
        ("72.ps1", "$a = 'it\u2019\u2019s'\n# \u2018a comment\u2019\n$b = \"a \u201C\u201C b\"\n$c = @'\n\u2018x\u2019\n'@\n"),
        ("83.ps1", "Read-Host 'x'\nShow-Thing -MaskInput\n"),
        ("shell.ps1", "pwsh -File x.ps1\nShow-Thing cmd\nWrite-Output 'powershell'\n./cmdlets.ps1\n& $shell -File x.ps1\n\"cmd\"\n"
            + "Start-Process $exe -ArgumentList cmd\nStart-Process -FilePath $exe powershell\nStart-Process -Wait pwsh cmd\nStart-Process\n& \"$env:ProgramFiles\\pwsh.exe\"\n"),
        ("module.psm1", "function Get-It { 1 }\n"),
    ];

    private static readonly Lazy<Task<Result>> BreachesRun = new(() => Task.Run(() => Repository(Breaches.Select(b => (b.File, Requires + b.Text))).Check()));
    private static readonly Lazy<Task<Result>> CleanRun = new(() => Task.Run(() => Repository(Clean.Select(c => (c.File, Requires + c.Text))).Check()));

    public static TheoryData<string> BreachFiles => [.. Breaches.Select(b => b.File)];

    [Theory]
    [MemberData(nameof(BreachFiles))]
    public async Task A_breach_is_found_on_its_line_and_nothing_else_is(string file)
    {
        Result result = await BreachesRun.Value;
        string[] says = Breaches.Single(b => b.File == file).Says;

        string[] found = [.. Lines(result.Output)
            .Select(l => Regex.Match(l, @"^(FAIL|\.\.) +" + Regex.Escape(file) + @":(\d+ .*)$"))
            .Where(m => m.Success).Select(m => m.Groups[1].Value + " " + m.Groups[2].Value)
            .OrderBy(l => int.Parse(l.Split(' ')[1], System.Globalization.CultureInfo.InvariantCulture))];

        Assert.True(found.Length == says.Length, $"{file} should say {says.Length} things and says:\n{string.Join('\n', found)}\n\n{result.Output}");
        Assert.All(says.Zip(found), pair => Assert.StartsWith(pair.First, pair.Second, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Breaches_exit_4_and_are_counted_without_the_mentions()
    {
        Result result = await BreachesRun.Value;

        Assert.Equal(4, result.ExitCode);
        int fails = Breaches.SelectMany(b => b.Says).Count(s => s.StartsWith("FAIL", StringComparison.Ordinal));
        Assert.Contains($"FAIL  {fails} found in {Breaches.Length} scripts", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task What_only_looks_like_a_breach_is_none()
    {
        Result result = await CleanRun.Value;

        Assert.Equal($"ok    nothing found in {Clean.Length} scripts", result.Output.Trim());
        Assert.Equal(0, result.ExitCode);
    }

    /// <summary>The family's standard is none, and a recorded count is what the repository had when it took the check.</summary>
    [Theory]
    [InlineData(null, 4, "FAIL  2 scripts have no #Requires -Version 7, and 0 may (the family's standard): a.ps1, b.ps1")]
    [InlineData(1, 4, "FAIL  2 scripts have no #Requires -Version 7, and 1 may (.github/repository.json: Older than the rule.): a.ps1, b.ps1")]
    [InlineData(2, 0, "..    2 scripts have no #Requires -Version 7, and 2 may (.github/repository.json: Older than the rule.)")]
    [InlineData(3, 0, "..    \"withoutRequires\" can be lowered to 2; that needs no permission.")]
    public void A_script_without_Requires_7_fails_past_the_recorded_count(int? count, int exit, string says)
    {
        Result result = Repository([("a.ps1", "1\n"), ("b.ps1", "#Requires -Version 5.1\n1\n"), ("c.ps1", Requires)],
            count is null ? null : $$"""{ "powershell": { "withoutRequires": { "count": {{count}}, "reason": "Older than the rule." } } }""").Check();

        Assert.Contains(says, Lines(result.Output));
        Assert.Equal(exit, result.ExitCode);
    }

    [Fact]
    public void A_recorded_reason_lets_one_script_start_another_shell_and_no_other()
    {
        Result result = Repository([("a.ps1", Requires + "cmd /c dir\n"), ("b.ps1", Requires + "cmd /c dir\n")],
            """{ "powershell": { "otherShells": { "a.ps1": "It tests cmd itself.", "gone.ps1": "It went." } } }""").Check();

        Assert.Equal(4, result.ExitCode);
        Assert.Equal(
            [
                "FAIL  b.ps1:2 starts cmd; use pwsh, or record the script's reason under \"otherShells\".",
                "..    \"gone.ps1\" is recorded in .github/repository.json and no longer needed; remove it.",
                "FAIL  1 found in 2 scripts",
            ],
            Lines(result.Output));
    }

    [Fact]
    public void A_skipped_folder_or_script_is_not_read_and_its_neighbour_is()
    {
        Result result = Repository([("samples/bad.ps1", "$pid = 1\n"), ("samples-too/a.ps1", Requires), ("one.ps1", "$pid = 1\n")],
            """{ "powershell": { "skip": { "samples/": "Breaks the rules on purpose.", "one.ps1": "The same." } } }""").Check();

        Assert.Equal("ok    nothing found in 1 script", result.Output.Trim());
    }

    [Theory]
    [InlineData("{", "is not valid JSON")]
    [InlineData("""{ "powershell": 3 }""", "\"powershell\" in .github/repository.json is not an object.")]
    [InlineData("""{ "powershell": { "withoutRequire": {} } }""", "has \"withoutRequire\", which is none of")]
    [InlineData("""{ "powershell": { "withoutRequires": { "count": 3 } } }""", "\"withoutRequires\" in .github/repository.json has no reason.")]
    [InlineData("""{ "powershell": { "withoutRequires": { "count": "3", "reason": "x" } } }""", "needs a \"count\" of 1 or more")]
    [InlineData("""{ "powershell": { "otherShells": { "a.ps1": " " } } }""", "\"a.ps1\" under \"otherShells\" in .github/repository.json has no reason.")]
    public void A_malformed_setting_is_refused(string settings, string why)
    {
        Result result = Repository([("a.ps1", Requires)], settings).Check();

        Assert.Equal(1, result.ExitCode);
        Assert.Contains(why, Assert.Single(Lines(result.Output)), StringComparison.Ordinal);
    }

    /// <summary>New files count before they are added; ignored ones and deleted ones do not.</summary>
    [Fact]
    public void It_reads_what_git_tracks_or_would_add()
    {
        using Checkout repository = Repository([(".gitignore", "/out\n"), ("tracked.ps1", Requires), ("gone.ps1", "$pid = 1\n")]);
        repository.Git("add", "-A");
        File.Delete(Path.Combine(repository.Path, "gone.ps1"));
        repository.Write("new.ps1", Requires);
        repository.Write("out/built.ps1", "$pid = 1\n");

        Assert.Equal("ok    nothing found in 2 scripts", repository.Run().Output.Trim());
    }

    /// <summary>A commit hook's copy of a repository can have an index git does not read, and no script found reads as no breach.</summary>
    [Fact]
    public void A_list_git_cannot_give_is_never_an_empty_one()
    {
        using Checkout repository = Repository([("a.ps1", Requires + "$pid = 1\n")]);
        repository.Git("add", "-A");
        File.WriteAllText(Path.Combine(repository.Path, ".git", "index"), "not an index");

        Result result = repository.Run();

        Assert.Equal(5, result.ExitCode);
        Assert.Matches(@"^FAIL  git could not list the files of '.*', so nothing was checked\.$", result.Output.Trim());
    }

    [Fact]
    public void A_folder_that_is_no_repository_and_a_word_it_does_not_take_are_refused()
    {
        using Checkout repository = Repository([("a.ps1", Requires)]);

        Result nowhere = repository.Run("-Root", "nowhere");
        Assert.Equal((1, "FAIL  -Root names 'nowhere', which is no folder."), (nowhere.ExitCode, nowhere.Output.Trim()));

        Result stray = repository.Run("-Rot", ".");
        Assert.Equal((1, "FAIL  '-Rot' is not a parameter Test-PowerShell takes; -? lists them."), (stray.ExitCode, stray.Output.Trim()));
    }

    /// <summary>GitHub shows a line that starts so at the top of the run.</summary>
    [Fact]
    public void In_GitHub_Actions_a_failure_is_an_annotation()
    {
        using Checkout repository = Repository([("a.ps1", Requires + "$pid = 1\n")]);

        Assert.Contains("::error::FAIL  a.ps1:2 trap 23", repository.Run(actions: true).Output, StringComparison.Ordinal);
    }

    /// <summary>A lesson of the traps themselves: a comment in the wrong place loses the whole help.</summary>
    [Fact]
    public void Its_help_can_be_read()
    {
        using Checkout repository = Repository([]);

        string help = repository.Run("-?").Output;

        Assert.Contains("Checks a repository's PowerShell scripts for the traps", help, StringComparison.Ordinal);
    }

    /// <summary>This repository's own scripts, the check itself among them.</summary>
    [Fact]
    public void This_repository_s_scripts_pass()
    {
        string root = RepoConventions.ConventionsScript.RepoRoot();

        Result result = Checkout.Launch(root, actions: false);

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.StartsWith("ok    nothing found in ", result.Output, StringComparison.Ordinal);
    }

    private static string[] Lines(string output) =>
        [.. output.ReplaceLineEndings("\n").Split('\n').Where(l => l.Length > 0)];

    private static Checkout Repository(IEnumerable<(string File, string Text)> files, string? settings = null)
    {
        Checkout checkout = new();
        foreach ((string file, string text) in files)
        {
            checkout.Write(file, text);
        }
        if (settings is not null)
        {
            checkout.Write(".github/repository.json", settings);
        }
        checkout.Git("init", "-q");
        return checkout;
    }

    private sealed record Result(int ExitCode, string Output);

    private sealed class Checkout : IDisposable
    {
        public string Path { get; } = Directory.CreateDirectory(
            System.IO.Path.Combine(System.IO.Path.GetTempPath(), "test-powershell-" + Guid.NewGuid().ToString("N")[..8])).FullName;

        public void Write(string file, string text)
        {
            string target = System.IO.Path.Combine(Path, file);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(target)!);
            File.WriteAllText(target, text);
        }

        public void Git(params string[] arguments)
        {
            (int exit, string output) = RepoConventions.ConventionsScript.Execute("git", Path, arguments);
            Assert.True(exit == 0, output);
        }

        public Result Check()
        {
            using (this)
            {
                return Run();
            }
        }

        public Result Run(params string[] arguments) => Launch(Path, actions: false, arguments);

        public Result Run(bool actions) => Launch(Path, actions);

        public static Result Launch(string directory, bool actions, params string[] arguments)
        {
            ProcessStartInfo start = new("pwsh")
            {
                WorkingDirectory = directory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
            };
            foreach (string argument in (string[])["-NoProfile", "-File",
                System.IO.Path.Combine(RepoConventions.ConventionsScript.RepoRoot(), "scripts", "Test-PowerShell.ps1"), .. arguments])
            {
                start.ArgumentList.Add(argument);
            }
            // CI sets it for the tests themselves.
            start.Environment["GITHUB_ACTIONS"] = actions ? "true" : "";
            using Process process = Process.Start(start)!;
            Task<string> stdout = process.StandardOutput.ReadToEndAsync();
            Task<string> stderr = process.StandardError.ReadToEndAsync();
            process.WaitForExit();
            return new Result(process.ExitCode, stdout.Result + stderr.Result);
        }

        public void Dispose()
        {
            foreach (string file in Directory.Exists(Path) ? Directory.GetFiles(Path, "*", SearchOption.AllDirectories) : [])
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
