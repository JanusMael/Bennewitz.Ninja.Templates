using static Templates.Tests.Hooks.HookRepository;

namespace Templates.Tests.Hooks;

/// <summary>
/// The words a repository's <c>.githooks/checks.sh</c> is written in, <c>needs</c>, <c>offers</c> and
/// <c>check</c>, which <c>hooks/pre-commit</c> gives it, and what a commit then shows.
/// </summary>
public sealed class ChecksFileTests
{
    [Fact]
    public void A_missing_tool_refuses_in_one_sentence_that_names_it()
    {
        using HookRepository repository = new("needs no-such-tool\ncheck 'never' true\n");

        (int exit, string output) = repository.Commit("--allow-empty", "-m", "a");

        Assert.NotEqual(0, exit);
        Assert.Equal("pre-commit: no-such-tool is not installed, and this repository's checks need it. Nothing is committed.", output.Trim());
    }

    [Fact]
    public void A_tool_that_can_be_done_without_is_named_and_the_others_run()
    {
        using HookRepository repository = new("if offers no-such-tool \"the family's conventions\"; then check 'never' false; fi\n" + NoBrokenFile);

        (int exit, string output) = repository.Commit("--allow-empty", "-m", "a");

        Assert.True(exit == 0, output);
        Assert.Equal("pre-commit: no-such-tool is not installed, so the family's conventions was not checked.", output.Trim());
    }

    /// <summary>Every failure is shown, with a check that passes silent between them, and one's output is its own.</summary>
    [Fact]
    public void Every_failing_check_is_shown_with_its_own_output()
    {
        using HookRepository repository = new(
            "check 'first' sh -c 'printf \"one\\n\"; exit 4'\ncheck 'second' sh -c 'printf \"two\\n\"'\ncheck 'third' sh -c 'printf \"three\\n\" >&2; exit 2'\n");

        (int exit, string output) = repository.Commit("--allow-empty", "-m", "a");

        Assert.NotEqual(0, exit);
        Assert.Equal(
            "pre-commit: first failed, exit 4:\none\npre-commit: third failed, exit 2:\nthree\n"
            + "pre-commit: 2 of 3 checks failed on what is being committed. Nothing is committed.",
            output.ReplaceLineEndings("\n").Trim());
    }

    /// <summary>Side by side, or a commit would take the sum of every check.</summary>
    [Fact]
    public void The_checks_run_side_by_side()
    {
        // Each waits for the other's mark, so one after the other neither would ever pass.
        const string Meet = "sh -c 'touch $1; n=0; until [ -f $2 ]; do n=$((n+1)); [ $n -gt 100 ] && exit 1; sleep 0.1; done' -";
        using HookRepository repository = new($"check 'one' {Meet} one two\ncheck 'two' {Meet} two one\n");

        (int exit, string output) = repository.Commit("--allow-empty", "-m", "a");

        Assert.True(exit == 0, output);
    }

    /// <summary>
    /// ⛔ A check that never started must not read as one that passed. sh goes on after some errors and ends
    /// quietly at others, and which ones differs between bash and dash.
    /// </summary>
    [Theory]
    [InlineData("check one true\nif then\ncheck three false\n", "stopped before every check had started.")]
    [InlineData("check one true\nchek two false\n", "stopped before every check had started.")]
    [InlineData("check one true\nexit 0\ncheck two false\n", "stopped before every check had started.")]
    [InlineData("check one true\nreturn 0\ncheck two false\n", "stopped before every check had started.")]
    [InlineData("check one true\nprintf 'a\\n' | while read -r f; do check \"$f\" false; done\n", "where it can't be counted.")]
    [InlineData("check one true\n(check two false)\n", "where it can't be counted.")]
    [InlineData("(check one false)\ncheck two true\ncheck three true\n", "where it can't be counted.")]
    [InlineData("check one false &\ncheck two true\n", "where it can't be counted.")]
    public void A_checks_file_that_was_not_read_to_its_end_or_hides_a_check_refuses(string checks, string why)
    {
        using HookRepository repository = new(checks);

        (int exit, string output) = repository.Commit("--allow-empty", "-m", "a");

        Assert.True(exit != 0, "committed: " + output);
        Assert.Contains(why, output, StringComparison.Ordinal);
        Assert.Equal(1, repository.Commits());
    }

