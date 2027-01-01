using System.Text.Json.Nodes;

namespace Templates.Tests.RepoConventions;

/// <summary>
/// <c>check</c> on a repository that is not on GitHub and holds no .NET (plans/00018 decisions 1 to 4
/// and 9): a rule applies because of what the repository holds, and <c>"github": false</c> is the one
/// thing it declares.
/// </summary>
/// <remarks>
/// ⭐ <b>One conforming repository, broken one way per test</b>, as in <see cref="RepoConventionsTests"/>.
/// It is shaped like a repository of skills: a skill called <c>scripts</c>, which is why the family's
/// files are in <c>.githooks/</c> there, and no project, no <c>packages.push</c> and no workflow.
/// </remarks>
public sealed class WithoutGitHubTests
{
    private static readonly string Root = ConventionsScript.RepoRoot();

    [Fact]
    public void A_repository_of_skills_conforms_with_nothing_of_GitHub_or_dotnet()
    {
        (int exit, string output) = new Repository().Run("check");

        Assert.True(exit == 0, output);
        // Without --offline it must not ask GitHub: it could not name a repository there.
        Assert.Contains("conforms (check, offline depth)", output, StringComparison.Ordinal);
    }

    [Fact]
    public void Apply_refuses_a_repository_that_is_not_on_GitHub()
    {
        (int exit, string output) = new Repository().Run("apply", "--dry-run");

        Assert.Equal(2, exit);
        Assert.Contains("apply writes to GitHub, and .github/repository.json says \"github\": false.", output, StringComparison.Ordinal);
    }

