using Bennewitz.Ninja.AppServices.EntryPoint;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using Serilog.Extensions.Logging;

namespace Bennewitz.Ninja.CliStem;

/// <summary>
/// The entry point. What every family app's entry point must get right is
/// <see cref="AppMain"/>'s, from Bennewitz.Ninja.AppServices.EntryPoint, so a fix there reaches this
/// app with a package update:
/// <list type="bullet">
/// <item>exit 0 on success, 1 on an unhandled exception, with the report on stderr, 2 on a
/// <see cref="UsageException"/>, with the usage on stderr, and 130 after Ctrl+C;</item>
/// <item>Ctrl+C cancels the token the work is handed;</item>
/// <item><c>--version</c>, alone, prints the release version;</item>
/// <item>the run's <c>[App.Start]</c> and <c>[App.Exit]</c> lines are written to the log, and the log
/// is flushed once, however the run ends.</item>
/// </list>
/// What is here is this app's own: its log, its usage and its work.
/// </summary>
/// <remarks>
/// <para>
/// ⭐ <b><see cref="Main"/> only hands the process's streams to <see cref="RunAsync"/></b>, which is
/// the whole app, so a test runs the app's own entry code, case after case, in the test's process,
/// with each case's command line and streams. A test whose claim is about the process itself (its
/// exit code as the operating system reports it, a signal, the real stdout and stderr handles, or the
/// log once the process has exited) starts the process instead.
/// </para>
/// <para>
/// ⛔ <b>Nothing a run sets outlives it.</b> The run makes its own log and disposes it; nothing in a
/// run's path sets Serilog's static <c>Log.Logger</c>, touches <see cref="Console"/>, or keeps state
/// in a static field, since a second run in the same process would inherit it. CodeQuality's
/// BNCQ1013 reports each at build, and the tests' static-field check holds the compiled assembly to
/// the same list. A field runs may share by design carries <see cref="SharedAcrossRunsAttribute"/>,
/// with the reason.
/// </para>
/// </remarks>
internal static class Program
{
    public static Task<int> Main(string[] args) =>
        RunAsync(args, Console.In, Console.Out, Console.Error, AppLog.LogsDirectory);

    /// <summary>
    /// One run of the app: its command line, its three streams and the folder its log goes to.
    /// </summary>
    /// <returns>The exit code the process would exit with.</returns>
    public static async Task<int> RunAsync(string[] args, TextReader input, TextWriter output, TextWriter error, string logsDirectory)
    {
        // The log is set up before the entry point runs, so that everything from the first line of the
        // run to the last has somewhere to go; AppLog says where. The entry point's flush disposes it.
        Logger log = AppLog.Create(logsDirectory, error);

        // The work logs through ILogger, as a library would, and Serilog's bridge renders it into the
        // same log. Left undisposed by the factory (dispose: false, the default): the entry point's
        // flush is the one that ends the log.
        using SerilogLoggerFactory loggers = new(log);
        ILogger logger = loggers.CreateLogger(typeof(LineCount).FullName!);

        return await AppMain.RunConsoleAsync(
            typeof(Program).Assembly,
            args,
            (arguments, cancellationToken) => LineCount.RunAsync(arguments, input, output, logger, cancellationToken),
            new AppMainOptions
            {
                Usage = LineCount.Usage,
                Out = output,
                Error = error,
                WriteLogLine = log.Information,
                FlushLog = log.Dispose,
            });
    }
}
