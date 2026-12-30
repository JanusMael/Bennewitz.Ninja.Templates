# AGENTS.md — `src/`

The app. `src/AppStem` is an Avalonia desktop app on the Semi theme, with CommunityToolkit.Mvvm
view models and logging through Bennewitz.Ninja.AppServices.

<!-- bbpkg: list the projects under src/ and what each one is, once there is more than the app -->

| Path | What it is |
|---|---|
| `AppStem/Program.cs` | The entry point, `AppMain.RunDesktop` with `AvaloniaDiagnostics.EntryPointOptions()`, then logging and the Avalonia app; `--smoke` |
| `AppStem/App.axaml` | The theme, Semi.Avalonia, and application resources |
| `AppStem/App.axaml.cs` | Wiring by hand: the main window and its view model, no container |
| `AppStem/Views/` | Windows and views, each with `x:DataType` |
| `AppStem/ViewModels/` | View models, with no reference to a control |
| `AppStem/Converters/` | Value converters, which look a resource up only through a marked helper |
| `AppStem/Theme/Palette.cs` | The keys of the brushes `App.axaml` declares, and `Palette.Brush`, the one lookup of them in code |
| `AppStem/ResourceKeyAttribute.cs` | `Bennewitz.Ninja.ResourceKeyAttribute`, declared once, which marks a helper's key parameter |
| `AppStem/trim-warnings.txt` | The ILLink warnings a trimmed publish is expected to produce |
| `AppStem/TrimCanary.cs` | A trim hazard kept on purpose and never called, whose warning proves that ILLink's warnings reach the check |

## Before you change code here

List the entries of the list that covers the change, then read the ones that bear on it. Much of what
they hold builds, passes its tests and fails without a word.

- **Before changing a view or a binding,** the
  [Avalonia gotchas](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/avalonia-gotchas.md):
  `curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/avalonia-gotchas.md | grep -n '^### '`
- **Before changing code that handles events, timers, tasks, files or Rx,** the
  [resilience list](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/exception-resilience.md):
  `curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/exception-resilience.md | grep -n '^### '`

Run in Bash, each command prints from GitHub and saves nothing. With `sed -n '<first>,<last>p'` in
place of the `grep`, it prints an entry. Where the `grep` prints nothing, the file is a table of files:
list the entries of those it names for what you are changing. A checkout of
[Inspections](https://github.com/JanusMael/Bennewitz.Ninja.Inspections) serves as well. A tool that
reads web pages does not: it answers with a summary, and cuts a long file short.

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| `Main` only calls `AppMain.RunDesktop` with `AvaloniaDiagnostics.EntryPointOptions()`, and logging is configured inside the run | A failure is logged as fatal, shown in the native dialog and exits 1, the log is flushed on every exit, and `--version` prints the release version; all of it is the packages', so a fix reaches the app with an update. Configured inside the run, a failure configuring the log is still reported | `verify-release` in Bennewitz.Ninja.Templates, which runs the trimmed app with `--version` and with a start-up that throws |
| Every view declares `x:DataType`; bindings are compiled by default | A reflection binding is exactly what the trimmed release breaks without a word | `AvaloniaUseCompiledBindingsByDefault`; the build |
| No `{ReflectionBinding}` and no `x:CompileBindings="False"` | Same reason. If one is truly needed, the type it reaches must be kept from trimming, and a trimmed publish has to prove it works | review; the `trim` job |
| Every interactive control has `AutomationProperties.AutomationId` and `AutomationProperties.Name` | The id is how a test or an agent finds it, the name is what is read out. See the [drivable-UI guide](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/ai-drivable-ui.md) | `AutomationNameTests` |
| View models reference no control | They stay testable without a UI thread | review |
| View models name no colour: they state what they mean, as `HasGreeted` does, and a converter maps that to a brush `App.axaml` declares | A colour a view model names is out of the theme's reach, and nobody checks its contrast again | CodeQuality's BNCQ1014 at build |
| Code looks a resource up only through a helper whose key parameter carries `[ResourceKey]`, given a named constant of its key class, and each constant equals an `x:Key` | A misspelt or renamed key finds nothing, and the lookup falls back without a word | CodeQuality's BNCQ3003 and BNCQ1011 at build; `PaletteTests`, that every key of `Palette` resolves; AssemblyQuality's BNAQ1011, that every key is passed somewhere |
| A text file another program wrote is read by its byte order mark, then as strict UTF-8, `new UTF8Encoding(false, throwOnInvalidBytes: true)`, and by a guess only where that throws or gives zeros. The app shows a guess and lets the user change it, and every reader of the file uses the one answer | By default .NET puts U+FFFD in place of what is not UTF-8 and reports nothing, and a save then loses the text for good. Two readers that each guess can read one file differently | review |
| A window that shows a document names the document first and the app after it, as in `server.log - AppStem` | Two windows titled with the app's name alone cannot be told apart in the taskbar or the window switcher | review |
| The app project stays `IsPackable` `false` | An app is run, not referenced | `PackagingTests` |
| `ILLinkTreatWarningsAsErrors` stays `false`, `TreatWarningsAsErrors` stays `true` | ILLink's warnings are held to the baseline in both directions instead; the compiler's stay errors | `AppStem.csproj`; the `trim` job |

⚠ **The trim analyser in the build cannot see compiled XAML or the dependencies.** Only a trimmed
publish can, which is why CI's `trim` job publishes on every push.