    /// <summary>The same files without the declaration: what it sets aside, and nothing else.</summary>
    [Fact]
    public void Without_the_declaration_the_rules_for_GitHub_apply()
    {
        Repository repository = new();
        repository.Config.Remove("github");

        string[] failures = Failures(repository.Run("check", "--offline").Output);

        Assert.Contains(failures, f => f.StartsWith("FAIL docs: .github/copilot-instructions.md must exist", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.StartsWith("FAIL docs: .githooks/AGENTS.md is missing", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.StartsWith("FAIL repository.json: \"description\" is empty.", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.StartsWith("FAIL repository.json: \"topics\" lacks \"csharp\"", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.StartsWith("FAIL drift: scripts/repo-conventions.cs is missing.", StringComparison.Ordinal));
        // No project, so the .NET rules stay silent whether or not it is on GitHub.
        Assert.DoesNotContain(failures, f => f.StartsWith("FAIL quality:", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("\"no\"")]
    [InlineData("0")]
    [InlineData("{}")]
    public void A_declaration_that_is_not_true_or_false_fails_and_sets_nothing_aside(string value)
    {
        Repository repository = new();
        repository.Config["github"] = JsonNode.Parse(value);

        string[] failures = Failures(repository.Run("check", "--offline").Output);

        Assert.Contains(failures, f => f.StartsWith("FAIL repository.json: \"github\" is ", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.StartsWith("FAIL docs: .github/copilot-instructions.md must exist", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("https://github.com/o/r.git")]
    [InlineData("git@github.com:o/r.git")]
    [InlineData("ssh://git@github.com/o/r")]
    public void The_declaration_fails_where_a_remote_is_on_GitHub(string url)
    {
        Repository repository = new();
        repository.Remotes["origin"] = url;

        Assert.Equal(
            "FAIL repository.json: \"github\" is false, but the remote origin is on GitHub. Remove the key, and take the rules for a repository there.",
            Assert.Single(Failures(repository.Run("check").Output)));
    }

    [Fact]
    public void A_remote_that_is_a_checkout_on_another_machine_is_fine()
    {
        Repository repository = new();
        repository.Remotes["desk"] = "desk:C:/work/github.com-notes";
        repository.Remotes["server"] = "ssh://server/home/me/work/skills";

        (int exit, string output) = repository.Run("check");

        Assert.True(exit == 0, output);
    }

    /// <summary>
    /// Only a <c>SKILL.md</c> in the folder itself speaks for it: one further down, a test's sample or a
    /// skill kept in a tools folder, leaves the folder without guidance.
    /// </summary>
    [Fact]
    public void Only_a_folder_s_own_SKILL_md_stands_for_its_AGENTS_md()
    {
        Repository repository = new();
        repository.Files["tools/samples/one/SKILL.md"] = "---\nname: one\n---\n";

        string[] failures = Failures(repository.Run("check").Output);

        Assert.Equal(2, failures.Length);
        Assert.Contains(failures, f => f.StartsWith("FAIL docs: tools/AGENTS.md is missing", StringComparison.Ordinal));
        Assert.Contains(failures, f => f.StartsWith("FAIL docs: tools/CLAUDE.md is missing", StringComparison.Ordinal));
    }

    /// <summary>An <c>AGENTS.md</c> that a skill ships is a product, and nothing here reads it as guidance.</summary>
    [Fact]
    public void A_shipped_AGENTS_md_listed_as_content_asks_for_nothing_beside_it()
    {
        Repository repository = new();
        repository.Files["plan-file/rules/AGENTS.md"] = "# For the people who install this\n";

        Assert.Contains("NOTE instructions: Claude Code does not load plan-file/rules/AGENTS.md", repository.Run("check").Output, StringComparison.Ordinal);

        repository.Config["content"] = new JsonArray("plan-file/rules");
        Assert.DoesNotContain("plan-file/rules", repository.Run("check").Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Module.csproj")]
    [InlineData("Module.fsproj")]
    [InlineData("Module.vbproj")]
    public void The_dotnet_rules_begin_with_the_first_project(string project)
    {
        Repository repository = new();
        repository.Files["plan-file/" + project] = "<Project Sdk=\"Microsoft.NET.Sdk\" />\n";

        string output = repository.Run("check").Output;

        Assert.Contains("FAIL quality: Directory.Packages.props is missing", output, StringComparison.Ordinal);
    }

    /// <summary>A project that a skill ships, a sample for its reader, is not this repository's to build.</summary>
    [Fact]
    public void A_project_in_shipped_content_brings_no_dotnet_rule()
    {
        Repository repository = new();
        repository.Files["plan-file/sample/Module.csproj"] = "<Project Sdk=\"Microsoft.NET.Sdk\" />\n";
        repository.Config["content"] = new JsonArray("plan-file/sample");

        (int exit, string output) = repository.Run("check");

        Assert.True(exit == 0, output);
    }

    [Fact]
    public void A_clone_with_the_hook_switched_off_fails_and_says_how_to_switch_it_on()
    {
        Repository repository = new() { HooksPath = null };

        Assert.Equal(
            "FAIL hook: The commit hook is switched off in this clone, so nothing checks a commit. Switch it on with `git config core.hooksPath .githooks`.",
            Assert.Single(Failures(repository.Run("check").Output)));
    }

    [Theory]
    [InlineData(".githooks/pre-commit")]
    [InlineData(".githooks/checks.sh")]
    public void A_missing_hook_file_fails(string path)
    {
        Repository repository = new();
        repository.Files.Remove(path);

        Assert.StartsWith($"FAIL hook: {path} is missing:", Assert.Single(Failures(repository.Run("check").Output)), StringComparison.Ordinal);
    }

    /// <summary>plans/00018 decision 9: run from here, <c>--root</c> compares the copies as <c>--repo</c> does.</summary>
    [Fact]
    public void From_this_repository_a_script_that_is_behind_is_reported_in_a_folder()
    {
        Repository repository = new();
        repository.Files[".githooks/repo-conventions.cs"] += "// one line more\n";

        Assert.StartsWith(
            "FAIL drift: .githooks/repo-conventions.cs differs from the template's",
            Assert.Single(Failures(repository.Run("check").Output)), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(".githooks/pre-commit", "hooks/pre-commit")]
    [InlineData(".githooks/Test-PowerShell.ps1", "scripts/Test-PowerShell.ps1")]
    public void From_this_repository_every_family_file_that_is_behind_is_reported(string copy, string original)
    {
        Repository repository = new();
        repository.Files[copy] = File.ReadAllText(Path.Combine(Root, original)) + "# one line more\n";

        Assert.Equal(
            $"FAIL drift: {copy} differs from Bennewitz.Ninja.Templates' {original}. Copy that one over it.",
            Assert.Single(Failures(repository.Run("check").Output)));
    }

    [Fact]
    public void Scripts_without_the_family_s_check_of_them_are_a_note()
    {
        Repository repository = new();
        Assert.DoesNotContain("NOTE powershell", repository.Run("check").Output, StringComparison.Ordinal);

        repository.Files["plan-file/Show-Plan.ps1"] = "#Requires -Version 7.4\n";
        (int exit, string output) = repository.Run("check");
        Assert.True(exit == 0, output);
        Assert.Contains("NOTE powershell: This repository has PowerShell scripts, plan-file/Show-Plan.ps1 among them", output, StringComparison.Ordinal);
        Assert.Contains("to .githooks/Test-PowerShell.ps1,", output, StringComparison.Ordinal);

        repository.Files[".githooks/Test-PowerShell.ps1"] = File.ReadAllText(Path.Combine(Root, "scripts", "Test-PowerShell.ps1"));
        Assert.DoesNotContain("NOTE powershell", repository.Run("check").Output, StringComparison.Ordinal);
    }

    /// <summary>What passes for the markdown, <c>*.md text eol=lf</c> alone, leaves the hook's files to break on Windows.</summary>
    [Fact]
    public void A_hook_that_Windows_checks_out_as_CRLF_fails()
    {
        Repository repository = new();
        repository.Files[".gitattributes"] = "*.md text eol=lf\n*.sh text eol=lf\n";

        Assert.StartsWith(
            "FAIL line-endings: .gitattributes does not give .githooks/pre-commit eol=lf",
            Assert.Single(Failures(repository.Run("check").Output)), StringComparison.Ordinal);
    }

    /// <summary>git on Linux and macOS skips a hook that is not executable, and a file added on Windows is not.</summary>
    [Theory]
    [InlineData("-x", false)]
    [InlineData("+x", true)]
    public void A_hook_that_is_not_executable_in_git_fails(string mode, bool passes)
    {
        Repository repository = new() { HookMode = mode };

        (int exit, string output) = repository.Run("check");

        Assert.Equal(passes ? 0 : 1, exit);
        Assert.Equal(!passes, output.Contains("FAIL hook: .githooks/pre-commit is not executable in git", StringComparison.Ordinal));
    }

    /// <summary>In the repository itself there is nothing to compare with, so an older copy still runs.</summary>
    [Fact]
    public void In_the_repository_itself_an_older_script_is_not_reported()
    {
        Repository repository = new();
        repository.Files[".githooks/repo-conventions.cs"] += "// one line more\n";

        (int exit, string output) = repository.Run(fromHere: false, "check");

        Assert.True(exit == 0, output);
    }

    private static string[] Failures(string output) =>
        [.. ConventionsScript.Lines(output).Where(l => l.StartsWith("FAIL ", StringComparison.Ordinal))];

    /// <summary>A repository's files, its repository.json and its git settings, written out per run.</summary>
    private sealed class Repository
    {
        public Dictionary<string, string> Files { get; } = new(StringComparer.Ordinal)
        {
            ["README.md"] = "# Skills\n",
            ["PROGRESS.md"] = "# Progress\n",
            [".gitattributes"] = "* text=auto eol=lf\n",
            ["AGENTS.md"] = "# Skills\n",
            ["CLAUDE.md"] = "@AGENTS.md\n",
            [".github/AGENTS.md"] = "# .github\n",
            [".github/CLAUDE.md"] = "@AGENTS.md\n",
            [".githooks/pre-commit"] = File.ReadAllText(Path.Combine(Root, "hooks", "pre-commit")),
            [".githooks/checks.sh"] = "check 'conventions' csharp .githooks/repo-conventions.cs check\n",
            [".githooks/repo-conventions.cs"] = File.ReadAllText(Path.Combine(Root, "templates", "bbpkg", "scripts", "repo-conventions.cs")),
            ["plan-file/SKILL.md"] = "---\nname: plan-file\n---\n",
            ["scripts/SKILL.md"] = "---\nname: scripts\n---\n",
        };

        public JsonObject Config { get; } = new() { ["github"] = false };

        public Dictionary<string, string> Remotes { get; } = [];

        public string? HooksPath { get; init; } = ".githooks";

        /// <summary>Adds the hook to git with this mode, where it is given.</summary>
        public string? HookMode { get; init; }

        public (int ExitCode, string Output) Run(params string[] arguments) => Run(fromHere: true, arguments);

        /// <summary>From here with <c>--root</c>, or standing in the repository as its own hook does.</summary>
        public (int ExitCode, string Output) Run(bool fromHere, params string[] arguments)
        {
            string directory = Path.Combine(Path.GetTempPath(), "without-github-" + Guid.NewGuid().ToString("N"));
            try
            {
                foreach ((string path, string text) in Files.Append(new(".github/repository.json", Config.ToJsonString())))
                {
                    string target = Path.Combine(directory, path);
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    File.WriteAllText(target, text);
                }
                Git(directory, "init", "-q");
                if (HooksPath is not null)
                {
                    Git(directory, "config", "core.hooksPath", HooksPath);
                }
                if (HookMode is not null)
                {
                    Git(directory, "add", ".githooks/pre-commit");
                    Git(directory, "update-index", "--chmod=" + HookMode, ".githooks/pre-commit");
                }
                foreach ((string name, string url) in Remotes)
                {
                    Git(directory, "remote", "add", name, url);
                }
                return fromHere
                    ? ConventionsScript.Run(Root, [.. arguments, "--root", directory])
                    : ConventionsScript.Run(directory, arguments);
            }
            finally
            {
                foreach (string file in Directory.Exists(directory) ? Directory.GetFiles(directory, "*", SearchOption.AllDirectories) : [])
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                }
                Directory.Delete(directory, recursive: true);
            }
        }

        private static void Git(string directory, params string[] arguments)
        {
            (int exit, string output) = ConventionsScript.Execute("git", directory, arguments);
            Assert.True(exit == 0, output);
        }
    }
}
