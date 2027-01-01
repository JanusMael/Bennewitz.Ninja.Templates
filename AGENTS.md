# AGENTS.md — Bennewitz.Ninja.Templates

> For anyone changing this repository, human or agent. The invariants a change must not break, the
> commands, and the checklists for recurring work. Each top-level directory has an `AGENTS.md` of
> its own. Work state is [`PROGRESS.md`](PROGRESS.md); plans are in [`plans/`](plans/).

## What this repository is

The family's `dotnet new` templates, shipped as one NuGet package, `Bennewitz.Ninja.Templates`, and
only that way: the repository stopped being a GitHub template on 2026-09-28. `bbpkg` generates a
repository that publishes .NET packages to nuget.org through trusted publishing, with the two-list
packaging guard: a library, or with `--analyzer` a Roslyn analyzer package; `bbavalonia`, `bbweb`, `bbapi` and `bbconsole` generate apps released on GitHub
Releases, each starting through the shared entry point in Bennewitz.Ninja.AppServices.EntryPoint.
Every generated repository carries CI, a release workflow, and the family's documentation and
conventions.

It is also where the family's conventions are prescribed:
[`docs/repository-conventions.md`](docs/repository-conventions.md), enforced by
`scripts/repo-conventions.cs` in every family repository.

## Layout

| Directory | What it holds |
|---|---|
| `templates/` | The shipped content, one folder per template; nothing beneath them describes this repository |
| `scripts/` | File-based apps: the release gate, the packaging guard, the conventions check, and a test-suite converter; and the family's check of PowerShell scripts |
| `hooks/` | The family's commit hook, for a repository that is not on GitHub |
| `tests/` | `Templates.Tests`, which reads this repository's files and runs its scripts |
| `docs/` | The conventions, runbooks, and records of past decisions |
| `reference/` | The family's canonical kit for reading upstream sources, `fetch-reference.cs` with its manifest and shields; this repository lists no source |
| `plans/` | Numbered plans; approved ones are frozen |
| `.github/` | This repository's own workflows and `repository.json` |

## Invariants

| Invariant | Failure if broken | Guarded by |
|---|---|---|
| The packaging project packs `templates/**` with `PackagePath="content/"`: the bare root, with a forward slash | `.template.config/` is flattened away. The package still installs, lists and "generates", emitting the extracted nupkg | `Bennewitz.Ninja.Templates.csproj` comments; `scripts/verify-release.cs` content and tree checks |
| `NoDefaultExcludes` stays on | NuGet drops dotfiles, so a generated repository arrives without `.gitignore`, `.gitattributes` and `.github/` | `Bennewitz.Ninja.Templates.csproj`; `verify-release` |
| Every placeholder is substituted: each template's stem, `PKG_ID`, `REPO_OWNER`, `REPO_NAME` | A generated repository carries a literal placeholder | `verify-release`, placeholder check |
| Every template has a case in `verify-release` | A template ships without ever being generated, built or tested | `verify-release`, which compares `templates/` and the package against its cases |
| Every file a generated repository must carry is on `verify-release`'s required list | A file dropped from the template ships nowhere, and nothing fails | `verify-release`, `required` |
| `templates/bbpkg/scripts/repo-conventions.cs` is the canonical copy; `scripts/repo-conventions.cs` is identical to it | This repository checks itself with a different script than it ships | `repo-conventions check`, drift; this repository's `conventions` job |
| The release pushes the ids `packages.push` names, never a glob, in both release workflows; the shipped one takes them from `release-target.cs`, which reads `packages.push` or the tagged family's entry | A package nobody chose is published, permanently | `PackagingTests`; `ReleaseTargetTests`; `repo-conventions check`, in every family repository |
| A script run from this root passes `--file` | `dotnet run <file.cs>` binds to `Bennewitz.Ninja.Templates.csproj` instead and fails | `PackagingTests.A_script_run_from_this_repository_root_passes_the_file_flag` |
| An approved plan is never edited | The record of what was agreed turns into a record of what was built | `plans/AGENTS.md` |

## Commands

```bash
dotnet test tests/Templates.Tests/Templates.Tests.csproj -c Release
dotnet run --file scripts/verify-release.cs
dotnet run --file scripts/verify-release.cs -- --published <version>
dotnet run --file scripts/repo-conventions.cs -- check
dotnet run --file scripts/repo-conventions.cs -- check --repo JanusMael/<repository>
dotnet run --file scripts/repo-conventions.cs -- check --root <folder of a repository that is not on GitHub>
pwsh -NoProfile -File scripts/Test-PowerShell.ps1
dotnet run --file scripts/repo-conventions.cs -- grants
dotnet run --file scripts/repo-conventions.cs -- grants --root templates/<template>
```

- `grants` rewrites `AssemblyInfo.InternalsVisibleTo.cs` from the projects' assembly names. Run it
  after adding, removing or renaming a project, here or in a template (`--root templates/<template>`,
  then delete the `obj/` folders the evaluation leaves under `templates/`).

- `verify-release` packs this tree, installs it from the `.nupkg` into a template hive of its own,
  generates a repository from every template, `bbweb` in both variants, builds and tests each, and
  publishes each app for this machine. On Windows the native `bbapi` publish needs the C++ tools of
  Visual Studio or Build Tools; on Linux, `clang` and `zlib1g-dev`, which GitHub's Ubuntu runners carry.
  Run it before tagging, and with `--published` after releasing. It leaves the global template
  registration alone.
- Tests run on Microsoft.Testing.Platform (`global.json`), so `dotnet test` rejects VSTest-only
  switches such as `--nologo`.

## Checklists

**Changing the template:** edit under `templates/bbpkg/`. A file every generated repository must
carry goes on `verify-release`'s required list in the same change. Then run the tests and
`verify-release`.

**Changing the conventions:** change `templates/bbpkg/scripts/repo-conventions.cs` and
`docs/repository-conventions.md` together, and copy the script over `scripts/repo-conventions.cs`.
`check --repo` then reports every family repository whose copy is behind, and `check --root` one that is not on
GitHub. `hooks/pre-commit` and `scripts/Test-PowerShell.ps1` are originals that repositories copy, compared the same way.

**Releasing:** `verify-release` green, then tag `vYYYY.Q.MMDD` and push; the version is the tag.
After the run, `verify-release --published <version>` checks the package people will actually get.

**Passing on a lesson:** the family's sessions send this repository's session each gotcha, trap or correction that
another repository could use. Look for it in its list, by the search that
[Shared lessons](docs/repository-conventions.md#shared-lessons) gives, then send it whole to the list's owner by
message, with the versions and the measurement or source behind it, and tell the sender where it went. One whose
list is not ready stays in this session's notes until it is. What this repository learns goes the same way. Keep no
copy here.

**Every change:** update `PROGRESS.md` in the same commit. Commits are Conventional Commits.
