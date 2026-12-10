using System.Diagnostics;

namespace Bennewitz.Ninja.CliStem.Tests;

/// <summary>
/// What only the process shows, so each test here starts the built executable: the exit code as the
/// operating system reports it, what reaches the real stdout and stderr handles, a signal, and the log
/// once the process has exited.
/// </summary>
/// <remarks>
/// <para>
/// ⛔ <b>A fixed set: one test per exit path, plus <c>--version</c> and the log.</b> A new command or
/// option adds in-process cases to <see cref="CommandLineTests"/>, never a test here, because a launch
/// costs about a quarter of a second and a suite of them is spent starting processes.
/// </para>
/// <para>
/// ⭐ <b>Each run an in-process run can reproduce is run both ways</b>, asserting the same exit code
/// and the same stdout and stderr, byte for byte. That is what makes the in-process cases worth having:
/// it proves they get the process's answers. Ctrl+C and the log after exit have no in-process
/// counterpart, and assert the process alone.
/// </para>
/// </remarks>
public sealed class ProcessTests
{
    [Fact]
    public async Task Exit_0_counting_a_file_is_the_same_in_process()
    {
        string file = await AppRun.TempFileAsync("one\ntwo\nthree\n");

        try
        {
            RunResult process = await AssertSameBothWaysAsync([file]);

            Assert.Equal(0, process.ExitCode);
            Assert.Equal($"3\t{file}{Environment.NewLine}", process.Stdout);
            Assert.Equal(string.Empty, process.Stderr);
        }
        finally
        {
            File.Delete(file);
        }
    }

    /// <summary>A failure's report, its stack trace included, is the same text either way.</summary>
    [Fact]
    public async Task Exit_1_a_failure_is_the_same_in_process()
    {
        string missing = Path.Combine(Path.GetTempPath(), $"clistem-{Guid.NewGuid():n}-missing.txt");

        RunResult process = await AssertSameBothWaysAsync([missing]);

        Assert.Equal(1, process.ExitCode);
        Assert.Contains(nameof(FileNotFoundException), process.Stderr, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Exit_2_a_usage_error_is_the_same_in_process()
    {
        RunResult process = await AssertSameBothWaysAsync(["--no-such-option"]);

        Assert.Equal(2, process.ExitCode);
        Assert.Contains("Usage:", process.Stderr, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_version_flag_is_the_same_in_process()
    {
        RunResult process = await AssertSameBothWaysAsync(["--version"]);

        Assert.Equal(0, process.ExitCode);
        Assert.Equal(CommandLineTests.PublicVersion(), process.Stdout.Trim());
    }

    /// <summary>
    /// Ctrl+C is SIGINT, sent while the app waits on standard input. The first file's line on stdout
    /// is the sign the work has started, so the signal cannot arrive before the entry point is ready.
    /// </summary>
    /// <remarks>
    /// ⚠ Linux and macOS only. On Windows a console Ctrl+C cannot be sent to a child process
    /// reliably, so there it is not verified.
    /// </remarks>
    [Fact]
    public async Task Exit_130_Ctrl_C_cancels_the_work()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "A console Ctrl+C cannot be sent to a child process reliably on Windows.");

        string file = await AppRun.TempFileAsync("one\n");

        try
        {
            using Process process = AppRun.Start([file, "-"], redirectStdin: true);
            using CancellationTokenSource timeout = new(AppRun.Timeout);

            string? first = await process.StandardOutput.ReadLineAsync(timeout.Token);
            Assert.Equal($"1\t{file}", first);

            // Standard input stays open, so the app is waiting on it when the signal arrives.
            using (Process kill = Process.Start("kill", ["-INT", process.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)]))
            {
                await kill.WaitForExitAsync(timeout.Token);
                Assert.Equal(0, kill.ExitCode);
            }

            await process.WaitForExitAsync(timeout.Token);

            Assert.Equal(130, process.ExitCode);
        }
        finally
        {
            File.Delete(file);
        }
    }

    /// <summary>
    /// Once the process has exited, its log holds its start and exit lines: <see cref="AppLog"/>'s file
    /// in the user's local application data, never the console. The start line names the process; the
    /// exit line after it, its code. The class's tests run one at a time, so no other process of the
    /// app writes between the two.
    /// </summary>
    [Fact]
    public async Task The_log_holds_the_start_and_exit_lines_after_the_process_exits()
    {
        string file = await AppRun.TempFileAsync("one\n");

        try
        {
            using Process process = AppRun.Start([file], redirectStdin: false);
            using CancellationTokenSource timeout = new(AppRun.Timeout);
            Task<string> stdout = process.StandardOutput.ReadToEndAsync(timeout.Token);
            Task<string> stderr = process.StandardError.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            await Task.WhenAll(stdout, stderr);
            Assert.Equal(0, process.ExitCode);

            string start = "[App.Start] app=\"CliStem\" version=";
            string pid = $" pid={process.Id}";
            string[] lines =
            [
                // A file's name is its bucket's date and hour, so name order is time order.
                .. Directory.GetFiles(AppLog.LogsDirectory)
                    .Order(StringComparer.Ordinal)
                    .SelectMany(log => File.ReadAllLines(log))
                    .SkipWhile(line => !(line.Contains(start, StringComparison.Ordinal) && line.EndsWith(pid, StringComparison.Ordinal))),
            ];

            Assert.True(lines.Length > 0, $"No start line for process {process.Id} in {AppLog.LogsDirectory}.");
            Assert.Matches(@"\[App\.Exit\] code=0 elapsedMs=\d+$", lines.First(line => line.Contains("[App.Exit]", StringComparison.Ordinal)));
        }
        finally
        {
            File.Delete(file);
        }
    }

    /// <summary>
    /// Runs <paramref name="arguments"/> as a process and in this process, and asserts the two give the
    /// same exit code and the same text on each stream.
    /// </summary>
    /// <returns>The process's run.</returns>
    private static async Task<RunResult> AssertSameBothWaysAsync(string[] arguments)
    {
        RunResult process = await AppRun.ProcessAsync(arguments);
        RunResult inProcess = await AppRun.InProcessAsync(arguments);

        Assert.Equal(process.ExitCode, inProcess.ExitCode);
        Assert.Equal(process.Stdout, inProcess.Stdout);
        Assert.Equal(process.Stderr, inProcess.Stderr);

        return process;
    }
}
