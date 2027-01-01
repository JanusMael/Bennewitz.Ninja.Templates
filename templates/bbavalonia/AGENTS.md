# AGENTS.md — AppStem

> For anyone changing this repository, human or agent. The invariants a change must not break, the
> commands, and the checklists for recurring work. Each top-level directory has an `AGENTS.md` of
> its own for what only its files show. Work state is [`PROGRESS.md`](PROGRESS.md). What every
> repository in this family carries, and how it is checked, is prescribed in
> [`docs/repository-conventions.md`](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/repository-conventions.md)
> in Bennewitz.Ninja.Templates.

## What this repository is

<!-- bbpkg: describe what this app is for and who uses it -->

A desktop app on Avalonia, released as one self-contained, trimmed, single-file binary per platform
on GitHub Releases. Generated from the `bbavalonia` template in Bennewitz.Ninja.Templates.

## Layout

| Directory | What it holds |
|---|---|
| `src/` | The app: `src/AppStem`, its views, view models and the trim-warning baseline |
| `tests/` | `AppStem.Headless.Tests`, the headless UI tests, sharing one app; `AppStem.Tests`, the view models, the XamlQuality and AssemblyQuality rules, and the packaging guard |
| `scripts/` | File-based apps: `check-trim-warnings.cs` and `repo-conventions.cs` |
| `docs/` | `releasing.md`, the release runbook |
| `.github/` | The workflows, `repository.json`, and the pointer for tools that read `.github/` |

## Invariants

| Invariant | Failure if broken | Guarded by |
|---|---|---|
| Bindings are compiled: `AvaloniaUseCompiledBindingsByDefault`, and `x:DataType` on every view | A reflection binding works in a debug run and does nothing in the trimmed release, silently | `AppStem.csproj`; the trim analyser in every build |
| A trimmed publish trims Avalonia, and its ILLink warnings equal `src/AppStem/trim-warnings.txt` | A new trim hazard ships, or the publish stops trimming, or stops warning, and nobody notices | CI's `trim` job; the release, for every platform |
| Every interactive control has an `AutomationId` and an automation `Name` | An agent, a test or a screen reader cannot find or announce it | `AutomationNameTests` (BNXQ1001, BNXQ1002, BNXQ1007) |
| Every input control has a tooltip | A person pointing at it is left guessing what it does | `AutomationNameTests` (BNXQ1011) |
| A tooltip placed above or below its control sets `ToolTip.VerticalOffset` | The default of 20 moves the tip over the control it explains | `AutomationNameTests` (BNXQ1023) |
| The app is not packable, and any packable project is in `packages.push` or `packages.local` | A package nobody chose is published, permanently | `PackagingTests` |
| The release attaches binaries to a GitHub Release and pushes nothing to nuget.org | An app appears on nuget.org as a package nobody can use | `PackagingTests`; `.github/workflows/release.yml` |
| Packages resolve from nuget.org only | A second source added later silently starts supplying packages | `NuGet.config`, `packageSourceMapping` |
| Versions are pinned centrally, every Avalonia package at one version | A mismatch is a restore error, or worse, a runtime one | `Directory.Packages.props` |
| Warnings are errors | A warning ships | `Directory.Build.props`; `ci.yml` builds with `-warnaserror` |
| The version is the tag, `vYYYY.Q.MMDD` | The binary and the tag disagree | `release.yml`, step `Resolve version and tag` |
| The repository meets the family conventions | Documentation or settings go missing unnoticed | `scripts/repo-conventions.cs`, run by CI |

## Commands

```bash
dotnet build AppStem.slnx -c Release -warnaserror
dotnet test --solution AppStem.slnx
dotnet run --project src/AppStem
dotnet publish src/AppStem/AppStem.csproj -c Release -r win-x64 --self-contained -o publish/win-x64
dotnet run --file scripts/repo-conventions.cs -- check
dotnet run --file scripts/repo-conventions.cs -- grants
```

