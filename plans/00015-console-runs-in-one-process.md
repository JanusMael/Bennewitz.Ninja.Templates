# 00015 — A console app runs case after case in one process

> Status: **approved 2026-12-07**. Supersedes nothing.

On 2026-12-07 the GraphVizDotNet session (gvp.3) sent a lesson from its plans/00005: a check that
starts the program under test once per case can spend almost all its time starting processes, and
one long-lived process running the program's own entry code case after case removes that cost
without changing a result. There, the witness corpora went from 845 s to 71 s, byte-identical over
12,217 cases. The general practice went to bb-skills. The maintainer chose, through `choices` the
same day, to measure the family first, and then, with the measurement below in front of them:
"Prescribe it, and document in code and docs that tests needing to verify actual exitcodes must
manage their own processes".

## What exists today

| Where | What it is |
|---|---|
| AppKit, `AppServices.EntryPoint` | `AppMain.RunConsoleAsync` runs a console app. `EntryRun` already scopes a run: it hooks `UnhandledException`, `UnobservedTaskException`, `ProcessExit`, `Console.CancelKeyPress` and SIGTERM when the run starts and unhooks them when it ends, and keeps the current run in an `AsyncLocal`. It writes `--version`'s answer to `Console.Out` and every usage and failure report to `Console.Error`, read on 2026-12-07 at AppServices `bd1e4d3` |
| `bbconsole`, `Program.Main` | Sets Serilog's static `Log.Logger`, creates a `SerilogLoggerFactory` over it, and calls `RunConsoleAsync` with `WriteLogLine = Log.Information` and `FlushLog = Log.CloseAndFlush` |
| `bbconsole`, `LineCount` | Writes each result with `Console.Out.WriteLine`, and reads `-` from `Console.In` |
| `bbconsole`, its tests | `CommandLineTests` starts the app's executable once per test, 7 tests, 6 of them on Windows (`Ctrl_C_cancels_the_work_and_exits_130` runs on Linux). `LoggingTests` already calls `LineCount.RunAsync` in-process, with a logger of its own |
| `bbweb`, `bbapi` | Test their behaviour in-process, through `WebApplicationFactory`; `LoggingTests` starts the app once for the whole class, through a fixture |
| `bbavalonia` | Tests its windows in-process, headless |

Measured on 2026-12-07 at Templates `9d43544`, generated apps, Release, Windows:

| What | Time |
|---|---|
| `CliStem.exe --version`, a launch with almost no work | median 0.23 s of 10 |
| `CliStem.exe` counting a 100-line file | median 0.39 s of 10 |
| `bbconsole`'s 6 `CommandLineTests` on Windows | 0.41 s to 1.44 s each, 3.8 s summed |
| `bbconsole`'s whole suite, 16 tests | 4.1 s |
| `bbweb`'s, 19 tests, and `bbapi`'s, 20 tests | 2.8 s each |

So a per-case launch costs about a quarter of a second, and `bbconsole`'s command-line tests are
almost all launch. The suite is small today; what this plan fixes is the shape every family console
app starts from, before its cases multiply.

## Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **A console app's entry is a run method.** `Main` does nothing but call it with the process's own streams and return what it returns. The run method takes the command line, the three streams (standard input, output and error) and the log's folder, does everything `Main` does today, and returns the exit code the process would exit with | A test can then run the app's real entry code, case after case, in the test's own process, with each case's arguments and streams |
| 2 | **Nothing a run sets outlives it.** The run creates its log, hands it to the work as an `ILogger`, and disposes it through `FlushLog`; nothing in a run's path sets Serilog's static `Log.Logger`, calls `Console.SetOut`, `SetError` or `SetIn`, or keeps state in a static field. A test lists the app assembly's static fields and fails on one it does not account for: a `const`, a `static readonly` field of an immutable value, or one a run may share by design (a cache safe across runs), which carries a family attribute stating why. The attribute is declared once in the app, `internal`, as `[ResourceKey]` is in `bbavalonia`, and found by its full name; decision 7's rule accepts the same marked fields, so the rule and the test keep one list. The test stays beside decision 7's rule, as a second net over the compiled assembly, which also holds the fields the compiler and source generators add (the maintainer, 2026-12-07, through `choices`) | One process per case isolates static state for free; a run method in a shared process does not, and a leak shows up only as a case that passes or fails depending on what ran before it. GraphVizDotNet's harness refuses to run on a static field it cannot account for, for that reason |
| 3 | **`AppMain` writes through the run's streams.** `AppMainOptions` gains the output and error writers, defaulting to `Console.Out` and `Console.Error`, and `--version`'s answer and every report go through them. This is AppKit's change, in its own plan and release; Templates waits for it | Without it, an in-process run's `--version` and failure reports land on the test process's console, and a test of them cannot read them |
| 4 | **Tests run cases in-process by default. A test whose claim is about the process starts its own**: the exit code as the operating system reports it, a signal (Ctrl+C, SIGINT, SIGTERM), what reaches the real stdout and stderr handles, or what the log holds after the process has exited. Its class says, in its doc comment, which of these claims needs the process. The rule is written in `docs/repository-conventions.md`, in the template's `tests/AGENTS.md`, and in the template's checklist for adding a command | The maintainer's words: "tests needing to verify actual exitcodes must manage their own processes". Everything else is the app's own logic, which the run method reaches at a fraction of the cost |
| 5 | **Each process test whose run an in-process run can reproduce also proves it is the same run.** It runs its arguments both ways and asserts the same exit code, and the same stdout and stderr byte for byte: exit codes 0, 1 and 2, and `--version`. Ctrl+C and the log after exit have no in-process counterpart, and assert the process alone. The process tests stay a fixed set: one per exit code (0, 1, 2, and 130 on Linux), `--version`, and the log's start and exit lines once the process has exited. A new command or option adds in-process cases only (the maintainer, 2026-12-07, through `choices`) | The in-process path is only worth having if it gives the process's answers; this is the check that it does, and it costs no launch the process tests were not already making. GraphVizDotNet's proof is the same comparison over its whole corpus |
| 6 | **Console apps only.** `bbweb` and `bbapi` already test in-process through `WebApplicationFactory` and start one process per class for what only a process shows; `bbavalonia` tests headless. Neither changes (the maintainer, 2026-12-07, through `choices`) | They already have the shape this plan gives `bbconsole` |
| 7 | **A CodeQuality rule holds decisions 1 and 2 in every console app**, a new BNCQ id, on by default at warning. It applies to an assembly that calls `AppMain.RunConsoleAsync` and references no test framework, and reports: any use of `Console.Out`, `Error` or `In`, `Console.Write*` or `Read*`, or `Console.SetOut`, `SetError` or `SetIn` outside `Main`; an assignment to Serilog's static `Log.Logger`, or a line logged through Serilog's static `Log`; and a static field that is not `const`, or is `readonly` but holds a mutable type, unless it carries decision 2's attribute. Inspections plans and releases it (the maintainer, 2026-12-07, through `choices`: "if it does not have such a rule, but it is the appropriate home for one, it should consider making one") | Only a rule sees every call site in every family console app, at build, with warnings as errors; none of CodeQuality's 16 rules covers this today |

