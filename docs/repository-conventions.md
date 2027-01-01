# Repository conventions

Every repository of the family carries the same documentation layout and, on GitHub, the same
settings and the same gates on `main` and the release tags. This document is where that is
prescribed. [`scripts/repo-conventions.cs`](../scripts/repo-conventions.cs) is how it is enforced:
every repository carries a copy, and its CI runs the copy on every push and pull request.
[A repository that is not on GitHub](#a-repository-that-is-not-on-github) runs it from a commit hook.

A repository generated from any of the family's templates starts with all of it in place: `bbpkg`
for a NuGet package, `bbavalonia` for an Avalonia desktop app, `bbweb` for a Kestrel web site,
`bbapi` for a Kestrel API and `bbconsole` for a console app. What generation
cannot know is left as a marker, and CI stays red until every marker is gone. A repository that was
not generated from the template adopts the same files by hand; see
[Bringing an existing repository in](#bringing-an-existing-repository-in).

## Which rules apply

**A rule applies because of what a repository holds.** `check` reads that from the files git tracks, so
there is nothing to declare: the day a repository gains its first project, the .NET rules hold.

| Rules | Apply to | Told by |
|---|---|---|
| The documents, markdown as LF, what a session loads, the line on where a lesson goes, plans and commits | Every repository | |
| [Build properties](#build-properties), [friend grants](#friend-grants), the quality pins | One that holds .NET | A tracked `.csproj`, `.fsproj` or `.vbproj` outside `content`, or an id in `packages.push` |
| `release-target.cs`, the `nuget` topic, what a release pushes | One that publishes a package | An id in `packages.push` |
| [The PowerShell check](#powershell-scripts) | One with PowerShell scripts | A tracked `.ps1` or `.psm1` |
| Settings, rulesets, required checks, topics, the description, the Copilot pointer, `apply` | One on GitHub | Every repository, unless `repository.json` says `"github": false` |
| [The commit hook](#a-repository-that-is-not-on-github) | One that is not on GitHub | `"github": false` in `repository.json` |

`"github": false` is the one thing declared, because a repository without a remote looks just like a clone
that lost it. `check` fails the declaration in a repository that has a remote on GitHub.

**A limit is a setting, not a number in a script.** It has a standard value, and a repository's
`repository.json` can set another for itself or for one folder, with the reason. Only the maintainer makes
or raises one, lowering one needs no permission, and the check prints the value it used.

## What every repository carries

| File | Where | What it is | Checked by |
|---|---|---|---|
| `README.md` | root | For humans. In a package repository without families it is packed, so it is also each package's page on nuget.org: what the package does, how to install and use it, and its licence, linked absolutely. A maintainer's instructions go in `docs/publishing.md` and `AGENTS.md` | `check`; `assert-packages`, for its links |
| `PROGRESS.md` | root | The work state: what is published, what is on `main` and not released, what is next. Updated in the same change as the work it describes | `check` |
| `AGENTS.md` | root **and every top-level directory**, but one that holds a `SKILL.md` | For agents: the invariants a change must not break, the commands, and the checklists for recurring work, within [what a session may load](#how-much-a-session-loads) | `check` |
| `CLAUDE.md` | beside every `AGENTS.md` | The single line `@AGENTS.md` | `check` |
| `.github/copilot-instructions.md` | `.github/`, on GitHub | A pointer to the root `AGENTS.md` | `check` |
| `.github/repository.json` | `.github/` | What varies per repository: description, topics, required checks, exemptions | `check` |
| `.gitattributes` | root | [Markdown checked out as LF](#markdown-is-checked-out-as-lf) on every machine, and every `*.sh` too: `* text=auto eol=lf`, as the template's has, or at least `*.md text eol=lf` and `*.sh text eol=lf` | `check` |
| `scripts/repo-conventions.cs` | `scripts/`, or `.githooks/` in a repository that is not on GitHub | The enforcer, identical to the template's copy | `check --repo`, run from this repository |
| `Test-PowerShell.ps1` | beside `repo-conventions.cs`, in a repository with PowerShell scripts | [The check of them](#powershell-scripts), identical to this repository's | `check --repo` and `check --root`, run from this repository |
| A `conventions` CI job | `.github/workflows/ci.yml` | Runs `check` on every push and pull request | the `main` ruleset requires it |
| A preflight step | `.github/workflows/release.yml` | Runs `check --release` before anything is published | the release itself |
| `scripts/release-target.cs` | `scripts/`, where `packages.push` names an id | [Resolves each release](#what-a-sync-cannot-bring-in): its version, its family and the ids it publishes. `release.yml` runs it | `check` |
| The quality pins | `Directory.Packages.props` | [`Bennewitz.Ninja.AssemblyQuality` and `Bennewitz.Ninja.CodeQuality` pinned](#what-a-sync-cannot-bring-in), the first's rules run in the tests, the second's in the build | `check` |
| `AssemblyInfo.InternalsVisibleTo.cs` | root | The generated [friend grants](#friend-grants): every assembly the repository builds | `check` |
| `AssemblyInfo.InternalsVisibleTo.External.cs` | root | Grants to other repositories, by hand | `check` |
| The grants link | `Directory.Build.targets` | Links both files into every project | `check` |
| The reference kit | `reference/`, in a repository that reads upstream sources | [Read-only upstream checkouts](#reading-upstream-sources) under `reference/src/`, which `.gitignore` ignores with `/reference/src`, fetched by `fetch-reference.cs`, identical to this repository's | `check`; `check --repo`, run from this repository, for the script |

A **top-level directory** is any directory at the root that git tracks. `check` reads the list from
the tree, so a directory added later needs its documents on the day it is added. **One that holds a
`SKILL.md` needs neither `AGENTS.md` nor `CLAUDE.md`**: `SKILL.md` is its guidance, and an installer copies
a skill's folder whole, so the others would land on every machine. An `AGENTS.md` that a skill ships for
the people who install it is listed under [`content`](#githubrepositoryjson), and nothing here asks for a
`CLAUDE.md` beside it.

## A release publishes what `packages.push` names

**A workflow that publishes never globs a package.** It pushes each id `packages.push` names by its
exact file, `<id>.<version>.nupkg`, to nuget.org and to the GitHub release alike, as the template's
`release.yml` does. A `*.nupkg` glob publishes whatever the build happened to produce, and a
nuget.org version is permanent: one stray package is published for good.

`check` fails, at every depth including `--release`, on a `.nupkg` or `.snupkg` path holding `*` or
`?` anywhere in a workflow that publishes, by `nuget push`, `gh release create` or `upload`, or an
`action-gh-release` step. The whole workflow is read, not one step, so a glob on a continued or
folded command line is caught. A workflow that publishes nothing may glob: CI listing its packages
ships nothing. Comment lines are skipped.

## What a sync cannot bring in

A sync takes the template's pins and never a file the template gained after a repository was
generated. AutoVersioning released for weeks without `release-target.cs`, and nothing said so. Two
rules make such a gap visible, each at every depth including `--release`:

- **A repository whose `packages.push` names an id carries `scripts/release-target.cs`, and its
  `release.yml` resolves every release through it**, as the template's does. The tag's version and
  family, and the ids it publishes, are read by that one script, never re-derived in a workflow's
  bash. `check` fails when the script is missing, or when no line of `release.yml` outside a comment
  runs `scripts/release-target.cs -- resolve`. A repository that publishes nothing needs neither.
- **Every repository that holds .NET pins `Bennewitz.Ninja.AssemblyQuality` and `Bennewitz.Ninja.CodeQuality` in
  `Directory.Packages.props`**, as every template does, and runs AssemblyQuality's rules in its tests
  and CodeQuality's in its build. `check` fails when the file is missing or does not pin one of them;
  a comment pins nothing. A repository that publishes one of the packages is not asked to pin it: it
  builds it, and its tests take it by project. CodeQuality joined the rule in the release after the
  family adopted it, at its sync to `2026.4.1111`.

Either rule can be set aside for one repository in `repository.json`'s
[`exempt`](#githubrepositoryjson), with its reason and, when the exemption is temporary, the day it
ends. While an exemption holds, what the rule would fail is a NOTE that carries the reason, so it
stays in sight.

## Markdown is checked out as LF

**Every repository's markdown is checked out with LF line endings, on every machine.** A Windows git
with `core.autocrlf` true checks a text file out as CRLF unless `.gitattributes` says otherwise, and
the documents agents read are markdown: the tools that hash, diff, match or edit them by exact text
then see a `\r` the same file does not have on Linux or macOS. Markdown readers do not care, so
nothing else shows it.

The root `.gitattributes` says so with `* text=auto eol=lf`, as the template's does, or at least
`*.md text eol=lf`. `check` reads it as git does, for a markdown file at the root and one in a
directory, and fails when either is not `eol=lf`: a missing file, a pattern anchored to the root
alone, a later `eol=crlf`, or `-text`. A later `*.md text` keeps the `eol=lf` an earlier line gave.
It runs at every depth but `--release`: a publish is not stopped for it. `apply` writes GitHub's
settings and never commits a file, so the fix is a change to `.gitattributes` in a pull request.

**Every tracked `*.sh` is checked out as LF too.** `sh` takes the `\r` as part of each word, so a script that
Windows checked out as CRLF does not run there, in WSL, or in a container it is copied into. `check` looks at each
script by its path, and fails when it is not `eol=lf`. A script marked `-text` passes: git checks it out as it was
committed, which is what a test sample with CRLF on purpose needs. Only the root `.gitattributes` is read.

## A repository that is not on GitHub

Such a repository has no CI, so **a commit hook runs its checks**, and it keeps the family's files together in
`.githooks/`:

| File in `.githooks/` | What it is |
|---|---|
| `pre-commit` | The family's hook, identical to this repository's [`hooks/pre-commit`](../hooks/pre-commit) |
| `checks.sh` | What runs: the repository's own, and the only file here that is |
| `repo-conventions.cs` | The enforcer, identical to the template's |
| `Test-PowerShell.ps1` | Where there are PowerShell scripts, [the check of them](#powershell-scripts) |

**The hook checks what is being committed, not the folder.** Several sessions share such a checkout, and one's
unfinished file must not stop another's commit. The hook writes the files to be committed to a temporary
folder, makes that folder a repository of its own, and runs the checks there, side by side, so no git command a
check starts can change the repository being committed to. The copy has the files and no history: a check that
compares with an earlier commit stays with the session. git runs no such hook for a merge it commits by itself;
the next commit checks those files too.

`checks.sh` is written in four words, which the hook explains at its top:

```sh
needs pwsh
check 'PowerShell' pwsh -NoProfile -File .githooks/Test-PowerShell.ps1
if offers dotnet "the family's conventions"; then
    check 'conventions' csharp .githooks/repo-conventions.cs check
fi
```

`csharp` runs a C# file as `dotnet run --file` does, and compiles it once in place of at every commit. A check that
fails refuses the commit and shows what it printed, and so does a `checks.sh` with a mistake in it. Together they stay within about ten seconds;
a test suite stays with the session that changes its code.

To adopt it:

1. Write `.github/repository.json` with `"github": false`, and the documents every repository carries.
2. Copy the files above into `.githooks/`, write `checks.sh`, and make the hook executable in git, which a file
   added on Windows is not: `git update-index --chmod=+x .githooks/pre-commit`.
3. Give `.gitattributes` the line `* text=auto eol=lf`, as the templates have: `sh` cannot run a file with
   Windows line endings.
4. Switch the hook on, in every clone: `git config core.hooksPath .githooks`. git keeps that outside the
   repository, so a fresh clone has it off and says nothing. `check` fails until it is on.
5. Say in the root `AGENTS.md` how it is switched on, and that nobody passes `--no-verify` without the
   maintainer's word.

`check --root <folder>` from this repository then finds whatever is missing, and a copy of a family file that is
behind.

**Pushing without a host** goes over SSH to a checkout that takes pushes: its `receive.denyCurrentBranch` is
`updateInstead`, which brings its files up to date as well, and refuses while they hold uncommitted changes.
Never with `--force`. The repository's `AGENTS.md` says where its copies are listed. `check` sees none of this.

## PowerShell scripts

**A repository that tracks a `.ps1` or `.psm1` carries
[`Test-PowerShell.ps1`](../scripts/Test-PowerShell.ps1)**, which reads each script with PowerShell's own parser
and runs none of them. On GitHub it stands in `scripts/` and is a step of the `conventions` job; elsewhere it
stands in `.githooks/` and the hook runs it. Its numbers are those of the family's list of PowerShell traps.

```yaml
      - name: Check the PowerShell scripts
        run: pwsh -NoProfile -File scripts/Test-PowerShell.ps1
```

| A breach | What it does |
|---|---|
| It does not parse, or it meets trap 18, 59, 61, 69 or 72 | Fails |
| An automatic variable is assigned, or is a parameter when it can't be set, trap 23. `$null` and `$LASTEXITCODE` may be assigned | Fails |
| It starts `powershell.exe` or `cmd` | Fails, unless `otherShells` gives the script's reason |
| No `#Requires -Version 7` or later | Fails past the count in `withoutRequires`; the standard is none |
| Traps 26, 64 and 83, and a type or module that the machine running the check lacks | Is mentioned |

What a repository records is in `repository.json`, under `powershell`:

```json
"powershell": {
  "withoutRequires": { "count": 11, "reason": "Older than the rule." },
  "otherShells": { "tests/Test-Old.ps1": "It tests Windows PowerShell itself." },
  "skip": { "tests/samples": "Breaks the rules on purpose." }
}
```

The change that brings the check to a repository records the count it finds. After that the count only goes
down. The check exits 0 when nothing is found, 4 when something is, 1 when the settings are wrong, 3 when git is
missing, and 5 when a script could not be read. How a script behaves, its dry run and its exit codes, is bb-skills'
`scripts` skill's to say, and this check does not see it.

## Reading upstream sources

**A repository that reads an upstream library's source reads it one way: through the kit in this
repository's [`reference/`](../reference/README.md).** The kit fetches read-only checkouts of the
upstreams, each at the commit its package was built from. A search then reads the exact version the
build compiles against, whole and offline, instead of single files fetched through `gh api`. Only a
repository that reads upstream sources keeps the kit; no template ships it.

| File | What it is |
|---|---|
| `reference/fetch-reference.cs` | The script that fetches the checkouts, identical to this repository's |
| `reference/sources.json` | The repository's own manifest: the sources it reads, each pinned by its packages or by a `ref` |
| `reference/README.md`, `AGENTS.md`, `CLAUDE.md` | The account of the kit. The README's table of sources, and whether anything automated reads them, are the repository's own |
| `reference/Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props` | The shields: MSBuild walking up from a checkout finds them before the repository's own settings |
| `/reference/src` in `.gitignore` | The one line that ignores every checkout, all of them under `reference/src/`, including one linked in as a symlink |

To adopt it:
1. Copy `reference/` from this repository.
2. List the sources in `sources.json`, and write the README's table of them.
3. Add `/reference/src` to `.gitignore`.
4. Run `dotnet run --file reference/fetch-reference.cs`.

**The script refuses some setups itself.** It refuses a source whose folder is outside
`reference/src/`, and it refuses to run while git does not ignore `reference/src`. On Windows it also
refuses unless long paths are enabled, which it never changes itself; the kit's README gives the
administrator's command.

`check` adds four rules, each at every depth but `--release`, since a publish is not stopped for any
of them:

- **Git ignores `reference/src`**, in a repository that tracks `reference/fetch-reference.cs`.
  - In a checkout, git is asked `git check-ignore reference/src`, as the script asks it, so any
    `.gitignore` git honours passes.
  - Through the API, `check --repo` cannot ask git. It passes only the line `/reference/src`, or
    `reference/src`, which git reads the same way, and says so when it fails.
- **Git sees nothing under `reference/src/`.** A checkout is never committed.
- **A copy of the script matches this repository's.** Run from this repository, `check --repo` fails
  a `reference/fetch-reference.cs` that differs from this one's, line endings aside, as `drift`. The
  shields and the README are never compared.
- **No other fetch script.** Every repository, with the kit or without, fails a file named
  `fetch-reference.*` anywhere but `reference/fetch-reference.cs`: an earlier fetch script still in
  use.

## Package families

A repository that publishes several families of packages, each with its own version line,
declares them in `.github/repository.json` (`plans/00009`). Each family then releases alone: one
release publishes one family's ids, at that family's version.

```json
"families": {
  "widgets": ["Example.Widgets", "Example.Widgets.Analyzers"],
  "gadgets": ["Example.Gadgets"]
}
```

| What | Without `families` | With `families` |
|---|---|---|
| Release tag | `v<version>` | `<family>/v<version>`, the family's stem in lower case: `widgets/v2026.4.1101` |
| Dispatched release | the version | the version and the family |
| Published | every id in `packages.push` | the family's ids |
| Packed | the solution | the projects whose evaluated `PackageId` is one of the family's ids |
| Each package's README | the root `README.md` | the family's, `docs/<stem>.md`, named in each project's `FamilyReadme` |
| Each assembly's `AssemblyProduct` | the repository's | the family's, set in each project |
| GitHub release notes | GitHub's, from the previous release | the family's own commits since its previous tag, written by `release-target.cs notes` |
| GitHub's "Latest" | GitHub's choice | taken unless a tag of any family is newer |
| `release-tags` ruleset | `refs/tags/v*` | `refs/tags/v*` and `refs/tags/*/v*` |

**The release refuses what it cannot attribute.** `scripts/release-target.cs` resolves the tag or
the dispatch before anything is built. Where there are families it refuses a bare `v*` tag, a
dispatch without a family, and a family that is not declared; where there are none, it refuses a
family tag and a dispatch that names a family. In both kinds of repository it refuses a version
that is not `YYYY.Q.MMDD` with the quarter of its date, and one below the newest that nuget.org
lists for one of the release's ids, which nuget.org would take quietly and keep. A version nuget.org
already lists is let through, as a re-run's push is skipped; an id it has never seen has no floor;
and when nuget.org cannot be read, the release is refused.

**A family's notes are its own** (`plans/00011`). GitHub's generated notes list every pull request
merged in the repository, whichever family it touched, so `release-target.cs notes` writes them
instead: the commits since the family's previous tag that touched its projects, any project they
reference that packs nothing, or `docs/<stem>.md`; and, under a heading of their own, those
descending from that tag that touched a build input every package shares, such as
`Directory.Build.props` or the generated friend grants. A repository grown from one family names it
in `bareTags`, so that family's first release under its own tags starts from its last bare one.

**A family's packages read as its own on nuget.org** (`plans/00011`). Each packable project of a
family names the family's README, `docs/<stem>.md`, and sets the family's product beside it; the
root `Directory.Build.props` packs that file as the package's `README.md`, and the root `README.md`
for a project that names none:

```xml
<AssemblyProduct>Widgets</AssemblyProduct>
<FamilyReadme>docs/widgets.md</FamilyReadme>
```

The root's own `AssemblyProduct` stays the repository's, for its tests, tools and scripts:
AutoVersioning fails a project without one (`BNAV03`). A family's README is a page on
nuget.org, where a relative link resolves against nuget.org and goes nowhere, so it links
absolutely, or to an `#anchor` on the page. A link shown as an example inside code is text.

`check` holds a repository with families to these rules, at every depth:

- **The families' ids are exactly `packages.push`'s.** `packages.push` says what publishes, and
  `families` what releases together. An id that no family names would never be released, and one
  that `packages.push` does not name would be released unchecked.
- **A stem is fit for a tag and declared once:** letters and digits, separated by single `.`, `-`
  or `_`, compared in lower case.
- **A packable project never references a packable project of another family.** A family's release
  packs at its own version, so a `ProjectReference` across families would pack a dependency on a
  version of the other family that need not exist. Across families, reference the package at a
  published version. Both sides are read by their evaluated `PackageId`. A test project, or a
  tool or demo that packs nothing, may reference anything.
- **`bareTags`, where present, names a declared family**, and is present only with `families`.
- **Each family has its README, `docs/<stem>.md`, and it links absolutely**: a relative link or
  image fails, inline, as a reference definition (`[x]: target`) or as an HTML `href` or `src`,
  outside fenced and inline code.
- **Each of a family's packages names that README in `FamilyReadme`, and carries the family's
  `AssemblyProduct`**: the stem without regard to case or separators, `AppServices` for
  `app-services`. Both are read evaluated, as MSBuild builds the project.

The release's last gate checks what pack did: `assert-packages.cs --family` fails a package whose
packed `README.md` is not `docs/<stem>.md`, byte for byte. With or without a family, it also fails a
package of `packages.push` whose packed README, whatever the file is called, links relatively, by
the same rule as a family's README.

Apart from that last rule, a repository without `families` is unchanged by all of this.

## The AI-facing documents

The content is written once, in `AGENTS.md`, and addresses no particular agent. Each tool finds its
instructions under its own filename, so each gets a pointer file rather than a copy:

```mermaid
flowchart LR
    A["AGENTS.md<br/>(the content)"]
    C["CLAUDE.md<br/>@AGENTS.md"] --> A
    G[".github/copilot-instructions.md"] --> A
    O["tools that read AGENTS.md<br/>by name"] --> A
```

Two copies of the same guidance eventually disagree, and no reader can tell which is current. A
tool added later needs only its own pointer.

**The root `AGENTS.md`** says what the repository is, lists its top-level directories, and holds the
invariants that span the repository, the commands, and the checklists. **A directory's
`AGENTS.md`** holds what only that directory's files show: the rules its build files enforce, the
tests that guard it, and what must not be changed there without reading something first.

Write them **fact-shaped**. Every claim cites a file, a type, a member or a test, so when the code
moves, the stale claim shows up as a name `grep` cannot find. No line numbers, no dates and no
counts: all three go stale without anything noticing.

`PROGRESS.md` is the one document that is about time rather than structure. It is updated in the
same change as the work, and what has stopped changing moves out of it.

### How much a session loads

A session carries the root `CLAUDE.md`, and what it imports, in every request from its start, and a folder's own
from the first file it opens there. Nothing made these files stop growing, so `check` holds each to **40 KB**, a KB
being 1,000 bytes ([plans/00017](../plans/00017-lessons-are-read-by-entry.md), decision 11):

- **What counts** is the folder's `CLAUDE.md` and every file it imports with `@path`, by Claude Code's rules:
  relative to the file that imports, up to four imports deep, and not where the path stands in a code span or a
  fence. Shipped content, `content` in [`repository.json`](#githubrepositoryjson), does not count.
- **An `AGENTS.md` loads through the `CLAUDE.md` beside it,** the single line `@AGENTS.md`. With a `CLAUDE.md` at
  the root, Claude Code reads no `AGENTS.md` by name, so the rules in a folder that has an `AGENTS.md` alone reach
  none of its sessions. `check` notes each `AGENTS.md` that no `CLAUDE.md` beside it imports, and holds one that
  stands alone to the limit too, since other tools read it.
- **A change that would pass the limit moves as much out with it,** to a narrower folder's `AGENTS.md`, or to the
  list a [lesson](#shared-lessons) belongs in. It names each rule it moved, and leaves a ⛔ rule where it is.
- **Files that were larger when the check came** are held to a size recorded under `instructions` in
  `repository.json`, with the reason. The change that brings the check to a repository records the sizes it finds.
  After that only the maintainer records or raises one.
- **A recorded size lifts this check's limit, not Claude Code's.** Of a folder's file, or a file it imports, that
  passes 40,000 characters, a session with a 200K context window is given only the start, with a note to read the
  rest itself. With a 1M window the limit is 150,000 on the current models. The root's files, which load at the
  start, come whole
  ([its documentation](https://code.claude.com/docs/en/memory#claude-ignores-the-end-of-my-subdirectory-claude-md),
  since 2.1.309).
- **A change that shrinks such files lowers the record with them.** `check` notes a record more than a tenth above
  its files, and one that 40 KB would cover.

`check` cannot see who raised a record, or whether a change left each ⛔ rule in place and named what it moved.
Whoever makes the change does that, and whoever merges it looks. Every `check` but the release's lists what each
folder loads, so `check --repo`, run from this repository, shows a family repository's sizes and records.
`check --release` measures none of this.

### Shared lessons

A gotcha, a trap or a lesson that another repository could use has one home in the family, a list. Nobody else keeps
a copy, because two copies of a lesson drift and the reader cannot tell which is current.

| List | What it holds | Where | Search for its entries |
|---|---|---|---|
| Avalonia gotchas | What only Avalonia does | [`docs/avalonia-gotchas.md`](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/avalonia-gotchas.md) in Inspections | `^### ` |
| Exception resilience | What C# or a .NET library does unexpectedly in an application's own code, an exception or not | [`docs/exception-resilience.md`](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/exception-resilience.md) in Inspections | `^### ` |
| Drivable-UI guide | How to make a desktop UI that an agent can drive and verify | [`docs/ai-drivable-ui.md`](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/ai-drivable-ui.md) in Inspections | `^## `, its sections |
| PowerShell traps | What only PowerShell does | `~/.claude/skills/scripts/POWERSHELL-TRAPS.md`, installed from bb-skills | `^[0-9]+[.] ` |
| Mermaid lessons | What makes a Mermaid chart draw wrong | `~/.claude/skills/mermaid-charts/LESSONS.md`, installed from bb-skills | `^[0-9]+[.] ` |
| Annotation method | How a Windows binary is annotated | The `annotate-binary` skill, installed from bb-skills | None: a method, followed whole |
| Harness traps | Whatever else is met while working: a tool, a shell or a machine that misleads, a check that proves nothing | `docs/HARNESS-TRAPS.md` in GraphVizDotNet, until a skill of bb-skills, `harness-traps`, has them | `^- `, as they have no headings yet |

bb-skills and GraphVizDotNet are the maintainer's own and not on GitHub. `check` cannot see how a list is read or
written, so what follows is for whoever does it.

**Read a list by entry, never whole.** List its entries by the search in the last column, then read, by their line
numbers, the ones that bear on the work. An instruction that sends a session to a list says exactly this, with the
search, and never "read it": told that, most sessions read the whole list, and carry it from then on.

**Write an entry to be found by its first line,** which is all that the search shows. It says the symptom, or what to
do, in words its reader would search for. An entry that passes about 4 KB is usually two.

**Let an entry keep its name,** since other repositories cite it by number or heading. A number is never reused, a
heading that is cited keeps its words, and a cited entry that moves to another list leaves a line saying where to.

**Divide a list only when its first lines are too many to list,** into a root and files. The root keeps the list's
path. It is a table that says when to open each file, and holds no entry, nor any line that the list's search would
print, since a search that prints nothing is how an agent knows that the list is divided. A heading there that other
pages link to becomes an `<a id>`. Each file opens with one line that links to its root, and holds no rules of its
own. The Avalonia gotchas are divided, and the harness traps are to be. When another list's first lines pass 15 KB, ask
the maintainer. In a divided list, a topic that reaches 8 lessons or 8 KB, and is not its whole file, moves to a
file of its own. A division is a commit that only moves text, and is merged by rebase, never squashed, so that it
can be proven to have lost nothing.

**File a lesson with the `lessons` skill,** installed from bb-skills. It finds the list by the table above, looks
for the lesson there, and writes the entry. Its script then measures the list, says what is due for a file of its
own, moves it, and fails on a lost line, a dead link, a file without a row or a stale chart. The root of every list
names the skill, because a session may not be offered it. It runs where it is installed and never in CI, so without
it these rules are followed by hand.

**Show what a list costs to read in its repository's `README.md`,** in a chart that the skill draws: the tokens that
each list adds when loaded, and a table of a divided list's files. It is redrawn in the same commit as the lesson.
No `AGENTS.md` and no root of a list holds or names a chart, since a chart that sessions load adds to the cost it
shows.

**Send a new lesson to the narrowest list that covers it, through this repository.** A session files into its own
repository's lists itself. Anything else that another repository could use goes to this repository's session, by
message, with the versions and the measurement or source behind it. When no session can be reached, open an issue
here, or, from a repository that is not public, keep a line in its own work state until one can. This repository's
session looks for the lesson in its list, then passes it to the list's owner, who checks each claim before it lands
and replies with the outcome. Where a check can hold a lesson, write the check too, and name it in the entry.

**Say so where the work is.** Each repository's root `AGENTS.md` says where a lesson goes. An application's documents
also say which lists to open before the work, in the `AGENTS.md` of the folder it is in, or in the root file where
that folder has none: the gotchas before changing a view or a binding, the resilience list before changing code that
handles events, timers, tasks, files or Rx, and the guide before changing a test that drives the UI. Each says it with
the list's link and a command that prints its entries from GitHub, by the search above, and saves nothing. An agent
told to fetch the file asks a tool that reads web pages, which answers with a summary, and cuts a long file short.
One told to download it may leave the list unread, as beyond what it was asked to do. The app templates carry the
words.

## Settings

The baseline lives in `Baseline` inside `scripts/repo-conventions.cs`, not in each repository, so
one repository cannot quietly differ from the rest.

| Setting | Value | Why |
|---|---|---|
| Merge commits | off | Linear history; every commit on `main` is a Conventional Commit |
| Squash and rebase merges | on | |
| Auto-merge | unavailable | A merge happens because someone decided it, not because a check went green |
| Delete branch on merge | on | |
| Offer "update branch" | on | `main` requires branches to be up to date |
| Issues | on | |
| Wiki, projects, discussions | off | Documentation lives in the repository, where it is versioned with the code |
| Vulnerability alerts | on | |
| Dependabot security updates | on | A fix arrives as a pull request, gated like any other |
| Topics | include `csharp` and `dotnet`; and `nuget` when `packages.push` names an id | Every family repository is .NET. Only one that publishes to nuget.org is a NuGet package; an app, site or API that packs nothing is not, and the topic would send people looking for one |

### Rulesets

| Ruleset | Applies to | Rules | Who bypasses |
|---|---|---|---|
| `main` | the default branch | No deletion, no force push. Changes arrive by pull request with **0** required approvals and every conversation resolved, merged by squash or rebase. The checks in `requiredChecks` must pass on an up-to-date branch | Repository admins, mode `always` |
| `release-tags` | `refs/tags/v*`, and `refs/tags/*/v*` where `repository.json` declares [families](#package-families) | No creation, update or deletion | Repository admins, mode `always` |

⛔ **The bypass mode must be `always`.** GitHub's other mode, `pull_request`, lets an admin bypass
only inside a pull request, which blocks the maintainer's direct pushes to `main`.

**Zero approvals is deliberate.** A solo maintainer cannot approve their own pull request, and an
admin bypasses the rule anyway. The gate that matters is the one agents and contributors meet: a
pull request, green checks, and resolved conversations.

**The tag rule exists because a tag publishes.** Pushing `v*` runs the release workflow, and a
version on nuget.org can never be replaced.

⛔ **Never require a check that no job reports.** GitHub waits for it indefinitely, blocks every
pull request, and never says why. `check` and `apply` both refuse a `requiredChecks` entry that no
workflow job reports.

### Who can see what

GitHub shows part of a repository's settings to anyone and the rest only to its admins. A
workflow's `GITHUB_TOKEN`, which is read-only in these repositories, sees:

| Returned to the workflow's token | Admin only |
|---|---|
| description, homepage, topics | the six merge options |
| `has_issues`, `has_wiki`, `has_projects`, `has_discussions` | `security_and_analysis` (Dependabot) |
| each ruleset's rules, conditions and required checks | who may bypass a ruleset |
| | vulnerability alerts, classic branch protection |

So CI's `check` covers the left column and the documentation, and `check --admin`, run with the
maintainer's `gh` login, covers everything. `check --admin` **fails** on anything it could not
read, because an item that was skipped and an item that passed look identical in a report.

## Build properties

Every project builds with the same standard properties. `check` asks MSBuild what each project in
the repository's solution actually evaluates to, rather than reading the files, because a property
can be set, overridden or imported anywhere: a csproj, a nested `Directory.Build.props`, a package.

- It **restores first**, because a package's build props are imported only after a restore.
- It **evaluates as CI does**, with `GITHUB_ACTIONS=true`. A property set to `$(GITHUB_ACTIONS)` is
  empty on a developer machine and would otherwise pass there.
- It needs a checkout, so it runs in CI's `conventions` job and in `check --offline`. `check --repo`
  reports the properties as out of its reach; `check --release` skips them.

**A project's role** comes from the project itself, taking the first that matches: *template*
(`PackageType` Template), *analyzer* (`IsRoslynComponent`), *test* (`IsTestProject`), *tool*
(`PackAsTool`), *library* (packable), *app* (an executable that is not packable), *other*. The
order matters: an xUnit v3 test project is a non-packable executable. `bbpkg --analyzer` generates
an analyzer project.

| Rule | Every project | Libraries and tools |
|---|---|---|
| `TargetFramework` | `net11.0`, and no other version of .NET beside it; an analyzer, `netstandard2.0` ([one version of .NET](#one-version-of-net)) | |
| `Nullable`, `ImplicitUsings` | `enable` | |
| `TreatWarningsAsErrors`, `ManagePackageVersionsCentrally` | `true` | |
| `AssemblyCompany` | `Bennewitz.Ninja` | |
| `AutoVersioning` | references `Bennewitz.Ninja.AutoVersioning` at `2026.3.916` or later, with `GenerateAutoVersionedAssemblyInfo` `true` | |
| `IsContinuousIntegration` | unset | |
| `DebugType` | `embedded` in Release, so whatever ships carries its own symbols; a template package is not held to it | |
| `DebugSymbols` | in Debug, `DebugType` `portable` (a `.pdb` beside the assembly) or `embedded`, never `none`; read from a second, Debug evaluation | |
| `Authors` | | set |
| `PackageLicenseExpression` | | `MIT` |
| `RepositoryUrl` | | names this repository |
| `PackageReadmeFile` | | set, so nuget.org shows a README; any name, and `dotnet pack` itself fails (`NU5039`) when the named file is not packed |

**Trimming** follows from the projects, never from a declaration. A repository trims when any of
its projects evaluates `IsTrimmable`, `EnableTrimAnalyzer`, `PublishTrimmed` or `PublishAot` to
`true`: an app published trimmed or natively trims its own libraries too. When it trims, every
library must evaluate `IsTrimmable` and `EnableTrimAnalyzer` to `true`, or it fails, the finding
naming the projects that make it trim. When it does not, nothing is reported. Apps and tools are
not held to it: a `dotnet tool` runs on the installed framework, and an app's trimming is decided
by its kind. The `"trimming"` key `repository.json` once carried is no longer read; a NOTE asks for
it to be removed.

What a trimming repository takes from the family must be trimmable too: every `Bennewitz.Ninja.*`
package in a library's or an app's restore graph, transitive ones included, carries
`[assembly: AssemblyMetadata("IsTrimmable", "True")]` in each assembly it adds, or that project
fails, the finding naming each package with its version. It is read from `project.assets.json` and
the assemblies' metadata. A package that adds no assembly, an analyzer or an MSBuild package, has
nothing to trim, and a test's, a tool's or an analyzer's graph owes nothing: none of them is
trimmed. The fix is a version of the package that is trimmable.

**A repository that publishes packages leaves `CentralPackageTransitivePinningEnabled` off**, as
`bbpkg` generates it. With it on, `dotnet pack` lists every centrally pinned package that a project
only reaches through another as a direct dependency, and a published version's dependencies can never
be corrected. With it off, a central version applies only to a project that references the package, so
a version that overrides what another package brings, a security fix for example, needs a
`PackageReference` in the project it is for. Look for such versions before turning it off: a restore
reports one that is missed only when what it replaced has a known vulnerability. The app templates
publish no package and keep it on. `check` does not read this setting.

**A rule can be exempted for one project**, under `props` in `repository.json`, with its reason. The
rule names are the ones in the table above, plus `Trimming` and `TrimmablePackages`. An exemption
the project no longer needs is reported, so it is removed rather than left to hide a later
regression; a `Trimming` or `TrimmablePackages` exemption in a repository that does not trim is one
of those.

### One version of .NET

Every app, library, tool and test project targets `net11.0` and no other version of .NET, not even
while it moves. A library may ship `netstandard2.0` beside it: .NET Standard is not a version of
.NET. An analyzer stays on `netstandard2.0`, because Visual Studio loads it into a .NET Framework
process, and its tests target `net11.0`.

| A project targets | `check` |
|---|---|
| `net11.0`, with or without `netstandard2.0` | passes |
| `net10.0` alone, with or without `netstandard2.0` | passes, with a NOTE naming it, until the family's move to .NET 11 is over |
| two versions of .NET, such as `net10.0;net11.0` | fails |
| any other version | fails |

**Whatever uses a library moves before the library does.** A `net11.0` project can use a `net10.0`
library; a `net10.0` project cannot use a `net11.0` one. So the apps move first, then the shared
libraries, and last the libraries that tests use. In that order nothing in the family is ever cut
off, and no library needs two targets.

**A repository moves when three things are true**, and stays on `net10.0` until they are:

1. Everything in the family that uses its packages is on .NET 11, read from each repository's
   project files on the day.
2. Its third-party dependencies restore and run on .NET 11.
3. Its own tests, publish and CI pass on .NET 11.

**Before an app that runs on an x64 server moves, confirm the server's processor is `x86-64-v2`.**
.NET 11 does not start on an older one, and a virtual machine can present an older processor than
the one it runs on. On Linux, `/proc/cpuinfo` lists `cx16`, `lahf_lm`, `popcnt`, `pni`, `sse4_1`,
`sse4_2` and `ssse3`. An app whose server lacks one stays on `net10.0`.

**Then ask whether it is `x86-64-v3` too, where the app starts often or on little processor time.** On Windows
and Linux, .NET 11's precompiled code, the framework's own included, is built for `x86-64-v3`, where .NET 10's
was built for `x86-64-v2`. A server with only v2 runs the app and compiles that code again at each start. With
AVX2 switched off (`DOTNET_EnableAVX2=0`) bleedink.com's site took 2.57 s to its first answer and not 0.87 s, and
2.67 s of processor time and not 0.92 s, medians of five starts; on .NET 10 the switch cost nothing. The flags v3
adds are `avx`, `avx2`, `bmi1`, `bmi2`, `f16c`, `fma`, `movbe` and `abm`, which is LZCNT. Microsoft's
[page on the requirements](https://learn.microsoft.com/en-us/dotnet/core/compatibility/jit/11/minimum-hardware-requirements)
has the table, Arm's included. A Windows server has no `/proc/cpuinfo`:
`System.Runtime.Intrinsics.X86.X86Base.CpuId` reads the flags.

**An app handed out as a self-contained program carries `x86-64-v2` to its users**, whose machines nobody here can
check. Its README and its release notes say so, and name the last release on .NET 10 for a machine that lacks it.

**A .NET tool package on `net11.0` cannot be installed by the .NET 10 SDK**, nor updated to, also from a folder whose
`global.json` pins SDK 10 on a machine that has both. The error says that `DotnetToolSettings.xml` was not found, and
not why. An installed older version stays and works. So the README names the last tool version for .NET 10, as
chisel's does (measured on SDKs `10.0.405` and `11.0.101`).

**A self-contained tool that loads MSBuild through MSBuildLocator finds no SDK newer than its own runtime**, and may
report that there is none: built on `net10.0`, chisel's program fails where only SDK 11 is installed.

**What moves together**, in one change:

- The target, and `global.json`'s SDK to `11.0.100`, rolling forward within 11.0.
- The packages tied to the framework, to their 11.0 line: `Microsoft.AspNetCore.*`,
  `Microsoft.Extensions.*` and the Serilog bridges. `Serilog.Extensions.Hosting` and
  `Serilog.Extensions.Logging` `11.0.1` need Serilog `4.4.2`; an older pin fails the restore with
  NU1109, and with no pin they bring it themselves.
- Nine packages leave instead, reference and pin, because the framework now contains them and a
  direct reference to one warns with NU1510: under `Microsoft.Extensions`, `Options`, `Primitives`,
  and the `.Abstractions` of `Caching`, `Configuration`, `DependencyInjection`, `Diagnostics`,
  `FileProviders`, `Hosting` and `Logging`.
- A path that names the target, such as `bin/Release/net10.0` in a script. No build reports it, and
  it can pass on an old output, so `bin` and `obj` are cleared before the first run on 11.
- A target held in a test, with the project files that test builds, templates and fixtures included. Such a
  constant is often part of an output path, so moving it alone fails as a missing file and not as a build error.
- Prose that names the target, `.github/repository.json`'s reasons included.
- A `Dockerfile`'s images. The .NET 11 images on Ubuntu are 26.04, `resolute`: an image named with
  `noble` has no 11.0 version.

**What behaves differently on .NET 11**, beyond what the compiler reports:

| Change | What to check |
|---|---|
| On Windows, a script started by `dotnet run` with its output redirected gets the console's own code page, or UTF-8 when that run had to build it first. SDK 10 always gave it UTF-8 | A script that reads `git` or `gh` names UTF-8, which is what they write; the shared scripts do. One that reads `pwsh` names nothing, because `pwsh` writes in the console's code page. Test on a console that is not UTF-8, and twice: the first run after an edit hides the fault |
| A host whose `BackgroundService` fails throws from `RunAsync` | The app now exits with a failure code where it exited 0 |
| The OpenAPI document is version 3.2 by default | Whatever reads it accepts 3.2 |
| Kestrel is stricter about the HTTP protocol | A client that breaks the protocol may be refused |

**A library's first `net11.0` release** names, in its release notes, the last version built for
`net10.0`. Someone outside the family who stays on .NET 10 keeps that version.

## Friend grants

**Every project grants `InternalsVisibleTo` to every assembly its repository builds**, tests
included, and grants between product projects are encouraged. `internal` therefore means
solution-internal: a member no other assembly may reach is `private`. One list that is obviously
complete replaces per-project grants that were each precise and together unknowable. The rule is
[plans/00006](../plans/00006-solution-friend-grants.md)'s.

| File | What it is |
|---|---|
| `AssemblyInfo.InternalsVisibleTo.cs` | **Generated** by `repo-conventions grants`, at the root: one grant per assembly, from each project's evaluated `AssemblyName`, sorted. Never edited by hand |
| `AssemblyInfo.InternalsVisibleTo.External.cs` | **Written by hand**, at the root: grants to the maintainer's other repositories. `grants` writes an empty one when there is none, and never touches it after |
| `Directory.Build.targets` | Links both into every project, never copied: in targets, so a `Compile Remove` in a csproj cannot drop them. Not into a project that opts out, a file-based app under `scripts/` (`FileBasedProgram`), a template package, or a project that is not C# |

**A name is an assembly name, never a root namespace.** Most family assemblies are unprefixed
(`AppServices`), and a grant to `Bennewitz.Ninja.AppServices` compiles, ships and grants nothing.
Some carry the prefix, though: AutoVersioning's, FileServer's, Geo.Core's, GeoHash's and
TrueCourseCalculator's. The generated file cannot make the mistake. In the External file, `check`
reports every prefixed name as a NOTE, never a failure, and the note shows how to silence it: once
you have confirmed an assembly is named exactly that, end the grant's line with the comment
`// repo-conventions: assembly name`.

```csharp
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Bennewitz.Ninja.FileServer")] // repo-conventions: assembly name
```

A wrong name cannot pass unnoticed where it matters: the consumer that needs the grant fails to
compile with `CS0122` the first time it uses an internal it was meant to reach.

**A project opts out** with `<SolutionFriendGrants>false</SolutionFriendGrants>` in its csproj,
where a reader sees it. It then links neither file and may declare grants of its own, and it still
receives everyone else's: it stays in the generated list. This is also how a repository adopts the
convention before it has converted every project: a project not yet converted opts out and keeps its
grants. No other project declares a grant of its own, in any spelling.

**Two projects with an internal type of the same full name now collide.** Once each sees the other's
internals, a project referencing both, or one referencing the other, fails with `CS0436`, which
warnings as errors makes an error. Polyfills are the usual cause: two multi-targeted projects that
each carry an internal `NotNullWhenAttribute` for `netstandard2.0`, or a source generator that emits a
fixed-name internal type into every project. Keep a polyfill in one project, scope a generated type to
its file (`file class`), or opt one of the projects out. `check` cannot see this; the build does.

**None of this is a security boundary.** A grant matches by assembly name. No family assembly is
strong-named, and on modern .NET public signing satisfies a keyed grant without the private key, so
signing would not make one either. Grants name only assemblies the family ships, and public
consumers get none. A public project that happens to share an unprefixed family name, such as
`CodeQuality`, would receive its grants; the maintainer accepts that risk. Someone who generates a
repository from a template gets the same scheme within their own solution, with an empty External
file, and no family internal is visible to them.

**An internal another repository uses is a promise**: its owner changes it only together with a
release of the consumer. The guard runs at the provider's release, where AssemblyQuality's BNAQ1006
loads the published consumers beside the new build; how a provider finds them is a later plan.

`check` fails when:

| Finding | Fix |
|---|---|
| `AssemblyInfo.InternalsVisibleTo.cs` is missing, or differs from what `grants` would write (line endings aside) | Run `grants` |
| `AssemblyInfo.InternalsVisibleTo.External.cs` is missing | Run `grants`, which writes an empty one |
| A project that has not opted out does not compile both files | Add the link to the root `Directory.Build.targets`, import it from a nearer one that shadows it, or opt the project out |
| A project that has not opted out declares a grant: an `<InternalsVisibleTo>` item, an `<AssemblyAttribute>` for it, or `[assembly: InternalsVisibleTo]` in a file it compiles | Delete it: the generated file already grants every assembly in the repository, and the External file takes the rest |

These run wherever `check` evaluates the projects: offline, at the token and admin depths, and in
the release preflight. `check --repo` cannot, reading through the API. A multi-targeted project is
evaluated once per framework, since its outer evaluation holds none of its own source. The source
scan reads code, not comments or string literals, and finds the attribute anywhere in an
`[assembly: …]` section, across lines or under a `using` alias. It is still a reading of source, not
of the compiled assembly; a repository that uses AssemblyQuality reads the compiled grants too, with
BNAQ1005.

## Log lines

**Every line the family's code logs has one shape: a tag, then key=value pairs.** The form is
ClaudeForge's, and the rule is [plans/00014](../plans/00014-one-log-line-form.md)'s.

```text
[Backup.Tab] index=2 title="Recent files" elapsedMs=14
```

One shape is what makes a log both greppable and readable without a parser per message:
`[Backup.` finds an area, `[Backup.Tab]` one event, and every field after the tag is a pair.

| Rule | Written | Not |
|---|---|---|
| **The tag comes first, `[Area.Kind]`**, both parts PascalCase and one dot. `Area` is the surface or subsystem, `Kind` what happened there. `[Area]` alone is not allowed | `[Diff.Open] files=2` | `[Diff] opened 2 files`, `[diff.open] files=2` |
| **After the tag, key=value pairs only**, separated by single spaces, keys camelCase. No sentence | `[Diff.Open] files=2 elapsedMs=31` | `[Diff.Open] Opened 2 files in 31 ms` |
| **A Warning or an Error says why in `reason=`**, and the exception goes in the call's exception argument, never in the template | `LogWarning(exception, "[Config.Load] reason=unreadable path=\"{Path}\"", path)` | `"[Config.Load] failed: {Error}"` |
| **Free text is quoted by the template**: a name, a path, a heading, a message. Numbers, booleans, identifiers and enums are written bare | `name="{Name}" index={Index} flag={Flag}` | `name={Name}` |
| **An enum is passed as its name**, a `string` | `mode={Mode}`, given `mode.ToString()` | the enum itself, which a Serilog sink quotes: `mode="Fast"` |
| **No hole carries `:l`** | `path="{Path}"` | `path="{Path:l}"`; on an enum the line is lost |

**A line a framework writes passes through as it is.** ASP.NET Core's and the host's lines are
not the family's to reshape. Text the family's code forwards from elsewhere is a value of a line in
the form: `[Avalonia.Log] area={Area} text="{Message}"`.

### Every sink renders `{Message:lj}`

`{Message:lj}` writes a string as it is, so the quotes the template writes are the only ones. Every
other scalar it writes as JSON: `true`, not `True`. A sink, a formatter or a test helper that renders
through `LogEvent.RenderMessage()`, or through a rendered-JSON formatter, quotes strings itself, and
is not used. A quote inside a quoted value is not escaped.

What each stack writes for `name="{Name}" mode={Mode} level={Level} flag={Flag} count={Count}`, given
`"a b"`, `"Fast"`, the enum `Speed.Fast`, `true` and `7`:

| Rendered by | It prints |
|---|---|
| A `{Message:lj}` sink, from Serilog directly or from `ILogger` through Serilog's bridge | `name="a b" mode=Fast level="Fast" flag=true count=7` |
| Serilog.Sinks.Trace at its default template, which is `{Message}` | `name=""a b"" mode="Fast" level=Fast flag=True count=7` |
| Microsoft.Extensions.Logging's own formatter, with no Serilog | `name="a b" mode=Fast level=Fast flag=True count=7` |

The measurement is `Templates.Tests`' `LogLineRenderingTests`, at the Serilog versions AppServices
pins. It is why an enum is passed by name: under `{Message:lj}` the enum itself is quoted.

### One line per thing a user did

**At Information, a log reads as a list of what the user did.** No pointer motion, no scrolling, no
keystroke as typed and no timer tick is logged at Information; a run's internals log at Debug.
Something that happens in bursts logs its outcome once, with a count:

```text
[Search.Run] queryLength=12 count=40 elapsedMs=8
```

That is one line per search, never one per result. No analyzer can tell an action from a tick, so
review holds this rule.

**A web app sets `Microsoft.AspNetCore` to Warning**, so a request writes no line of the framework's
own, and leaves `Microsoft.Hosting.Lifetime` at Information, so the address it listens on is
logged.

### Every run has a start line and an exit line

```text
[App.Start] app="Tally" version=1.0.0 pid=4120
[App.Exit] code=0 elapsedMs=212
```

The shared entry point writes both, through `AppMainOptions.WriteLogLine`, from
`Bennewitz.Ninja.AppServices.EntryPoint` `2026.4.1130`; an app writes neither itself. An app sets
`WriteLogLine` to its logger's method, `Log.Information` where Serilog's static logger is set up in
`Main`, the run's own logger's `Information` in a console app, and
`AvaloniaDiagnostics.EntryPointOptions()` sets it for a desktop app. A
log with a start line and no exit line reads as a death. A run ended by SIGTERM, by a crash or by an
aborted host writes `signal=SIGTERM`, `reason=unhandledException` or `reason=hostAborted` in place of
`code=`, still with `elapsedMs=`.

### Never in a value

A secret, a token or a password; an environment variable's value; a document's or the clipboard's
text; a search query, whose length is logged instead, as `queryLength=`. A value under a sensitive
key goes through `LogRedaction.Redact(key, value)`, in `Bennewitz.Ninja.AppServices.Abstractions`,
which references nothing and writes `***`. A key is sensitive by any of its parts, split on `.`, `:`
and `__`, so a configuration key, `Credentials:User`, and its environment variable,
`Credentials__User`, are as sensitive as `credentials.user`:

```text
[Sync.Connect] host="sync.example.org" apiKey=***
```

A log is attached to issues and read by agents, so what is in it is, in effect, published. No
analyzer holds this rule; review does.

### Every app logs through Serilog

One renderer prints every line, an app's own and a library's alike. Each app plugs Serilog into
Microsoft.Extensions.Logging by Serilog's own bridge, so code written against `ILogger` is rendered
by the same sinks as the app's own lines:

| Template | Its log |
|---|---|
| `bbweb`, `bbapi` | Serilog's console, every level on stderr, through Serilog.Extensions.Hosting. The levels are set in `src/<app>/AppLog.cs`, never in `appsettings.json`, which the bridge's logger factory does not read |
| `bbconsole` | AppServices.Logging's rolling file only, through Serilog.Extensions.Logging, so stdout and stderr stay the tool's own |
| `bbavalonia` | AppServices.Avalonia's rolling file, Trace sink and Avalonia bridge |
| `bbpkg` | None: a library logs through `ILogger` only and leaves the sink to the app |

Every generated app writes one line of its own in the form, and its `LoggingTests` reads that line
where the app's log goes.

### What holds it

**CodeQuality's BNCQ1012, a warning on by default, holds the form**, from CodeQuality `2026.4.1126`,
which every template pins. It reads the constant template of every `ILogger` `Log*` call, `LoggerMessage.Define`,
`[LoggerMessage]` and Serilog call, and reports:
- a template not in the form;
- a hole with `:l`;
- an enum passed to a hole;
- a template built at run time, whose form cannot be read.

A line that passes on one already rendered is suppressed where it is written, with its reason. With
warnings as errors, a repository whose lines are not yet in the form converts them, or suppresses the
rule, at the upgrade that brings it.

BNCQ1012 judges the shape only. One line per action and nothing sensitive in a value are review's.

## A console app runs case after case in one process

A check that starts the program once per case spends its time starting processes: a launch of a
generated console app costs about a quarter of a second, whatever the case does. So a family console
app's tests run its own entry code in the test's process, case after case, and start the process
only for what only a process shows (Templates' plans/00015).

**The entry is a run method.** `Main` does nothing but hand the process's streams to it:

```csharp
public static Task<int> Main(string[] args) =>
    RunAsync(args, Console.In, Console.Out, Console.Error, AppLog.LogsDirectory);
```

The run method takes the command line, the three streams and the log's folder, makes the run's own
log, and passes the streams on to `AppMain.RunConsoleAsync` through `AppMainOptions.Out` and `Error`,
from `Bennewitz.Ninja.AppServices.EntryPoint` `2026.4.1210`. `--version`'s answer and every report a
run makes on its own path go through them. What a process-wide event raises, such as an exception on
another thread or a task exception nobody observed, stays on the process's stderr, so an in-process
case never sees it.

**Nothing a run sets outlives it.** Nothing outside `Main` touches `Console`; nothing uses Serilog's
static `Log`, `Main` included; and a static field is a `const`, `readonly` of an immutable type, or
marked `[SharedAcrossRuns("why")]` with the reason runs may share it.
`Bennewitz.Ninja.SharedAcrossRunsAttribute` is declared once in the app, `internal`, and found by its
full name. An auto-property is marked `[field: SharedAcrossRuns("…")]`.

**A test starts the process only for a claim about the process**: the exit code as the operating
system reports it, a signal, what reaches the real stdout and stderr handles, or the log once the
process has exited. Its class says which in its doc comment. Those tests are a fixed set, one per
exit code (0, 1, 2, and 130 on Linux), `--version`, and the log after exit. Each run an in-process
run can reproduce is run both ways, asserting the same exit code and the same stdout and stderr byte
for byte. A new command or option adds in-process cases only.

### What holds it

| What | Held by |
|---|---|
| No `Console` outside `Main`, no Serilog static `Log`, no static field a second run would inherit | CodeQuality's BNCQ1013, a warning on by default from CodeQuality `2026.4.1208`, in a compilation that calls `AppMain.RunConsoleAsync` and references no test framework |
| The same static fields, read from the compiled assembly, with what the compiler and generators add | The template's `StaticFieldTests` |
| An in-process run gives the process's answers | The template's `ProcessTests` |
| A process test only for a claim about the process, and a fixed set of them | Review: `check` reads files, not syntax, so it cannot see what a test starts. Add a command's cases to `CommandLineTests`, never to `ProcessTests` |

`bbweb` and `bbapi` already test in-process through `WebApplicationFactory`, and `bbavalonia`
headless; this section is the console app's.

## `.github/repository.json`

Only what varies from one repository to the next:

```json
{
  "description": "One sentence: what it is, then \"Ships as\" and the package ids.",
  "homepage": "",
  "topics": ["csharp", "dotnet", "nuget", "avalonia"],
  "requiredChecks": ["build", "pack", "conventions"],
  "content": [],
  "undocumented": {}
}
```

| Key | Meaning |
|---|---|
| `github` | `false` in a repository that is [not on GitHub](#a-repository-that-is-not-on-github), and left out in any other. The description, the topics and the required checks are then not asked for. Any value but `true` or `false` fails, and so does `false` where a remote is on GitHub |
| `description` | The GitHub description. Empty fails `check`, including at release |
| `homepage` | The GitHub homepage URL, usually empty |
| `topics` | Must include the family topics: `csharp` and `dotnet`, and `nuget` when `packages.push` names an id |
| `requiredChecks` | The check names the `main` ruleset requires: a job's `name:`, or its id when it has none. A matrix job reports one check per combination, such as `Build (ubuntu-latest)` |
| `content` | Paths whose Markdown is shipped content rather than this repository's own documentation, so a marker inside them is intended. This repository lists `templates/bbpkg` |
| `undocumented` | Top-level directories exempt from `AGENTS.md`, each mapped to its reason. An empty reason fails |
| `props` | Per-project exemptions from the [build properties](#build-properties): `{ "<project>": { "<rule>": "<reason>" } }`. An empty reason fails |
| `families` | Only in a repository that releases several [package families](#package-families): `{ "<stem>": ["<id>", …] }`. The ids together must be exactly `packages.push`'s |
| `bareTags` | Only with `families`: the stem of the family whose releases the repository's bare `v…` tags were, before it had families. That family's notes then start from the newest of them. A stem that is not a declared family fails |
| `exempt` | Whole rules set aside for this repository: `{ "<rule>": { "reason": "…", "until": "YYYY-MM-DD" } }`, for `release-target` and `quality-pins` ([what a sync cannot bring in](#what-a-sync-cannot-bring-in)). `until` is optional: the first day the rule applies again. While it holds, what the rule would fail is a NOTE carrying the reason. An empty reason, another rule's name or a malformed date fails; an exemption from a rule the repository meets is a NOTE to remove it. This repository is exempt from both, as the templates' source; FileServer from `release-target` until `2027-01-01` |
| `instructions` | Folders whose instructions may come to more than [40 KB](#how-much-a-session-loads): `{ "<folder>": { "kb": 188, "reason": "…" } }`, in whole KB, with `"."` for the root. The change that brings the check in records what it finds; after that only the maintainer records or raises one. A size of 40 or less, or an empty reason, fails; a record more than a tenth too high, or no longer needed, is a NOTE |
| `powershell` | What [the PowerShell check](#powershell-scripts) lets pass: `withoutRequires`, `otherShells` and `skip`, each with its reason. `Test-PowerShell.ps1` reads it, and refuses a malformed one |
| `trimming` | Retired: no longer read, and a NOTE while present. Whether a repository trims follows from its projects ([build properties](#build-properties)) |

## Commands

```bash
dotnet run --file scripts/repo-conventions.cs -- check
dotnet run --file scripts/repo-conventions.cs -- check --admin
dotnet run --file scripts/repo-conventions.cs -- apply --dry-run
dotnet run --file scripts/repo-conventions.cs -- apply
dotnet run --file scripts/repo-conventions.cs -- grants
```

| Command | Run by | What it does |
|---|---|---|
| `check` | CI, on every push and pull request | Documentation, markers, what a session loads, package globs, `release-target.cs`, the quality pin, families, description, topics, homepage, feature toggles, rulesets, required checks, markdown line endings, the reference kit |
| `check --release` | the release workflow | Only what is prescribed: the documents, the markers, the package globs, `release-target.cs`, the quality pin, a non-empty description, the friend grants and, where there are families, the families' rules. A drifted setting does not stop a publish |
| `check --admin` | the maintainer | Everything, including the merge options and security toggles; fails on anything unreadable |
| `check --offline` | `verify-release`, a maintainer without network access to GitHub | Only what the checkout shows: the documents, what a session loads, the package globs, `release-target.cs`, the quality pin, the families, the required checks against the workflows, the build properties, the friend grants, the script copy, the markdown line endings, and the reference kit |
| `grants` | anyone, after adding, removing or renaming a project | Writes `AssemblyInfo.InternalsVisibleTo.cs` from the projects' assembly names, and an empty External file when there is none. Asks nothing of GitHub |
| `apply --dry-run` | the maintainer | Prints every request `apply` would send |
| `apply` | the maintainer | Writes the description, homepage, topics, baseline settings, security toggles and both rulesets |
| `apply --replace-branch-protection` | the maintainer, once | Also deletes classic branch protection, after the `main` ruleset exists |
| `--repo OWNER/NAME` | any of the above | Acts on another repository, reading its files through the API, and lists what each of its folders loads. From this repository, it also reports a `scripts/repo-conventions.cs` that differs from the template's, and a `reference/fetch-reference.cs`, `Test-PowerShell.ps1` or commit hook that differs from this repository's |
| `--root DIR` | `check` and `grants` | Acts on the checkout in `DIR`. From this repository, `check` also compares its copies of the family's files, as `--repo` does: the way to check a repository that is not on GitHub |

`dotnet run --file` rather than `dotnet run`: in a directory with a `.csproj`, `dotnet run <file>`
binds to the project instead.

## Starting a new repository

What generation does is marked ✅; the rest is yours.

1. ✅ `dotnet new <template> -n <Stem> --RepoOwner <owner>`, with `bbpkg`, `bbavalonia`, `bbweb`,
   `bbapi` or `bbconsole`, writes every file in the table above. An app template also takes `--RepoName` when
   the repository is not named after the app, `bbweb` takes `--blazor`, and `bbpkg` takes
   `--analyzer`, with `--rule-prefix`, for a Roslyn analyzer package.
2. Create the GitHub repository and push `main`. CI goes red on the `conventions` job, listing
   every gap. That is expected.
3. In `.github/repository.json`, write the description and add topics beyond the family's.
4. Replace every `<!-- bbpkg: … -->` marker: the root `README.md`, `AGENTS.md` and `PROGRESS.md`,
   and each directory's `AGENTS.md`. Every template uses this one marker. Delete an example that
   does not apply rather than leaving it.
5. Run `apply`, then `check --admin`. Both need the maintainer's `gh` login.
6. Push. The `conventions` job goes green. After adding, removing or renaming a project later, run
   `grants`: the [friend grants](#friend-grants) list must name every assembly.
7. For a package, set up trusted publishing:
   [`docs/publishing.md`](../templates/bbpkg/docs/publishing.md) in the generated repository. An
   app releases to GitHub Releases with no credential to set up; its `docs/releasing.md` says how.
8. If the repository will read an upstream library's source, adopt the
   [reference kit](#reading-upstream-sources): copy `reference/` from this repository and list the
   sources in its `sources.json`. Read a checkout, not single files fetched through `gh api`.

## Bringing an existing repository in

1. Copy `scripts/repo-conventions.cs` from this repository's `templates/bbpkg/scripts/`.
   ⛔ **A project at the repository root compiles it**, because an SDK project's default glob takes
   every `.cs` beneath it, and the build fails with `CS9314` on the script's `#!` line. Add
   `scripts\**` to that project's `DefaultItemExcludes` in the same change, and run the
   repository's own build before pushing: `check` compiles the script alone and cannot see this.
   The same glob takes every other top-level directory whose C# is not that project's source,
   including one that only *generates* C#: a harness that writes consumer solutions beneath the
   repository hands the project their sources and their `obj\` folders, and the build fails with
   `CS0579` on duplicate attributes. Exclude each such directory in the change that adds it.
2. Write `.github/repository.json`, listing in `requiredChecks` only jobs that already exist, and
   a root `.gitattributes` with [markdown checked out as LF](#markdown-is-checked-out-as-lf).
3. Add the `conventions` job to CI and the preflight step to the release workflow, as the template's
   workflows have them. Where `packages.push` names an id, copy `scripts/release-target.cs` from the
   template too and resolve the release through it, as the template's `release.yml` does. Pin
   `Bennewitz.Ninja.AssemblyQuality` and run its rules in the tests, as the template's do.
4. Write the documents. A directory that holds nothing written by hand, such as committed build
   output, goes in `undocumented` with its reason. The root `AGENTS.md` carries the
   [shared lessons](#shared-lessons) rule, as the template's does; `check` cannot see whether it
   is there. Where the documents a session loads come to more than
   [40 KB](#how-much-a-session-loads), record their size in `repository.json`.
5. Adopt the [friend grants](#friend-grants): add the link to the root `Directory.Build.targets`,
   as the template's has, and run `grants`. Delete every grant a project declares of its own; a
   project not yet converted sets `SolutionFriendGrants` to `false` and keeps its grants for now.
   A repository that documented "grants to tests only" rewrites that rule in the same change.
6. Run `apply`, then `check --admin`.
7. Once the `conventions` job is green, add it to `requiredChecks` and run `apply` again. Required
   while red, it would block every pull request in the meantime.
8. A repository that reads upstream sources with a script of its own replaces it with the
   [reference kit](#reading-upstream-sources), and deletes the old script in the same change:
   `check` fails a `fetch-reference.*` outside `reference/`.

## When the convention changes

Change `templates/bbpkg/scripts/repo-conventions.cs` and this document together, then copy the
script over `scripts/repo-conventions.cs` here. Run from this repository,
`check --repo <owner>/<name>` then reports every repository whose copy is now behind, until each
has been updated. The reference kit's script changes in this repository's `reference/`,
`Test-PowerShell.ps1` in its `scripts/` and the commit hook in its `hooks/`, and
`check --repo` reports every copy of them that is behind in the same way. For a repository that is not on
GitHub, `check --root <folder>` does.
