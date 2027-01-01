using System.Diagnostics;

namespace Templates.Tests.Hooks;

/// <summary>A repository with the family's commit hook switched on, and one commit made before it was.</summary>
internal sealed class HookRepository : IDisposable
{
    /// <summary>A check that refuses any file holding the word BROKEN, written so that it does not find itself.</summary>
    public const string NoBrokenFile = "check 'words' sh -c '! git ls-files -z | xargs -0 grep -l \"BROKE[N]\"'\n";

    /// <summary>What every test's repository starts as, made once: git is slow to start on Windows, and five runs of it make one.</summary>
    private static readonly Lazy<string> Prepared = new(Prepare, LazyThreadSafetyMode.ExecutionAndPublication);

    public string Path { get; } = NewPath();

    public HookRepository(string? checks)
    {
        foreach (string file in Directory.GetFiles(Prepared.Value, "*", SearchOption.AllDirectories))
        {
            string target = System.IO.Path.Combine(Path, System.IO.Path.GetRelativePath(Prepared.Value, file));
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
        // git's own folders, one of which is empty and needed.
        Directory.CreateDirectory(System.IO.Path.Combine(Path, ".git", "refs", "tags"));
        if (checks is not null)
        {
            Write(".githooks/checks.sh", checks);
            Git("add", ".githooks/checks.sh");
            Git("-c", "core.hooksPath=no-such-folder", "commit", "-q", "--amend", "--no-edit");
        }
    }

    private static string NewPath() => System.IO.Path.Combine(System.IO.Path.GetTempPath(), "hook-" + Guid.NewGuid().ToString("N")[..8]);

    private static string Prepare()
    {
        string path = NewPath();
        Directory.CreateDirectory(System.IO.Path.Combine(path, ".githooks"));
        string hook = System.IO.Path.Combine(path, ".githooks", "pre-commit");
        string original = System.IO.Path.Combine(RepoConventions.ConventionsScript.RepoRoot(), "hooks", "pre-commit");
        File.WriteAllText(hook, File.ReadAllText(original).ReplaceLineEndings("\n"));
        File.WriteAllText(System.IO.Path.Combine(path, ".gitattributes"), "* text=auto eol=lf\n");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
        // ⚠ A commit starts git's maintenance, which goes on after the commit has returned: its lock then disappears
        // from under a test that copies or deletes the repository. Seen on macOS.
        foreach (string[] arguments in (string[][])
            [["init", "-q"], ["config", "maintenance.auto", "false"], ["add", "-A"], ["commit", "-q", "-m", "first"], ["config", "core.hooksPath", ".githooks"]])
        {
            (int exit, string output) = Run("git", path, arguments);
            Assert.True(exit == 0, output);
        }
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Delete(path);
        return path;
    }

    public void Write(string path, string text)
    {
        string target = System.IO.Path.Combine(Path, path);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(target)!);
        File.WriteAllText(target, text);
    }

    public string Git(params string[] arguments)
    {
        (int exit, string output) = Run("git", Path, arguments);
        Assert.True(exit == 0, string.Join(' ', arguments) + ": " + output);
        return output;
    }

    public (int Exit, string Output) Commit(params string[] arguments) => Run("git", Path, ["commit", "-q", .. arguments]);

    /// <summary>Commits with one more variable in the environment, which the hook and its checks inherit.</summary>
    public (int Exit, string Output) CommitWith((string Name, string Value) variable, params string[] arguments) =>
        Run("git", Path, [variable], ["commit", "-q", .. arguments]);

    public int Commits() => int.Parse(Git("rev-list", "--count", "HEAD"), System.Globalization.CultureInfo.InvariantCulture);

    public void Dispose() => Delete(Path);

    public static (int Exit, string Output) Run(string file, string directory, params string[] arguments) =>
        Run(file, directory, [], arguments);

    private static (int Exit, string Output) Run(string file, string directory, (string Name, string Value)[] environment, string[] arguments)
    {
        ProcessStartInfo start = new(file == "sh" ? Shell.Value : file)
        {
            WorkingDirectory = directory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (string argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }
        foreach ((string name, string value) in environment)
        {
            start.Environment[name] = value;
        }
        // A person's own settings, such as a commit template or signing, are no part of a test.
        start.Environment["GIT_CONFIG_GLOBAL"] = System.IO.Path.Combine(directory, "no-such-file");
        start.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
        foreach (string name in (string[])["AUTHOR", "COMMITTER"])
        {
            start.Environment[$"GIT_{name}_NAME"] = "Test";
            start.Environment[$"GIT_{name}_EMAIL"] = "test@example.com";
        }
        using Process process = Process.Start(start)!;
        Task<string> stdout = process.StandardOutput.ReadToEndAsync();
        Task<string> stderr = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        return (process.ExitCode, stdout.Result + stderr.Result);
    }

    /// <summary>The shell git runs a hook with: on Windows its own, which need not be on the path.</summary>
    private static readonly Lazy<string> Shell = new(() =>
    {
        if (!OperatingSystem.IsWindows())
        {
            return "sh";
        }
        string core = RepoConventions.ConventionsScript.Execute("git", Directory.GetCurrentDirectory(), "--exec-path").Output.Trim();
        return System.IO.Path.GetFullPath(System.IO.Path.Combine(core, "..", "..", "..", "bin", "sh.exe"));
    });

    public static void Delete(string directory)
    {
        if (!Directory.Exists(directory))
        {
            return;
        }
        foreach (string file in Directory.GetFiles(directory, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }
        Directory.Delete(directory, recursive: true);
    }
}
