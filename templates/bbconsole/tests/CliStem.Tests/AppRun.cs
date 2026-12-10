using System.Diagnostics;

namespace Bennewitz.Ninja.CliStem.Tests;

/// <summary>What one run of the app gave back: its exit code and the text of its two streams.</summary>
internal sealed record RunResult(int ExitCode, string Stdout, string Stderr);

/// <summary>
/// Runs the app two ways: in this process, through <see cref="Program.RunAsync"/> with streams of the
/// test's own, and as the built executable in a process of its own.
/// </summary>
/// <remarks>
/// ⭐ <b>In-process is the default.</b> It runs the app's own entry code, the same as <c>Main</c> does,
/// at a fraction of a launch's cost. Start the process only for a claim about the process: the exit
/// code as the operating system reports it, a signal, what reaches the real stdout and stderr handles,
/// or the log once the process has exited (<see cref="ProcessTests"/>).
/// </remarks>
internal static class AppRun
{
    /// <summary>How long a run may take before the test fails rather than hangs.</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    /// <summary>
    /// One run in this process, with <paramref name="stdin"/> as its standard input and its log in a
    /// folder of its own, deleted afterwards.
    /// </summary>
    public static async Task<RunResult> InProcessAsync(string[] arguments, string stdin = "")
    {
        string logs = Path.Combine(Path.GetTempPath(), $"clistem-logs-{Guid.NewGuid():n}");

        try
        {
            return await InProcessAsync(arguments, logs, stdin);
        }
        finally
        {
            if (Directory.Exists(logs))
            {
                Directory.Delete(logs, recursive: true);
            }
        }
    }

    /// <summary>One run in this process, its log written to <paramref name="logs"/>.</summary>
    public static async Task<RunResult> InProcessAsync(string[] arguments, string logs, string stdin)
    {
        using StringReader input = new(stdin);
        using StringWriter output = new();
        using StringWriter error = new();

        int exitCode = await Program.RunAsync(arguments, input, output, error, logs)
            .WaitAsync(Timeout, TestContext.Current.CancellationToken);

        return new RunResult(exitCode, output.ToString(), error.ToString());
    }

    /// <summary>One run of the built executable, with standard input closed.</summary>
    public static async Task<RunResult> ProcessAsync(string[] arguments)
    {
        using Process process = Start(arguments, redirectStdin: false);
        using CancellationTokenSource timeout = new(Timeout);

        Task<string> stdout = process.StandardOutput.ReadToEndAsync(timeout.Token);
        Task<string> stderr = process.StandardError.ReadToEndAsync(timeout.Token);

        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        return new RunResult(process.ExitCode, await stdout, await stderr);
    }

    /// <summary>
    /// The app's own executable, built beside these tests by the project reference: the apphost a
    /// person runs, not <c>dotnet CliStem.dll</c>.
    /// </summary>
    public static Process Start(string[] arguments, bool redirectStdin)
    {
        string executable = Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "CliStem.exe" : "CliStem");
        Assert.True(File.Exists(executable), $"The app was not built beside the tests: no {executable}.");

        ProcessStartInfo startInfo = new(executable)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = redirectStdin,
            UseShellExecute = false,
        };

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        return Process.Start(startInfo) ?? throw new InvalidOperationException($"Could not start {executable}.");
    }

    /// <summary>A file of the test's own in the temp folder, holding <paramref name="text"/>.</summary>
    public static async Task<string> TempFileAsync(string text)
    {
        string file = Path.Combine(Path.GetTempPath(), $"clistem-{Guid.NewGuid():n}.txt");
        await File.WriteAllTextAsync(file, text, TestContext.Current.CancellationToken);
        return file;
    }
}
