using System.Reflection;

namespace Bennewitz.Ninja.CliStem.Tests;

/// <summary>
/// The app's contract with whatever calls it, a person or a script: its exit codes and what it
/// writes to each stream. Every case runs the app's own entry code in this process, through
/// <see cref="Program.RunAsync"/>, with streams of the test's own.
/// </summary>
/// <remarks>
/// <list type="table">
/// <item><term>0</term><description>success, results on stdout, nothing on stderr</description></item>
/// <item><term>1</term><description>an unhandled failure, reported on stderr</description></item>
/// <item><term>2</term><description>a usage error, with the usage on stderr</description></item>
/// <item><term>130</term><description>cancelled by Ctrl+C, which only a process can be sent</description></item>
/// </list>
/// ⭐ A new command or option adds its cases here. <see cref="ProcessTests"/> is a fixed set, one
/// per exit path, and proves the in-process run gives the process's answers.
/// </remarks>
public sealed class CommandLineTests
{
    [Fact]
    public async Task Counting_a_file_prints_its_lines_and_exits_0()
    {
        string file = await AppRun.TempFileAsync("one\ntwo\nthree\n");

        try
        {
            RunResult run = await AppRun.InProcessAsync([file]);

            Assert.Equal(0, run.ExitCode);
            Assert.Equal($"3\t{file}", run.Stdout.TrimEnd());
            Assert.Equal(string.Empty, run.Stderr);
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public async Task Counting_several_files_prints_one_line_each_in_order()
    {
        string first = await AppRun.TempFileAsync("one\n");
        string second = await AppRun.TempFileAsync("one\ntwo\n");

        try
        {
            RunResult run = await AppRun.InProcessAsync([first, second]);

            Assert.Equal(0, run.ExitCode);
            Assert.Equal($"1\t{first}{Environment.NewLine}2\t{second}{Environment.NewLine}", run.Stdout);
        }
        finally
        {
            File.Delete(first);
            File.Delete(second);
        }
    }

    [Fact]
    public async Task A_dash_counts_standard_input()
    {
        RunResult run = await AppRun.InProcessAsync(["-"], stdin: "one\ntwo\n");

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("2\t-", run.Stdout.TrimEnd());
        Assert.Equal(string.Empty, run.Stderr);
    }

    /// <summary>
    /// ⛔ The release version, never AutoVersioning's AssemblyInformationalVersion, which reads
    /// "Built with ♥ &lt;commit&gt;". The expected value is read from the app's own assembly.
    /// </summary>
    [Fact]
    public async Task The_version_flag_prints_the_release_version_and_exits_0()
    {
        RunResult run = await AppRun.InProcessAsync(["--version"]);

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(PublicVersion(), run.Stdout.Trim());
        Assert.DoesNotContain("Built with", run.Stdout, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_unknown_option_is_a_usage_error_and_exits_2()
    {
        RunResult run = await AppRun.InProcessAsync(["--no-such-option"]);

        Assert.Equal(2, run.ExitCode);
        Assert.Contains("Unknown option '--no-such-option'", run.Stderr, StringComparison.Ordinal);
        Assert.Contains("Usage:", run.Stderr, StringComparison.Ordinal);
        Assert.Equal(string.Empty, run.Stdout);
    }

    [Fact]
    public async Task No_file_is_a_usage_error_and_exits_2()
    {
        RunResult run = await AppRun.InProcessAsync([]);

        Assert.Equal(2, run.ExitCode);
        Assert.Contains("No file given.", run.Stderr, StringComparison.Ordinal);
        Assert.Contains("Usage:", run.Stderr, StringComparison.Ordinal);
    }

    /// <summary>
    /// A failure the command does not handle, here a file that does not exist, is reported on stderr
    /// and exits 1, so a calling script can tell it from success and from a bad invocation.
    /// </summary>
    [Fact]
    public async Task A_failure_is_reported_on_stderr_and_exits_1()
    {
        string missing = Path.Combine(Path.GetTempPath(), $"clistem-{Guid.NewGuid():n}-missing.txt");

        RunResult run = await AppRun.InProcessAsync([missing]);

        Assert.Equal(1, run.ExitCode);
        Assert.Contains("fatal:", run.Stderr, StringComparison.Ordinal);
        Assert.Contains(nameof(FileNotFoundException), run.Stderr, StringComparison.Ordinal);
        Assert.Equal(string.Empty, run.Stdout);
    }

    /// <summary>
    /// The entry point writes each run's start and exit lines to that run's own log, which the run
    /// disposes as it ends. The start line names this process, the exit line the run's code.
    /// </summary>
    [Fact]
    public async Task A_run_writes_its_start_and_exit_lines_to_its_own_log()
    {
        string logs = Path.Combine(Path.GetTempPath(), $"clistem-logs-{Guid.NewGuid():n}");
        string file = await AppRun.TempFileAsync("one\n");

        try
        {
            RunResult run = await AppRun.InProcessAsync([file], logs, stdin: string.Empty);
            Assert.Equal(0, run.ExitCode);

            string[] lines = [.. File.ReadAllLines(Assert.Single(Directory.GetFiles(logs)))];

            Assert.Contains(lines, line => line.Contains("[App.Start] app=\"CliStem\" version=", StringComparison.Ordinal) && line.EndsWith($" pid={Environment.ProcessId}", StringComparison.Ordinal));
            Assert.Contains(lines, line => line.Contains($"[LineCount.File] path=\"{file}\" lines=1", StringComparison.Ordinal));
            Assert.Matches(@"\[App\.Exit\] code=0 elapsedMs=\d+$", lines[^1]);
        }
        finally
        {
            File.Delete(file);

            if (Directory.Exists(logs))
            {
                Directory.Delete(logs, recursive: true);
            }
        }
    }

    /// <summary>The version <c>--version</c> must print, read from the app's own assembly.</summary>
    internal static string PublicVersion() =>
        typeof(LineCount).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "PublicVersion")
            .Value!;
}