    /// <summary>A condition that does not hold is no error, on the last line too.</summary>
    [Fact]
    public void A_check_that_depends_on_a_file_may_be_the_last_line()
    {
        using HookRepository repository = new("check one true\n[ -d no-such-folder ] && check two false\n");

        (int exit, string output) = repository.Commit("--allow-empty", "-m", "a");

        Assert.True(exit == 0, output);
    }

    /// <summary>checks.sh is read into the hook, which removes the folder it made: no name it uses may lead to another.</summary>
    [Fact]
    public void A_variable_of_checks_sh_changes_nothing_in_the_hook()
    {
        using HookRepository repository = new("work=$KEPT count=9 n=9 failed=0 index=x\ncheck one true\n");
        string kept = System.IO.Path.Combine(repository.Path, ".git", "kept");
        Directory.CreateDirectory(kept);

        (int exit, string output) = repository.CommitWith(("KEPT", kept), "--allow-empty", "-m", "a");

        Assert.True(exit == 0, output);
        Assert.True(Directory.Exists(kept));
    }

    /// <summary>With nothing kept yet, each of them puts the file there.</summary>
    [Fact]
    public void Several_checks_of_one_CSharp_file_do_not_disturb_each_other()
    {
        using HookRepository repository = new(
            "dotnet() { test -s \"$3\"; }\n" + string.Concat(Enumerable.Range(1, 6).Select(n => $"check 'app {n}' csharp app.cs\n")));
        repository.Write("app.cs", "return 0;\n");
        repository.Git("add", "-A");

        (int exit, string output) = repository.CommitWith(("XDG_CACHE_HOME", System.IO.Path.Combine(repository.Path, ".git", "cache")), "-m", "a");

        Assert.True(exit == 0, output);
    }

    /// <summary>
    /// Run from the exported folder, a new one each time, .NET would compile the file for every commit. It
    /// runs from a folder named for its content, so another content is another folder, and works in the export.
    /// </summary>
    [Fact]
    public void A_CSharp_file_is_kept_by_its_content_and_works_in_the_export()
    {
        const string App = "Console.WriteLine(string.Join(' ', args) + ' ' + File.ReadAllText(\"what.txt\") + AppContext.GetData(\"EntryPointFilePath\"));\nreturn 1;\n";
        using HookRepository repository = new("check 'app' csharp tools/app.cs one 'two three'\n");
        string cache = System.IO.Path.Combine(repository.Path, ".git", "cache");
        repository.Write("tools/app.cs", App);
        repository.Write("what.txt", "staged ");
        repository.Git("add", "-A");

        string first = repository.CommitWith(("XDG_CACHE_HOME", cache), "-m", "a").Output;
        string second = repository.CommitWith(("XDG_CACHE_HOME", cache), "-m", "a").Output;
        repository.Write("tools/app.cs", "// Changed.\n" + App);
        repository.Git("add", "-A");
        string third = repository.CommitWith(("XDG_CACHE_HOME", cache), "-m", "a").Output;

        Assert.True(first.Contains("one two three staged ", StringComparison.Ordinal), first);
        Assert.Equal(first, second);
        Assert.NotEqual(first, third);
        Assert.Equal(2, Directory.GetFiles(cache, "app.cs", SearchOption.AllDirectories).Length);
        Assert.Equal(2, Directory.GetFiles(cache, "*", SearchOption.AllDirectories).Length);
    }

    [Theory]
    [InlineData("# nothing yet\n", ".githooks/checks.sh runs no check.")]
    [InlineData(null, ".githooks/checks.sh is not among the files being committed")]
    public void A_hook_with_nothing_to_run_refuses(string? checks, string why)
    {
        using HookRepository repository = new(checks);

        (int exit, string output) = repository.Commit("--allow-empty", "-m", "a");

        Assert.NotEqual(0, exit);
        Assert.Contains(why, output, StringComparison.Ordinal);
    }
}