### Dismissed

- **The harness redirects the console with `Console.SetOut` and `SetError`.** It changes nothing in the
  app, but the console is the process's: cases could not run in parallel, and a case that wrote to
  the real console would pass in the test and differ in the process. Kept dismissed by the
  maintainer, 2026-12-07, through `choices`; decision 7's rule reports it in a console app.
- **A test that compares every in-process case with a process run.** It is the strongest proof, and
  it puts back every launch the plan removes. The fixed set of decision 5 proves each exit path both
  ways, at the cost the suite pays today. Kept dismissed by the maintainer, 2026-12-07, through
  `choices`, against an opt-in switch that would compare every case before a release.
- **Enforcement in `repo-conventions check`.** It reads files, not syntax, so it cannot see where a
  run's state lives or what a test starts; decision 7's rule and the template's tests hold the code,
  and the conventions state the rest as a checklist step. Kept dismissed by the maintainer,
  2026-12-07, through `choices`.

## Scope

**In:** a message to AppKit with decision 3, and to Inspections with decision 7; the templates' pins
of the AppServices and CodeQuality releases that bring them; `bbconsole`'s run method, its log per run, and its work writing to the given streams; its
tests split into in-process cases and the fixed set of process tests, with the static-field test and
decision 2's attribute; `verify-release`'s required list for the attribute's file and the new test
files; the section in
`docs/repository-conventions.md` and the lines in `bbconsole`'s `AGENTS.md`, `src/AGENTS.md` and
`tests/AGENTS.md`; `PROGRESS.md`.

**Out:** `AppMain`'s change, which AppKit plans, and the rule, which Inspections plans; bringing any
other family repository's console app under the rule, which each does when the rule reaches it; `bbweb`, `bbapi` and `bbavalonia` (decision 6);
`bbpkg`, which has no entry point; the general practice of batching a check, which bb-skills writes;
any family repository's own console app, which takes the shape at its next sync with the template.

## Steps

| # | Step | Verified by |
|---|---|---|
| 1 | Send decision 3 to AppKit and decision 7 to Inspections, with this plan's number, each for its own plan and release. AppKit's message also names what runs side by side in one process share: `EntryRun` hooks the process-wide exception events per run, so an exception on another thread reaches every live run, and which run it belongs to is AppKit's to settle | Each reply, its plan's number and its release's version recorded in `PROGRESS.md` |
| 2 | `bbconsole`'s run method (decision 1), its log per run and its work on the given streams (decision 2), on the AppServices release of step 1, and every template's CodeQuality pin raised to the release that brings the rule | `verify-release` passes, publishing `bbconsole` trimmed with no ILLink warning and every generated repository with no finding of the new rule; a run of the generated app counts a file, answers `--version` and writes `[App.Start]` and `[App.Exit]` to its log as before |
| 3 | `bbconsole`'s tests: every command-line case in-process; the fixed set of process tests, each asserting the process's outcome and its parity with the in-process run (decisions 4 and 5); the static-field test (decision 2) | The generated suite passes. Planted, each meant to fail: a mutable static field in the app fails the build with the new rule, and with the rule suppressed on that line fails the static-field test alone; `LineCount` writing to `Console.Out` again fails the build with the rule, and suppressed fails the counting case's parity test; a `Console.SetOut` in the run method fails the build with the rule. The suite's time is measured against the 4.1 s above. If a parity test finds the two runs' bytes differ, a failure report's stack trace among them, the plan stops there and the difference comes back to the maintainer |
| 4 | The rule in `docs/repository-conventions.md`, as a checklist step since `check` cannot hold it, and in `bbconsole`'s `AGENTS.md` checklist for adding a command, `src/AGENTS.md` and `tests/AGENTS.md` | Templates' `check` conforms; `verify-release` passes, its required list naming the new test files |
| 5 | Templates releases, on the maintainer's word | `verify-release --published` from nuget.org |
