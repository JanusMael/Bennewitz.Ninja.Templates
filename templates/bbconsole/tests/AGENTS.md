# AGENTS.md — `tests/`

The test projects. `tests/Directory.Build.props` makes every project here an xUnit v3 test
executable that is never packed.

<!-- bbpkg: list what the tests cover beyond the command line and the packaging guard, as they grow -->

⭐ **A command's cases run in this process.** `Program.RunAsync` is the whole app, so a test hands it
a command line and streams of its own and reads back the exit code and the text, case after case,
without a launch. Only `ProcessTests` starts the executable.

| Path | What it covers |
|---|---|
| `CliStem.Tests/AppRun.cs` | Runs the app in this process, through `Program.RunAsync` with streams of the test's own, or as the built executable |
| `CliStem.Tests/CommandLineTests.cs` | The command line, every case in-process: counts on stdout and exit 0, standard input, `--version`, an unknown option and no file exiting 2 with the usage, a missing file exiting 1 with the report, and a run's `[App.Start]` and `[App.Exit]` in its own log |
| `CliStem.Tests/ProcessTests.cs` | The fixed set that starts the executable: exits 0, 1 and 2 and `--version`, each also run in-process and compared byte for byte; Ctrl+C exiting 130; the log's start and exit lines once the process has exited |
| `CliStem.Tests/LoggingTests.cs` | The log, in process: the command's line, logged through `ILogger`, reaches `AppLog`'s rolling file, in a directory of the test's own, as written; a log that cannot be kept says so on the run's error stream |
| `CliStem.Tests/Architecture/StaticFieldTests.cs` | Every static field in the compiled app is a `const`, `readonly` of an immutable type, marked `[SharedAcrossRuns]`, or the compiler's own, so a run inherits nothing from the one before it |
| `CliStem.Tests/Architecture/AssemblyQualityTests.cs` | AssemblyQuality's BNAQ1001, BNAQ1002, BNAQ1004 and BNAQ1005 over the compiled app, each asserting it skipped nothing and, where it can, that it inspected something; BNAQ1005: every compiled grant names an assembly the two grant files at the root allow |
| `CliStem.Tests/PackagingTests.cs` | The app is never packed, and any library added later is declared |

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| Tests run on Microsoft.Testing.Platform | `dotnet test` takes `--solution` and rejects VSTest-only switches | `global.json`, `test.runner` |
| A case runs in-process, through `Program.RunAsync`, never by calling `Main` | A launch costs about a quarter of a second, and `Main` would hand the run the test host's console | `CommandLineTests`; `AppRun` |
| A test starts the process only for a claim about the process: the exit code as the operating system reports it, a signal, the real stdout and stderr handles, or the log after the process exits. Its doc comment says which | Everything else is the app's own logic, which the run method reaches without a launch | `ProcessTests`, whose class says so; review |
| The process tests are a fixed set, one per exit path plus `--version` and the log; a new command or option adds in-process cases only | A suite of launches spends its time starting processes | `ProcessTests`; review |
| Each process test an in-process run can reproduce runs both ways and compares exit code, stdout and stderr byte for byte | It proves the in-process cases get the process's answers | `ProcessTests.AssertSameBothWaysAsync` |
| Every run a test makes has a timeout | An app that ignores cancellation would hang the run instead of failing it | `AppRun.Timeout` |

⚠ **Ctrl+C is verified on Linux and macOS only.** The test sends SIGINT; on Windows a console Ctrl+C
cannot be sent to a child process reliably, so the test is skipped there. CI runs it on Linux.

⛔ **Never weaken a test to make it pass.** When one fails, the app is wrong, not the test.
