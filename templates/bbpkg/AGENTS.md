# AGENTS.md — PKG_ID

> For anyone changing this repository, human or agent. The invariants a change must not break, the
> commands, and the checklists for recurring work. Each top-level directory has an `AGENTS.md` of
> its own for what only its files show. Work state is [`PROGRESS.md`](PROGRESS.md). What every
> repository in this family carries, and how it is checked, is prescribed in
> [`docs/repository-conventions.md`](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/repository-conventions.md)
> in Bennewitz.Ninja.Templates.

## What this repository is

<!-- bbpkg: describe what this repository is for, which packages it ships, and who consumes them -->

## Layout

| Directory | What it holds |
|---|---|
| `src/` | The shipped projects. Every one is packable and declared in a package list |
| `tests/` | The test projects, including the packaging guards and the AssemblyQuality rules |
| `scripts/` | File-based apps: `assert-packages.cs`, `release-target.cs` and `repo-conventions.cs` |
| `docs/` | `publishing.md`, the release runbook |
| `.github/` | The workflows, `repository.json`, and the pointer for tools that read `.github/` |

## Invariants

| Invariant | Failure if broken | Guarded by |
|---|---|---|
| Every packable project's id is in exactly one of `packages.push` and `packages.local` | A package nobody chose is published, permanently | `PackagingTests`; `scripts/assert-packages.cs`; the release step `Assert packed matches declared` |
| The release pushes the ids `scripts/release-target.cs` resolves from `packages.push`, or from the tagged family, and never globs `*.nupkg` | A new packable project is published by the next tag | `.github/workflows/release.yml`, steps `Resolve what this release publishes` and `Push to NuGet.org`; `repo-conventions check` |
| Where `.github/repository.json` declares families, each family's packages carry its README, `docs/<stem>.md`, and its `AssemblyProduct` | nuget.org shows the repository's README on the family's page, and its assemblies name another product, permanently | `FamilyReadme` in each project, packed by the root `Directory.Build.props`; `repo-conventions check`; `scripts/assert-packages.cs --family` |
| The README each package of `packages.push` carries links only absolutely, whatever the file is called | It is the package's page on nuget.org, where a relative link resolves against nuget.org and goes nowhere, permanently for that version | `scripts/assert-packages.cs`, in CI's `pack` job and the release |
<!--#if (Analyzer) -->
| The analyzer is packed under `analyzers/dotnet/cs` alone, a development dependency with no dependencies | Under `lib/` the compiler never loads it; a dependency is nowhere near it when the compiler does, and the rule goes quiet as `AD0001` | the analyzer's project file; `AnalyzerShapeTests` |
| Every shipped library declares itself trimmable; the analyzer opts out | A consumer's trimmed publish keeps a library whole and outside its trim analysis, and says nothing. The SDK does not support the mark on netstandard2.0 | `src/Directory.Build.props`, the analyzer's project file; `AnalyzerShapeTests` |
<!--#else -->
| Every shipped assembly declares itself trimmable | A consumer's trimmed publish keeps it whole and outside its trim analysis, and says nothing | `src/Directory.Build.props`; `TrimmableTests` |
<!--#endif -->
| Packages resolve from nuget.org only | A second source added later silently starts supplying packages | `NuGet.config`, `packageSourceMapping` |
| Versions are pinned centrally | Two projects drift to different versions of one dependency | `Directory.Packages.props` |
| Transitive pinning stays off | A package lists dependencies its project does not reference, permanently for that version | `CentralPackageTransitivePinningEnabled` in `Directory.Packages.props` |
| Warnings are errors | A warning ships | `Directory.Build.props`; `ci.yml` builds with `-warnaserror` |
| The version is the tag, `vYYYY.Q.MMDD`, or `<family>/vYYYY.Q.MMDD` where `.github/repository.json` declares families | The package and the tag disagree. A published version can never be replaced | `scripts/release-target.cs`, run by `release.yml` before anything is built |
| A release's version is never below the newest nuget.org lists for one of its ids, unless nuget.org already lists it (a re-run, whose push is skipped) | nuget.org takes the lower version without a word, and it is permanent | `scripts/release-target.cs resolve`, which reads nuget.org's flat container and refuses when it cannot |
| `NUGET_USER` is a repository **variable**, not a secret | A masked value hides why a trusted-publishing login fails | `release.yml`, step `Refuse to release without NUGET_USER` |
| The repository meets the family conventions | Documentation or settings go missing unnoticed | `scripts/repo-conventions.cs`, run by CI |

## Commands

```bash
dotnet build PkgStem.slnx -c Release -warnaserror
dotnet test --solution PkgStem.slnx
dotnet pack PkgStem.slnx -c Release --output ./packages/Release
dotnet run scripts/assert-packages.cs -- ./packages/Release
dotnet run scripts/release-target.cs -- resolve --event push --ref v<version>
dotnet run --file scripts/repo-conventions.cs -- check
dotnet run --file scripts/repo-conventions.cs -- grants
```

- Tests run on Microsoft.Testing.Platform (`global.json`), so `dotnet test` takes `--solution` and
  rejects VSTest-only switches such as `--nologo`.
- Write `-p:` rather than `/p:`: Git Bash on Windows rewrites a leading-slash argument into a path.

## Checklists

**Adding a package**
1. Add the project under `src/`.
2. Add its id to `packages.push`, or to `packages.local` with the reason as a comment above it.
3. Widen the trusted-publishing policy's glob on nuget.org to cover a new `packages.push` id; see
   `docs/publishing.md`.
4. Add it to the package table in `README.md`, and record it in `PROGRESS.md`.

**Adding, removing or renaming a project:** run `repo-conventions grants`, which rewrites
`AssemblyInfo.InternalsVisibleTo.cs`: every project grants its internals to every assembly this
repository builds, so `internal` means solution-internal and what no other assembly may reach is
`private`. Never declare a grant in a project; grants to another repository go in
`AssemblyInfo.InternalsVisibleTo.External.cs`, by assembly name. A project that must stay out sets
`<SolutionFriendGrants>false</SolutionFriendGrants>`. CI fails on a stale list or a stray grant.

**Adding a top-level directory:** give it an `AGENTS.md` and a `CLAUDE.md` containing `@AGENTS.md`,
or exempt it in `.github/repository.json` under `undocumented`, with the reason. CI fails until
one of the two is done.

**Releasing:** `docs/publishing.md`.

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
