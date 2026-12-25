# AGENTS.md — `src/`

The app. `src/CliStem` is a console app, published trimmed as one self-contained executable.

<!-- bbpkg: list the projects under src/ and what each one is, once there is more than the app -->

| Path | What it is |
|---|---|
| `CliStem/Program.cs` | The entry point: `Main` hands the process's streams to `RunAsync`, the whole app, which makes the run's log, then hands the command line, the work, the usage and the run's streams to `AppMain.RunConsoleAsync` |
| `CliStem/AppLog.cs` | The log: Serilog writing AppServices.Logging's rolling file in `CliStem/logs`, in the user's local application data, one per run |
| `CliStem/LineCount.cs` | The example command, in the shape every command takes: usage errors thrown, results on the run's output, what it did in the log, the token honoured |
| `CliStem/SharedAcrossRunsAttribute.cs` | The mark for a static field runs may share by design, with the reason; CodeQuality finds it by its full name |

## Before you change code here

**Before changing code that handles events, timers, tasks, files or Rx,** list the entries of the
[resilience list](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/exception-resilience.md),
then read the ones that bear on it:
`curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/exception-resilience.md | grep -n '^### '`

Much of what they hold builds, passes its tests and fails without a word. Run in Bash, the command
prints from GitHub and saves nothing. With `sed -n '<first>,<last>p'` in place of the `grep`, it prints
an entry. A checkout of [Inspections](https://github.com/JanusMael/Bennewitz.Ninja.Inspections) serves
as well. A tool that reads web pages does not: it answers with a summary, and cuts a long file short.

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| `Main` only calls `RunAsync` with the process's streams, and `RunAsync` makes the run's log, then only calls `AppMain.RunConsoleAsync` | The exit codes, the fatal report, Ctrl+C, `--version` and the log's flush are the package's, so a fix there reaches this app with an update. A hand-written `try`/`catch` around it would answer first and differ | `CommandLineTests`; `ProcessTests` |
| Nothing a run sets outlives it: nothing outside `Main` touches `Console`, nothing uses Serilog's static `Log`, and a static field is a `const`, `readonly` of an immutable type, or marked `[SharedAcrossRuns("why")]` | The tests run case after case in one process, so state one run leaves behind decides what the next one does | CodeQuality's BNCQ1013, warnings as errors; `StaticFieldTests` |
| The log writes to its file and never to the console, and every line it carries is in the family's form, `[Area.Kind] key=value` | Stdout and stderr are the tool's own; AppServices.Logging's file renders `{Message:lj}`, so a value the template quotes prints quoted once | `LoggingTests`; `ProcessTests`, a successful process's stderr empty |
| A bad command line throws `UsageException` | It is what exits 2 with the usage on stderr; anything else exits 1 as a crash | `CommandLineTests` |
| Nothing writes to the run's output but results | A script reading the output takes every line as data | `CommandLineTests` |
| Every wait honours the `CancellationToken`, and a read from standard input waits off the calling thread | `Console.In`'s reads block the caller, so a token checked after one is never reached while it waits | `ProcessTests.Exit_130_Ctrl_C_cancels_the_work`, on Linux |
| `PublishTrimmed` stays `true`, with ILLink's warnings as errors, and nothing here needs reflection | The trimmer removes what reflection would reach, and the binary fails on that path at runtime | the trim analyser, warnings as errors; CI's `publish` job |
| `InvariantGlobalization` stays `true` | A self-contained Linux binary would otherwise need libicu on every machine it runs on | `CliStem.csproj` |
| The app project stays `IsPackable` `false` | An app is run, not referenced | `PackagingTests` |