- A published binary run with `--smoke` opens the main window and exits 0: the quickest proof that
  a trimmed build still starts, loads its theme and binds. Only a smoke run turns off AppServices'
  UI-thread exception handler (`HandleUiThreadExceptions = !App.Smoke` in `Program.cs`), so a
  failure there ends the run with a non-zero code instead of being logged while it exits 0. A
  separate switch, `ShowUnobservedTaskExceptions = !App.Smoke`, keeps a smoke run from showing a task
  exception nobody observed: one that is not benign is logged at Warning and written on stderr; a
  benign one (nothing but cancellations, or what `IsBenignException` accepts) is logged at Debug and
  kept off stderr. A third, `FailOnUnobservedTaskExceptions = App.Smoke`, makes a smoke run catch
  one: it collects twice at exit, and a task exception nobody observed that is not benign turns the
  exit code of 0 into 1. A benign one leaves it 0.
- Tests run on Microsoft.Testing.Platform (`global.json`), so `dotnet test` takes `--solution` and
  rejects VSTest-only switches such as `--nologo`.
- Write `-p:` rather than `/p:`: Git Bash on Windows rewrites a leading-slash argument into a path.

## Checklists

**Adding a view:** give it `x:DataType`, an `AutomationId` and a `Name` on every interactive control,
and a test in `AppStem.Headless.Tests` that drives it by `AutomationId`. Raise the `Inspected` floor in
`AutomationNameTests` to the new count.

**Looking a resource up in code:** add it to `App.axaml` under a key, add that key to `Palette` as a
`const string`, or to a key class of its own with a helper marked `[ResourceKey(typeof(…))]`, and pass
the constant by name, one call per key. CodeQuality's BNCQ3003 fails the build on a lookup that skips
the helper, BNCQ1011 on a key that is not a named constant; `PaletteTests` fails on a constant that
finds nothing, and AssemblyQuality's BNAQ1011 on one nothing passes, so remove a key with its last use. A brush that must follow a change of theme while shown stays in markup, as a
`DynamicResource`: a helper resolves it once.

**Adding a dependency:** pin it in `Directory.Packages.props`, then run CI's `trim` job, or the
publish it runs. A new ILLink warning fails it; either fix the cause or add the line to
`src/AppStem/trim-warnings.txt` with the reason, in the same commit.

**Adding a library under `src/`:** it is packable only if something outside this repository will
reference it. If so, add its id to `packages.push`, or to `packages.local` with the reason, and
bring over what `bbpkg` generates for publishing: the pack job and `assert-packages.cs`,
`release-target.cs` and the release steps that resolve through it, a `Push to NuGet.org` release
step, and trusted publishing on nuget.org. `repo-conventions` then holds
it to the package properties and to trimming.

**Adding, removing or renaming a project:** run `repo-conventions grants`, which rewrites
`AssemblyInfo.InternalsVisibleTo.cs`: every project grants its internals to every assembly this
repository builds, so `internal` means solution-internal and what no other assembly may reach is
`private`. Never declare a grant in a project; grants to another repository go in
`AssemblyInfo.InternalsVisibleTo.External.cs`, by assembly name. A project that must stay out sets
`<SolutionFriendGrants>false</SolutionFriendGrants>`. CI fails on a stale list or a stray grant.

**Adding a top-level directory:** give it an `AGENTS.md` and a `CLAUDE.md` containing `@AGENTS.md`,
or exempt it in `.github/repository.json` under `undocumented`, with the reason. CI fails until
one of the two is done.

**Releasing:** `docs/releasing.md`.

**Passing on a lesson:** a gotcha, a trap or a correction that another repository could use goes to the
session of [Bennewitz.Ninja.Templates](https://github.com/JanusMael/Bennewitz.Ninja.Templates) by
message, with the versions and the measurement or source behind it. That session passes it on to its
list, one of the family's
[shared lessons](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/repository-conventions.md#shared-lessons).
When no session can be reached, open an issue there, or, if this repository is not public, keep a line
in `PROGRESS.md` until one can. Keep no copy here; what only this repository needs goes in its own
documents.

**Reading an upstream library's source:** read a checkout, not single files fetched through
`gh api`. Copy `reference/` from
[Bennewitz.Ninja.Templates](https://github.com/JanusMael/Bennewitz.Ninja.Templates/tree/main/reference),
list the sources in its `sources.json`, and add `/reference/src` to `.gitignore`; its `README.md`
says the rest, and
[Reading upstream sources](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/repository-conventions.md#reading-upstream-sources)
the rules `check` holds it to.

**Every change:** update `PROGRESS.md` in the same commit. Commits are Conventional Commits. A
line it logs is in the family's form, `[Area.Kind] key=value`, as
[Log lines](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/repository-conventions.md#log-lines)
prescribes.
