# AGENTS.md — `tests/`

The test projects. `tests/Directory.Build.props` makes every project here an xUnit v3 test
executable that is never packed.

<!-- bbpkg: list what the tests cover beyond the window, the rules and the packaging guard, as they grow -->

| Path | What it covers |
|---|---|
| `AppStem.Headless.Tests/MainWindowTests.cs` | The main window driven by `AutomationId` on the headless platform, under the real theme, the greeting in its `Palette` brush |
| `AppStem.Headless.Tests/PaletteTests.cs` | Every key of `Palette` names a brush in the app's resources, which no build can check |
| `AppStem.Headless.Tests/Session/` | The headless app, which is the real `App`; the fixture that gives the session's thread the UI dispatcher before any test runs; the guards on that, on the one-session premise and on tooltips staying shut |
| `AppStem.Tests/MainWindowViewModelTests.cs` | The main window's view model, with no headless session |
| `AppStem.Tests/Accessibility/` | XamlQuality's BNXQ1001, BNXQ1002, BNXQ1007, BNXQ1011 and BNXQ1023 over the app's markup |
| `AppStem.Tests/Architecture/` | AssemblyQuality's BNAQ1001, BNAQ1002 (over Serilog), BNAQ1004 and BNAQ1011 over the compiled app, each asserting it skipped nothing; BNAQ1011 fails a `Palette` key nothing passes. BNAQ1005: every compiled grant names an assembly the two grant files at the root allow; and only `AppStem.Headless.Tests` references `Avalonia.Headless` |
| `AppStem.Tests/Packaging/` | The app is never packed, and any library added later is declared |

## Before you change a test here

**Before changing a test that drives the UI,** list the sections of the
[drivable-UI guide](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/ai-drivable-ui.md),
then read the ones that bear on it:
`curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/ai-drivable-ui.md | grep -n '^## '`

Run in Bash, the command prints from GitHub and saves nothing. With `sed -n '<first>,<last>p'` in
place of the `grep`, it prints a section. A checkout of
[Inspections](https://github.com/JanusMael/Bennewitz.Ninja.Inspections) serves as well. A tool that
reads web pages does not: it answers with a summary, and cuts a long file short.

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| Tests run on Microsoft.Testing.Platform | `dotnet test` takes `--solution` and rejects VSTest-only switches | `global.json`, `test.runner` |
| **A test that dispatches on the headless session goes in `AppStem.Headless.Tests`; one that does not, does not** | That assembly shares one `Application` for the whole process. A test that expects no app, `Application.Current` null, breaks beside it | `AppStem.Tests` has no `Avalonia.Headless`, so a headless test there does not compile; `TestProjectTests` fails any project but the headless one that references it |
| **The headless assembly is isolated per assembly, and its fixture claims the UI dispatcher first** | Per test, every dispatch clears `Dispatcher.UIThread`, and a background thread that reads it during the rebuild takes it: 1,815 of 2,000 dispatches failed, measured in ClaudeForge. Per assembly without the fixture, a read before the first dispatch takes it for good | `HeadlessSessionOwnership`, which fails every headless test otherwise; `HeadlessSessionOwnershipTests`; CodeQuality's BNCQ3004 at build, when the assembly states no isolation, or `PerAssembly` without a fixture that dispatches |
| Headless tests run one at a time | One session drives one dispatcher and one shared `Application`, which two tests must not drive at once | `[assembly: Parallelization]` in `Session/HeadlessTestApp.cs`; `HeadlessSessionTests` |
| **The body passed to `Session.Dispatch` is synchronous** | An `async` lambda becomes a task nothing awaits, and the test passes whatever it does | CodeQuality's BNCQ3011 at build |
| **No window opens a tooltip in a headless test** | It opens on the real clock, so on a slow machine it took a click meant for the control below it. A test about a tip reads `ToolTip.GetTip` | `Session/HeadlessTestApp.cs` switches the service off; `HeadlessTooltipTests` |
| A headless test restores what it changes, in a `finally`: windows it opens, theme, resources | Avalonia disposes nothing between tests, so the next test inherits it | review |
| A rule test asserts how much it inspected, not only that it found nothing | A rule that inspected nothing finds nothing | each rule test |

⛔ **Never weaken a test to make it pass.** When `PackagingTests` or a rule test fails, the project or
the markup is wrong, not the test. The shared lessons behind these rules are that guide and the
entries on testing in the
[Avalonia gotchas](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/avalonia-gotchas.md),
which `src/AGENTS.md` says how to list.
