using static Templates.Tests.Hooks.HookRepository;

namespace Templates.Tests.Hooks;

/// <summary>
/// <c>hooks/pre-commit</c> (plans/00018 decisions 5 and 6), run by git itself: every test commits in a
/// repository of its own, and reads what git then holds.
/// </summary>
/// <remarks>
/// ⭐ The check in these repositories refuses any file holding the word BROKEN. It asks git for the files,
/// as the family's checks do, so it also shows that the export is a repository that git can read.
/// ⚠ Runs on macOS too, in the <c>reference-macos</c> job: <c>mktemp</c> and <c>sh</c> are others there.
/// </remarks>
public sealed class PreCommitTests
{
    [Fact]
    public void A_commit_that_passes_is_made_and_says_nothing()
    {
        using HookRepository repository = new(NoBrokenFile);
        repository.Write("a.txt", "fine\n");
        repository.Git("add", "a.txt");

        (int exit, string output) = repository.Commit("-m", "a");

        Assert.True(exit == 0, output);
        Assert.DoesNotContain("pre-commit:", output, StringComparison.Ordinal);
        Assert.Equal(2, repository.Commits());
    }

    /// <summary>Another session's half-done file, new, changed or staged, does not stop a commit by path.</summary>
    [Fact]
    public void A_broken_file_that_is_not_being_committed_stops_nothing()
    {
        using HookRepository repository = new(NoBrokenFile);
        repository.Write("b.txt", "fine\n");
        repository.Git("add", "b.txt");
        Assert.Equal(0, repository.Commit("-m", "b").Exit);

        repository.Write("a.txt", "fine\n");
        repository.Write("b.txt", "BROKEN\n");
        repository.Write("new.txt", "BROKEN\n");
        repository.Write("staged.txt", "BROKEN\n");
        repository.Git("add", "a.txt", "staged.txt");

        (int exit, string output) = repository.Commit("-m", "a", "--", "a.txt");

        Assert.True(exit == 0, output);
        Assert.Equal("a.txt", repository.Git("show", "--name-only", "--format=", "HEAD").Trim());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_broken_file_being_committed_is_refused_and_named(bool byPath)
    {
        using HookRepository repository = new(NoBrokenFile);
        repository.Write("a.txt", "BROKEN\n");
        repository.Git("add", "a.txt");

        (int exit, string output) = repository.Commit([.. (string[])["-m", "a"], .. byPath ? (string[])["--", "a.txt"] : []]);

        Assert.NotEqual(0, exit);
        Assert.True(output.Contains("pre-commit: words failed, exit 1:", StringComparison.Ordinal), output);
        Assert.Contains("a.txt", output, StringComparison.Ordinal);
        Assert.Contains("1 of 1 checks failed on what is being committed. Nothing is committed.", output, StringComparison.Ordinal);
        Assert.Equal(1, repository.Commits());
    }

    /// <summary>The broken version is staged and the folder already holds the repaired one: the staged one counts.</summary>
    [Fact]
    public void What_is_staged_is_checked_and_not_what_the_folder_holds()
    {
        using HookRepository repository = new(NoBrokenFile);
        repository.Write("a.txt", "BROKEN\n");
        repository.Git("add", "a.txt");
        repository.Write("a.txt", "fine\n");

        Assert.NotEqual(0, repository.Commit("-m", "a").Exit);
        Assert.Equal(1, repository.Commits());
    }

    /// <summary>
    /// ⛔ git gives a hook variables that name the repository being committed to, in a worktree above all. A
    /// check that makes a repository of its own, as a test suite does, would write into that one.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_check_that_commits_and_configures_leaves_no_trace_in_the_repository(bool fromWorktree)
    {
        using HookRepository repository = new(
            "check 'own' sh -c 'mkdir own && cd own && git init -q . && git config probe.value 1 && printf x > x && git add x && git commit -qm trace && git branch trace'\n"
            + "check 'here' sh -c 'git config probe.value 1 && git rm -rq --cached .'\n");
        string folder = fromWorktree ? repository.Path + "-worktree" : repository.Path;
        try
        {
            if (fromWorktree)
            {
                repository.Git("worktree", "add", "-q", "-b", "side", folder);
            }
            File.WriteAllText(System.IO.Path.Combine(folder, "a.txt"), "fine\n");
            Assert.Equal(0, Run("git", folder, "add", "a.txt").Exit);
            string before = repository.Git("config", "--local", "--list");

            (int exit, string output) = Run("git", folder, "commit", "-q", "-m", "a", "--", "a.txt");

            Assert.True(exit == 0, output);
            Assert.Equal(before, repository.Git("config", "--local", "--list"));
            Assert.Equal("2", Run("git", folder, "rev-list", "--count", "HEAD").Output.Trim());
            Assert.DoesNotContain("trace", repository.Git("branch", "--list"), StringComparison.Ordinal);
            Assert.Equal("", Run("git", folder, "status", "--porcelain").Output.Trim());
        }
        finally
        {
            if (fromWorktree)
            {
                Delete(folder);
            }
        }
    }

    /// <summary>
    /// A check asks git which files there are and how they stand: one tracked though ignored is there, a
    /// mode that no file on Windows has is kept, and the hook counts as switched on.
    /// </summary>
    [Fact]
    public void The_export_has_the_index_and_the_setting_of_the_repository()
    {
        using HookRepository repository = new(
            "check 'index' sh -c 'git ls-files -s | grep \"^100755 .*forced.txt\"'\n"
            + "check 'setting' sh -c 'test \"$(git config core.hooksPath)\" = .githooks'\n");
        repository.Write(".gitignore", "forced.txt\n");
        repository.Write("forced.txt", "fine\n");
        repository.Git("add", ".gitignore");
        repository.Git("add", "-f", "forced.txt");
        repository.Git("update-index", "--chmod=+x", "forced.txt");

        (int exit, string output) = repository.Commit("-m", "a");

        Assert.True(exit == 0, output);
    }

    [Fact]
    public void A_worktree_s_commit_is_checked_as_the_checkout_s_is()
    {
        using HookRepository repository = new(NoBrokenFile);
        string worktree = repository.Path + "-worktree";
        try
        {
            repository.Git("worktree", "add", "-q", "-b", "side", worktree);
            File.WriteAllText(System.IO.Path.Combine(worktree, "a.txt"), "BROKEN\n");
            Assert.Equal(0, Run("git", worktree, "add", "a.txt").Exit);
            (int refused, string output) = Run("git", worktree, "commit", "-q", "-m", "a");
            Assert.NotEqual(0, refused);
            Assert.Contains("words failed", output, StringComparison.Ordinal);

            File.WriteAllText(System.IO.Path.Combine(worktree, "a.txt"), "fine\n");
            Assert.Equal(0, Run("git", worktree, "add", "a.txt").Exit);
            (int made, string log) = Run("git", worktree, "commit", "-q", "-m", "a");
            Assert.True(made == 0, log);
        }
        finally
        {
            Delete(worktree);
        }
    }

    /// <summary>Past 260 characters under the temporary folder, where Windows stops a git without core.longpaths.</summary>
    [Fact]
    public void A_long_path_is_exported_and_checked()
    {
        string path = string.Join('/', Enumerable.Repeat(new string('d', 40), 6)) + "/a.txt";
        using HookRepository repository = new("check 'long' test -f " + path + "\n");
        repository.Git("config", "core.longpaths", "true");
        repository.Write(path, "fine\n");
        repository.Git("add", "-A");

        (int exit, string output) = repository.Commit("-m", "a");

        Assert.True(exit == 0, output);
    }

    /// <summary>
    /// git may leave a file out of an index it writes to a folder, or hold the index in two files. A broken file
    /// is refused all the same.
    /// </summary>
    [Theory]
    [InlineData("split")]
    [InlineData("skip-worktree")]
    [InlineData("assume-unchanged")]
    public void However_the_index_is_kept_a_broken_file_is_found(string kind)
    {
        using HookRepository repository = new(NoBrokenFile);
        if (kind == "split")
        {
            repository.Git("config", "core.splitIndex", "true");
        }
        repository.Write("a.txt", "BROKEN\n");
        repository.Git("add", "a.txt");
        if (kind != "split")
        {
            repository.Git("update-index", "--" + kind, "a.txt");
        }

        (int exit, string output) = repository.Commit("-m", "a");

        Assert.NotEqual(0, exit);
        Assert.Contains("words failed, exit 1:", output, StringComparison.Ordinal);
    }

    /// <summary>A file only marked to be added is not in the commit, so it is not in the export.</summary>
    [Fact]
    public void A_file_that_is_only_marked_to_be_added_is_not_exported()
    {
        using HookRepository repository = new("check 'files' sh -c 'test -f a.txt && ! test -e later.txt && test -z \"$(git ls-files later.txt)\"'\n");
        repository.Write("a.txt", "fine\n");
        repository.Write("later.txt", "half done\n");
        repository.Git("add", "a.txt");
        repository.Git("add", "-N", "later.txt");

        (int exit, string output) = repository.Commit("-m", "a");

        Assert.True(exit == 0, output);
    }

    /// <summary>Another session's edit of .gitattributes, not committed, does not reach the export.</summary>
    [Fact]
    public void Line_endings_are_those_of_what_is_being_committed()
    {
        using HookRepository repository = new("check 'endings' sh -c 'test \"$(wc -c < a.txt)\" -eq 5'\n");
        repository.Write("a.txt", "fine\n");
        repository.Git("add", "a.txt");
        repository.Write(".gitattributes", "a.txt text eol=crlf\n");

        (int exit, string output) = repository.Commit("-m", "a");

        Assert.True(exit == 0, output);
    }

    /// <summary>The contents too, and not only the list: a check may ask git for a file as it is committed.</summary>
    [Fact]
    public void The_export_can_read_every_file_s_contents_through_git()
    {
        using HookRepository repository = new("check 'contents' sh -c 'test \"$(git show :a.txt)\" = fine && git diff --exit-code'\n");
        repository.Write("a.txt", "fine\n");
        repository.Git("add", "a.txt");

        (int exit, string output) = repository.Commit("-m", "a");

        Assert.True(exit == 0, output);
    }

    [Fact]
    public void The_export_is_removed_afterwards()
    {
        using HookRepository repository = new("check 'where' sh -c 'pwd -P >&2; exit 1'\n");

        (_, string output) = repository.Commit("--allow-empty", "-m", "a");

        string export = output.ReplaceLineEndings("\n").Split('\n')[1];
        Assert.EndsWith("/tree", export, StringComparison.Ordinal);
        (int exit, string log) = Run("sh", repository.Path, "-c", "test -e \"$1\"", "-", export[..^"/tree".Length]);
        Assert.True(exit == 1, "still there: " + export + log);
    }

    /// <summary>git on Linux and macOS skips a hook that is not executable, with no more than a hint.</summary>
    [Fact]
    public void The_hook_is_executable_in_git()
    {
        string listed = Run("git", RepoConventions.ConventionsScript.RepoRoot(), "ls-files", "-s", "--", "hooks/pre-commit").Output;

        Assert.StartsWith("100755 ", listed, StringComparison.Ordinal);
    }
}
