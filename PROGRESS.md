# Progress

Work state for `Bennewitz.Ninja.Templates`. Plan: [plans/00001-package-template.md](plans/00001-package-template.md),
approved 2026-09-20 and frozen — drift from it is recorded here, never edited into it. The same
holds for [plans/00003](plans/00003-repository-conventions.md), in progress: see its own section.

## Resume

*Replaced, never appended, at each handoff. Rewritten 2026-11-19 after `2026.4.1119` was released; updated 2027-01-01, after `2027.1.101` was released.*

**[`plans/00017`](plans/00017-lessons-are-read-by-entry.md), lessons are read by entry, not whole**, was
approved 2026-12-24 (its section below). Done here: step 1, the rule and the size check, and step 5 in the
templates, both released in `2026.4.1227`. The family's sessions have been asked for their parts, and the six
that step 5 concerns were sent its words on 2026-12-25, with how to record a size where one needs it. Step 3 is
in bb-skills since 2026-12-28, and complete on the first machine since 2026-12-30, the global section included.
Step 6 is done: QuailTail's part on 2026-12-30, and DiffView's merged on 2026-12-31.
**This session holds the rest of the plan** since 2026-12-31, the maintainer's word. That day, also on their
word, the three steps that waited behind other work each got a session of its own: the `lessons` skill in
bb-skills (step 2), the division of the gotchas in Inspections (step 4), and the test of the first harness traps
in GraphVizDotNet (step 7).
Step 2 is done since: the skill is merged and installed on the first machine, and decisions 6 and 7 are in the
conventions.
Step 4 is done since 2027-01-01: the gotchas are a table and 31 files.
**Next here:** what step 7 reports. Step 9's first count is due from 2027-02-01.

**[`plans/00018`](plans/00018-family-rules-beyond-dotnet-on-github.md), family rules for a repository without GitHub or .NET**, was approved
2027-01-01 (its section below). Steps 1 to 4 are done, released in `2027.1.101`. **Next:** bb-skills and the PowerShell
repository adopt, each in its own session.

**[`plans/00019`](plans/00019-one-set-of-exit-codes-for-apps.md), one set of exit codes for the family's .NET apps**, was approved 2027-01-01
(its section below). Steps 1 and 2 are AppKit's and Inspections', each with a plan of its own.

**Next, in order** (the maintainer's decisions, below among the locked decisions and in each
section):
1. **[`plans/00016`](plans/00016-everything-on-net-11.md), everything on .NET 11**, approved
   2026-12-16 (its section below). This repository and the templates are on .NET 11, released in
   `2026.4.1217`; `2026.4.1216` is the last release on .NET 10.
   - **DiffView has moved**, 2026-12-25, the first of step 4.
   - **Step 3, telling each family session, is under way**: AppKit, Inspections, ClaudeForge and
     DiffView have answered. ClaudeForge moves after AgentForge has its own repository, and AppKit
     and JsonC wait for both of those. AutoVersioning moved on 2026-12-30. bleedink.com is
     ready and waits to know its server's processor. chisel and ObexNet moved on 2027-01-01
     (step 4 in its section).
     Every other repository moves in its own session. `check --repo` from here fails each on `drift`
     until it takes the new `repo-conventions.cs`, which it can do while still on .NET 10.
   - **`CentralPackageTransitivePinningEnabled` is off in `bbpkg`** (2026-12-24, its section below),
     released in `2026.4.1227`. AppKit, Inspections, JsonC and DiffView have turned it off too,
     read from their `main` on 2026-12-30.
   - **CodeQuality and XamlQuality are at `2027.1.101`** (2027-01-01, their section below), not released yet.
   - **AppServices is at `2026.4.1231`** in every app template (2027-01-01, its section below), released in `2027.1.101`.
   - **`2027.1.101` is out** (its section below), the latest release.
2. ✅ **[`plans/00015`](plans/00015-console-runs-in-one-process.md), a console app runs case after
   case in one process, is complete** (2026-12-10, its section below), released in `2026.4.1210`
   on AppServices `2026.4.1210` (AppKit's plans/00011) and CodeQuality `2026.4.1208` (Inspections'
   plans/00017, BNCQ1013), which every template pinned; CodeQuality has since moved to
   `2027.1.101`. `bbconsole`'s `Main` hands the process's streams to `Program.RunAsync`,
   its command-line cases run in-process, and a fixed set of process tests proves the in-process run
   gives the process's answers. Each family console app takes the shape at its next sync.
3. **`2026.4.1119` is out** (2026-11-19, its section below), and with it
   **[`plans/00013`](plans/00013-reference-sources.md), one way to read upstream sources, is
   complete** (its section below). It carries the kit's `reference/src` layout and long-path refusal,
   `check`'s ignore and stray rules, `check --repo`'s drift on the kit's script, the documents, the
   release's macOS gate, and `bbavalonia`'s headless tests in a project of their own. Open:
   - **AppKit has adopted it**: JanusMael/Bennewitz.Ninja.AppKit#51, merged 2026-11-23 at `a0f43fe`,
     its `reference/` and `repo-conventions.cs` the same blobs as `v2026.4.1119`'s. `check --repo
     JanusMael/Bennewitz.Ninja.AppKit` from here conforms, run 2026-11-23.
   - **Inspections has adopted it**, syncing to `2026.4.1126` in
     JanusMael/Bennewitz.Ninja.Inspections#161 (`13d6460`). That brought the reference kit,
     `repo-conventions.cs`, and CodeQuality `2026.4.1126`. `check --repo
     JanusMael/Bennewitz.Ninja.Inspections` from here conforms, run 2026-11-30.
   - **DiffView has adopted it**: `check --repo JanusMael/Bennewitz.Ninja.DiffView` from here, run
     2026-12-25, has no finding on `reference` or `release` any more (what is left is in the .NET 11
     section, step 4).
   - **XamlQuality** has the headless finding in `docs/avalonia-gotchas.md` (Inspections #148), and
     this repository's follow-up in its #150. **Inspections' plan 00015 made it three CodeQuality
     warnings, released in `2026.4.1202`, which every template now pins** (the CodeQuality section
     below): BNCQ3004 for a headless test assembly's isolation, BNCQ3005 for `Application.Current`
     deciding the UI thread, and BNCQ3006 for a converter reading the theme variant. A plant proved
     BNCQ3004 runs in `bbavalonia`.
   - **Inspections' plan 00013 was released in CodeQuality `2026.4.1203`**, which every template now
     pins (the CodeQuality section below): BNCQ1011, a key passed to a `[ResourceKey]` parameter is a
     named constant, and BNCQ3003, an Avalonia resource lookup takes its key from such a parameter.
     As the maintainer decided on 2026-12-03, `bbavalonia` now carries the attribute, the `Palette`
     key class and its helper, used by a converter on the greeting, and `PaletteTests`; plants proved
     both rules run in it. AssemblyQuality `2026.4.1126`'s BNAQ1011 fails a key nothing passes.
     Both are released in `2026.4.1204`.
4. ✅ **[`plans/00014`](plans/00014-one-log-line-form.md), one form for a log line, is complete**
   (2026-12-01, its section below). The maintainer asked on 2026-11-19 for ClaudeForge's
   `[Area.Kind] key=value` form everywhere, and approved the plan on 2026-11-23 through `choices`.
   `2026.4.1126` carried `bbweb`, `bbapi` and `bbconsole` on Serilog and *Log lines*. `2026.4.1201`
   carries BNCQ1012, through CodeQuality `2026.4.1126`, and every run's start and exit lines, through
   AppServices `2026.4.1130`. DiffView's plan 00037, approved 2026-11-21, takes the rule in its own
   session.
5. **From the maintainer's decisions of 2026-11-13** (the locked decisions):
   - **AppKit** pins XamlQuality `2026.4.1111` and adopts BNXQ1011, in its own session.
   - **DiffView** has adopted `release-target.cs` and pins the quality packages, seen from here on
     2026-12-25.
   - **Not ours to sync**: ClaudeForge, on AppServices `2026.4.1001` and ScopedEditors `2026.3.924`,
     is left to its owner. TrueCourseCalculator, Geo.Core and GeoHash have no remote and push
     `artifacts/*.nupkg`, which the no-glob rule fails once they adopt the script.
6. **[`plans/00009`](plans/00009-package-consolidation.md) is complete** (2026-11-09, its section
   below).
   - **AppServices and ScopedEditors were released from AppKit** at `2026.4.1110` on 2026-11-10, on
     the maintainer's word, with all eight ids verified from nuget.org.
   - **DiffView**, kept in its own repository, needs a policy of its own for its first nuget.org
     release.
   - **nuget.org shows images only from its list of trusted hosts**, and none from a relative path.
     `plans/00012` checks links, not images, and no family README carries an image today. A plan
     follows only when one first does (the maintainer, 2026-10-30).
7. **xunit.v3 4.x** ([docs/xunit-v3-4.md](docs/xunit-v3-4.md)): part 1 released in `2026.4.1031`;
   part 2 done in the syncs, AppKit, FileServer and JsonC on `4.0.3` since 2026-11-09, AutoVersioning
   testing with MSTest. Part 3 is not taken: Inspections and DiffView stay on `3.2.2` until Avalonia
   supports 4.x.
8. ✅ **FileServer is on the family's version scheme** since 2026-12-31, the evening its exemption ended:
   JanusMael/Bennewitz.Ninja.FileServer#21 (`d74bcc9`), on the maintainer's word. It has
   `release-target.cs`, the current `repo-conventions.cs` with the limit of 40 KB, and decision 13's
   sentence. Its next release is the first as `v2027.1.MMDD`. Until then it had kept `vYYYY.M.D` tags:
   - It is recorded in FileServer's PROGRESS.md and AGENTS.md by JanusMael/Bennewitz.Ninja.FileServer#17
     (`50967b2`): every `2026.Q.MMDD` sorts below its published `2026.9.23`.
   - Its exemption from `release-target` lapsed on `2027-01-01`.
   - The session suggested that `release-target.cs` refuse a version below the latest published
     one. The maintainer took it on 2026-11-11, and `2026.4.1113` shipped it.

**`bbavalonia` is on Avalonia `12.2.2`** and Semi.Avalonia `12.2.0` since 2026-12-28 (its section below),
released in `2026.4.1230`.

**Waiting on others:**
- bleedink.com: its `/version` reads `AssemblyInformationalVersion`, so it answers "Built with ♥";
  passed to its session on 2026-10-09.

**Peer sessions on this machine** (addresses change when a session restarts; `ListAgents` gives the
current names): AppKit, which owns the AppServices and ScopedEditors families, the repository
`Bennewitz.Ninja.AppServices` renamed to `Bennewitz.Ninja.AppKit`; Inspections, which owns XamlQuality,
AssemblyQuality and CodeQuality; FileServer; AutoVersioning; JsonC; DiffView.

**Environment:** Docker Desktop is running (engine 29.8.0). A native Windows publish takes the newest
Visual Studio or Build Tools with the C++ tools, now Build Tools 2026. An agent shell sets
`NoDefaultCurrentDirectoryInExePath=1`, so there `vswhere.exe` must be on `PATH`
(`%ProgramFiles(x86)%\Microsoft Visual Studio\Installer`); a normal terminal does not need it, and
`verify-release` adds it for its own publish. A deep scratch path overflows Windows' path limit for
TrueCourseCalculator's long project names: clone it under a short `%TEMP%` path with
`core.longpaths=true`.

**Locked decisions** (the maintainer's; do not reopen):
- Every family repository meets `docs/repository-conventions.md`: the settings baseline lives in the
  script; `main` is gated by pull requests with 0 approvals and an admin bypass in mode `always`;
  AI-facing content is in `AGENTS.md` with tool pointers; a `README.md` at the root only; Dependabot
  security updates on; one script copy per repository, drift-checked from here.
- A lesson goes to the narrowest list that covers it, through this repository's session (`plans/00017`,
  decision 13). The Avalonia and drivable-UI lists are XamlQuality's.
- DiffView sends everything it learns to this repository's session, which passes each lesson on to its
  list's owner (2026-12-24). The other repositories follow with `plans/00017`.
- Enforce the standard `Directory.Build.props`; trimming is a goal that may roll out slowly.
- A library or tool packs a README under any name.
- The `nuget` topic is required only where `packages.push` names an id.
- Work only from a git worktree under this session's scratch directory, never in the shared checkout
  `C:\c\cl\Bennewitz.Ninja.Templates`, which other sessions use. Push with
  `git -c credential.helper= -c "credential.helper=!gh auth git-credential" push …`.
- A change in a family repository updates that repository's `PROGRESS.md` in the same commit, in
  that file's own format.
- Green pull requests in this repository may be admin-merged (the maintainer, 2026-09-25 and since);
  auto-merge is off by the family baseline. The repository allows rebase and squash merges, not merge
  commits; its pull requests are rebase-merged.
- One release per calendar day, `YYYY.Q.MMDD`, three parts, family-wide (2026-09-25). No same-day
  patch: a fourth part already means AutoVersioning's `HHmm`, and a prerelease suffix sorts below
  the release it would fix.
- A release happens only on the maintainer's explicit word for that release.
- Trimming is a family policy (2026-09-28, decided with XamlQuality): a repository that trims sets
  `IsTrimmable` and `EnableTrimAnalyzer` on its libraries, and every family library it depends on,
  transitively, must be trimmable too; with neither property set, nothing is enforced. The
  conventions checker enforces both sides.
- Friend grants (`plans/00006`): solution-wide, generated, linked; opt out per project; adoption on
  next sync with the opt-out as the escape hatch, no repository-wide switch; a prefixed External name
  is a NOTE silenced by `// repo-conventions: assembly name` (2026-10-01).
- Entry points (`plans/00007`): exit codes 0/1/2/130 with 2 for `bbconsole` only; `bbconsole` trimmed
  single-file; the behaviour lives in an AppServices helper.
- The repository is not a GitHub template (`isTemplate: false`, 2026-09-28); templates ship only
  through `dotnet new`.
- Decided 2026-10-09, through `choices`:
  - The trimming enforcement: draft `plans/00008` for side 1 now, and tell XamlQuality its side 2 is
    unblocked.
  - A release never pushes a `*.nupkg` glob: a conventions FAIL, in the next release.
  - AssemblyQuality in every template, in the next release. (Asked for `bbpkg`, `bbweb` and `bbapi`;
    `bbconsole`, which postdates the question, is included on the same reasoning.)
  - xunit.v3 4.x: investigate and report first; the scope is decided after.
  - An analyzer template: `plans/00010` (first named `00009`, which the package consolidation
    took on 2026-10-22), after the trimming enforcement.
  - The next release waits for the no-glob rule, AssemblyQuality in every template, and the trimming
    enforcement's side 1.
  - The family is told about the friend grants after that release, in one note per repository.
  - bleedink.com's `/version` defect goes to its session by message.
  - The previous session's leftover worktrees are removed once each is checked clean and merged.
- Decided 2026-11-03, through `choices`:
  - Markdown is checked out as LF in every repository, a conventions FAIL (DiffView's request), next.
  - Then the family adopts `Microsoft.VisualStudio.Threading.Analyzers` with only `VSTHRD101` and
    `VSTHRD110` on.
- Decided 2026-11-10, through `choices`: `Bennewitz.Ninja.CodeQuality` in every template, every rule
  at its default, in the next release; the family adopts it at its next sync, measured, a finding
  that cannot throw suppressed where it stands, with the reason.
- Decided 2026-11-11, through `choices`: AutoVersioning caught up with the template now, and its
  `NUGET_USER` moved to a variable; `check` gains two rules in the next release, `release-target.cs`
  where `packages.push` exists (FileServer exempt until 2027) and the AssemblyQuality pin everywhere.
  This repository is exempt from both, with its reasons, the maintainer's choice the same day.
- Decided 2026-11-11 after the family synced, through `choices`, for the next release:
  - It waits for CodeQuality's next release, and raises the templates' pin to it.
  - It requires the CodeQuality pin in `check`, and moves the AppServices pins to `2026.4.1110`.
  - It adds `release-target.cs` refusing a version below the latest nuget.org lists, taken over
    declining it: a guard against a hand-typed wrong tag, at the cost of one query to nuget.org per
    release.
- Decided 2026-11-12, through `choices`: the next release pins AppServices `2026.4.1112`, released
  that day, rather than `2026.4.1110`. `bbavalonia` turns 1112's UI-thread handler off for `--smoke`.
  Taken over keeping `2026.4.1110` (a second family sync later) and over taking 1112 without the line
  (a smoke run that no longer fails on a broken build).
- Decided 2026-11-12, through `choices`: the next release also pins XamlQuality `2026.4.1111` in
  `bbavalonia` and adopts its BNXQ1011, tooltips on every input control. Taken over the pin alone and
  over leaving `2026.4.1109`.
- Decided 2026-11-13, through `choices`: the next release pins AppServices `2026.4.1113`, released
  that day, rather than `2026.4.1112`; `bbavalonia` sets `ShowUnobservedTaskExceptions = !App.Smoke`
  beside its 1112 line. Taken over keeping `2026.4.1112` (a second family sync later) and over the pin
  without the line.
- Decided 2026-11-13 after the release and the sync, through `choices`:
  - CodeQuality `2026.4.1113` is taken now: the templates' pin raised and measured, a Templates
    release on 2026-11-14 for it, then a second family sync. Taken over waiting for the next release
    and over staying on `2026.4.1111`. Its one change: BNCQ1009 and BNCQ3001 follow a delegate held in
    a local to its body, so it can report what `2026.4.1111` did not.
  - A smoke run that should fail on a task exception nobody observed is asked of AppServices: a
    smoke-mode option in `AvaloniaDiagnostics` that forces a collection and turns such an exception
    into an exit code, so every Avalonia app has it; `bbavalonia` takes it once released. Taken over
    leaving it (the exception reaches the log and stderr only) and over the template forcing the
    collection itself.
  - AppKit pins XamlQuality `2026.4.1111` and adopts BNXQ1011 over its own markup, measured by
    AppKit's session, in the next AppServices release. Taken over the pin alone and over `2026.4.1109`.
- Decided 2026-11-16, through `choices`: the five family repositories take CodeQuality `2026.4.1113`
  now, from `2026.4.1114`, one pull request each, measured, a finding fixed or suppressed with its
  reason. Taken over folding it into the next sync (the widened rules unmeasured in the family until
  then) and over measuring without pull requests.
- Decided 2026-11-16, through `choices`, for `plans/00013`: the `reference/` kit is held at this
  repository's root only and shipped in no template, with a pointer to it in every template's root
  `AGENTS.md`, the conventions document and this repository's `README.md`, so a repository starting
  out finds it; a repository that tracks `reference/fetch-reference.cs` without git ignoring
  `/reference/*/` FAILs `check`. The plan, with its decision 7, approved the same day.
- Decided 2026-11-17, by the maintainer, for `plans/00013`, superseding decision 3's form of the
  ignore: one rule for every repository, fixed in the script itself. Every checkout is a folder under
  `reference/src/`, and `.gitignore` ignores it whole with the one line `/reference/src`, which also
  covers a checkout linked in as a symlink and needs no `!` line for the kit's files. The kit stays in
  `reference/`, where the shields must be for MSBuild's walk up from a checkout. The script refuses
  any other `dir`, and refuses to run unless git ignores `reference/src`.
- Decided 2026-11-19, by the maintainer, for `plans/00013` step 6: nobody in the family can run the
  macOS test, so the run decision 5 asks for is CI's, a `reference-macos` job on `macos-latest`
  running `FetchReferenceTests` on every change. It is not a required check.
- Decided 2026-11-19, by the maintainer, through `choices`: `bbavalonia`'s headless tests move to a
  test project of their own, isolated per assembly with a warm-up fixture and the guard tests, as
  ClaudeForge proved on Windows, Ubuntu and macOS; its ordinary tests stay where they are. Taken over
  staying per test, and over leaving it open.
- Decided 2026-11-19, by the maintainer, through `choices`: the next Templates release waits for the
  `bbavalonia` split and carries it with the reference kit, rather than shipping the kit today and the
  split later. Until then AppKit, DiffView and Inspections cannot sync to `reference/src`, and their
  `check --repo` stays red. The tag itself still waits on the maintainer's word.
- Decided 2026-11-19, by the maintainer, through `choices`: CI's `reference-macos` stays optional, so
  a macOS runner outage never blocks `main`. Then, asked whether an outage could be sniffed so the
  job blocks only a real failure: this repository's release runs the reference kit's tests on macOS
  as a job `publish` needs, so any failure, an outage included, stops the release and none blocks a
  merge. Sniffing was dropped: GitHub's status reports Actions as one component with no macOS part,
  an outage usually leaves the job queued with no step to run, and a wrong guess passes a real
  failure.
- Decided 2026-11-17, by the maintainer, through `choices`: on Windows, `fetch-reference.cs` refuses
  with exit 2 unless `LongPathsEnabled` is 1, printing the administrator's command; it never changes
  the setting.
- Decided 2026-11-16, through `choices`: jmui gets the headless UIThread finding from XamlQuality's
  `docs/avalonia-gotchas.md` once it lands, not by a message now; it has no GitHub repository and its
  only session is offline.
- Decided 2026-12-16, through `choices`, for `plans/00016`: `netstandard2.0` beside `net11.0` is not a
  second version; .NET 11's `x86-64-v2` requirement is accepted, with each server's processor checked
  before its app moves; the plan approved; and the templates released once more on .NET 10 first,
  taken over sending CodeQuality `2026.4.1212` out with the first .NET 11 release.
- Decided 2026-12-30, by the maintainer, through `choices`:
  - `bbavalonia`'s guide for app code gains a rule on reading text files other programs wrote, which
    follows the file's mark, then tries strict UTF-8, then guesses, and shows a guess and lets the
    user change it. Taken over leaving it to Inspections' list, and over every app template.
  - The same guide gains a rule on titles: a window that shows a document names the document first.
  - This repository and every template move to CodeQuality `2026.4.1230`.
  - One templates release, once those are merged, `main` is green and `verify-release` passes, with
    no further word needed. It also carries Avalonia `12.2.2`.
  - bleedink.com, AutoVersioning, chisel and ObexNet are told about .NET 11 now, taken over
    bleedink.com alone.

## Status

| Step | State | Notes |
|---|---|---|
| 1 · Repo + approved plan | **done** | `ca2552f`, the plan alone |
| 2 · Packaging project + skeleton | **done** | Packs clean; layout verified inside the `.nupkg` |
| 3 · `template.json` | **done** | Install-from-nupkg → generate → names verified |
| 4 · Packaging tests | **done** | Both halves. Shipped: `PackagingTests` + `scripts/assert-packages.cs`. Root: `tests/Templates.Tests`, 13 tests, asserting **both** release workflows by path. Mutation-tested |
| 5 · Both CI and release workflows | **done** | Both halves. The root pair was missing until step 8 and this row wrongly read done — see the drift note |
| 6 · `package-release` skill, in `bb-skills` | **done** | Approved as `*.proposed`, then installed alone — see below |
| 7 · `verify-release` | **done** | `scripts/verify-release.cs`; pack → packed-content → install-from-nupkg → generate → tree → build/test/pack. Feed poll and published install are step 8's, per the plan |
| 8 · First release | **done** | `2026.3.921` published 2026-09-21 and verified from the feed: installed from nuget.org, generated, tree asserted, generated repo builds/tests/packs. `isTemplate` flipped |

Generating a repo from the template currently yields: **build clean with `-warnaserror`, 11 tests
passing, pack succeeding, and `assert-packages` green** — on the first run, with no edits.

## Drift from the approved plan

**Renamed to `Bennewitz.Ninja.Templates`** — repo, package id and directory. The plan's Decisions
table names `Bennewitz.Ninja.PackageTemplate`, decided before the ecosystem convention was checked.

Every `PackageType=Template` package with meaningful download share is **plural**:
`Microsoft.Android.Templates`, `Microsoft.iOS.Templates`, `Microsoft.MacCatalyst.Templates`,
`Aspire.ProjectTemplates`, `Uno.ProjectTemplates.Dotnet`, `HotChocolate.Templates.Server`. Singular
survives only in `Furion.Template.*`, where it is a prefix across a dozen per-flavour packages.

The structural reason matters more than the convention: a template package **bundles one or more
templates**, so the id names a container. `bbpkg` is the first; a second ships inside the same
package instead of claiming a new id, which a singular name fights.

Done while nothing was published and no remote existed, which is the only cheap moment for it. The
repo name still follows the package stem, so that decision is unchanged.

**Steps 4 and 5 were done together.** The plan orders the packaging tests before the workflows, but
the tests assert against those workflows, so step 4 alone could only have been written blind. No
scope changed; only the order.

**The release workflow is driven by `packages.push` rather than repeating the ids.** The plan's
step 4 verification expects each id named literally in the workflow. A template cannot know how many
ids a repository will have — and more importantly, a workflow that repeats the list has two homes
for it, and the second silently rots when a package is added. That is the failure this whole
mechanism exists to prevent, reintroduced by the guard meant to stop it. So the workflow reads the
file, the test asserts it reads the file and globs nothing, and `assert-packages` closes the loop
against the packed output.

**Package path has no `templates/` segment.** The plan's step 2 verification names
`content/templates/bbpkg/.template.config/template.json`. The explicit
`PackagePath="content\%(RecursiveDir)…"` produces `content/bbpkg/.template.config/template.json`,
because `%(RecursiveDir)` is relative to the wildcard root and so excludes `templates/` itself.

The shorter path is correct and is what the engine expects; the plan's line described the behaviour
of `ContentTargetFolders`, which that step replaced. No action — recorded so the next reader is not
surprised by the mismatch.

## Verified, not assumed

Each of these was run, not reasoned about. They are the findings that four rounds of plan review did
not surface.

- **`dotnet pack` fails without the NU5128 suppression.** `Directory.Build.props` sets
  `TreatWarningsAsErrors`, and a template package ships no `lib/` by design. Reproduced twice
  independently before the suppression existed.
- **`IncludeContentInPack=false` is not an alternative fix** — it drops the packed README and pack
  dies with NU5017 instead.
- **Content outside the packaging project's cone flattens**, dropping `.template.config/`, and the
  resulting package still installs, still lists, and still "generates" — emitting the extracted
  nupkg. Any check written against an exit code passes on it. This is why step 3 installs from the
  packed `.nupkg` and asserts the generated tree.
- **One `sourceName` cannot produce both names.** Verified end to end:
  `dotnet new bbpkg -n Widget` yields `AssemblyName` `Widget` and `PackageId`
  `Bennewitz.Ninja.Widget`, the latter from a `join` generator over `name`.
- **NuGet excludes dotfiles from a package by default** (NU5119), so a template ships generated
  repos with no `.gitignore` and no `.gitattributes`. `NoDefaultExcludes` fixes it. ⚠ This is a
  *warning*: the family's `TreatWarningsAsErrors` is the only reason it surfaced here rather than in
  somebody's generated repo.
- **`PackagePath` must be the bare root `content/`.** Both more explicit forms are wrong, and both
  were tried: `content/%(RecursiveDir)%(Filename)%(Extension)` is correct for every file *with* an
  extension and packs `LICENSE` to `content/bbpkg/LICENSE/bbpkg/LICENSE`, because NuGet reads a
  final segment with no extension as a folder. `content/%(RecursiveDir)` is a folder too, so NuGet
  appends the recursive path a second time.
- **⛔ The trailing separator must be a FORWARD slash, and this one shipped broken.** NuGet decides
  "folder or file?" by whether `PackagePath` ends in a directory separator, and a backslash is
  only a separator on Windows. `content\` was correct on Windows and **flattened on Linux**,
  dropping `.template.config/` — precisely the failure the bare-root form exists to prevent,
  reintroduced by the separator rather than the path. Every earlier observation in this section
  was a Windows pack, which is why nothing caught it; the release runs on `ubuntu-latest`, so the
  first real release would have published a template that installs, lists and "generates" while
  emitting the extracted nupkg.
  ⭐ Found by `verify-release` on this repository's **first CI run**, in the 26 seconds after the
  branch merged. That is the whole argument for running the gate on the platform that publishes
  rather than trusting a green local check — and the bug predates all of step 7, having been in
  the packaging project since step 2.
- **Both guards fail when they should.** Removing the id from `packages.push` fails
  `Every_packable_project_is_classified` *and* makes `assert-packages` exit `1` — checked without a
  pipe, since `$?` after one reports the last command's status rather than the script's.
- **Duplicate template installs break generation.** Installing the same identity from a folder and
  from a `.nupkg` leaves two registrations and `dotnet new` fails with "Sequence contains more than
  one matching element". Uninstall until `dotnet new list` is clean, and clear
  `~/.templateengine/packages/`, before reinstalling.
- **`dotnet run <file.cs>` binds to the PROJECT when the working directory has one.** From this
  repository root it tries to run `Bennewitz.Ninja.Templates.csproj` and fails with *"The current
  OutputType is 'Library'"*. `verify-release` therefore needs `dotnet run --file`, while
  `assert-packages` does not: a generated repository keeps its projects under `src/` and `tests/`,
  so nothing at its root captures the bare form. Both invocations are correct where they appear,
  which is why they differ.
- **This repository's own `Directory.Build.props` still carried XamlQuality's identity** — both
  `PackageProjectUrl` and `RepositoryUrl` pointed at `Bennewitz.Ninja.XamlQuality`, and
  `AssemblyProduct` read `XamlQuality`. The shipped props under `templates/bbpkg/` were always
  correct, tokenised as `REPO_OWNER`/`PKG_ID`; this was the template repo's own copy-paste
  leftover. Found by `verify-release` on its first run, before step 8 could make it permanent.
  Fixed, and the check compares the packed nuspec against `git remote get-url origin` rather than
  a constant, so a rename cannot rot it.
- **The same leftover was in `Directory.Packages.props`, and grep did not find it.** A
  `System.CommandLine` `PackageVersion` nothing here references, under a comment about "the rules
  LIBRARY", beside an xunit comment explaining the ThemeAudit port. Both describe XamlQuality
  without ever writing the word, so a search for `XamlQuality` — which is what confirmed the
  `Directory.Build.props` fix had no twins — came back clean. It was found by reading the file.
  ⚠ **The lesson is about the search, not the file:** copy-paste residue is identifiable by what
  it *describes*, and a string search only finds residue that names its origin. Removed; the two
  genuinely-used entries and the TrxReport version-pin rationale stayed. Verified by deleting
  every `bin/` and `obj/` outside `templates/` and restoring from scratch, because an existing
  `obj/` caches the dependency graph and would have hidden a pin that was doing work.
- **`grep -qv '^[[:space:]]*#'` is not "has a real id" — a blank line is not a comment either.**
  The preflight's `packages.local` guard used the negated form, so a single blank line made it
  print the `⛔ That pattern must NOT match anything in packages.local:` header with nothing
  beneath it — while `packages.local`'s own header promises blank lines are ignored. Code
  contradicting its file's documented contract. Replaced in **both** workflows with the positive
  form `grep -qE '^[[:space:]]*[^#[:space:]]'`, checked against six shapes: comments only,
  comments plus a blank line, blanks only, a bare id, an indented id, and an empty file. Only the
  two blank-line cases changed behaviour. Cosmetic — it never affected what was pushed — but it
  shipped inside the template, so every generated repository would have inherited it.
- **`dotnet test --nologo` is rejected under Microsoft.Testing.Platform.** `global.json` selects
  MTP, which forwards unrecognised switches to the test app; xunit's runner answers
  *"Unknown option '--nologo'"* and the run ends **"Zero tests ran"**. It does exit non-zero
  (5), so CI fails rather than passing vacuously — but the message names the option, not the
  platform, so it reads like a typo rather than a runner difference. Neither workflow passes it.
- **The root packaging tests fail when they should**, checked rather than assumed, one mutation at
  a time with everything else restored in between:
  - id removed from `packages.push` → `Every_packable_project_is_classified` fails, naming
    `Bennewitz.Ninja.Templates`; 12 others still pass.
  - a `*.nupkg` glob put into the **shipped** `gh release create` →
    `The_release_workflow_globs_nothing_and_publishes_what_is_declared` fails for the shipped
    path. That is the mutation that matters: the shipped workflow never runs in this repository,
    so this test is the only thing standing between a glob and somebody's first generated release.
- **⛔ `NUGET_USER` was a secret, and the masking is what made the first release cost six runs.**
  The value was not a nuget.org username. Every preflight therefore returned nuget.org's
  deliberately vague 401 — `No matching trust policy owned by user '***' was found` — with the
  one diagnostic fact redacted by GitHub's secret masking. Six runs went into the policy fields
  instead: Environment, scopes, creator-versus-owner, delete-and-recreate. **The policy was
  correct from the first attempt.** Setting the value to the profile name `JanusMael` turned it
  green immediately.
  ⭐ It is now a repo **variable**, in both workflows and in the shipped runbook, so the error
  names the value. A profile name is public; the secret bought no protection and cost the
  diagnosis. The runbook's "Working the 401" list now *starts* with "read the value out loud".
  ⚠ The trap worth naming: the push step takes `--api-key`, so "this variable is the API key" is
  the natural reading. It is not — the key is an **output** of `NuGet/login`, minted per run. The
  action's documented input is *"Your NuGet account username."*

## The skill, as built (step 6)

It lives at `C:\c\cl\bb-skills\package-release\SKILL.md` and is installed to `~/.claude/skills/`.

⚠ **Its gate is not `packages.push`.** That was the first design, and testing it against the real
repositories showed it would decline in `Bennewitz.Ninja.XamlQuality` — the repository that taught it
every rule it states — because none of the five package repos has that file yet. It greps for
`NuGet/login` instead, engages in all five, and declines in a repository that does not publish to
nuget.org at all. That matters because it is installed globally and fires everywhere: FileServer,
AutoVersioning and chisel all glob their pushes by deliberate design.

⚠ **`Install-Skills.ps1` was NOT run.** It replaces every skill, and four of the eight differ from
their installed copies in both directions. `package-release` was installed on its own by copying its
folder. Resolving that drift is deferred.

## `scripts/mstest-to-xunit.cs` — outside the plans

Added 2026-09-23 at the maintainer's request. It lives here because this repository defines the
family's test shape (`bbpkg` ships `xunit.v3` on MTP), and it is not specific to any one suite.
OpenForge2k's `plans/00006` (draft) runs it at a pinned commit of this repository.

- **Rewrites the syntax tree** (Roslyn `5.9.0`, pinned in `Directory.Packages.props`, because a
  file-based app under central package management may not carry a `#:package` version — NU1008).
- **Never guesses.** Anything outside its rules is left as written and listed with its line; exit
  code 2 says so. The MSTest leftover then fails the build, which is the second list.
- **`--emit-helpers`** writes `MessageAssert` — derived from `Bennewitz.Ninja.ScopedEditors`' hand
  port, extended — and the `DoNotParallelize` collection definition.
- ✅ **Proven on a real suite before it was committed:** OpenForge2k's `JsonC.Tests` converted with
  nothing unmapped, built with 0 warnings, and ran 73 of 73, the same identities by fully-qualified
  name (the theory rows by count — their display names differ by design).
- ⭐ **The pilot's build found rules the table lacked**, all now in it: `MemberData` must be public
  (xUnit1016); `Equal(0|1, xs.Count)` must be `Empty`/`Single` (xUnit2013), and a filtered count the
  predicate overloads (xUnit2029/2030); a typeof must use the generic `IsAssignableFrom<T>`
  (xUnit2007, CA2263); former setup methods must not stay public (xUnit1013); and a throw-lambda
  binds to xUnit's obsolete `Throws<T>(Func<Task>)` (CS0619), so it is refused.
- ⭐ **2026-09-24, OpenForge2k's second project (`AgentForge.Artifacts.Tests`) found one more:**
  `IsTrue`/`IsFalse(xs.Any(p))` must be `Contains`/`DoesNotContain(xs, p)` (xUnit2012). It is the
  first form that takes MORE arguments than the original, which crashed the rewrite (no separator to
  reuse) until the site learned to make one.
- ⭐ **2026-09-24, the rest of OpenForge2k's suite needed six more**, all now in the table:
  `[Description]` → `[Trait("Description", …)]` (the maintainer's choice); `nameof(x)` is a message;
  named `delta:`/`ignoreCase:`/`message:` arguments become positional — ⚠ and a call that then finds
  no rule is returned WITH its names, since a refused form is left exactly as written; the
  4-argument `StringComparison` + message string forms; `AreEqual`/`AreNotEqual` with a
  `StringComparer` and a message; `CollectionAssert.AreNotEqual` and `AllItemsAreUnique` with a
  message. Each has a `MessageAssert` overload. The new expected output compiled with the emitted
  helpers under warnings-as-errors and xUnit's analyzers before it was accepted; breaking the
  `nameof` rule fails the two fixture tests that see it.
- ⛔⛔ **Every string assertion was converted WEAKER until 2026-09-24.** MSTest's `StringAssert.*` and
  string `Assert.Contains/StartsWith/EndsWith` are ORDINAL; xUnit's default to the CURRENT CULTURE,
  which ignores e.g. a soft hyphen. Measured both sides: `Contains("coop", "co­op")` FAILS in
  MSTest (all five forms) and PASSES in xUnit's default; `DoesNotContain` flips the other way. A
  converted suite stays green precisely because the weakened assertion still passes, so nothing
  showed it. Now every such form goes to an emitted `OrdinalAssert` (or the message helpers, now
  ordinal): its string overloads compare ordinally, and its generic overloads take collections, so
  overload resolution binds as MSTest's did — which also settles MSTest 4's `Assert.Contains` being
  string-or-collection. `IsTrue(s.StartsWith(x))` still maps to xUnit's default, because
  `string.StartsWith(string)` is itself culture-sensitive. Pinned: the helper test fails if any
  emitted string helper calls xUnit without a comparison; canaried both halves.
- ✅ **Found in review of #1, fixed forward:** `IsFalse(x.Contains(y))` →
  `OrdinalAssert.DoesNotContain(y, x)` was WEAKER when `x` brings its own comparer and is not a
  set. ⚠ The review's example was a set, and **a set was never affected**: measured on
  xunit.v3.assert 3.2.2, xUnit asks any `ISet<T>` for itself even through `IEnumerable<T>`
  (`HashSet`, `SortedSet`, `FrozenSet`, `ImmutableHashSet`, all case-insensitive, agree with
  MSTest both ways). A dictionary's `Keys` is the case: case-insensitive keys holding `"a"` fail
  `IsFalse(keys.Contains("A"))` in MSTest and passed after conversion. The generic `OrdinalAssert`
  overloads now decide by the collection's own `Contains`, as `x.Contains(y)` and MSTest 4's
  `Assert.Contains` both do. ⭐ The fixture tests compare TEXT and could not see this;
  `The_emitted_collection_helpers_decide_as_the_original_Contains_did` RUNS the emitted helpers
  against each original, and canaried red on exactly the two `Keys` lines with the old helper.
- ✅ **The same family, fixed 2026-09-25:** MSTest's three collection-membership families disagree,
  measured on MSTest 4.3.3 — `x.Contains(y)` and `Assert.Contains/DoesNotContain` ask the collection,
  `CollectionAssert.Contains/DoesNotContain` compares each element by the default equality — and
  `MessageAssert.Contains<T>` had served both of the last two. Now each family has its own helper:
  the `Assert.*` message forms ask the collection (through `OrdinalAssert`), and every
  `CollectionAssert` form goes to a new `ElementAssert`, which hands xUnit a plain iterator so a set
  cannot answer for itself. ⭐ The semantics test now uses **MSTest as the oracle**: it runs every
  such MSTest form beside its converted call — 108 pairs over case-insensitive dictionary keys, a
  `HashSet`, a `SortedSet` and a plain `List` — and requires `checked 108, disagreed 0`. Canaried:
  with both halves reverted it reports exactly the 10 predicted disagreements (`"A"` over `keys`
  and `sortedSet`). OpenForge2k's 119 converted sites are all `List<string>`/`string[]`, so none
  changed verdict.
- Tests: `tests/Templates.Tests/MstestToXunit`, over `.cs.txt` fixtures whose output was compiled
  and run with the emitted helpers before it was accepted. Canaried both ways — a corrupted expected
  file and a broken rule each fail exactly one test.
- ✅ **`scripts/xunit1051-fix.cs`, the step after (2026-09-25):** xUnit1051 asks every call that
  takes a `CancellationToken` to pass the test's, and xUnit's fixer cannot Fix All, so
  `dotnet format` reports "Unable to fix" and changes nothing. The script injects a per-project
  SARIF log (exact spans: a call passed as an argument ties with its `ArgumentSyntax`, and a chained
  call shares its start with the inner one), appends the token by syntax tree, rebuilds, and names
  each token the compiler rejected — `cancellationToken:`, `ct:`, `token:` in turn, so the compiler
  picks the name. First run, OpenForge2k: 469 sites, 146 named `ct:`, one line each, build clean.
  Tests: `Xunit1051FixTests`, over a fixture with one call of each shape.
- ✅ **`scripts/mstest-areequal-scan.cs`, its companion (2026-09-25):** the one weakening no syntax
  rule can see. MSTest's `AreEqual` compares by `Equals`, so a collection without an override is
  compared by REFERENCE, and xUnit's `Equal` compares elements. The script builds a Roslyn analyzer
  and injects it into the target's build through `CustomAfterMicrosoftCommonTargets`, then lists
  every collection-typed or wholly opaque `AreEqual` (exit 2), or says none (exit 0), or says it
  could not conclude (exit 3: a failed build, or no site seen). First real run, OpenForge2k's MSTest
  tree: **2,935 sites, none to look at** — corroborated by MSTest 4.3.3's own MSTEST0065, which
  flags statically-typed collection `AreEqual` and raised nothing there. ⓘ On that MSTest a plain
  build already finds the static cases; the scan adds the opaque ones, older MSTest versions, and
  one report per solution. Tests: `MstestAreEqualScanTests`, over a warnings-as-errors fixture;
  canaried — ignoring `Equals` overrides fails exactly the classification test.
- ✅ **The emitted `DoNotParallelize` collection is suppressed for xUnit1073 (2026-11-09).** xunit.v3
  `4.0.3`'s analyzers report a collection definition nothing joins, and `--emit-helpers` writes the
  definition whether or not a converted class joins it, so JsonC's converted suite failed its build
  on that version during the sync to `2026.4.1109`. The definition now carries a `SuppressMessage`
  saying why. `The_emitted_helpers_build_clean_under_xunits_analyzers` builds the emitted helpers
  alone in an xunit.v3 test project under warnings-as-errors, at this repository's pinned version;
  the semantics test could not see it, compiling against xunit's assert and core packages, which
  carry no analyzers. Canaried: without the suppression it fails on xUnit1073 at the definition.
  ClaudeForge's `tests/Shared/MessageAssert.cs` holds the same definition.

## `docs/windows-defender-dev-exclusions.md` — outside the plans

Added 2026-09-23 at the maintainer's request: a Windows-only runbook for excluding development
locations from Defender real-time scanning, with PowerShell 7 snippets to add, verify, measure and
remove exclusions, and the Dev Drive alternative. Prompted by GraphVizDotNet's gate pass, whose
cost is dominated by thousands of short-lived process launches. Not packed — the package ships
`templates/**` only.

## Next

All eight steps are done. `Bennewitz.Ninja.Templates 2026.3.921` is published and verified from
the feed, and the repository is marked as a GitHub template. What remains is follow-on work, none
of it blocking:

1. ✅ **`NUGET_USER` carried to `Bennewitz.Ninja.XamlQuality`** on 2026-09-21, and verified by a
   real credential preflight rather than by reading the diff: the run logged the profile name in
   plain text, which as a secret had printed `***`. ⓘ That run also proved a trusted-publishing
   policy is **not branch-scoped** — it matched from a feature branch — so credentials can be
   proven before anything is tagged.
2. ✅ **[`plans/00002`](plans/00002-layerededitors-becomes-two-package-repositories.md) is
   complete** — all nine steps, 2026-09-23. Seven ids published at `2026.3.923` across
   `Bennewitz.Ninja.AppServices` (4) and `Bennewitz.Ninja.ScopedEditors` (3), verified from the
   nuget.org flat-container rather than from a green run, and consumed from a project whose
   `nuget.config` names only nuget.org, so they resolve with no PAT anywhere. The publish landed
   inside the policies' seven-day window, which by nuget.org's own description makes both permanent;
   not re-checked in the UI. Drift is recorded below.

   ⛔ **But `2026.3.923` shipped without `IsTrimmable`, and the gap started in THIS repository** —
   see the drift record. Both package repositories are fixed and ship `2026.3.924` on 2026-09-24.

   ⚠ **`2026.3.924` carries more than the trim fix, each change verified against a control that
   fires.** In the packages:
   - **Inside the two Avalonia packages, the assembly and namespaces become `.AvaloniaUI`**,
     because `Bennewitz.Ninja.AssemblyQuality`'s AQ1004 forbids a namespace segment that shadows a
     referenced assembly's root. The package ids keep `.Avalonia`: renamed at first, they were put
     back the same evening before anything was published, so `.924` is the next version of the same
     packages and nothing is deprecated. ⚠ Every `avares://` URI a host wrote changes with the assembly name,
     and a stale one is not silent: a build error in AXAML, and an exception at layout in a
     single-family `FontFamily`. Every rename since the split, with its reason, is in
     [`docs/layered-editors-renames.md`](docs/layered-editors-renames.md).
   - **No `CancellationToken` has a default** (AQ1001), so `ShareTextAsync`'s `uri` became required
     as well, and `ShareOutcome` gained `Cancelled`.
   - **`AvaloniaDiagnosticsOptions` gains `ConfigureLogger` and `EventListener`**, so a host extends
     the log pipeline and receives events without reaching into the library. The jmui session wires
     ClaudeForge's F12 windows through them.
   - **Both Avalonia packages require Avalonia 12.1.3 or later** (AppServices `d1c5c9c`,
     ScopedEditors `64769ae`), the developer's floor for every project in the family: 12.1.3 fixes UI
     Automation selection never reaching the client on Windows (AvaloniaUI/Avalonia#22151). ⚠ A
     host referencing Avalonia directly below that fails restore with `NU1605`, measured against both
     packed packages. ClaudeForge and AgentForge pin 12.1.0, and jmui has been told.

   In the repositories, guarding what ships:
   - **The original test suites were ported**, MSTest 4 → xunit v3: 92 cases into AppServices and
     219 into ScopedEditors, with class-by-class case-count parity against the originals. The plan's
     scope said "moving the projects and their tests"; step 2 moved only the projects. **17 more**
     followed into AppServices (`cfb5b14`): `DefaultShareService` and the two dialogs had been
     tested only from ClaudeForge, through public API, so the scan that sized the port missed them.
   - **The family's AssemblyQuality rules run as tests** over every shipped assembly in both
     repositories, so the two rules `2026.3.923` broke would now fail CI.
   - **ScopedEditors' CI publishes every assembly trimmed and ROOTED**, and fails if ILLink's
     warnings change in either direction (`5b08b46`). It is the only check that reads compiled XAML.
   - **ScopedEditors lays out text in every bundled font by its documented URI** (`ab442f7`).
   - **ScopedEditors guards its own markup again** (`3ee1593`, `14bd2a9`): the package-side halves
     of the five ClaudeForge scans the move left behind, namely AXAML accessibility and Expander
     names (now XamlQuality's XQ1002 and XQ1001), `LE.*` token integrity, the danger banner and
     severity-glyph sizing. `LE.DangerText` and `LE.DangerBorder` stay declared for hosts, on a list
     that fails once either is deleted or used by the package itself. 12 cases against the
     originals' 10 package-side ones, each proven by a planted defect: the two added are that list's
     self-check and a check that every `LE.*` key the C# resolves is declared. ⓘ No OpenForge2k app
     resolves any `LE.*` key; every mention there is a comment.

   What was learned along the way is in XamlQuality's
   [`docs/avalonia-gotchas.md`](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/avalonia-gotchas.md)
   (`d80e53b`): the library side of trim safety, and the four ways an `avares://` URI fails.
3. ✅ **The trim fix is released as `Bennewitz.Ninja.Templates 2026.3.923`**, 2026-09-23, and
   verified from the feed rather than from the green run. `verify-release --published 2026.3.923`
   installed it FROM NUGET.ORG, generated a repository and built, tested and packed it — the tree
   check now requires `src/Directory.Build.props`, so passing it proves the published package carries
   the file. The `.nupkg` downloaded from the flat-container was also read directly:
   `src/Directory.Build.props` with `IsTrimmable` and `EnableTrimAnalyzer` both `true`, and the
   shipped `TrimmableTests`. ⚠ A repository generated from `2026.3.922` or earlier lacks all three
   and has to add `src/Directory.Build.props` by hand.
4. **Stage two belongs to the jmui session**: its `plans/00005` in OpenForge2k, which its
   maintainer widened to ClaudeForge and AgentForge together. As of 2026-09-23 it reports steps 1–8
   done on `feat/scopededitors-stage-two` (`de22e55`, pushed), with the F12 hook adopted. Step 9
   waits for `.924` on nuget.org and gets the flat-container proof once that is published.
   ✅ The markup guards it reported as covering nothing are ported into ScopedEditors, along with a
   fifth, the Expander-name check, which was left behind the same way. See item 2.
5. **`Bennewitz.Ninja.AutoVersioning` is pinned at `2026.3.916`**, raised from `.914` on 2026-09-24
   in both the template and this repository. Upstream calls it a drop-in: its suppressions move to
   `Build.targets`, so a `GenerateAutoVersionedAssemblyInfo` set in a `.csproj` now takes effect.
   Verified by the 18 tests and a passing `verify-release`. ⚠ **Not yet released**: repositories
   generated from `2026.3.923` still get `.914`, so the next template release carries it. Nothing
   else under `templates/` has changed since `.923` except that `IsContinuousIntegration` is gone
   from both `Directory.Build.props` files: `.916` no longer reads it, and nothing else did.

⛔ **This entry used to reserve `plans/00002` for `Bennewitz.Ninja.DiffView`, and that was wrong
twice over.** DiffView stopped being the interesting case when its ThemeAudit tool moved to
XamlQuality: it now packs two ordinary ids and names both explicitly, so it would never exercise
the `packages.local` half the template exists for. ClaudeForge does — eleven packable projects
across three families, one of which must not reach nuget.org. ⚠ DiffView is handled by a session on
another machine and is **not** tracked here; if it ever needs a plan it takes the next free number,
not this one.

✅ The `NUGET_USER` **secret is gone** from this repository and from XamlQuality, AppServices and
ScopedEditors — checked 2026-09-23, all four report no secrets and a `NUGET_USER` variable. This
entry previously said it was still present; that was stale.

## Drift from `plans/00002`

The plan is approved and frozen, so this is where its drift lives. All nine steps are done;
seven ids published at `2026.3.923`, with no bare `Bennewitz.Ninja.ScopedEditors` — still 404 on
nuget.org, and the policy's dotted pattern could not have authorised one.

**Step 1 was "strip and populate", not "generate".** The repositories were created with GitHub's
*Use this template* rather than `dotnet new bbpkg`, so each arrived as a full copy of this one,
carrying a root `Bennewitz.Ninja.Templates.csproj`. They were populated from a freshly generated
`bbpkg` tree rather than stripped by hand, because generation emits a correctly tokenised
`Directory.Build.props` and stripping inherits the identity leftovers this repository has already
paid for twice. ⭐ **`verify-release` caught the inherited leftover on its own** — CI was red on the
initial commit of both repositories, reporting packed metadata pointing at
`Bennewitz.Ninja.Templates`. The check written in step 7 here, firing in a different repository,
before anything was released.

**⛔ The plan is wrong about `LiveLogWindowSink`, and it changed what ships.** The Out section states
it "ships without the window it is named after, and never referenced one". It does reference one:
`LiveLogWindowSink.Emit` calls `LiveLogWindow.EnqueueLog` directly, and the type is `internal`, so it
can neither ship without the window nor cross an assembly boundary to whoever wires it. The split
document's claim that `AppServices.Logging` touches "no window, no Avalonia" is false for that one
file and true for `BucketedRollingFileSink`.

Resolved by **severing the edge** rather than publishing the held-back windows.
`AvaloniaDiagnostics` was the only shipping type reaching into that cluster — six reaches and three
options — so `ToggleLiveLogWindow`, `ToggleEventTailWindow`, the sink wiring, the window
construction and `EnableLiveLogWindow` / `LiveLogWindowTitle` / `EnableEventTailWindow` /
`EventTailWindowTitle` / `EventTailLaunchLabel` are gone from the first release. Host-fed events keep
their rolling **file**, which never needed a window. `LiveLogWindow`, `LiveTailWindow`, `HeaderLink`
and the sink stay in OpenForge2k.

**⚠ `AppServices.Avalonia` references `AppServices`, an edge the split document's graph does not
draw.** `ShowNativeFatalError` wraps `NativeErrorDialog`, a T0 implementation, so the edge already
existed in the code and the graph missed it. Kept rather than dropping the wrapper: T3 → T0 is the
natural direction.

**⛔ The bundled fonts nearly did not travel, and nothing would have failed.**
`ScopedEditors.Avalonia` embeds five JetBrains Mono faces and their OFL licence as
`AvaloniaResource`, ~1.2 MB, and a move carrying only `.cs` and `.axaml` drops them. A bad
`avares://` path **falls back to a default face rather than throwing**, which is the precise failure
bundling exists to prevent. Verified after packing by reading the `!AvaloniaResources` blob out of
the assembly. ⚠ The assembly name changed with the rename, so a consumer's URI must change with it —
`ClaudeForge/App.axaml` still says `avares://LayeredEditors.Avalonia/Assets/Fonts`. Stage two's work.

**⚠ `GenerateDocumentationFile` is on here and was off in OpenForge2k**, so roughly 250 public
members needed comments on arrival. Overrides and `IValueConverter` members took `<inheritdoc/>`;
accessors, singletons and constructors took written summaries. ⭐ The compiler caught three that
would otherwise have shipped **wrong**: a generated `param` tag naming a parameter that does not
exist, a stale `paramref` on `BaseSizeFrom` pointing at a `culture` parameter it never had, and a
styled property documented as an attached one.

⭐ **The packaging guard failed before it passed**, naming all three unclassified ids in AppServices
and refusing them. That is step 6 arriving early because a test demanded it.

**Decided 2026-09-23:** the trusted-publishing expiry clock is treated as **non-binding** —
reactivation is a UI click, while a published version is permanent — so steps 4–8 are done properly
rather than compressed to beat it.


**⛔ `2026.3.923` shipped without `IsTrimmable`, and the root cause is this template.** OpenForge2k set
`IsTrimmable` and `EnableTrimAnalyzer` for every shipped assembly in a **nested**
`src/Directory.Build.props`, deliberately and with measured reasons in its comments. The move copied
project files and never read that one — and `bbpkg` set neither, so the generated repositories had
nothing to fall back on. The plan never mentions trimming, so no step was positioned to notice.

The CODE was never the problem, and that was measured rather than assumed. The Roslyn trim analyser
reports zero warnings under `src/` in both repositories, proven to be running by a planted
`Type.GetType(string)` that reddened with `IL2057`. ⭐ And because **the analyser cannot see compiled
XAML** — XamlIl weaves that IL in after Roslyn — an ILLink trimmed publish of the *published*
packages, every assembly rooted with `TrimmerRootAssembly` and `TrimmerSingleWarn=false`, reported
nothing from them; its only warnings were three distinct `IL2070`s in one `Avalonia.Controls.DataGrid` method.

What was missing is the DECLARATION, and it travels in the package: `IsTrimmable` compiles to
`[AssemblyMetadata("IsTrimmable", "True")]`, and an app publishing with `TrimMode=partial` trims
**only** assemblies carrying it. ClaudeForge publishes exactly that way, so consuming `2026.3.923`
keeps these assemblies whole and outside its trim analysis. Nothing fails — which is how it shipped.

Fixed in all three repositories with one byte-identical `src/Directory.Build.props`, which imports
the root props explicitly because MSBuild applies only the closest one. Verified from **evaluated**
properties rather than files, and proven by mutation:

| Mutation | Result |
|---|---|
| `src/Directory.Build.props` removed, package repo | guard **failed**, naming every assembly |
| trim break planted, **plain** `dotnet build -c Release` | **failed** on `IL2057` — green before the fix |
| repository generated from the fixed template | guard **passed** as generated |
| same, with `src/Directory.Build.props` removed | guard **failed** |

ⓘ **How it would have been caught:** diff the evaluated properties of the source project against the
moved one — `dotnet msbuild <proj> -getProperty:IsTrimmable -getProperty:EnableTrimAnalyzer` — not the
files. It is the second loss of the same shape in this plan: the bundled fonts were the first. A
file-by-file move carries only what it can see.

⚠ `IsAotCompatible` stays off everywhere. It would also switch on the AOT and single-file analysers,
which is a claim about these libraries that nothing has measured.

**Step 5's guards were written as the plan asked, and two of its mutations could not be.** A reference
into the other family cannot be added while none of its ids is published — the restore fails and the
build breaks before any test runs — and an UNUSED `PackageReference` never reaches the assembly
reference table, so the reflection check cannot see it either. Both were re-aimed at references that
genuinely exist. ⭐ The first finding is the csproj-versus-reflection argument demonstrated rather than
asserted: an unused bad `ProjectReference` fails the project check and leaves the reflection check
green, in both repositories.

## `plans/00003` — repository conventions

[`plans/00003`](plans/00003-repository-conventions.md), approved 2026-09-24 (`faa5c4f`) and frozen.

| Step | State | Notes |
|---|---|---|
| 1 · `repository.json` + `repo-conventions.cs` | **done** | `check`, `check --admin`, `check --release`, `apply [--dry-run]`, `--repo`. 22 tests in `RepoConventions/`; 9 planted defects, all caught. Against AppServices live, `check --admin --repo` reported 26 findings, including the empty description, the missing topics and every baseline difference |
| 2 · What `GITHUB_TOKEN` can read | **done** | Measured by a throwaway workflow on a deleted branch, `permissions: contents: read`, which is this repository's default. See below |
| 3 · `docs/repository-conventions.md` + template documents + `verify-release` tree check | **done** | The template ships `AGENTS.md` and a `CLAUDE.md` pointer at the root and in `src/`, `tests/`, `scripts/`, `docs/` and `.github/`, plus `PROGRESS.md`, `.github/copilot-instructions.md` and `.github/repository.json`. `verify-release` requires all 16, failed naming `tests\CLAUDE.md` with only that file removed, and passes with all present. A generated repository's `check` reports only the empty description and 8 markers, nothing structural |
| 4 · CI job + release preflight in the template's workflows | **done** | Shipped `ci.yml` gains a `conventions` job (`contents: read`), and `release.yml` runs `check --release` before login and push, in the preflight dispatch too. `conventions` joins the template's `requiredChecks`. 4 tests in `ConventionsWorkflowTests`; 5 planted defects, all caught. The two `NUGET_USER secret` comments in the shipped `release.yml` now say variable |
| 5 · Adopt it all in this repository, then `apply` | **done** | `AGENTS.md` and a pointer at the root and in all six top-level directories, `.github/repository.json`, the `conventions` CI job and the release preflight; `ConventionsWorkflowTests` covers both repositories' workflows. `apply` ran 2026-09-24 with the maintainer's go-ahead, and `check --admin` then passed against the rulesets as GitHub returns them. The direct push after it went through the admin bypass, with GitHub listing the two rules bypassed. CI green on `e1d2695`, `verify` and `conventions` both |
| 6 · The other seven: script, CI job and `repository.json`, then `apply` | **done** | All seven applied 2026-09-24 with the maintainer's go-ahead; `check --admin --repo` then reported only documentation gaps in each. Pushed direct to `main` in six; DiffView through [DiffView#2](https://github.com/JanusMael/Bennewitz.Ninja.DiffView/pull/2), still open. AutoVersioning's classic branch protection replaced by its ruleset. A throwaway draft PR in each of the six showed every required check reporting, then was closed and its branch deleted: all green except AutoVersioning, see below. Worked from worktrees of `origin/main`, because XamlQuality's and DiffView's clones sit on other sessions' branches |
| 7 · Documentation in AppServices and ScopedEditors | **done** | `AGENTS.md` and a pointer at the root and in every top-level directory, `.github/copilot-instructions.md` and a `PROGRESS.md` in each (AppServices `a0b4706`, ScopedEditors `1f80a3d`). Drafted by one agent per repository from the code, then reviewed: every cited name was grep-checked against the tree and every cited hash against the history. `conventions` is required in both, the release preflight is in both, and `check --release` passes. `check --admin` conforms in both; CI green on every job |
| 8 · XamlQuality and AssemblyQuality reshaped | **done** | XamlQuality `b306e49`: `CLAUDE.md`'s narrative moved verbatim into `AGENTS.md` ahead of the operational rules, and all 15 headings of the two old files are present in the merged one; `CLAUDE.md` is now the pointer. AssemblyQuality `d653a09`: its `CLAUDE.md` was already the pointer; its root `AGENTS.md` gained the conventions link and a "What this repository is" section, and `docs/publishing.md` no longer calls `NUGET_USER`'s store a secret. Directory documents in both, drafted per repository by an agent and checked: every cited name resolves in the tree. `conventions` required and the release preflight added in both; `check --release` passed before the push, since AssemblyQuality plans `2026.3.924` today. `check --admin` conforms in both; CI green on every job |
| 9 · FileServer, AutoVersioning, then DiffView by pull request | **done except DiffView** | FileServer `d9edae6` and AutoVersioning `3e27363`: `AGENTS.md` and a pointer at the root and in every top-level directory (FileServer's `publish/` holds hand-written scripts, so it is documented, not exempted), `.github/copilot-instructions.md`, `conventions` required, and the release preflight, before `Publish all RIDs` in FileServer. Every cited name resolves; AutoVersioning's own build and tests ran clean before the push. `check --admin` conforms in both; CI green on every job. **DiffView is handed to its own session** (maintainer's decision, 2026-09-24): its `main` was already red before any of this, on `ReferenceAuditTests.The_committed_report_equals_a_fresh_run`, and the ruleset now requires those checks, so no DiffView pull request, DiffView#2 included, can merge until that session makes `main` green |
| 10 · Record the outcome | **done, 7 of 8** | `check --admin --repo` from this repository, 2026-09-24: Templates, AppServices, ScopedEditors, XamlQuality, AssemblyQuality, FileServer and AutoVersioning conform. DiffView reports 23 findings, all waiting on DiffView#2 and its documentation |

✅ **Released as `Bennewitz.Ninja.Templates 2026.3.924`**, 2026-09-24, tag `v2026.3.924` at
`6425705`, so `dotnet new bbpkg` now generates everything above. The credential preflight passed
first, including the new `check --release`. Verified from the feed rather than the green run: the
nuget.org flat-container lists `2026.3.924`; the `.nupkg` downloaded from it carries 40 content
entries, none outside `content/bbpkg/`, among them `scripts/repo-conventions.cs` and `AGENTS.md`;
and `verify-release --published 2026.3.924` installed it from nuget.org, generated a repository,
asserted the tree, and built, tested and packed it. It also carries AutoVersioning `2026.3.916` and
drops `IsContinuousIntegration`.

✅ **Released as `Bennewitz.Ninja.Templates 2026.3.925`**, 2026-09-25, tag `v2026.3.925` at
`f743d42`. It carries the shared-lessons rule in the template's root `AGENTS.md` (`4a778c0`), and
everything else under `templates/` since `v2026.3.924`: `repo-conventions.cs` checking the family's
build properties (`caa8c03`), generated repositories requiring trimming with `verify-release`
checking their properties (`8ad9aa8`), a package README under any name (`a8bd8de`), the `nuget`
topic required only where `packages.push` names an id (`fb6961a`), and, by the maintainer's
decision, the second template `bbavalonia` (`f5f7871`). The credential preflight passed first.
Verified from the feed rather than the green run: the nuget.org flat-container lists `2026.3.925`;
the `.nupkg` downloaded from it carries 89 content entries, 40 under `content/bbpkg/` and 49 under
`content/bbavalonia/`, none outside the two, each with its `.template.config/template.json`, and
`content/bbpkg/AGENTS.md` says the lessons go to XamlQuality; `verify-release --published
2026.3.925` installed it from nuget.org, generated a repository, asserted the tree, and built,
tested and packed it; and `dotnet new list`, in a clean hive after installing it from nuget.org,
shows both `bbpkg` and `bbavalonia`.

**Decided 2026-09-24, on XamlQuality's request:** Avalonia and drivable-UI lessons go to
XamlQuality, whose `docs/avalonia-gotchas.md` and `docs/ai-drivable-ui.md` are the one living copy
of each. Family-wide, by the maintainer's choice: `docs/repository-conventions.md` gains "Shared
lessons", and this repository's and the template's root `AGENTS.md` state the rule. It reaches
generated repositories with the next template release after `2026.3.924`; existing family
repositories carry it only once their own sessions add it.

**Decided 2026-09-24** (maintainer, through `choices`):
1. Step 9 proceeds for FileServer and AutoVersioning.
2. DiffView goes to its own session, which owns its red `main` and DiffView#2. No DiffView session runs on this machine, so it has not been told yet.
3. ScopedEditors' README names the package in its Semi warning: done in `3b0c45f`.
4. Stale items found along the way go into each repository's own `PROGRESS.md`: XamlQuality `45c080a` and AssemblyQuality `eea0de4` gained a Follow-ups section; AppServices and ScopedEditors already listed theirs under Next.

⛔ **Step 5 leaked this repository's own documents into the package, and nothing caught it.**
`templates/AGENTS.md` and `templates/CLAUDE.md`, which describe the `templates/` directory, fell
under `Content Include="templates/**/*"` and packed to `content/AGENTS.md` and `content/CLAUDE.md`.
`verify-release` passed, because every check it had asserted what must be present, never what must
not. Found by listing the packed content before a release. Fixed by excluding `templates/*`, which
keeps every template folder beneath it, and by a fourth packed-content check in `verify-release`:
every `content/` entry must lie inside a folder with its own `.template.config/template.json`. That
check failed naming both files before the exclusion, and passes after it. Nothing was released with
the leak: the last release, `2026.3.923`, predates step 5.

**Found during step 9, not fixed here:**
- FileServer: CI builds `samples/SampleWebApp` without `-p:FileServerVersion`, so it restores the default from nuget.org rather than the package it just packed, while two comments say otherwise; the sample's `FileServerVersion` was not bumped after `v2026.9.23`; `publish/Pack-Local.ps1` reads `$env:USERPROFILE`, null on Linux and macOS; `NUGET_USER` is still a secret there, not a variable; the release runs no tests before publishing.
- AutoVersioning: the release pushes a `*.nupkg` glob and runs no tests; `AnalyzerReleases.Shipped.md` is empty across three tagged releases; `Microsoft.Bcl.HashCode` is referenced but not shipped, which `EnumTypeInfo.GetHashCode` would need on netstandard2.0 if anything called it during generation; no test builds a consuming project.

**What a workflow's read-only `GITHUB_TOKEN` reads** (2026-09-24):

| Returned | Not returned |
|---|---|
| description, homepage, topics, default branch | the six merge options: `allow_merge_commit`, `allow_squash_merge`, `allow_rebase_merge`, `allow_auto_merge`, `delete_branch_on_merge`, `allow_update_branch` |
| `has_issues`, `has_wiki`, `has_projects`, `has_discussions` | `security_and_analysis` |
| the rulesets list, the tree, file contents | vulnerability alerts, classic branch protection |

The feature toggles were a finding: the anonymous stand-in did not predict them. `check` now checks
every setting GitHub returns, at either depth, and notes by name the ones it could not read.
**Rulesets, measured in step 5's CI run:** the token reads each ruleset's rules, conditions and
required checks, but not `bypass_actors`. So CI checks every ruleset rule, and only `check --admin`
checks who may bypass.

### Drift from `plans/00003`

**The family baseline lives in the script, not in `repository.json`.** Decision 1 makes
`repository.json` the source of truth for merge options, features, security toggles and rulesets.
As built, those values are in `Baseline` inside `scripts/repo-conventions.cs`, and
`repository.json` holds only what varies from one repository to the next: description, homepage,
topics, required checks, shipped-content paths, and exempt directories with their reasons. Two
reasons:
- A per-repository copy of the baseline could differ from one repository to the next, which is the
  inconsistency this plan exists to remove. The script is byte-identical everywhere because
  decision 10 checks that it is.
- `check` can then compare a repository with no `repository.json` yet against the baseline. Step 1's
  own verification against AppServices depends on that.

**The copy comparison ignores line endings.** Decision 10 says "byte for byte". A Windows checkout
converts to CRLF, so a strict byte comparison would report every Windows copy as drifted.

**The canonical copy is `templates/bbpkg/scripts/repo-conventions.cs`**, and this repository's
`scripts/repo-conventions.cs` is a copy of it. Both are identical as committed.

⭐ **Planting defects found a real flaw, not just a weak test.** `check` compared a ruleset's bypass
against a hard-coded `always` instead of against the baseline `apply` writes, so the two could have
drifted apart silently. The expected bypass is now derived from the baseline, like every other
facet, and the planted `pull_request` mode fails the conforming test.

⛔ **Step 6 broke AutoVersioning's `main` for about 35 minutes.** Its project sits at the repository
root, so the SDK's default glob compiled `scripts/repo-conventions.cs` into it and the build failed
with `CS9314` on the `#!` line (`162fdbf`). The local `check` in the worktree compiled the script
alone and could not see it; the throwaway PR's required `build` did. Fixed in `3100149`, which adds
`scripts\**` to `DefaultItemExcludes` beside `Tests\**`, and `build` is green again. The conventions
document now warns about a root project in its checklist for bringing a repository in.

**The release preflight is not in the other seven yet.** Plan step 6 names the script, the CI job
and `repository.json`. The preflight would refuse every release until that repository's
documentation exists, so it lands with the documentation in steps 7–9, when the `conventions` job
also becomes required.

⛔ **The marker check matched prose about markers.** It looked for `<!-- bbpkg:` anywhere in a
line, so this repository's own check failed on `docs/repository-conventions.md`,
`templates/AGENTS.md` and `plans/00003`, where the syntax appears in backticks. A marker is now a
line that begins with it, which is how the template writes every one. Found by adopting the
convention here, before any other repository ran it.

⚠ **An agent never sees a marker in documentation its tool loaded automatically.** Working inside
`templates/bbpkg/`, this session's tool loaded the template's own `CLAUDE.md` and, through it,
`AGENTS.md` as instructions for this repository, with the HTML-comment markers stripped out. So a
marker can only be found by reading the file or by running `check`, and `templates/AGENTS.md` now
says that the documents beneath it describe a generated repository.

⚠ **A file-based app compiles trimmed.** A `JsonArray` built from a collection expression, or passed
a `JsonObject` to `Add`, binds to the generic `Add<T>` and fails the build with `IL2026`/`IL3050`.
The script builds its arrays through the constructor.

## `plans/00004` — standard build properties

[`plans/00004`](plans/00004-standard-build-properties.md), approved 2026-09-24 (`6616e4b`) and frozen.

| Step | State | Notes |
|---|---|---|
| 1 · Remove `IsContinuousIntegration`, AutoVersioning `2026.3.916` | **done** | AppServices `a50294e`, ScopedEditors `3f44048`, XamlQuality `8b9e4c3`, AssemblyQuality `ad75b45`, FileServer `1f16364`, direct to `main`; DiffView by [DiffView#3](https://github.com/JanusMael/Bennewitz.Ninja.DiffView/pull/3). In each: the untouched tree, evaluated with `GITHUB_ACTIONS=true` after a restore, gave `IsContinuousIntegration = 'true'`; with the change every project in the solution evaluates it empty; the repository's own CI build and tests passed locally before the push, and CI is green on every job after it |
| 2 · Measure the baseline across the family | **done** | See the measurement below. Three repositories missed parts of the baseline, and the maintainer decided each |
| 3 · The property check in `repo-conventions.cs` | **done** | Restore, evaluation with `GITHUB_ACTIONS=true`, roles (with *other* for non-packable libraries), the baseline, package rules for libraries and tools, `props` exemptions with reasons and a note for a stale one, the trimming stage, `--offline`; documented in `docs/repository-conventions.md`. 15 tests in `PropsTests` over three real repositories built in a temp directory; 8 planted defects, each caught, each also compiled and run to prove the catch was not a build failure. Against real repositories before any test: AppServices conforms, AutoVersioning shows step 2's gaps |
| 4 · The template requires trimming; `verify-release` runs `check --offline` | **done** | The template's `repository.json` requires trimming; `ConventionsWorkflowTests.The_template_requires_trimming` pins it. `verify-release` gains step 9: the generated repository's OWN script copy, `check --offline`, with a guard that the properties were evaluated at all, allowing only the empty description and the markers. Passes as shipped (8 markers). Planted in the template: dropping `Nullable` or `IsTrimmable` was caught earlier, by the generated build and its `TrimmableTests`; re-adding `IsContinuousIntegration` and changing `AssemblyCompany`, which build and test cleanly, were each caught by step 9 alone |
| 5 · This repository adopts the new script | **done** | Done by step 3: `scripts/repo-conventions.cs` is the new script, and this repository's CI ran the property check green on `caa8c03`, the packaging project as role *template* |
| 6 · Each family repository adopts the script, with step 2's decisions | **done** | Direct to `main`, the script copy first and then `a8bd8de`'s again: AppServices `ef0f573` `cf30a9b`, ScopedEditors `c0c331c` `a01aa2a`, XamlQuality `de4a4b0` `006745b`, AssemblyQuality `d147dba` `b9711a3`. FileServer `f10c674` (central package management, its tests gain AutoVersioning; version-neutral, build, tests and sample build passed), `762cdd9` (both Dockerfiles copy `Directory.Packages.props` before the restore), `514fec0`. AutoVersioning `f093331` (a root `Directory.Build.props` and central versions; only its use of itself exempted, with the reason), `2631253`. CI is green on every job of every final commit, and `check --repo` from here reports no FAIL and no drift for all six. DiffView: the script copy is on [DiffView#2](https://github.com/JanusMael/Bennewitz.Ninja.DiffView/pull/2); [DiffView#3](https://github.com/JanusMael/Bennewitz.Ninja.DiffView/pull/3), with `main` merged in, builds cleanly and has no property FAIL, only the two trimming notes. Both reached `main`: #3 merged 2026-09-25, and the script copy came with DiffView's conformance work, not through #2 |
| 7 · Trimming, repository by repository | **done** | Required, each proved both ways: the check conforms, and a planted loss of the property fails the check and the repository's mark test. AppServices `8e07ab7` and ScopedEditors `3a20d6a`: already marked, `"trimming": "required"`. AssemblyQuality `e9f63e1`: marked through `IsAotCompatible`, now required, and `TrimmableTests` added. DiffView: both libraries marked in [DiffView#5](https://github.com/JanusMael/Bennewitz.Ninja.DiffView/pull/5), analyzer clean, its existing `TrimMode=link` trim check the ILLink pass, a mark test added, merged 2026-09-25. The key never reached it: `plans/00008` retired the key first, and its projects hold it now (the drift below). **Stay at the note:** XamlQuality and FileServer, for the reasons below |
| 8 · The record | **done** 2026-11-06 | DiffView, the last repository, has `conventions` green in its own CI on `8ae466f` (the drift below). Required: Templates, AppServices, ScopedEditors, AssemblyQuality; DiffView is held by its projects' properties instead. At the note: XamlQuality's library (22 analyzer findings; 18 of them reflect over the consumer's compiled types, and fixing them honestly means `[RequiresUnreferencedCode]` on the public rule API, which the plan leaves to XamlQuality) and FileServer's library (see the drift below). Not held: AutoVersioning, an analyzer; apps and tools, by decision 8 |

**Step 2's measurement, 2026-09-24.** Every project in the eight repositories' solutions (or, with
none, every csproj outside `templates/`), from each `origin/main`, restored and evaluated in Release
with `GITHUB_ACTIONS=true`, against decision 4's baseline and, for libraries and tools, decision 5's
package properties:

| Repository | Projects that miss something | What they miss |
|---|---|---|
| Templates, AppServices, ScopedEditors, XamlQuality, AssemblyQuality | none | — |
| FileServer | all three | central package management; `Bennewitz.Ninja.FileServer.Tests` also references no AutoVersioning |
| AutoVersioning | the analyzer and its tests | `ImplicitUsings`, `TreatWarningsAsErrors`, central package management, `AssemblyCompany`, and AutoVersioning applied to itself |
| DiffView | all seven | AutoVersioning `2026.3.819` and `IsContinuousIntegration`, which DiffView#3 fixes; `PackageReadmeFile` on its three packable projects |

Trimming notes (decision 7): XamlQuality's library, FileServer's library and both DiffView libraries
are not yet trimmable; AppServices', ScopedEditors' and AssemblyQuality's are.

⚠ **The measurement's first run was wrong everywhere, and was caught as implausible.** It reported
every project below AutoVersioning `2026.3.916`, this repository included, because under central
package management a `PackageReference` item carries no version; the version is on the
`PackageVersion` item. Step 3's check must read it the same way: `VersionOverride`, then the
reference's own `Version` (FileServer, without central management), then the `PackageVersion` item.

⚠ **Decision 3's roles have a gap:** AssemblyQuality's test fixtures `Absent` and `Orphan` are
libraries that are neither packable nor tests. They meet the baseline, and step 3 gives them the
baseline's role without the package properties.

**Decided 2026-09-24 on step 2's gaps** (maintainer, through `choices`), carried out in step 6:
1. **FileServer migrates** to central package management, and its tests gain AutoVersioning, in the
   commit that adopts the new check; its build and tests prove the migration.
2. **AutoVersioning fixes its real gaps**: `TreatWarningsAsErrors`, central versions,
   `AssemblyCompany` and `ImplicitUsings` where they build cleanly. Only "AutoVersioning applied to
   itself" is exempted, with its reason: a package cannot generate its own build.
3. **DiffView packs its README** into its three packable projects, by pull request alongside
   DiffView#3; both merge once DiffView's session makes `main` green.

### Drift from `plans/00004`

**Step 8 closed on 2026-11-06 without DiffView#2, because `plans/00008` overtook "required".** Step 7
sets `"trimming": "required"`, and the rows above expected DiffView's from #2, which will not merge.
`plans/00008` retired the key on 2026-10-22: a repository trims when one of its projects sets a
trimming property, and the `Trimming` rule holds its libraries from there, so the note those rows
name went too. On DiffView's `main`, `DiffView.Core` and `DiffView.Avalonia` set `IsTrimmable` and
`EnableTrimAnalyzer`, and the demo sets `PublishTrimmed` with `TrimMode=link`. Its `conventions` job
runs `check` with a script copy that carries the `Trimming` rule, and it and `Trim Check` passed in
run `41651995944` on `8ae466f`. That copy is behind this repository's: it lacks `TrimmablePackages`,
which is `plans/00008`'s and found nothing in DiffView on 2026-10-30, and the current script's
property check has not run over DiffView; that comes with its sync. The maintainer chose to close
the step now rather than after the sync. From 2026-11-04 to 2026-11-06 this file and two notes to
DiffView's session listed the key as a gap, read from the rows above without checking them against
`plans/00008`; DiffView's session caught it. Its sync followed the same day: `main` at `0ca1d54`
carries this repository's script, blob `7be1c18`, and `conventions` passed in run `42273505615`.

⛔ **FileServer's library is analyzer-clean when marked, and marking it breaks its consumers.** With
its three `MapGet(string, Delegate)` calls moved to `RequestDelegate` handlers, the trim analyzer and
an ILLink pass both report nothing in it. But a consumer publishing with `TrimMode=partial` then
trims the library, keeps each compiled Razor view type without its constructor, and every listing
and Markdown page answers 500 (`Views_FileServer_Directory does not have a default constructor`):
measured on a self-contained trimmed publish, against 200s from the same publish unmarked. MVC
creates views by reflection no analysis sees. An embedded `ILLink.Descriptors.xml` preserving
`AspNetCoreGeneratedDocument` restored all three pages, but holding that would need a trimmed-publish
job in FileServer's CI, and the library pulls in MVC, which Microsoft does not support trimming, so
the mark would buy consumers little. **Not marked**; the experiment was discarded. The same blind
spot as compiled XAML: a Razor library's trim analysis is a trimmed publish that serves a page, not
a build.

**Removing `EnableTrimAnalyzer` is not a defect, so it cannot be planted.** The SDK turns the
analyzer on whenever `IsTrimmable` is true: with the line removed it still evaluates `true`, and the
first planted defect of that shape survived for that reason. Planting it as `false` is caught.

⛔ **None of the family commits for `plans/00004` updated their repository's `PROGRESS.md`**, 22
commits across six repositories, although each repository's `AGENTS.md` asks for it in the same
change. Found in step 7. AppServices `d9f3312`, ScopedEditors `05ed128`, AutoVersioning `59eecc5`
and FileServer `5d04f8a` record them after the fact, FileServer's with why its library is not marked
trimmable; AssemblyQuality's step 7 commit records its own. XamlQuality's list takes only what a
consumer can see, so its commits stay out, and FileServer's `CHANGELOG.md` takes only what a user
would notice, which none of these is: the Docker break arrived and left between two releases.

⛔ **Step 2 misreported DiffView's READMEs, and decision 5's rule changes because of it.** The
measurement flagged `PackageReadmeFile` on all three of DiffView's packable projects, and this was
reported as "no README". In fact `DiffView.Avalonia` and `DiffView.Core` deliberately pack
`docs/hosting-diffview.md`, a hosting guide, as their README; the rule compared the value with
`README.md` literally, so a different name read as a miss. Only the `ThemeAudit` tool packs none.
Found in step 6 when a pack showed both. **Decided 2026-09-24** (maintainer): the rule is that a
library or tool packs a README under any name, since its purpose is that nuget.org shows one;
`dotnet pack` already fails with `NU5039` when the named file is missing. `PropsTests` pins both
sides, and a planted defect in the rule was caught.

**Decision 3 is moot for DiffView: it has no project left without a README.** Its `ThemeAudit` tool,
the one packable project that packed none, moved to XamlQuality in DiffView#1, merged by DiffView's
session. There, as `XamlQuality.ThemeAudit`, it evaluates `PackageReadmeFile` to `README.md`, and
XamlQuality's `check --offline` at `006745b` reports no property FAIL. DiffView gets no README change.

**DiffView#3 conflicted with the move, and was brought up to date by a merge, not a rebase.** Both
touched the Tooling group in `Directory.Packages.props`. The resolution keeps `main`'s entries with
AutoVersioning at `2026.3.916` and drops `System.CommandLine`, which only `ThemeAudit` used
(`603896c`). A force-push of rebased branches was refused by this session's permission check, so both
DiffView pull requests carry a merge commit from `main` instead.

**FileServer's `Dockerfile.bundle` has the restore fix but no build proves it.** CI builds only the
main `Dockerfile`, which failed with `NU1015` until `762cdd9`; the bundle's Dockerfile got the same
line, unbuilt, since Docker's engine was not running on this machine.


⛔ **The plan's premise about AutoVersioning is false, and it came from this session.** `00004`'s
"What the family looks like today" says AutoVersioning's package `Build.props` in `2026.3.819` and
`2026.3.914` sets `IsContinuousIntegration`, and decision 10 builds on it. It does not: the line is
inside an XML comment in that file, setup advice for consumers, and a text search matched it. The
package only declared the property compiler-visible. So each repository's own line was the only
thing setting it, and step 1's removal alone removed it; the `2026.3.916` pins it added are harmless
and now required by the baseline. Found in step 3, when a test built on the premise failed.

**Step 3's restore is kept but not proven by a test.** Decision 1's reason was exactly that false
premise. A restore is still needed in general, since any package's build props could set a
property the rules read, but no fixture here has such a package, so no test fails without it.

⛔ **A test that asserts only absence passes on a script that never ran.** A planted defect written
as `if (false)` failed to compile under warnings-as-errors, and
`A_conforming_repository_has_no_property_finding`, which only asserted no `FAIL props` line, still
passed. It now requires the "projects evaluated" line too. Each planted defect was then also
compiled and run on its own, so a catch cannot come from a build failure.


**FileServer pinned AutoVersioning `2026.2.522`, not `2026.3.914`.** The plan's table and step 1 say
`.914`; the pin was in two csproj files, since FileServer has no `Directory.Packages.props`. A survey
script that errored on FileServer printed the previous repository's value. Both files now pin
`2026.3.916`, and FileServer's build, 159 tests and sample build passed on it.

⛔ **Verifying the removal locally would have proved nothing without `GITHUB_ACTIONS=true`.** The
property is `$(GITHUB_ACTIONS)`, empty on a developer machine, so it evaluates empty whether or not
anything sets it. Each repository was first evaluated untouched with the variable set, and gave
`'true'`; only then did "empty after the change" mean something. Step 2's measurement and step 3's
check must set it the same way, or neither can fail on this property.

**DiffView's local run has 33 failing tests, identical with and without the change**, compared
test by test on the same worktree: rendering snapshots on this machine and the theme-audit report
test that also fails its CI. None is caused by step 1. DiffView#3 merges when its `main` is green,
which is DiffView's session's work. Its build also fetches reference checkouts during the build
(`scripts/fetch-reference.cs`), which failed once in a fresh worktree and succeeded when run directly.

## `plans/00005` — app templates

[`plans/00005`](plans/00005-app-templates.md), approved 2026-09-24 (`886f107`) and frozen.

**Decided 2026-09-25** (maintainer, asked during step 2): **the `nuget` topic is required only
where `packages.push` names an id**; `csharp` and `dotnet` stay required everywhere. A generated app
failed the conventions on `"topics" lacks "nuget"` although it publishes no package, and every app,
site or API would have. `repo-conventions.cs` changes with `docs/repository-conventions.md`, and
every family repository takes the new copy after it merges.

**Decided 2026-09-25** (maintainer): **`2026.3.925` ships `bbavalonia`**, ahead of steps 5 and 6,
since the merge landed an hour before the scheduled release. `verify-release` covering it and
the package README describing it follow in a later release.

The family took the new script copy the same morning, each with its `PROGRESS.md` entry:
AppServices `118dacc`, ScopedEditors `c1a26bd`, AssemblyQuality `bdd4bef`, AutoVersioning
`ca38307`, FileServer `7205fc5`, XamlQuality `35a94bf` (script only: its list takes what a
consumer sees), and DiffView on #2 (`e5f1203`).

| Step | State | Notes |
|---|---|---|
| 1 · Wait for `00004`'s script | **done** | `00004` step 5 was done on 2026-09-24 |
| 2 · `bbavalonia` from ClaudeForge | **done**, merged in #6 as `fb6961a`, `f5f7871`, `4e63eca`, admin-merged green by the maintainer's word | Generated from the PACKED template as `Notebook`: builds with warnings as errors, 14 of 14 tests pass, `check --offline` fails only on the empty description and the markers, a trimmed publish for linux-x64 matches the 7-warning baseline, and a trimmed single-file win-x64 binary run with `--smoke` exits 0 in about 2 s. All six runtime identifiers publish from one Windows machine with the same 7 warnings, all in `Avalonia.DesignerSupport`. 9 planted defects, each caught: an unnamed button (XQ1002) or Expander (XQ1001), the Semi theme removed, the name box unbound, the view model's trim dropped, the app made packable, a defaulted `CancellationToken` (AQ1001), and the baseline changed in each direction |
| 3 · `bbweb` from bleedink.com and FileServer | **done**, merged in #7 | Generated from the PACKED template as `Gallery`, both variants: build with warnings as errors, 10 of 10 tests without `--blazor` and 13 of 13 with it, `check --offline` failing only on the description and the markers. A self-contained single-file win-x64 publish with `-p:Version=2026.3.920` serves `/healthz` (`ok`), `/version` (`2026.3.920`, its build stamp, the commit), the home page (with the counter prerendered when `--blazor`), the stylesheet and a 404. The container image of each variant, built on Docker 29.8.0 as CI's `container` job builds it, serves `/healthz`, the home page and `/version` (`1.0.0`, the build stamp, the commit passed in) and runs as uid 1654, `app`. 9 planted defects, each caught: `/healthz` changed, `/version` reading the informational version, the exception handler removed, static assets unmapped, status pages not re-executed, the site packable, and with `--blazor` the hub unmapped, the circuit script dropped and the component rendered static |
| 4 · `bbapi` from `bbweb` | **done**, merged in #8 | Generated from the PACKED template as `Catalog`: builds with warnings as errors and the AOT analyser, 11 of 11 tests pass, `check --offline` fails only on the description and the markers. A native linux-x64 build, compiled in the SDK's AOT image, runs in a 35.3 MB chiseled image as `app` and answers `/healthz`, `/version`, a greeting and the OpenAPI document. A native win-x64 build, 11.8 MB, answers the same in about 0.75 s from process start, at 23.5 MB working set, with 400 and 404 as problem details. 9 planted defects, each caught, the last, a type missing from the JSON context, by the tests and by the native container |
| 5 · `verify-release` covers every template | **done**, merged in #9 as `f6b8cf4`, admin-merged green by the maintainer's word | Five cases, each generated from the packed package into a template hive of the run's own: `bbpkg` (12 tests, packed and guarded), `bbavalonia` (15), `bbweb` (10), `bbweb --blazor` and `bbapi`, each building with warnings as errors, passing its tests and `check --offline` with only the description and 8 markers. The package must hold exactly the templates on disk, and those exactly the script's cases. 3 planted defects, each caught and naming only its own case: a type error in `Counter.razor` (only `bbweb --blazor` fails; the plain variant excludes it), `bbapi`'s `Dockerfile` deleted, and a fifth template with no case. The global registration's timestamp is unchanged by the run |
| 6 · Document the templates, and release | **done**: `2026.3.928` published 2026-09-28 from `af909cf` and verified from the feed | The preflight logged in; the tag's run published; nuget.org lists `2026.3.928`; installed from nuget.org, `dotnet new list` shows all four templates, and `verify-release --published 2026.3.928` passed, all five generated repositories building, passing their tests and publishing for win-x64. `plans/00005` is complete. On the same day the maintainer had the repository's GitHub template flag turned off (`isTemplate: false`), since that route copied the template factory rather than generating anything; plans/00001's "shipped two ways" is drift, recorded here. The package README, its nuget.org description and tags, and `docs/repository-conventions.md` describe all four templates. The README no longer offers `gh repo create --template`: this repository is the GitHub template, so that copies the packaging project and every template rather than generating a `bbpkg` repository. The release is `v2026.3.926`, since `2026.3.925` is taken and one release per calendar day stands |

### Drift from `plans/00005`

**The plan's premise about ClaudeForge's tests is wrong: they are xUnit v3, not MSTest.** Decision 4
contrasts the two; it changes nothing, since the template follows AppServices and ScopedEditors,
which run headless on xUnit v3 through `HeadlessUnitTestSession` exactly as ClaudeForge does.

**ClaudeForge holds no trim-warning baseline.** It gates on zero warnings through warnings as
errors. Decision 5 asks for a baseline "as ScopedEditors' `trimcheck/` does", so the template follows
ScopedEditors: `ILLinkTreatWarningsAsErrors` off, the compiler's warnings still errors, and
`scripts/check-trim-warnings.cs` comparing the set in both directions, in CI's `trim` job and for
every platform in the release. The baseline is the app's own publish, not a separate `trimcheck/`
project, since an app's publish is the thing that ships.

**ClaudeForge takes Semi through ScopedEditors' theme bundle**, not a `SemiTheme` of its own, and
references a Fluent theme it never uses. The template references `Semi.Avalonia` directly, with its
locale fixed to `en-US`, and nothing else.

**ClaudeForge names controls with `AutomationProperties.Name` only.** Decision 4 asks for every
interactive control "named for automation"; the template sets `AutomationId` as well, and its window
test finds each control by it.

**`bbavalonia` has no pack job and no `assert-packages.cs`.** Decision 2 asks for the two-list guard
with an empty `packages.push`; the guard that runs on every commit, `PackagingTests`, is there and
allows zero packable projects. The pack job's `assert-packages.cs` fails on a pack that produces
nothing, by design, so an app cannot run it. Adding a library brings both over, as the generated
`AGENTS.md` says.

**`--smoke` is not in the plan.** Step 2's "runs and exits cleanly" needs a GUI app to exit on its
own; `--smoke` opens the main window and exits 0 once it has opened.

**The generated documents reuse the `<!-- bbpkg:` marker.** The conventions check knows one marker;
a marker per template would change the script in every family repository for a name.

**Only the executable is archived for release.** A win-x64 publish also leaves the native
libraries' `.pdb` files beside it, about 100 MB, which ClaudeForge strips with a target of its own.

⛔ **Every template's local builds recorded no version, and `bbavalonia` shipped showing "Built with
♥" as its version.** Found in step 3, when `/version` answered `{"version":"Built with ♥"}` and a test
asserting only "not empty" passed on it. Two defects, one inherited from `bbpkg`:
- AutoVersioning puts `Built with ♥ <commit>` in `AssemblyInformationalVersion`, by design; the
  release version is `[AssemblyMetadata("PublicVersion")]`. `bbavalonia`'s About panel read the
  informational version, and so does bleedink.com's `/version`.
- `Directory.Build.props` defaulted `PublicVersion` to `$(Version)` before the SDK gives `Version`
  its default, so it was empty on every local build, though `bbpkg`'s comment said "reads 1.0.0".
  Measured: `""` from the props file, `1.0.0` from a `Directory.Build.targets`, and `-p:Version=`
  wins in both. A release, which passes `-p:Version=` globally, was never affected.

All three templates now default `PublicVersion` in `Directory.Build.targets`, on `verify-release`'s
required list; `bbavalonia` and `bbweb` read the metadata; and each has a test asserting the version's
SHAPE, which a planted return to the informational version fails. The repositories generated from
`bbpkg` before this carry the early default, harmless to their packages; bleedink.com's `/version` is
that site's own to fix.

**bleedink.com's Blazor is the pre-.NET 8 model**: `AddServerSideBlazor`, `MapBlazorHub`,
`blazor.server.js` and the Component Tag Helper, and it embeds no interactive component, only a
router. Decision 6 says "as bleedink.com does", so `bbweb --blazor` uses the same model and adds one
component, a counter, tested over HTTP as bleedink.com tests its circuit: prerendered markup, the
script served, the hub negotiating.

**bleedink.com is hosted by IIS; `bbweb` is Kestrel.** Left out: its garbage-collector settings for a
CPU-capped pool, `/diag`, `web.config`, ReadyToRun for cold starts after idle shutdown, and the
publish checks for in-process hosting. Added, since IIS no longer terminates TLS in front of it:
forwarded headers, trusting loopback proxies only.

**The container image was proven locally, not by a generated repository's CI.** Docker Desktop's
engine was first down and WSL has none; the maintainer brought it up, and both variants' images
built and served, as the step row says. CI's `container` job itself first runs in a generated
repository. The image leaves out FileServer's `HEALTHCHECK`, which needs curl installed in the runtime
image and passed only because `curl -f` follows a redirect as success; CI requests `/healthz` from
outside instead.

**FileServer's release passes `-p:ReadyToRun=true`**, which is not the SDK's property
(`PublishReadyToRun`), so its binaries are probably not ReadyToRun. FileServer's own to fix; found by
this step's survey.

⛔ **A type missing from `bbapi`'s JSON context passes the build and every JIT test, and the native
API answers it with a 500.** Measured: `Greeting` left out of `ApiJson` built clean with warnings
as errors and the AOT analyser, and all 11 tests passed, because the test host falls back to
reflection. The first drafts of the generated documents said the analyser "catches most misses";
it caught none. The test project now sets `JsonSerializerIsReflectionEnabledByDefault` to `false`,
as the native binary has it: the same defect then fails two tests, and still 500s in the native
container, which CI's `container` job requests. The documents say what was measured.

**The release's native matrix is unexercised.** Native AOT has no cross-OS publish, so each runtime
identifier builds on a runner of its operating system: `ubuntu-24.04-arm` for linux-arm64, and
win-arm64 and osx-x64 cross-architecture on `windows-latest` and `macos-latest`. Proven here:
linux-x64 in Docker and win-x64 natively. On this machine the Windows publish needed the Visual
Studio Installer folder on `PATH`: the AOT compiler finds MSVC through `vswhere.exe` by its full
path, but the install's `VsDevCmd.bat` then calls `vswhere.exe` by name from the Installer folder,
which fails where `NoDefaultCurrentDirectoryInExePath` is set, as it is in an agent shell. Found in
step 5; GitHub's Windows runners carry it on `PATH`.

**`bbapi`'s image is chiseled**: no shell, so CI reads the image's configured user rather than
running `id` in the container, and no ICU, so the project sets `InvariantGlobalization`.

**`verify-release` publishes one runtime identifier of each app: the machine's own**, not a fixed
one, since native AOT has no cross-OS publish. `bbavalonia` publishes trimmed and is held to its
warning baseline by its own `check-trim-warnings.cs`; `bbweb` in both variants publishes
self-contained single-file, and `bbapi` natively, and each is started from its publish folder and
must answer `/healthz` with `ok` and `/version` with the version passed to the publish. Step 5 first
merged without it (#9), on the claim that the native toolchain would be needed on every machine;
this machine had it, and the maintainer asked for decision 9 as written. `bbavalonia` is not run: a
GUI app needs a display, and its `--smoke` run stays in the manual checks. Measured on win-x64: 7
trim warnings, as the baseline; the two sites answer in about 0.7 s and the native API in 0.6 s.

⛔ **`verify-release` emptied the maintainer's global template registration.** It uninstalled
`Bennewitz.Ninja.Templates` before and after every run, and so did the step 2–4 scratch scripts; on
2026-09-25 `dotnet new list bb` found nothing until the maintainer reinstalled `2026.3.925`. Step 5
installs into `--debug:custom-hive` under the run's scratch directory and uninstalls nothing.


⛔ **The first push of step 2 failed this repository's own `conventions` job.** `repository.json`
listed only `templates/bbpkg` as shipped content, so the check read `bbavalonia`'s markers as this
repository's unfinished documents and evaluated its projects as this repository's. The step's
verification ran the GENERATED repository's check, never this one's. `templates/bbavalonia` is now
content, and `TemplateCopiesTests.Every_template_is_declared_shipped_content` fails for the next
template that is not, which a planted removal confirmed.

## `plans/00006` — solution-wide friend grants

[`plans/00006`](plans/00006-solution-friend-grants.md), approved 2026-09-28 (`e19966c`) and frozen.
Asked for by AssemblyQuality on the maintainer's decision of that day. The draft went through three
review rounds (two by this session, one by an independent reviewer) and AssemblyQuality's own review
before approval. The maintainer confirmed directly the decisions first relayed by AssemblyQuality:
the cross-repository guard runs at the provider's release (decision 9), and a public assembly that
shares an unprefixed family name receiving its grants is an accepted, documented risk (decision 8).
The rollout's escape hatch is the per-project opt-out, with no repository-wide switch (decision 10).

| Step | State | Notes |
|---|---|---|
| 1 · The convention and the checker, in one change | **done** on `feat/friend-grants-convention` | `docs/repository-conventions.md` gains "Friend grants"; `repo-conventions.cs` gains `grants` and the checks, sharing one restore and evaluation with the property rules (`Projects.Evaluate`), now also run by `check --release`. `GrantsTests`, 26 cases since the review's fixes, over three real fixture repositories built on the shipped `Directory.Build.targets`: every one of the plan's fixtures, plus `grants` refusing `--repo`, string literals, the multi-targeted, listed, split and aliased grants, the `False` opt-out and the prefix note. 105 of 105 tests pass. ⛔ The pull request's first `conventions` run failed on this repository's own `GrantsTests.cs`: the source scan matched the attribute's text inside string literals. It now matches only at the start of a line, where an assembly attribute stands (`1c3d127`) |
| 2 · Every template links and ships both files | **done**, same branch | Each template's `Directory.Build.targets` links both files; each ships them, written by `grants --root templates/<t>` (`<Stem>`, `<Stem>.Tests`); both are on `verify-release`'s required list; each template's `AGENTS.md` names `grants`. Planted in a generated `bbpkg`: an `internal` member called from a planted test compiles and passes (13 of 13); with the library opted out, `CS0122` |
| 3 · `verify-release` covers the grant list | **done**, same branch | `verify-release` passes, every generated repository's offline check clean of grant findings; a stale list fails its check (`GrantsTests`) |
| 4 · This repository adopts it | **done**, same branch | A root `Directory.Build.targets`, the two files (`Templates.Tests` alone: the packaging project is a template), and the script copy. `check --offline` here conforms |
| 5 · `bbavalonia` calls BNAQ1005 | **done**, same branch | AssemblyQuality 2026.3.929; the allowed names are the two grant files' own. A generated `bbavalonia` passes 17 of 17; with a grant to `Nobody.Ships.This` planted in its source, BNAQ1005 fails, and so does its own conventions check |

✅ **Released as `Bennewitz.Ninja.Templates 2026.3.1001`**, 2026-10-01, tag `v2026.3.1001` at
`fb51c6c`, on the maintainer's word. It carries the friend grants with the review's fixes (#20, #22)
and `bbavalonia` on AssemblyQuality 2026.3.929 and XamlQuality 2026.3.928 (#13, #15, #17). Before the
tag: `verify-release` passed locally on `fb51c6c`, CI on `main` was green, and the blank-version
preflight logged in and pushed nothing. Verified from the feed rather than the green run: the
nuget.org flat-container lists `2026.3.1001`; the `.nupkg` downloaded from it carries 198 content
entries across the four templates, each with `AssemblyInfo.InternalsVisibleTo.cs` and its `External`
twin, and `bbavalonia` pins AssemblyQuality 2026.3.929 and XamlQuality 2026.3.928; and
`verify-release --published 2026.3.1001` installed it from nuget.org, and all five generated
repositories built, passed their tests and published for win-x64.

### Drift from `plans/00006`

**Steps 1–5 land in one pull request, not one each.** The checker the plan changes in step 1 is the
canonical copy, and this repository's `conventions` job fails when its own copy differs from it, so
step 4's copy must land with it; every generated repository runs the new checker inside
`verify-release`, so step 2's files must too. Step 5 joined once AssemblyQuality 2026.3.929 shipped
on the same day. Each step is its own commit in that request.

**The open question is settled: a file-based app does import `Directory.Build.targets`**, measured on
SDK 10.0.401 by a probe that compiled a linked file into `dotnet run --file app.cs`. It sets
`FileBasedProgram=true`, which the link now excludes, as decision 5 says.

**`check --release` did not evaluate projects before**, so the grant checks brought the evaluation to
the release preflight, as decision 3 requires; it runs only the grant checks there, not the property
rules.

⛔ **A review after the merge (2026-09-30, an independent reviewer and a trial adoption in AppServices)
found the checker wrong in real repositories, before any release shipped it.** Fixed on
`fix/friend-grants-review`, each case now a test that fails against the merged checker:
- **A multi-targeted project's own grants were invisible.** Its outer evaluation holds none of its own
  Compile items, nor an item conditioned on a framework, so `[assembly: InternalsVisibleTo]` in its
  source passed. TrueCourseCalculator's `Geo.Core` declares five; the check reported none. Each
  framework is now evaluated and the items combined; the trial now reports them.
- **The source scan missed real grants and failed on text.** A grant after another attribute in one
  section, one split across lines and one through a `using` alias all compiled and went unseen; a raw
  string whose line begins with the attribute's text failed, as CodeQuality's tests have one. The scan
  now reads code with comments and every literal stripped, the whole `[assembly: …]` section, aliases
  included; the CodeQuality trial reports only its real grant.
- **The opt-out was compared case-sensitively**, unlike MSBuild, so `False` unlinked the files and then
  failed the check. Now case-insensitive. The link is also limited to C# projects.
- **Decision 4's premise, "family assemblies are unprefixed", is false** for AutoVersioning, FileServer,
  Geo.Core, GeoHash and TrueCourseCalculator, so failing every prefixed External name would reject a
  correct grant to them. **Decided 2026-10-01** (maintainer): a prefixed name is a NOTE, never a
  failure, and the note shows how to silence it, with the exact line: end the grant's line with
  `// repo-conventions: assembly name`. A wrong name still fails the consumer's build with `CS0122`.
- **Duplicate internal types now collide (`CS0436`)**, reproduced with two multi-targeted projects each
  carrying a `NotNullWhenAttribute` polyfill. The checker cannot see it; the docs now say how to avoid
  it. The AppServices and TrueCourseCalculator trials built clean under warnings as errors.
- **Two of the plan's verifications are manual, not automated**: step 2's planted `internal` and its
  `CS0122` once opted out, and step 5's planted grant failing BNAQ1005. Both were run, as the step rows
  say; `verify-release` does not repeat them.

## `plans/00007` — a console template, and one entry point for every app

[`plans/00007`](plans/00007-console-template-and-entry-points.md), approved 2026-09-29 (`fc9aa19`) and
frozen. The maintainer chose its entry-point behaviours and the AppServices helper on 2026-09-28, and
on 2026-09-29 the exit codes 0/1/2/130 with 2 scoped to `bbconsole`, and a trimmed single-file
`bbconsole`. An independent review of the first draft found eight problems, all confirmed and fixed
before approval: among them, that `bbavalonia` has neither the `UnobservedTaskException` hook nor
stderr, as the draft had claimed, and that the helper must survive `WebApplicationFactory`.

| Step | State | Notes |
|---|---|---|
| 1 · AppServices ships the helper | **done** 2026-10-01 | `2026.4.1001`, tag `v2026.4.1001` at `03ebb64`, built in JanusMael/Bennewitz.Ninja.AppServices#8. Checked here, not taken on report: all five AppServices ids list `2026.4.1001` in the nuget.org flat-container, `.EntryPoint` among them, and the release run and the required `aot-linux` and `aot-windows` jobs are green on `03ebb64`. AppServices reports a warning-free native AOT publish on both, the probe's contract passing 18 of 18 on Linux, including real SIGINT and SIGTERM, and 14 on win-x64 with the 4 signal cases skipped |
| 2 · `bbconsole` and its `verify-release` case | **done** 2026-10-09 | `templates/bbconsole`, stem `CliStem`: one console project calling `AppMain.RunConsoleAsync`, an example command counting lines (`LineCount`), and `CommandLineTests`, which run the built executable as a child process: exit 0 with the count on stdout, `--version` printing `PublicVersion`, 2 with the usage for an unknown option and for no file, 1 with the report for a missing file, and 130 after SIGINT, skipped on Windows. Trimmed and single-file with ILLink's warnings as errors, no baseline; the release publishes six runtime identifiers from Linux; CI's `publish` job publishes linux-x64 and runs it. `verify-release` gains its case and a `Console` publish kind, which runs the published binary: `--version` must print exactly the published version, and an unknown option must exit 2 with the usage on stderr and nothing on stdout. Verified: 10 of 10 tests on Linux (WSL, SDK 10.0.401), 9 and the SIGINT skip on Windows; a trimmed linux-x64 publish with no warnings, 13 MB; `verify-release` passes, all six generated repositories, 244 package entries in five templates; 105 of 105 root tests. Canaried: `--version` changed to print the informational version fails the generated repository's own test (actual "Built with ♥"), and with that test silenced, fails `verify-release`'s check of the published binary |
| 3 · The other app templates call the helper | **done** 2026-10-09 | `bbweb` and `bbapi` build and run their host inside `AppMain.RunHostAsync`, send every log line to stderr (`LogToStandardErrorThreshold`) and dispose the app on exit; both take `AppServices.EntryPoint 2026.4.1001`. `bbavalonia` calls `AppMain.RunDesktop` with `AvaloniaDiagnostics.EntryPointOptions()` and configures logging inside the run, on `AppServices.Avalonia 2026.4.1001`. `verify-release` now runs `--version` on every published app, which must print exactly the published version, and publishes each app once more with its `Program.cs` replaced, in the scratch copy only, by one that throws inside the entry point: it must exit 1 with the fatal report naming the failure on stderr, and for `bbavalonia` in its log file too. Verified: `verify-release` passes, every existing test passing (the web ones through `WebApplicationFactory`), `bbavalonia`'s trim baseline unchanged at 7. Canaried in one run, every other case still passing: `bbapi` calling its host without `AppMain` fails the `--version` check (the API took `--version` as configuration and served until killed at 60 s), and a planted throw outside `AppMain` fails the exit-1 check (the runtime's own code, -532462766) |
| 4 · Documents, and a release | **done**: documents 2026-10-09; released as `2026.4.1022` on 2026-10-22 (its section below) | The package README names `bbconsole` with an example and the shared entry point; the package description and tags name it; `docs/repository-conventions.md` lists it in both template lists. The root `AGENTS.md` no longer describes only `bbpkg`, nor a GitHub template repository, which this stopped being on 2026-09-28 |

### Drift from `plans/00007`

**Decision 9's exit-1 case is a missing file, not a test-only argument.** The example command
counts lines, so a path that does not exist is a real failure it does not handle:
`FileNotFoundException` escapes and the entry point reports it and exits 1. A flag that exists only for
tests would ship in every generated app.

⛔ **A read from standard input never saw Ctrl+C, and only Linux showed it.** `Console.In` is a
synchronised reader whose `ReadLineAsync` runs synchronously, so the work blocked inside the read and
`WaitAsync` on the token was never reached: measured in WSL, the app was still waiting 5 s after
SIGINT, and the test timed out at 30 s. On Windows the test is skipped, so a Windows run alone passes.
Standard input is now read on a thread of its own, and the wait for it observes the token: exit 130,
and the test passes. ⓘ The harness has a trap of its own: a non-interactive bash starts a background
job with SIGINT ignored, so a by-hand reproduction needs `set -m`.

**CI's job that publishes and runs the binary is `publish`**, a required check beside `build` and
`conventions`; `bbavalonia`'s equivalent is `trim`, which holds a baseline this template does not have.

**Step 3's planted failure for `bbavalonia` does not use the package's own `OnFatal`.**
`EntryPointOptions()` logs the failure and then opens the native fatal-error dialog, which blocks until
someone dismisses it, so an unattended `verify-release` would never end. Its replacement keeps the
package's `FlushLog` and `OnUnobservedTaskException` and logs the failure without the dialog; the log
file, written by the trimmed binary's own Serilog pipeline, is what the check reads. The dialog itself is
verified by nobody.

**`verify-release` also runs `bbconsole`'s planted failure and every app's `--version`**, beyond the
three templates step 3 names: the check costs one publish per app, and it is the only place a published
`bbweb`, `bbapi` or `bbavalonia` is asked for its version.

⚠ **`bbavalonia`'s BNAQ1002 test inspected nothing once its entry point moved.** The rule was limited
to Serilog, and the app referenced Serilog only through `Log.Fatal` and `Log.CloseAndFlush` in
`Program.cs`, which the package now calls. With no candidate the test fails by design ("inspected
nothing, so it proved nothing"), and it did. The rule now covers `Bennewitz.Ninja.AppServices` too,
which the app references directly, so the entry point's options and the diagnostics types are held out
of its public surface.

⛔ **Decision 3's reason and step 3's verification are wrong about `WebApplicationFactory`.** Found
by AppServices on 2026-09-30 in the .NET 10 sources: `WebApplicationFactory` resolves the entry point
with `stopApplication: false` (aspnetcore `release/10.0`,
`src/Mvc/Mvc.Testing/src/WebApplicationFactory.cs:288-292`), so it never throws
`HostAbortedException`; the entry point runs until the factory is disposed.
`HostFactoryResolver` throws it only when stopping the application, the default the design-time tools
take (`dotnet ef`, build-time OpenAPI) (runtime `release/10.0`, `HostFactoryResolver.cs:64`, `:340`).
So:
- the helper must still re-throw `HostAbortedException`, but for the design-time tools, not the test
  host; it matches the type by its short name, as the resolver catches it (`:249`), since the
  resolver throws a private type of that name when the public one does not load (`:353-364`);
- step 3's "the existing web tests still pass, which proves `HostAbortedException` is not reported as
  fatal" cannot fail. What proves it is a resolution that stops the application: a test that listens
  on the `Microsoft.Extensions.Hosting` diagnostic source and throws the public
  `HostAbortedException` on its `HostBuilt` event, as the resolver does (`:221`, `:317`, `:336`).
  `Microsoft.Extensions.HostFactoryResolver.Sources` is not on nuget.org. AppServices' own plan now
  carries that test; step 3 relies on it, and the existing web tests prove only that the helper does
  not break the test host.

**Decision 1(a) and decision 3 conflict for a crash on another thread.** 1(a) says any unhandled
exception returns 1; 3 says the helper never calls `Environment.Exit`. An exception on a thread other
than the one running `Main` terminates the process through the runtime, with the runtime's own exit
code, and only `Environment.Exit` could turn that into 1. AppServices' approved plan (its
`plans/00001`, 2026-09-30) keeps decision 3: such a crash is reported as fatal on stderr and the log is
flushed from the terminating `UnhandledException` hook, but the exit code is the runtime's. An
exception on the entry point's own thread still returns 1.

**AppServices' helper is approved** (2026-09-30): `Bennewitz.Ninja.AppServices.EntryPoint`, with
`AppMain.RunConsoleAsync`, `RunHostAsync` and `RunDesktop`, `AppMainOptions` (`Usage`, `FlushLog`,
`OnFatal`, `OnUnobservedTaskException`), `UsageException`, and `AvaloniaDiagnostics.EntryPointOptions()`
for `bbavalonia`. `FlushLog` also runs on `ProcessExit` (SIGTERM). Its native AOT measurement is a
required CI job on linux-x64 and win-x64. Step 1 is done once it is released and verified.

**As released (`2026.4.1001`), the API steps 2 and 3 call**, namespace
`Bennewitz.Ninja.AppServices.EntryPoint`, referencing nothing but the framework:
`AppMain.RunConsoleAsync(Assembly, string[], Func<string[], CancellationToken, Task<int>>, AppMainOptions?)`,
`RunHostAsync(Assembly, string[], Func<string[], Task>, AppMainOptions?)` and
`RunDesktop(Assembly, string[], Func<string[], int>, AppMainOptions?)`. `bbavalonia` takes
`AvaloniaDiagnostics.EntryPointOptions()` from `Bennewitz.Ninja.AppServices.Avalonia`
(namespace `Bennewitz.Ninja.AppServices.AvaloniaUI`). `--version` as the only argument prints
`[AssemblyMetadata("PublicVersion")]` and exits 0, or 1 if it is missing.

⛔ **SIGTERM is not `ProcessExit` on Linux.** AppServices measured that .NET 10 raises no `ProcessExit`
on SIGTERM there, so its plan's premise, and this plan's "`FlushLog` also runs on `ProcessExit`
(SIGTERM)" above, were wrong. As released, a console or desktop run registers a SIGTERM
`PosixSignalRegistration` that flushes the log and lets the signal end the process (exit code 143); a
web run relies on its host's own SIGTERM handling. A run flushes once, so an app that handles SIGTERM
itself, such as a generic host, belongs in `RunHostAsync`, not inside `RunConsoleAsync`.

## `plans/00008` — the trimming enforcement

[`plans/00008`](plans/00008-trimming-enforcement.md), approved 2026-10-09 and frozen. The maintainer
chose, through `choices`, each of the decisions that could have gone another way: all four properties
make a repository a trimming one, a repository that does not trim gets no finding at all, and the
`"trimming"` key is retired with a NOTE where it remains. Side 2 is XamlQuality's, which was told the
plan is unblocked the same day.

| Step | State | Notes |
|---|---|---|
| 1 · The predicate, the library rule and the retired key's NOTE, with the documentation | **done** 2026-10-22 | `Trimming.Trims` and `Trimming.Reasons` in the canonical script, over the four properties, now in `Projects.Names`. The rule is `Trimming` among the library rules, so its exemption and the stale-exemption NOTE come from the shared path; the FAIL names up to three projects that make the repository trim. `TrimmingRequired` is gone, and `"trimming"` present is a `repository.json` NOTE. `PropsTests` gains three runs over a `Directory.Build.props` that sets no trimming property: one trimming through nothing, one through an app's `PublishTrimmed`, one through `PublishAot`. Six new tests, each failing against the previous script while the other 17 pass; 23 of 23 with the new one, 112 of 112 root tests. This repository's own `check` conforms |
| 2 · The templates drop `"trimming"` | **done** 2026-10-22 | All five templates' `repository.json`. `ConventionsWorkflowTests.The_template_requires_trimming` becomes `No_template_ships_the_retired_trimming_key`, over every template. `verify-release` passes, every generated repository's offline check showing only the intended gaps. Canaried with `IsTrimmable` removed from `bbpkg`'s `src/Directory.Build.props`: `verify-release` fails on `bbpkg` alone, and the generated repository's own `check --offline`, with no `"trimming"` key, fails `Widget (library): is not trimmable, and the repository trims (Widget: EnableTrimAnalyzer)` |
| 3 · Side 2, behind the same predicate | **done** 2026-10-30 | Written here, not by XamlQuality: below. `TrimmablePackages`, a rule for libraries and apps, run only when `Trimming.Trims`. It reads `ProjectAssetsFile`, now among the evaluated properties, and each `Bennewitz.Ninja.*` package's runtime assemblies in it, transitive ones included, for `[AssemblyMetadata("IsTrimmable", "True")]`, with System.Reflection.Metadata, loading nothing; the FAIL names each package with its version. `PropsTests` gains two runs over the same six projects from nuget.org, one trimming and one not; seven new tests, the three of new behaviour failing against the previous script; 203 of 203 root tests, this repository's `check` conforms, and `verify-release` passes. Measured on every family repository's `main` with a `packages.push`, and DiffView: no finding, since only test projects there take a family package that adds an assembly |

### Drift from `plans/00008`

- **A `Trimming` exemption in a repository that does not trim is reported as no longer needed.** The plan
  says only that a stale exemption is still reported; with nothing to exempt from, the exemption is
  stale too. It is a NOTE about the exemption, not a trimming finding about a library.
- **Step 2's canary fails `verify-release` earlier than the plan says.** The plan expects the generated
  `bbpkg`'s trimming FAIL; the generated repository's own `TrimmableTests` fails first, at its test
  step, so the conventions step never runs. The FAIL was shown instead by running that repository's
  `check --offline` on the tree `--keep` left. Two guards for one loss, and the earlier one wins.
- **Side 2 was written here, on 2026-10-30, not sent by XamlQuality.** Nobody held the patch, and the
  maintainer chose to have it written from this session. The plan left its design to XamlQuality;
  the design of 2026-10-10 is what was built, and three choices it did not make were made here:
  - *Libraries' and apps' graphs only.* A test runs untrimmed, a tool on the installed framework and
    an analyzer in the compiler, as decision 3 says of a repository's own projects; Inspections
    records that XamlQuality, used only from tests, owes nothing.
  - *A package that adds no runtime assembly is not read*: AutoVersioning, an analyzer, a
    source-only package. There is nothing of it to trim.
  - *A `TrimmablePackages` exemption*, per project with its reason, as every property rule has; a
    stale one is a NOTE.
- **Inspections' `XamlQuality` exemption does not go with side 2.** Its `PROGRESS.md` says the
  `Trimming` exemption on its own library goes "when side 2 lands for it", but side 2 checks what a
  project takes, not the repository's own libraries, which side 1 still holds to `IsTrimmable`.

⚠ **A script canary must touch the file it swaps in.** `Copy-Item` keeps the source's timestamp, and
`dotnet run --file` then reused its cached build of the newer script: the first canary of step 1 passed
all 23 tests against the previous script. With the copy's `LastWriteTime` set to now, the six new tests
failed as they should.

## Symbols in both configurations — outside the plans

Asked for by the maintainer on 2026-10-09: every template generates or embeds PDBs in Debug and in
Release. Every template's `Directory.Build.props` already did, `portable` in Debug and `embedded` in
Release, with no project overriding it. Two gaps were closed:

- **`bbapi`'s native symbols were thrown away at every release.** A native binary's symbols are files of
  their own (`.pdb` on Windows, `.dbg` on Linux, the `.dSYM` bundle on macOS), and the release archived
  only the executable and its settings. They are now a second asset per runtime identifier,
  `ApiStem-<version>-<rid>-symbols`, named in the release like the binary; a missing one fails the
  release. `verify-release` asserts the native publish writes this platform's file.
- **The conventions held only libraries and tools to symbols, and only in Release.** `DebugType` is now
  `embedded` in Release for every project but a template package, and a new rule, `DebugSymbols`, reads
  a second, Debug evaluation and requires `portable` or `embedded`. `PropsTests` gains an app without
  Release symbols and a library without Debug symbols; both fail against the previous script, and
  every other case is unchanged (18 of 18).

⚠ **`DebugSymbols` does not decide whether symbols are emitted; `DebugType` does.** Measured on SDK
10.0.401: with `DebugType` `embedded`, Release evaluates `DebugSymbols` to `false` by default and the PDB
is embedded all the same. The first version of the rule also required `DebugSymbols` not to be `false`,
and failed every correct project in the fixtures. The rule is named `DebugSymbols` for what it protects;
it reads `DebugType`.

## No package glob in a release — outside the plans

The maintainer's decision of 2026-10-09: a release never publishes a `*.nupkg` glob, and the
conventions check fails it, not merely notes it. Until now only this repository's own two release
workflows were held to it, by `PackagingTests`; every family repository now is, through `check`.

`Workflows.CheckPublishing` fails a `.nupkg` or `.snupkg` path holding `*` or `?` anywhere in a
workflow that publishes (`nuget push`, `gh release create` or `upload`, `action-gh-release`), at every
depth including `--release`, so the preflight stops the publish. It reads the whole workflow because
the family's globs sit on continued or folded lines apart from their command. A workflow that
publishes nothing may glob, and comments are skipped. Documented as its own section of
`docs/repository-conventions.md`.

`RepoConventionsTests` gains three: AutoVersioning's former release (both globs, at release depth),
Geo.Core's folded `run: >` shape, and a passing case of exact files per id, a glob in a commented line
and one in a workflow that only lists packages. The two failing cases fail against the previous
script. The passing case was proven by two planted over-reaches, each caught by it alone: comments
read as code, and every workflow treated as publishing. 30 of 30 in the class.

⚠ **A planted mutant must still compile.** The first version of the second mutant, `if (false)`, is
unreachable code, an error under warnings-as-errors, so the script never built and 29 of 30 tests
failed for that reason alone. `line.Length >= 0` in place of the publishing match compiles and
failed only the passing case.

Who it reaches today, read from GitHub on 2026-10-22: no family repository. AutoVersioning dropped its
glob that day (its `aa0b9bd`, PR #5), and FileServer already had; a stale local checkout of either
still shows one. TrueCourseCalculator, Geo.Core and GeoHash glob, but are local-only and carry no
script.

## Markdown checked out as LF — outside the plans

DiffView's request of 2026-11-01, on the maintainer's agreement of 2026-10-30 that agent-facing
markdown is LF, placed next by the maintainer on 2026-11-03. On a Windows git with `core.autocrlf`
true, a repository without an `eol=lf` rule checks its markdown out as CRLF: the maintainer's global
`CLAUDE.md` was CRLF on all 528 of its lines (DiffView, measured 2026-10-30).

`LineEndings.Check` reads the root `.gitattributes` as git does, for `README.md` and
`docs/guide.md`, and fails when either is not `eol=lf`: a missing file, a pattern anchored to the
root alone, a later `eol=crlf`, or `-text`. It runs in `check` and `check --offline`, not at
`--release` depth, so a publish is not stopped for it. Documented as its own section of
`docs/repository-conventions.md`, with a row in the table of what every repository carries and a
step in bringing one in.

`apply` does not write it, as DiffView asked: `apply` writes GitHub's settings through the API and
never commits a file, so the finding names the line to add and the fix goes in a pull request.

**Measured against git, 2026-11-03.** The check's verdict matched `git check-attr text eol` for both
probes in all eight family checkouts at `main`. Seven conform, with `* text=auto eol=lf`, which a
later `*.md text` does not undo, or FileServer's `*.md text eol=lf`; **AutoVersioning has no
`.gitattributes` at all** and fails. The tests' eight cases are git's verdicts on the same text, and
the four failing ones and the missing file each fail against the script without the check.

Released in `2026.4.1103`, and the family synced to it the same day; AutoVersioning's sync added the
file (that release's section).

## Two threading rules in every repository — outside the plans

The maintainer's decision of 2026-11-03, after Inspections measured
`Microsoft.VisualStudio.Threading.Analyzers` on DiffView, the family's most async code: 49 sites and
no defect, and `VSTHRD101` and `VSTHRD110` silent. The family takes the package for those two alone:
`VSTHRD101`, an async lambda given where a void delegate is expected, which makes it async void and
ends the process on a throw, and `VSTHRD110`, a task nobody awaits, whose failure is lost. Both are
the ground Inspections' plan 00005 left to this package.

Every template, and this repository, references `18.12.1`, the newest stable, privately, in
`Directory.Packages.props` and `Directory.Build.props`; `NoWarn` turns off the other 27 of the 29
rules the package carries, read from its DLLs: the `JoinableTaskFactory` rules and the style ones. The
two left are warnings, so errors under the family's warnings-as-errors.

**Proven:** a probe built in this repository's tests, then deleted, failed with `VSTHRD101` on an
async lambda given to `List.ForEach` and `VSTHRD110` on an unawaited call, and nothing for
`VSTHRD200`, which is off. This repository's own tests and scripts build and pass with the rules on,
212 of 212, and `verify-release` builds and tests every generated repository with them.

Released in `2026.4.1103`, and the family synced to it the same day (that release's section).
`VSTHRD101` reported four sites, AppServices' three copy handlers and ScopedEditors' one, and nothing
else in the family; `VSTHRD110` reported nothing.

## The root tests in 93 s instead of about 260 — outside the plans

Asked for by the maintainer on 2026-10-22. Measured class by class first, each alone: `GrantsTests`
106 s, `PropsTests` 93 s, `RepoConventionsTests` 25 s, the other six 37 s together. The first three
shared one serial collection, because parallel `dotnet run --file` builds of one script contend for
its output, so the suite's wall-clock was that chain. A `dotnet run --file` launch also cost about 0.5 s
against 0.06 s for the built program.

`ConventionsScript` builds `repo-conventions.cs` once per test run, `--no-incremental`, and launches
the program; the collection is gone, and `PropsTests`' six repositories and `GrantsTests`' three run
at once. One test, `The_script_runs_as_a_person_runs_it`, still launches it with `dotnet run --file`.
116 of 116 in 93 s, and 97 s on a second pass. `tests/AGENTS.md` records the rule.

⭐ **The canary trap is gone with it.** The file-based cache trusts timestamps, so the first canary of
`plans/00008` step 1 ran a stale build. With the pre-no-glob script copied in under a January
timestamp, the forced build read it as it was and the two glob tests failed, as they should.

## "No FAIL" assertions that could not fail in CI — outside the plans

Found 2026-10-23, when `plans/00009` step 3's first CI run went red: under GitHub Actions
`repo-conventions.cs` prefixes a failing finding with `::error::`, so a test line reading
`::error::FAIL …` never `StartsWith("FAIL …")`. A positive assertion of that form failed, which is how
it was noticed; the 15 `DoesNotContain(…StartsWith("FAIL …"))` in `PropsTests` and `GrantsTests`
instead passed whatever the script found, in CI only. `ConventionsScript.Lines` now strips the prefix,
and both classes read lines through it.

Proven 2026-10-23 with two defects planted that only those assertions guard (the grant list always
stale; `AssemblyCompany` wanted as another value), the suite run with `GITHUB_ACTIONS=true`: **0 of
157 failed on `main`**, 9 failed with the fix, each an absence or "not blamed" assertion. Clean, 157 of
157 pass with and without the variable.

## AssemblyQuality in every template — outside the plans

The maintainer's decision of 2026-10-09, for the next release. `bbpkg`, `bbweb`, `bbapi` and `bbconsole`
gain `tests/<Stem>.Tests/Architecture/AssemblyQualityTests.cs`, as `bbavalonia` has it, with
AssemblyQuality `2026.3.929`, its latest, pinned in each: BNAQ1001, BNAQ1002, BNAQ1004 and BNAQ1005
over the compiled assembly, each asserting it skipped nothing and, where it can, that it inspected
something. BNAQ1003 is left out as in `bbavalonia`: a one-project repository has no layers yet.

- **BNAQ1002 covers `Bennewitz.Ninja.AppServices` in the three apps,** which each references through
  the shared entry point, so it inspects something there.
- **In `bbpkg` it cannot fail yet, and says so.** A new library references no namespace worth keeping
  inside it, so the default set inspects nothing. The test asserts only that it skipped and found
  nothing; its comment and `tests/AGENTS.md` say to name the first such dependency and assert
  `Inspected` then.

`verify-release` passes: each generated repository gains exactly the four tests (`bbpkg` 16, `bbweb`
14, `bbweb --blazor` 17, `bbapi` 15, `bbconsole` 14 with SIGINT skipped on Windows). Canaried with one
planted defect per template, each failing only its own rule: a defaulted token in `bbpkg` (BNAQ1001),
an `AppMainOptions` returned from a public method in `bbweb` (BNAQ1002), a stray grant in `bbapi`
(BNAQ1005), a `Planted.System` namespace in `bbconsole` (BNAQ1004).

⚠ **A namespace planted under the app's own root broke the build instead.** `Bennewitz.Ninja.CliStem.System`
made the tests' `System.Globalization`, read from inside `Bennewitz.Ninja.CliStem.Tests`, resolve to it:
CS0234, exactly the failure BNAQ1004 exists for, but at compile time, so the rule never ran. A plant
outside the tests' namespace chain compiles and reaches the rule.

⚠ **The raw `templates/bbweb` folder is not a valid build of the template.** Its `ComponentTests.cs`
belongs to the `--blazor` variant and is excluded by `template.json` otherwise, so testing the folder
directly fails three tests that `dotnet new` would never have emitted. Test a template through
`verify-release`, or through `dotnet new` from the packed template.

## The family's own packages, current in every template — outside the plans

The maintainer chose, through `choices` on 2026-11-09, after XamlQuality's release: every template
takes the family's latest releases, with two third-party patches. Nothing else under `templates/` had
changed since `2026.4.1103`. Released in `2026.4.1109`, its section below.

| Package | From | To | Where |
|---|---|---|---|
| `Bennewitz.Ninja.AppServices.EntryPoint` | `2026.4.1001` | `2026.4.1103` | `bbweb`, `bbapi`, `bbconsole` |
| `Bennewitz.Ninja.AppServices.Avalonia` | `2026.4.1001` | `2026.4.1103` | `bbavalonia`: its dialogs log a failed copy, the `VSTHRD101` fixes |
| `Bennewitz.Ninja.AssemblyQuality` | `2026.3.929` | `2026.4.1031` | every template |
| `Bennewitz.Ninja.XamlQuality` | `2026.3.928` | `2026.4.1109` | `bbavalonia` |
| `Bennewitz.Ninja.AutoVersioning` | `2026.3.928` | `2026.4.1031` | every template and this repository; no change of its own |
| `xunit.v3` | `4.0.2` | `4.0.3` | every template and this repository |
| `Avalonia`, `.Desktop`, `.Fonts.Inter`, `.Headless` | `12.1.4` | `12.1.6` | `bbavalonia`, together, as its comment requires |

Each target is the newest stable version nuget.org lists. Verified 2026-11-09: the root tests, 212 of
212; `verify-release` passes all seven generated repositories, `bbavalonia` 17 of 17 with its trim
warnings at the baseline, none new, and every app published for win-x64 and run.

Decided the same day: the family repositories take these pins in the sync after the release, one pull
request each, DiffView left to its own session; ClaudeForge, on AppServices `2026.4.1001` and
ScopedEditors `2026.3.924`, is left to its owner, nothing sent; DiffView's session was told that
XamlQuality `2026.4.1109` carries the reading its plan 00030 waits for.

## CodeQuality in every template — outside the plans

The maintainer's decision of 2026-11-10, through `choices`, for the next release: every template, and
this repository, builds with `Bennewitz.Ninja.CodeQuality` `2026.4.1104`, its latest, every rule at its
default. It is the source-side twin of the AssemblyQuality tests every template already runs (decided
2026-10-09): what `BNAQ1001`, `BNAQ1002` and `BNAQ1004` find after the build, `BNCQ1001`, `BNCQ1002`
and `BNCQ1004` report while the code is written, and `BNCQ1005` to `BNCQ1009` and `BNCQ3001` report the
shapes Inspections' `docs/exception-resilience.md` measured to end the process or fail silently. A
private analyzer, beside `Microsoft.VisualStudio.Threading.Analyzers` in each `Directory.Build.props`,
pinned in each `Directory.Packages.props`. The family repositories adopt it at their next sync, each
measured first, a finding that cannot throw on real input suppressed where it stands, with the reason.

- **Measured before the decision**, on the published `2026.4.1109`: all seven generated repositories
  built with it, warnings as errors, with no finding. A canary, a `SemaphoreSlim` released outside a
  `finally` in `bbpkg`, failed the build with `BNCQ1008`, so the analyzer ran.
- **This repository's own adoption found four**, all `BNCQ1009`, in `scripts/verify-release.cs`: the
  two pairs of `Process` output handlers that capture a child's output. Each appends a line under a
  lock, which cannot throw on real input, so each pair is suppressed in place with that reason. No
  other such callback exists here.
- **Verified 2026-11-10**: the root tests, 213 of 213; `verify-release` passes all seven generated
  repositories with it, `bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 17, `bbweb` 14,
  `bbweb --blazor` 17, `bbapi` 15, `bbconsole` 14 with SIGINT skipped on Windows, every app published
  for win-x64 and run; `check` conforms.
- **What else was looked for, the maintainer asking that no quality package be missed.** Every
  `Bennewitz.Ninja` package nuget.org lists was read against the templates. AssemblyQuality is in
  every template, `BNAQ1001` to `BNAQ1005`; `BNAQ1006` checks a provider against consumers already
  published, which a new repository has none of. XamlQuality is in `bbavalonia`, `BNXQ1001`, `1002` and
  `1007`; the other seven read custom controls, fixed or zero-size Grid slots and lists generated from
  `ItemsSource`, none of which its two windows have, so a test of theirs would inspect nothing.
  `XamlQuality.ThemeAudit` and `.ThemeRuntime` audit an app's own theme dictionaries, and `bbavalonia`
  uses Semi.Avalonia's. Chisel is a source-extraction tool. CodeQuality was the one gap.
- ⚠ **Inspections' `AnalyzerReleases.Unshipped.md` still lists `BNCQ1005` to `BNCQ3001`**, which
  `codequality/v2026.4.1104` shipped; its own convention moves them to `Shipped` in the tag's change.
  Inspections' session fixes it in JanusMael/Bennewitz.Ninja.Inspections#132 (2026-11-11), which
  also lets `BNCQ1009` and `BNCQ3001` accept a catch-all whose filter passes only fatal exceptions.
  A CodeQuality release follows it, on the maintainer's word.

### CodeQuality `2026.4.1202`, 2026-12-03

CodeQuality `2026.4.1202` is on nuget.org with Inspections' plan 00015, which Inspections reported.
This repository and every template now pin it, raised from `2026.4.1126`. Its three warnings are on by
default, each only where the compilation references its Avalonia stack:
- **BNCQ3004**, `Avalonia.Headless`: a headless test assembly states its isolation, and under
  `PerAssembly` has an assembly fixture that dispatches.
- **BNCQ3005**, `Avalonia.Base`: `Application.Current` against null never decides between running work
  inline and posting it to a dispatcher.
- **BNCQ3006**, `Avalonia.Base`: a converter never reads `ActualThemeVariant` or
  `RequestedThemeVariant`, the two members of `Application` that Inspections measured to throw off the
  UI thread.

- **A generated `bbavalonia` builds with warnings as errors on `2026.4.1202`.**
- **Planted, in a generated `bbavalonia`:** with `AvaloniaTestIsolation` removed, the headless project
  fails with BNCQ3004 at `HeadlessTestApp.cs`. With `PerAssembly` but no `AssemblyFixture`, it fails
  with BNCQ3004 at `HeadlessSessionOwnership.cs`, beside xUnit1041 for the fixture its tests still take.
- **`bbavalonia`'s `tests/AGENTS.md`** names BNCQ3004 among the guards of its per-assembly isolation.
- **`verify-release` passes:** all 7 generated repositories build, pass their tests and publish for
  `win-x64`. All 276 root tests pass under `CI` and `GITHUB_ACTIONS`, and `check` conforms.

### CodeQuality `2026.4.1203` and `bbavalonia`'s resource keys, 2026-12-03

CodeQuality `2026.4.1203` is on nuget.org with Inspections' plan 00013, which Inspections reported.
This repository and every template now pin it, raised from `2026.4.1202`. Its two warnings are on by
default:
- **BNCQ1011**: a key given to a parameter marked `[ResourceKey]`, `Bennewitz.Ninja.ResourceKeyAttribute`,
  is a named constant of its key class. It follows locals, conditionals and tuples, and a parameter
  to its callers, but not an array or a table: one call per key. It runs only where the compilation
  can name the attribute.
- **BNCQ3003**: an Avalonia resource lookup takes its key from a marked parameter. It runs where
  `Avalonia.Base` is referenced and no test framework is.

As decided on 2026-12-03, by the maintainer, through `choices` (the Resume), `bbavalonia` carries the
form, so an app's first lookup in code has a helper to go through. The example's shape was decided the
same day, through `choices`: a converter, the shape the family's real lookups take, and a test that
every key resolves.
- **`src/AppStem/ResourceKeyAttribute.cs`** declares the attribute once, `internal`.
- **`Theme/Palette.cs`** holds the keys as `const string`s and `Palette.Brush`, whose key parameter is
  marked. `App.axaml` declares the two brushes.
- **`Converters/GreetedToBrushConverter.cs`** maps the view model's new `HasGreeted` to a brush, one
  `Palette.Brush` call per key, and `MainWindow.axaml` binds the greeting's `Foreground` through it.
- **`PaletteTests`**, headless, fails when a constant of `Palette` names no brush in the app's
  resources, which no build can see. `MainWindowTests` asserts the greeting's brush before and after
  Greet; `MainWindowViewModelTests` asserts `HasGreeted`.
- **`verify-release` requires** the attribute's file and `PaletteTests.cs` in a generated `bbavalonia`.
- **`bbavalonia`'s documents:** its `AGENTS.md` gains a checklist for looking a resource up in code,
  `src/AGENTS.md` the rule and the paths, and `tests/AGENTS.md` the tests.

Two changes ride along, both decided 2026-12-03 by the maintainer, through `choices`, to go in the
next templates change rather than a change of their own:
- **AutoVersioning `2026.4.1202`**, raised from `2026.4.1031` in this repository and every template.
  Its plans/00003 makes a stamp carry its own zone. No template code reads the stamp.
- **`docs/repository-conventions.md`, "Bringing an existing repository in", step 1**, widens from
  `scripts\**` to every top-level directory whose C# is not the root project's source, one that only
  generates C# included. AutoVersioning found it with its `Harnesses/`: generated consumer solutions
  reach a root project's glob with their `obj\` folders, as `CS0579`. A checklist step, so
  `repo-conventions.cs` does not change.

- **A generated `bbavalonia` builds with warnings as errors** on `2026.4.1203`, and passes 22 of 22
  tests.
- **Planted, in a generated `bbavalonia`, each meant to fail and each failing:**
  - a lookup in the converter that skips the helper fails the build with BNCQ3003 at
    `GreetedToBrushConverter.cs(18,69)`;
  - `Palette.Brush` given the literal `"AppStem.Greeting.Done"` fails it with BNCQ1011 at
    `GreetedToBrushConverter.cs(17,39)`, naming the literal;
  - the brush renamed in `App.axaml` builds, and fails 2 of 22 tests, `PaletteTests` and
    `MainWindowTests`.
- **`verify-release` passes:** all 7 generated repositories build, pass their tests and publish for
  `win-x64`. All 276 root tests pass under `CI` and `GITHUB_ACTIONS`, and `check` conforms.

### AssemblyQuality `2026.4.1126` and BNAQ1011, 2026-12-03

AssemblyQuality `2026.4.1126` carries BNAQ1010, `ConfinedUseRule`, and BNAQ1011, `HelperKeyRule`, the
compiled-assembly side of the resource keys; its sources under `src/AssemblyQuality/` are unchanged on
Inspections' `main` since its tag. Every template pins it, raised from `2026.4.1031`; this repository
pins no AssemblyQuality, by its exemption. It brings ICSharpCode.Decompiler (MIT) to the test projects
that reference it, and to nothing shipped.

Decided 2026-12-03, by the maintainer, through `choices`: every template's pin, so they stay aligned,
and BNAQ1011 in `bbavalonia`'s `AssemblyQualityTests`. CodeQuality's BNCQ1011 holds each call to a
marked helper at build; only BNAQ1011, reading the compiled app, fails a key that nothing passes, the
other half of the rule. BNAQ1010 is not taken: compiled markup looks its resources up by literal keys,
which would need a list of allowed files.

- **Measured before the decision, in a generated `bbavalonia`:** the pin and the test build with
  warnings as errors and pass 23 of 23 tests.
- **Planted, meant to fail and failing:** a `Palette` key with its brush but no caller builds, and
  fails 1 of 23 tests, the BNAQ1011 test, naming `Palette::GreetingUnused` as reaching no marked
  parameter.
- **`bbavalonia`'s documents** name BNAQ1011: `tests/AGENTS.md` among the architecture tests,
  `src/AGENTS.md` among the resource rule's guards, and the checklist in `AGENTS.md`.
- **`verify-release` passes:** all 7 generated repositories build, pass their tests and publish for
  `win-x64`, `bbavalonia` with 23 of 23. All 276 root tests pass under `CI` and `GITHUB_ACTIONS`, and
  `check` conforms.

### Release `2026.4.1204`, 2026-12-04

The maintainer chose to release through `choices` on 2026-12-04. Tag `v2026.4.1204` at `0223b68`
carries the three sections above: CodeQuality `2026.4.1202` with the headless rules, CodeQuality
`2026.4.1203` with `bbavalonia`'s resource keys, and AssemblyQuality `2026.4.1126` with BNAQ1011,
with AutoVersioning `2026.4.1202` alongside.
- `verify-release` passed on `main` before the tag.
- **The tag was pushed at 00:00:26 UTC on 2026-12-05**, a few seconds past the UTC day its version
  names; the release workflow does not compare the two. No other release took `1204` or `1205`, so
  nothing collides, and the next release is `2026.4.1205` at the earliest.
- The release run succeeded, and nuget.org served the package about 17 minutes after the tag.
- `verify-release --published 2026.4.1204` passes, installed from nuget.org: all 7 generated
  repositories build, pass their tests and publish for `win-x64`.

### CodeQuality `2026.4.1211`, 2026-12-11

CodeQuality `2026.4.1211` is on nuget.org with Inspections' plan 00018, which Inspections reported:
ClaudeForge's two build guards, `GuardRawHexInViewModels` and `GuardUnusedResxKeys`, made rules, as
this repository asked on 2026-12-08. This repository and every template now pin it, raised from
`2026.4.1208`. Its two warnings are on by default:
- **BNCQ1014**: a view-model names no colour, neither a hex string constant nor a colour built or
  named through Avalonia's, WPF's or MAUI's colour types. A view-model is a type named `…ViewModel`,
  one in a `*ViewModel.cs` file or a `ViewModels` folder, or one whose base chain reaches a
  `…ViewModel`, CommunityToolkit.Mvvm's `ObservableObject` or ReactiveUI's `ReactiveObject`.
- **BNCQ1015**: every key of a strongly-typed resource class, one a resource generator wrote, is read
  through its property in the project's C# or markup, and nothing reads the class's
  `ResourceManager` by name.

`bbavalonia` already has the shape BNCQ1014 asks for: the view model states `HasGreeted`, and
`GreetedToBrushConverter` maps it to a brush `App.axaml` declares. Its `src/AGENTS.md` now states the
rule. No template has a resource class, so BNCQ1015 registers nothing in any of them until an app
adds one.

- **A generated `bbavalonia` builds with warnings as errors** on `2026.4.1211`, and passes 23 of 23
  tests.
- **Planted, in a generated `bbavalonia`, each meant to fail and each failing its build:**
  - the view model given `"#2E8B57"` fails with BNCQ1014 at `MainWindowViewModel.cs(35,37)`;
  - the view model given `Brushes.SeaGreen` fails with BNCQ1014 at `MainWindowViewModel.cs(35,51)`;
  - a resource class with two keys, one read through its property, fails with BNCQ1015 at the other
    key alone, in `Strings.Designer.cs`;
  - both keys read through their properties and one also through `Strings.ResourceManager`, by name,
    fails with BNCQ1015 at the read by name alone.
- **`verify-release` passes:** all 7 generated repositories build with warnings as errors, pass their
  tests and publish for `win-x64`: `bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 23, `bbweb` 19,
  `bbweb --blazor` 22, `bbapi` 20, `bbconsole` 24 of 25 with Ctrl+C skipped on Windows. All 276 root
  tests pass under `CI` and `GITHUB_ACTIONS`, and `check` conforms.

### Release `2026.4.1212`, 2026-12-12

The maintainer said yes to releasing it as `2026.4.1211`. By the time #144 had merged the UTC day had
turned, so, asked again, the maintainer chose `2026.4.1212`, keeping a release named for its UTC day.
Tag `v2026.4.1212` at `b16b18b` carries the section above: CodeQuality `2026.4.1211` with BNCQ1014
and BNCQ1015.
- `verify-release` passed on the merged tree before the tag (the section above); `main`'s tree at
  `b16b18b` is the tree it passed on.
- **The tag was pushed at 00:23:48 UTC.** The push printed `Cannot create ref due to creations being
  restricted`, yet the tag was created and the release run started at once. Most likely a tag rule
  that the pusher's admin rights bypass; the repository's rulesets were not read to confirm it.
- The release run succeeded, its `reference-macos` and `publish` jobs both, and nuget.org listed the
  package about 14 minutes after the tag.
- `verify-release --published 2026.4.1212` passes, installed from nuget.org: all 7 generated
  repositories build, pass their tests and publish for `win-x64`.

### CodeQuality `2026.4.1212`, 2026-12-15

CodeQuality `2026.4.1212` is on nuget.org, which Inspections reported: no new rule, and the three
cases BNCQ1014 left out in `2026.4.1211`. This repository and every template now pin it.
Released in `2026.4.1216`; this repository's own `2026.4.1212` carries CodeQuality `2026.4.1211`.
- A hex string handed straight to a colour call, `Color.Parse("#2E8B57")`, is reported once, at the
  call.
- Avalonia's `SolidColorBrush` and `ImmutableSolidColorBrush` made from a `uint` are reported.
- MAUI's `Color` converted from a `Vector4` is reported. No template uses MAUI, so it is not tested
  here.

- **A generated `bbavalonia` builds with warnings as errors** and passes 23 of 23 tests.
- **Planted in its view model, each meant to fail and each failing its build** with one BNCQ1014 and
  nothing else: `Color.Parse("#2E8B57")`, `new SolidColorBrush(0xFF2E8B57)` and
  `new ImmutableSolidColorBrush(0xFF2E8B57)`.
- **`verify-release` passes:** all 7 generated repositories build, pass their tests and publish for
  `win-x64`. All 276 root tests pass under `CI` and `GITHUB_ACTIONS`, and `check` conforms.

### CodeQuality and XamlQuality `2026.4.1224`, 2026-12-24

On the maintainer's word, after Inspections reported both releases. This repository and every template
pin CodeQuality `2026.4.1224`, raised from `2026.4.1212`, and `bbavalonia` pins XamlQuality
`2026.4.1224`, raised from `2026.4.1111`. No code of ours changed for either.

| New rule, on by default | Where it can report in what we generate |
|---|---|
| BNCQ1016, a parsed number is range-checked and NaN gets through | every template |
| BNCQ1017, a stream is moved to its end after the `StreamWriter` over it is made | every template |
| BNCQ3007, a window's bounds are saved with nothing checking them against the screen | `bbavalonia` |
| BNCQ3008, a test ends on the headless session's thread | nowhere: `bbavalonia` tests without `Avalonia.Headless.XUnit` |
| BNCQ1019, `RetryWhen` limits its retries with `Take` | nowhere: no template uses System.Reactive |

- **Planted in a generated `bbavalonia`, one defect for each of the first three, meant to fail its
  build:** it failed with exactly those three, one each. Without the plant it builds clean.
- **`bbavalonia` runs the same four XamlQuality rules as before**, BNXQ1001, BNXQ1002, BNXQ1007 and
  BNXQ1011. BNXQ1012 to BNXQ1022 are new since its old pin, and none runs until a test names it.
- **`verify-release` passes:** all 7 generated repositories build, pass their tests and publish for
  `win-x64`. All 283 root tests pass under `CI` and `GITHUB_ACTIONS`, and `check` conforms.

### CodeQuality `2026.4.1230`, 2026-12-30

On the maintainer's word, the day it came out. This repository and every template pin it, raised from
`2026.4.1224`. No code of ours changed for it.

| New rule, on by default | Where it can report in what we generate |
|---|---|
| BNCQ1020, a `?.` before `Should()` skips the assertion on a null | nowhere: no template uses AwesomeAssertions or FluentAssertions |
| BNCQ3009, a logically scrolled panel notes the mouse wheel on itself | `bbavalonia` |
| BNCQ3010, a window's bounds are saved as it closes, maximised or not | `bbavalonia` |
| BNCQ3011, a headless dispatch is given a body whose task nobody awaits | `bbavalonia` |
| BNCQ3012, a view loads its markup without setting the fields of its named controls | `bbavalonia` |

- **Planted in a generated `bbavalonia`, one defect for each of the last four, meant to fail its
  build:** it failed with BNCQ3009, BNCQ3010 and BNCQ3012, which stop the app before its tests compile.
  With warnings left as warnings, exactly the four came up, one each.
- **BNCQ3011 now guards a rule that was left to review**, that the body given to `Session.Dispatch` is
  synchronous. `tests/AGENTS.md` in `bbavalonia` names it.
- **`verify-release` passes:** all 7 generated repositories build, pass their tests and publish for
  `win-x64`. All 298 root tests pass under `CI` and `GITHUB_ACTIONS`, and `check` conforms.

### XamlQuality `2026.4.1230`, 2026-12-31

On the maintainer's word. `bbavalonia` pins it, raised from `2026.4.1224`, for its one new rule, BNXQ1023: a
tooltip placed above or below its control with no `VerticalOffset`, whose default of 20 moves the tip over
the control.

- **A rule of XamlQuality runs only where a test names it**, so the template gains
  `BNXQ1023_no_placed_tooltip_covers_its_control`. The rule counts tooltips that set a placement, and the
  template has none, so the test asserts instead that every markup file was read.
- **Planted in a generated app:** a tooltip with `Placement="Top"`, meant to fail, failed that test alone, and
  passed once `VerticalOffset="0"` stood beside it.
- **`verify-release` passes,** all 7 generated repositories, and all 298 root tests.

### CodeQuality and XamlQuality `2027.1.101`, 2027-01-01

On the maintainer's word. This repository and every template pin CodeQuality `2027.1.101`, and `bbavalonia` XamlQuality
`2027.1.101`, both raised from `2026.4.1230`. What they bring:

- **BNCQ1021, a warning on by default:** a pattern such as `is Marker` names a constant where a type has the same name,
  so it compares with the constant and says nothing.
- **BNCQ3013, off by default:** a headless test application leaves the tooltip service on. `bbavalonia` turns the service
  off already.
- **BNXQ1024 to BNXQ1026:** markup that builds and is then drawn wrong. A rule of XamlQuality runs only where a test
  names it, and the template names none of these three.

### AppServices `2026.4.1231`, and no tooltips in headless tests, 2027-01-01

On the maintainer's word. Every app template pins AppServices `2026.4.1231`, raised from `2026.4.1210`. In an
Avalonia app its dialogs scroll, can be resized and fit the screen. No code of ours changed for it.

- **`bbavalonia`'s headless app switches the tooltip service off.** DiffView found that a tooltip opens on the real
  clock even in a test that never waits, so on a slow machine it lay over the next button and took its click. None
  of the template's own tests clicks by pointer: the setting is for the tests an app adds.
- **`HeadlessTooltipTests` guards it,** and is on `verify-release`'s required list. In a generated app it passes, and
  with the service left on, meant to fail, it failed alone, 1 of 7.
- **`verify-release` passes,** all 7 generated repositories, and all 298 root tests.

## Transitive pinning off in `bbpkg` — outside the plans

2026-12-24, on the maintainer's word. ClaudeForge's session had found that three of AgentForge's six
packages, generated from `2026.4.1217`, declared dependencies their projects do not reference, and the
maintainer had turned `CentralPackageTransitivePinningEnabled` off there.

**Reproduced here** on a library generated from `bbpkg`, SDK `11.0.101`, with `Serilog` and
`Serilog.Sinks.File` pinned and three projects added. What each package declares:

| Project references | Setting on | Setting off |
|---|---|---|
| `Serilog` | `Serilog` | `Serilog` |
| `Serilog.Sinks.File` | `Serilog.Sinks.File`, **`Serilog`** | `Serilog.Sinks.File` |
| the first project | its package, **`Serilog`** | its package |

**`bbpkg --analyzer` relied on the setting** for one pin: the patched
`System.Security.Cryptography.Pkcs` that `Analyzer.Testing` does not bring. With the setting off and
nothing else changed, its restore fails with NU1902 and NU1903, as it was meant to. Its test project now
references the package, resolves `10.0.14`, and passes 23 of 23 tests.

- **The app templates and this repository keep it on**: none of them publishes a package that carries
  dependencies.
- **AppKit, Inspections, JsonC and DiffView had it on**, read from their `main` on 2026-12-24, and all
  four have it off, read again on 2026-12-30.
- **One published package declares a dependency too many**: `Bennewitz.Ninja.AppServices.Avalonia`
  `2026.4.1210` lists `Serilog.Sinks.File` `7.0.0`, which its project does not reference. It installs
  nothing extra, because `AppServices.Logging`, which it does reference, brings the same package. The
  latest version of each published id of AppKit, Inspections and JsonC was compared with its project at
  the commit the package names, 14 in all, on 2026-12-24. DiffView has published nothing on nuget.org.

**Verified** on Windows, SDK `11.0.101`: `verify-release` passes for all 7 generated repositories, all
283 root tests pass under `CI` and `GITHUB_ACTIONS`, and `check` conforms.

## Native debug symbols stay in the NuGet cache — outside the plans

2026-12-30, on the maintainer's word. They suspected that repositories and worktrees each kept a NuGet cache of
their own, and asked for `NUGET_PACKAGES` to make them share one. Measured on this machine, they share one
already: 1,065 of the 1,070 restored projects under `C:\c` used the user's one cache.

- **`NUGET_PACKAGES` is not set, on purpose.** It overrides `globalPackagesFolder` in a repository's
  `nuget.config` without a word: a probe project isolated that way restored to the shared cache once the variable
  was set. AutoVersioning's packaging tests isolate themselves that way, and would then test whatever version the
  shared cache holds.
- **What fills the disk is `libSkiaSharp.pdb` and `libHarfBuzzSharp.pdb`**, native debug symbols that every build
  copies to every project that can reach Avalonia: 1,337 copies, 102 of the 148 GB in `bin` folders under `C:\c`.
- **`bbavalonia`'s `Directory.Build.targets` leaves them in the cache**, by removing them from the SDK's lists of
  native files before anything copies. The same lists make the app's `.deps.json`, which no longer names them.

| A generated app, on Windows | Without the rule | With it |
|---|---|---|
| The app's Debug output | 565 MB | 261 MB |
| Each test project's | 571 and 575 MB | 267 and 271 MB |
| The `win-x64` publish | 122 MB | 22 MB |
| Native libraries in each output | 36 | 36 |
| `--smoke`, built and published | exits 0 | exits 0 |

- **`KeepNativeSymbols` names the libraries to be able to debug into**, added the same day after the maintainer
  found all or nothing too blunt. Each one's symbols for the build's own platform are copied, and no other's. The
  default is theirs, through `choices`: SkiaSharp in a Debug build of the app, about 85 MB, and nothing in tests,
  in Release or for any other library. With it, `dbghelp` finds Skia's functions and lines with no symbol path.
- **A single-file publish cannot hold symbols**, NETSDK1142. Kept, they lie beside the executable, while the
  library is unpacked to a temporary folder at each start, so a debugger finds them only through a symbol path to
  the publish folder or the NuGet cache. Both were tried. The release archives the executable alone.
- **`verify-release` holds it**: it fails a generated repository whose build copied a native `.pdb`, and a desktop
  app whose build copied no `libSkiaSharp`. Tried on the app without the rule, meant to fail, it named 18 files
  and 954 MB; on an output with no native library it failed too. It asks the build which symbols a Debug build
  of the app and of its tests would keep as well.
- **A rebuild clears the old copies**, without a clean: MSBuild removes what the build before it copied and this one
  did not. The three sessions were told otherwise at first, and then corrected.

## Two rules for an app that opens files — outside the plans

2026-12-30, on the maintainer's word (the locked decisions). Both came from QuailTail, a log viewer, and are
rows in `bbavalonia`'s `src/AGENTS.md`, each guarded by review:

- **A text file another program wrote** is read by its mark, then as strict UTF-8, and then by a guess that
  the app shows and lets the user change.
- **A window that shows a document** names the document first.

Why the first says strict, measured here on .NET 11 on Windows and by Inspections on .NET 10 on Windows and
Linux, alike: `File.ReadAllText` turns a Latin-1 `é` into U+FFFD and reports nothing, and writing the text back
loses it. Naming `Encoding.UTF8` changes nothing on a read and adds a mark on a write, so the rule does not ask
for an encoding in every call, as was first suggested, and no analyzer rule comes of it. UTF-16 with no mark
that is all ASCII passes the strict read with a zero beside each letter, so zeros send a file to the guess too.
Inspections holds the lesson, "A file read in the wrong encoding is not an error, and saving it makes the damage
permanent".

`docs/layered-editors-renames.md` now says that it stops at `2026.3.924`. ScopedEditors `2026.4.1230` moved
`WrapperStrings` to another package, and AppKit's release notes are where such a move is found.

## `bbavalonia` on Avalonia `12.2.2` — outside the plans

On the maintainer's word of 2026-12-28. Avalonia, `.Desktop`, `.Fonts.Inter` and `.Headless` move from `12.1.6`
to `12.2.2`, and Semi.Avalonia from `12.1.0.1` to `12.2.0`, which requires Avalonia `12.2.0`.

**The trimming check needed a new proof.** From 12.2.0 Avalonia marks `Avalonia.DesignerSupport` trimmable
(Inspections' `docs/avalonia-gotchas.md`), so the seven warnings that `trim-warnings.txt` expected are gone.
They had shown two things at once, and each now has a proof of its own:

- **ILLink's warnings reach the check:** `TrimCanary.cs`, a hazard kept on purpose and never called. Its
  warning is the baseline's one line, and the script refuses a baseline that expects none.
- **Avalonia was trimmed:** the project's `ReportTrimming` target names `Avalonia.Base.dll` before and after
  ILLink in the publish's log, and the script fails unless the second is smaller.

The script now also counts `IL2104`, which is all that a dependency's warnings amount to where
`TrimmerSingleWarn` is on. It matched only the detailed form, which the seven lines had hidden.

**Measured on Windows, SDK 11.0.101,** each on an app of its own generated from this tree:

| Publish | The check |
|---|---|
| Each of the six platforms a release ships | passes; `Avalonia.Base` goes from 2,630,144 bytes to between 1,852,928 and 1,876,992 |
| `TrimmerSingleWarn` on | passes: the canary is the app's own, and is still named in full |
| `PublishTrimmed` off | fails: ILLink did not run |
| `SuppressTrimAnalysisWarnings` on | fails: the canary's warning is missing |
| `Avalonia.Base` kept whole | fails: not trimmed |
| Avalonia `12.1.6`, whose `DesignerSupport` still warns | fails on the new warnings, with `TrimmerSingleWarn` off and on |

`verify-release` passes on Windows for all 7 generated repositories, and all 298 of this repository's tests
pass. It runs the trimmed app only with `--version`; with `--smoke`, run by hand, the app on `12.2.2` opened its
window and exited 0.

⚠ **The template engine evaluates `Condition` attributes in a project file itself.** An item in the target with
`Condition="'%(Filename)' == 'Avalonia.Base'"` was missing from the generated project, with no message. Every
condition that the templates do carry, all of them on `$(…)`, was found in what they generate, all seven
variants compared. Select items with `WithMetadataValue` instead.

## What a sync cannot bring in: two `check` rules — outside the plans

The maintainer's decision of 2026-11-11, through `choices`, for the next release, after JsonC's
session found that a pins-only sync never delivers a file the template gained after a repository was
generated (the Resume). `check` gains two rules, at every depth including `--release`, documented in
`docs/repository-conventions.md`, "What a sync cannot bring in":

- **`release-target`**: a repository whose `packages.push` names an id carries
  `scripts/release-target.cs`, and some line of its `release.yml` outside a comment runs
  `scripts/release-target.cs -- resolve`, with or without `--file`.
- **`quality-pins`**: every repository's `Directory.Packages.props` pins
  `Bennewitz.Ninja.AssemblyQuality`; a comment pins nothing. A repository whose `packages.push` names
  the package builds it and takes it by project, so it is not asked to pin it: Inspections.
  `Bennewitz.Ninja.CodeQuality` joins `QualityPins.Required` once the family has adopted it, at the
  sync after the next release; required sooner, it would fail every repository on the sync that
  brings in this rule.
- **`exempt` in `repository.json`**: `{ "<rule>": { "reason": "…", "until": "YYYY-MM-DD" } }`, for those
  two rules only. While it holds, what the rule would fail is a NOTE carrying the reason; from `until`
  on, the rule fails again. An empty reason, another rule's name or a malformed date fails, and an
  exemption from a rule the repository meets is a NOTE to remove it.
- **This repository is exempt from both**, the maintainer's choice of 2026-11-11: it is the templates'
  source, its own `release.yml` publishes its one id by name, and it ships no assembly for
  AssemblyQuality to inspect. The surprise was found before the build: its own `check` failed both.
- **The app templates' "Adding a library" checklist** now names `release-target.cs` among what to
  bring over from `bbpkg`, since the rule applies the day `packages.push` names an id.
- **The family, checked from this branch with `check --repo`**: JsonC, Inspections, AppKit and
  AutoVersioning meet both, drift aside. Two do not, and neither is red until it takes the new script:
  - **FileServer** needs `"exempt": { "release-target": { "reason": "…", "until": "2027-01-01" } }` in
    its `repository.json` at that sync, its `vYYYY.M.D` tags kept until its first 2027 release (the
    Resume); told to its session. Trialled on a local clone with that field: conforms, with the NOTE.
  - **DiffView**, which pushes two ids and has not released, needs `release-target.cs` with the
    `release.yml` that resolves through it, before its first release or at that sync; told to its
    session, which owns the repository.
- **Verified 2026-11-11**: the root tests, 223 of 223, ten of them new; `verify-release` passes all
  seven generated repositories, each running its own copy of the new script with `check --offline`
  (`bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 17, `bbweb` 14, `bbweb --blazor` 17, `bbapi` 15,
  `bbconsole` 14 with SIGINT skipped on Windows); this repository's `check` conforms through its two
  exemptions. Canaried, each turning only its own tests red: `release-target` never checking (5),
  the pin rule wanting nothing (3), an exemption never lapsing (1).
- **No twin of the gap elsewhere in `check`**: the template's other files a sync would not bring
  are `docs/publishing.md` and the AssemblyQuality tests themselves, neither checked here; the pin
  rule stands in for the tests, and the maintainer's decision named these two rules only.

## The release runbook's verification step, measured — outside the plans

Found by Bennewitz.Ninja.AutoVersioning's release of `2026.4.1124` on 2026-11-24, which published
**two ids at once** — one that existed and one brand new — and so exposed two things step 6 of
`templates/bbpkg/docs/publishing.md` did not say. Both are in it now; every family repository picks
them up at its next sync.

**1. A flatcontainer `200` is not an installable package, and the lag is per id.** Probed every 60 s
from the push: flatcontainer had both ids at about **nine minutes**, and at eight it had the id that
already existed while the **new one was still missing** — so a release of several ids does not land
at once. The registration index, which the client resolves `PackageReference` through, trailed
further still, so the new package *downloaded* before it could be *installed*. Step 6 now names that
index with its URL, and asks for a real install as the finish: a scratch project taking the package
from nuget.org, which is the only check covering a package's **contents** rather than its presence.

**2. ⛔ NuGet's local HTTP cache misreports the nearest version of a fully indexed package.** The
first install attempt failed `NU1102 … Found 12 version(s) in nuget.org [ Nearest version:
2026.4.1116 ]` **for the id that was already indexed**, out of a cached service response rather than
any feed state; `dotnet restore --no-http-cache` resolved it at once. ⚠ It reads exactly like a feed
that has not caught up, which is why it earns a row of its own in the failure table: without one,
the obvious reading is that the publish failed, and the obvious response — re-running or re-tagging
— is the wrong one.

**Corrected 2026-12-02, from AppKit's measurement: a restore lists versions from the flat container,
not the registration index.** Item 1 above, and step 6 until now, said the client resolves
`PackageReference` through the registration index. AppKit read NuGet 7.9.0, in SDK 10.0.404, putting
the flat container's provider ahead of the registration-based one. This machine's HTTP cache shows it: each AppServices `list_<id>.dat` holds the flat
container's `{"versions":[…]}`, written on 2026-12-01, while each `list_<id>_index.dat`, the
registration entry, is unchanged since 2026-11-10, though restores have since taken `2026.4.1130`. The
registration lag is real, but what it holds back is `dotnet add package` without a version and the
IDEs. Step 6 and the failure table's `NU1102` row now say so; AppKit's runbook says the same in
JanusMael/Bennewitz.Ninja.AppKit#63.

⭐ **What that release confirmed rather than taught**, and the runbook already said: a preflight
cannot detect a policy that fails to cover an id, since the exchange happens before any id is
considered. That repository's single policy carries the wildcard `Bennewitz.Ninja.AutoVersioning*`
and admitted a brand-new id, so the `403` the table warns about did not happen — but nothing short
of the push could have established that.

## `plans/00009` — package families consolidate into Inspections and AppKit

[`plans/00009`](plans/00009-package-consolidation.md), approved 2026-10-22 and frozen, **complete
2026-11-09** by the maintainer's decision: every step that could run did, and the two families in
AppKit release when they next change, as ordinary releases. The catalog
and the groupings it rests on are [`docs/package-consolidation.md`](docs/package-consolidation.md),
measured 2026-10-20. The maintainer chose, through `choices`: groupings A and B in full; the names
`Bennewitz.Ninja.Inspections` and `Bennewitz.Ninja.AppKit`; growing the largest family's repository by
renaming it; a release per family; archiving with a pointer; `Bennewitz.Ninja.AgentForge.*` staying in
ClaudeForge on GitHub Packages; multi-family support in the release after the queued one; old policies
lingering until each family's first release from its new home. Decisions 9–22 were proposed and
accepted with the plan.

| Step | State | Notes |
|---|---|---|
| 1 · AutoVersioning: `packages.push`, no glob push | **done** 2026-10-22 | JanusMael/Bennewitz.Ninja.AutoVersioning#5, merged as `aa0b9bd`, `build` and `conventions` green. The queued release's no-glob rule confirms it on the next sync. Its first preflight ran on 2026-11-11, run `43050490199`, with AutoVersioning#10 |
| 2 · XamlQuality: `packages.push` | **done** 2026-10-22 | JanusMael/Bennewitz.Ninja.XamlQuality#94, merged as `2694968`, every required check green. The preflight has not been run |
| 3 · Templates: multi-family support | **done**, released 2026-10-23 as `2026.4.1023` | Below; [JanusMael/Bennewitz.Ninja.Templates#41](https://github.com/JanusMael/Bennewitz.Ninja.Templates/pull/41). `verify-release --published 2026.4.1023` passed |
| 4 · DiffView conforms | **done** 2026-11-06 | DiffView's own session, the maintainer's word of 2026-10-22 keeping that of 2026-09-24. Read from GitHub: `main` at `0ca1d54` (DiffView#45), `conventions` and the other five jobs passed in run `42273505615`, `gh pr list` empty with #2 closed and #44 merged, `packages.push` names `Bennewitz.Ninja.DiffView.Core` and `.Avalonia`, and `scripts/repo-conventions.cs` is this repository's blob `7be1c18`. `check --admin --repo` conforms. Two left as they are, reported by DiffView's session as the maintainer's choice: `conventions` is not a required check, which the step does not ask for and the AppKit move would make short-lived; `release.yml` is unchanged, having never run, because AppKit replaces it |
| 5 · Inspections: rename, import | **done** 2026-10-26 | Below. [JanusMael/Bennewitz.Ninja.Inspections#98](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/pull/98), merged as `a18a303` by a merge commit, every check green; `check --admin` conforms |
| 6 · Inspections: the policy | **done** 2026-10-29 | Below. One policy, edited, naming Inspections with a pattern per family; the blank-version preflight logged in, run `40933076378` |
| 7 · Archive AssemblyQuality and CodeQuality | **done** 2026-10-29 | Below. Both archived, no open issue or pull request on either |
| 8 · AppKit | **done** 2026-11-06, two families of three | Below. `main` at `05ba4bb`, every job green in run `42298194345`, `check --admin` conforms, the preflight logged in, run `42300352526`. ScopedEditors archived. DiffView stays in its own repository, by the maintainer's decision |
| 9 · Each family's first release from its new home | **AssemblyQuality done** 2026-10-29, **CodeQuality done** 2026-11-04 | Below. `assemblyquality/v2026.4.1029`, verified from the feed; its old policy deleted by the maintainer the same day. `codequality/v2026.4.1104`, on the maintainer's word, with `plans/00005`'s six rules in Inspections: the feed lists it, the nuspec names Inspections, `BNCQ1009` fires from the installed package. Its old policy went on 2026-10-30, below. **XamlQuality done** 2026-11-09: `xamlquality/v2026.4.1109` on `827c54e`, release run `42656565927`, verified from the feed, below. AppServices and ScopedEditors were never released from AppKit: decision 21 holds them until each changes, and the plan closed without them, below |
| 10 · AgentForge rename in ClaudeForge | **already true before the plan** | See the drift below |
| 11 · Links | **done** 2026-11-06 | Below. Inspections' on 2026-10-29; AppKit's in JanusMael/Bennewitz.Ninja.Inspections#126, where two passages named ScopedEditors' code. The search finds one more on purpose: `tools/real-code/inputs.json` keeps ScopedEditors' URL, because the commit it pins exists only there |

### Step 3, as built

What a release publishes is resolved by a new shipped script, `templates/bbpkg/scripts/release-target.cs`,
which the shipped `release.yml` runs first, before anything is built:

| Part | What it does |
|---|---|
| `release-target.cs resolve` | The tag (`v<version>`, or `<family>/v<version>` where `families` is declared) or the dispatch's `version` and `family`, into `VERSION`, `TAG`, `FAMILY`, `IDS` and `PREVIOUS_TAG`, appended to `$GITHUB_ENV`. Refuses a bare tag or a dispatch without a family where there are families, a family tag or a family dispatch where there are none, an undeclared family, and a family id `packages.push` lacks |
| `release-target.cs projects` | After the build, the project that packs each of the family's ids, by evaluated `PackageId`; the release packs those alone |
| `assert-packages.cs --family` | A family's pack must hold exactly the family's ids; without `--family`, unchanged |
| `release.yml` | Tags `v*.*.*` and `*/v*.*.*`; a `family` dispatch input; `fetch-depth: 0` for the tags; push and GitHub release iterate `IDS`; a family's notes start at `PREVIOUS_TAG` |
| `repo-conventions.cs` | `families` parsed and checked: a stem fit for a tag and declared once, the ids exactly `packages.push`'s, at every depth. `release-tags` includes `refs/tags/*/v*` only where `families` is declared. A packable project referencing another family's packable project FAILS, read by evaluated `PackageId` and `ProjectReference` |

Tests: 157, from 116. `ReleaseTargetTests` (each tag and dispatch form, each refusal, the previous tag,
the version check, `projects`), `AssertPackagesTests` (a family pack that matches, one with an extra
id, one with a missing id), four conventions tests (the single-family ruleset unchanged, the family
include, `families` against `packages.push`, a bad stem), and a seventh `PropsTests` run for the
cross-family reference. Canaried 2026-10-22 with six defects planted at once, each in one new rule;
nine tests failed, each on its own defect, and every file was restored byte for byte.
`verify-release` also resolves a `v` tag in the generated `bbpkg`, compiling the script under that
repository's own build properties.

### Step 5, as built

Begun 2026-10-26, when AssemblyQuality#17, the last open pull request among the three, had merged.
Built in a fresh clone of XamlQuality, on a branch, `feat/inspections`. Its commits: AssemblyQuality's history and CodeQuality's, each imported whole by
`git filter-repo` with its tags renamed `<family>/v…` and AssemblyQuality's plans moved to
`plans/assemblyquality/`; then the merge itself, by the plan's *Merging* table, with this
repository's canonical files from `2026.4.1023`; then the documents. Its `PROGRESS.md` holds the
merged state, what changes for each family's consumers, and the decisions below in full.

Verified on the branch, 2026-10-26, against the plan's step 5 and the release's own commands:

| Check | Result |
|---|---|
| `dotnet build Inspections.slnx -c Release -warnaserror` | 0 warnings, 0 errors |
| `dotnet test --solution Inspections.slnx` | 916 of 916 passed |
| `dotnet pack` of the solution, then `assert-packages.cs` | the five ids of `packages.push`, nothing else |
| Each family as the release packs it: `release-target.cs projects --family`, a pack of those projects, `assert-packages.cs --family` | `xamlquality` three ids, `assemblyquality` one, `codequality` one; each passes |
| `release-target.cs resolve` | `codequality/v2026.4.1026` resolves with `PREVIOUS_TAG` `codequality/v2026.3.928`; `xamlquality/v…` with none, so its notes say it is the family's first; a bare `v2026.4.1026` is refused |
| `repo-conventions.cs check --offline --root … --repo JanusMael/Bennewitz.Ninja.Inspections` | conforms |
| `git tag` | `assemblyquality/v…` for `2026.3.922`, `.925`, `.928` and `.929`; `codequality/v…` for `2026.3.925` and `.928`; XamlQuality's own `v…`; no duplicate |
| `IAssemblyRule.cs`'s history | `git log --follow` reaches `bd44084`, AssemblyQuality's first commit, which the rewrite left unchanged: `commit-map` maps it to itself, since only later commits held `plans/` |

### What step 5 found for the merge

- **XamlQuality's `main` takes squash and rebase merges only**, the family baseline. The branch
  holds two merge commits, the imports, and either kind of merge would drop the imported histories
  off `main`, leaving the renamed tags on commits `main` does not reach. The plan's step 5 says only
  that the pull request merges.
- **XamlQuality's `main` moved after the branch was cut**: PR #96, docs, and the maintainer's call
  for a release, on 2026-10-26. The branch takes it by a merge of XamlQuality's `main`, regenerating
  `PROGRESS.md`, before it is pushed.

### How step 5 landed, 2026-10-26

On the maintainer's word, in this order:

1. XamlQuality released `2026.4.1026` under its own name first, and its `main` after the release,
   with XamlQuality#97, was merged into the branch; the verification above passed again on it.
2. `JanusMael/Bennewitz.Ninja.XamlQuality` renamed `Bennewitz.Ninja.Inspections`. The branch and the
   six `assemblyquality/v…` and `codequality/v…` tags pushed, the tags before `apply` put
   `refs/tags/*/v*` under the release-tags ruleset.
3. Inspections#98 opened, and `repo-conventions.cs apply --root <branch>` run: the description, the
   topics, the `main` ruleset's required checks renamed to the merged CI's jobs, and the family tag
   include. The `conventions` runs that started before it failed on exactly those four settings and
   passed when rerun.
4. A merge commit allowed on the repository, and the pull request merged by one with the admin
   bypass, since the `main` ruleset's `pull_request` rule also allows only squash and rebase. Merged
   as `a18a303`, every check green.
5. `apply` run again from `main`, disallowing merge commits; `check --admin` conforms. On `main`,
   `IAssemblyRule.cs`'s history reaches `bd44084`, and `assemblyquality/v2026.3.929` and
   `codequality/v2026.3.928` are ancestors of `main`.

### Step 6, 2026-10-29

The maintainer edited XamlQuality's policy on nuget.org rather than adding one, by decision 20:
named `Bennewitz.Ninja.Inspections — release.yml`, patterns `Bennewitz.Ninja.XamlQuality*`,
`Bennewitz.Ninja.AssemblyQuality*` and `Bennewitz.Ninja.CodeQuality*`, workflow `release.yml`, no
environment. `NUGET_USER` carried over the rename.

**Decision 20's open question is answered: nuget.org matches the repository by name.** The policy
records the repository's id beside its name, `#1378633436`, which the rename did not change, yet the
first blank-version preflight failed with a 401, *"No matching trust policy owned by user
'JanusMael'"*, while the policy still showed `Bennewitz.Ninja.XamlQuality`. Edited to
`Bennewitz.Ninja.Inspections`, the next one logged in (run `40933076378`). So a renamed repository's
policy must be edited before its first release, and step 8 has the same edit to make for
AppServices. Inspections' `docs/publishing.md` gains the cause in its 401 checklist
(JanusMael/Bennewitz.Ninja.Inspections#100); `bbpkg`'s runbook has no rename in it, and does not need
one until a repository it generated is renamed.

### Step 7, 2026-10-29

By the maintainer's decisions of that day, taken one at a time:

| Decision | Choice |
|---|---|
| When | Archive both now: nothing blocked it once steps 5 and 6 were done |
| CodeQuality#3, its one open issue | Closed as done rather than transferred, as the plan's letter had it: it asked for the conventions of `2026.4.1022`, and Inspections carries `2026.4.1023`'s |
| The final README commits | Pushed straight to each `main` with the admin bypass, not through pull requests: a notice under the title naming Inspections, its README there, the unchanged ids and the `<family>/v…` tags, above the README as it was |
| The AssemblyQuality session | Not messaged; the maintainer's to tell |

Each README is kept whole below its notice: the help links CodeQuality `2026.3.928` shipped point at its
`#bncq…` sections, and its packed README at AssemblyQuality's `#bnaq…` ones. Then both archived;
`gh api` reports `archived: true` for each, with no open issue or pull request on either. Their
policies on nuget.org stay until each family's first release from Inspections, by decision 20.

### After Inspections: the maintainer's decisions of 2026-10-29

| Decision | Choice |
|---|---|
| Step 9 | Release AssemblyQuality now: it had a change of its own, its #17, unreleased since `2026.3.929`, so decision 21 does not hold it, and it proves the family release path end to end |
| Its notes, once the defect below was found | Release anyway and replace the generated notes by hand; the packages, the permanent part, were right |
| Step 11 | Inspections' moved repositories' links now, AppKit's after step 8 |
| `bbpkg`'s gaps for families | A plan, `plans/00011`, before AppKit, so AppKit merges onto canonical files instead of repeating step 5's hand fixes; the `Pkcs` pin to `plans/00010` |
| DiffView | One note about step 4, then left to its session |

### Step 9: AssemblyQuality `2026.4.1029`, 2026-10-29

Tagged `assemblyquality/v2026.4.1029` on Inspections' `3092aee`, CI green there; release run
`40939268891` resolved the family, built, tested, packed and asserted it alone, logged in through
the edited policy, and pushed `Bennewitz.Ninja.AssemblyQuality 2026.4.1029`, its one asset. Read back
from nuget.org: the flat container lists it; the served nuspec's repository is Inspections at
`3092aee`; its DLL is byte-identical to the release asset's; a project restoring from nuget.org alone
gets it, version `2026.4.1029.1921`, and finds all six rules. Against `2026.3.929`, the package adds
the friend grants of #17, sixteen, all to Inspections' own assemblies, names Inspections, and packs
`docs/assemblyquality.md` as its README; no dependency, rule or public API changed.

**A defect of step 3: a family's generated notes list the whole repository's pull requests.**
`release.yml` passes `--generate-notes --notes-start-tag "$PREVIOUS_TAG"`, and GitHub lists every pull
request merged between the two tags, whichever family it touched. For this release that was 95 of
XamlQuality's, since the imported tag `assemblyquality/v2026.3.929` shares no history with them, and not
#17, which merged in the archived repository. It would list other families' work in every later
family release too. Found by previewing the notes through the API before tagging; the release's notes
were replaced by hand after the run. The fix, notes scoped to the family's own paths, is
`plans/00011`'s. **GitHub also marked the release "Latest"** for the whole repository, over
XamlQuality's `v2026.4.1026`; with three families the marker means little, and whether a family
release takes it is `plans/00011`'s to decide too.

### Step 11, Inspections' links, 2026-10-29

Every link naming Bennewitz.Ninja.XamlQuality now names Bennewitz.Ninja.Inspections: this
repository's `AGENTS.md`, `docs/repository-conventions.md`, `PROGRESS.md`'s one link, and the
`AGENTS.md` that `bbavalonia` and `bbpkg` generate, here; ClaudeForge's seven documents, 18 links,
in ClaudeForge#126, and JsonC's `AGENTS.md` in Bennewitz.Ninja.JsonC#5, each changing nothing but the
repository's name, since the documents kept their paths and headings. Bare references to a past pull
request, such as `JanusMael/Bennewitz.Ninja.XamlQuality#94`, are left: GitHub redirects them, and
they record where the work happened. AssemblyQuality and CodeQuality are linked from nothing outside
their own and Inspections' documents, which carry the moved notices. DiffView's links wait for step 8,
since a pull request there would hold up its import. TailBlazer's hit is a local `CLAUDE.md` in a
checkout of another owner's repository, and not this family's. The maintainer merged ClaudeForge#126
(`7482f4b`) and Bennewitz.Ninja.JsonC#5 (`e7b75af`) the same day, and deleted AssemblyQuality's old
policy on nuget.org.

### What step 5 found for the templates

Each is a candidate for `bbpkg`, not yet a change here:

- **A repository with families needs a root `AssemblyProduct`.** AutoVersioning fails the build
  without one (`BAUTOVERSIONING03`); each package then sets its family's.
- **A family's packages need their family's README.** `bbpkg`'s root props pack the root
  `README.md` into every package. Inspections packs each family's `docs/<family>.md` instead, through
  a `FamilyReadme` property in each package's project, and the root README condenses them.
- **A family's README is a nuget.org page, so its links must be absolute**, and the maintainer's
  sections, releasing and publishing, belong in the root README instead.
- **`System.Security.Cryptography.Pkcs` needed a pin at `10.0.14`.** `Microsoft.CodeAnalysis.Analyzer.Testing`
  brings in `9.0.6` through `NuGet.Packaging` `7.0.3`, which GHSA-2fmv-rv2c-59x7 and
  GHSA-846f-f764-76mx (2026-10-13) made a restore error. CodeQuality's own `main` has failed restore
  so since that date, unseen. An analyzer template (`plans/00010`) would meet it first.

### Step 8, 2026-11-06

AppKit holds two families, not three. AppServices is renamed `Bennewitz.Ninja.AppKit`, ScopedEditors'
history is imported and its repository archived, and DiffView stays in `Bennewitz.Ninja.DiffView`,
which is not archived. `main` is `05ba4bb`, on the import `6865533` on AppServices' `0c2dfae`: all nine
tags kept their exact commits, so the source links of published packages still resolve, and
ScopedEditors' tags are `scopededitors/v…`. Every job passed on that commit, run `42298194345`, and
`check --admin` conforms. The policy is new, names AppKit with a pattern for each of the two
families, and logged in on the blank-version preflight, run `42300352526`. ScopedEditors' old policy
stays until that family's first release from here, as step 9 says: the maintainer's decision, unlike
CodeQuality's.

**Run on a pull request first, then renamed.** The other jobs were read before the rename, which
Inspections did the other way round, so `conventions` was the only red check to explain.

**The merge was replaced twice.** AppKit#20 needed a merge commit, and the repository disallows them,
so GitHub's button offered only a squash, which dropped the imports. `d335f63` replaced it as a real
merge commit, by the maintainer's choice. When the maintainer then kept DiffView out, they had its
removal and the rewrite done together: nothing after `6865533` survives, including AppKit#21, whose
work DiffView's session confirmed it did not need from here. A pull request that must merge by merge
commit has to have merge commits allowed first, or be merged by whoever knows why.

**GitHub still holds the old commits**, through `refs/pull/20` and `refs/pull/21` and those pull
requests' pages. A fresh clone has none of them. The maintainer decided to leave them: DiffView's
code is public in its own repository, and only GitHub Support could purge them.

### Step 9: XamlQuality `2026.4.1109`, 2026-11-09

The maintainer chose, through `choices`, to release XamlQuality: the one family with a change of its
own since its last release, PR #123 in Inspections (a themed control with no parts in its code gets
an entry in `TemplatePartRule.ReadParts`'s reading), so decision 21 did not hold it. A blank-version
preflight logged in on `827c54e` (run `42656351081`); the tag `xamlquality/v2026.4.1109` resolved to
the family's three ids with `v2026.4.1026` as the previous tag, by `bareTags`, and release run
`42656565927` pushed them alone. Read back from nuget.org: the flat container lists
`Bennewitz.Ninja.XamlQuality`, `.ThemeAudit` and `.ThemeRuntime` at `2026.4.1109`, about seven
minutes after the push; each served nuspec names Inspections at `827c54e`; every DLL is byte-identical
to the GitHub release's assets; and from nuget.org alone the library and `ThemeRuntime` restore and
`theme-audit` installs and runs. The notes list only the family's commits and the two shared syncs.
Recorded in Inspections in JanusMael/Bennewitz.Ninja.Inspections#128.

The same day, also through `choices`: the shared checkout was fast-forwarded to `main`, and the old
clones under `%TEMP%\insp`, each checked for anything not on GitHub, were deleted.

### Drift from `plans/00009`

- **DiffView stayed out of AppKit**, against decision 2 and step 8. The maintainer decided on
  2026-11-06, with development active there; step 7's archive does not apply to it, and step 9 has no
  DiffView release. AppKit is the record's Variant B−.
- **A policy's repository cannot be edited**, the maintainer found on 2026-11-06, so a renamed
  repository needs a new policy and the old one deleted, not decision 20's edit. Step 6's entries here
  and in Inspections say edited.
- **CodeQuality's old policy went before its first release from Inspections**, which decision 20
  waited for. Chosen by the maintainer on 2026-10-30, through `choices`: the policy named the
  archived CodeQuality repository, which can run no workflow, so it could never publish again and
  was no fallback for Inspections' one policy, which carries `Bennewitz.Ninja.CodeQuality*`.
  Decision 21 stands, so CodeQuality had nothing to release. Inspections records it in
  [JanusMael/Bennewitz.Ninja.Inspections#107](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/pull/107).
- **ScopedEditors' old policy went before its first release from AppKit too**, for the same reason:
  chosen by the maintainer on 2026-11-09, through `choices`, and deleted by the maintainer on
  nuget.org the same day, by their report. AppKit's policy carries `Bennewitz.Ninja.ScopedEditors.*`
  and logged in on the blank-version preflight, run `42300352526`.
- **The plan closed with step 9 open for AppKit's two families**, by the maintainer's decision of
  2026-11-09. A sync to Templates `2026.4.1109` and two new tests (`BNXQ1009` and `BNXQ1010`,
  AppKit#24, after XamlQuality's other unadopted rules were measured and inspected nothing in
  ScopedEditors' markup) changed no package, so neither family had anything to release.
- **The release also checks the version**, in every repository, families or not: `YYYY.Q.MMDD`,
  three parts, the quarter of the date. Decision 13 moved the resolution into a script; refusing a
  malformed version there costs nothing, and it would have refused `2026.3.1001`.
- **A family's first release has no previous tag**, so its GitHub release says it is the first
  rather than generating notes against another family's tag.
- **This repository's own release is unchanged.** `release-target.cs` ships in `bbpkg` only, as
  `assert-packages.cs`'s root copy is kept apart by intent: a template-motivated edit must not change
  how Templates releases itself.
- **A family's key is matched without regard to case and stored lower-case**; its tags must be
  lower-case exactly, and a dispatch's family is lower-cased. An id in two families FAILS.
- **Decision 7 and step 10 rested on a misread catalog.** ClaudeForge's `src/Directory.Build.props`
  has set `PackageId` to `Bennewitz.Ninja.$(MSBuildProjectName)` since `c3f34ca8` (2026-09-13), and
  GitHub Packages holds `Bennewitz.Ninja.AgentForge.*`. The catalog read only each `.csproj` and the
  root props, so it reported the bare ids and a collision with `subhajitlabs`' `AgentForge.*` on
  nuget.org that does not exist. Nothing was changed in ClaudeForge; the catalog is corrected.

## `plans/00011` — package families, completed

[`plans/00011`](plans/00011-package-families-completed.md), approved 2026-10-29 and frozen. It
supersedes `plans/00009` decision 13's release notes only. It answers what Inspections had to fix by
hand, so AppKit merges onto canonical files: a family's README packed into its packages, its
`AssemblyProduct`, conventions checks for both, release notes scoped to the family, and GitHub's
"Latest". The maintainer chose, through `choices`: `"bareTags"`, so a grown repository's bare `v…`
tags count as its first family's previous releases; a family release marked "Latest" when no tag is
newer; and a single-family repository's packed README, which has the same relative links, left to a
plan of its own, `plans/00012`, drafted after this one is released. A `step-back` review added a
real pack through `bbpkg`'s root props to step 2, made the link rule precise, counted unpacked
projects a package references among its family's paths, and made "Latest" depend on the tags.

The notes rule was measured on Inspections before the plan was written. A family's own paths are
read across the whole range, and the shared build inputs only on commits descending from the
family's previous tag: this gives AssemblyQuality `2026.4.1029` exactly `7e82d76`, `1701070`,
`7e5236f` and `ed5544b`, #17, which changed only root files and tests.

| Step | State | Notes |
|---|---|---|
| 1 · The `notes` verb, `bareTags` and `LATEST` | **done** 2026-10-29 | Below |
| 2 · `FamilyReadme`, the `AssemblyProduct` and README rules, the packed README compared | **done** 2026-10-29 | Below |
| 3 · `docs/repository-conventions.md` and the shipped files' comments | **done** 2026-10-29 | With steps 1 and 2, each in its own change, as the conventions checklist asks |
| 4 · A Templates release | **done** 2026-10-29 | `2026.4.1029`, its section below |
| 5 · Inspections syncs, with `"bareTags": "xamlquality"` | **done** 2026-10-29 | Below |

### Step 1, as built

`release-target.cs` gains a `notes` verb and two values from `resolve`; `release.yml` passes the
notes file and `--latest=$LATEST` for a family, and keeps `--generate-notes` without families;
`repo-conventions.cs` checks `bareTags`, copied to `scripts/` and every template.

| Part | What it does |
|---|---|
| `resolve` | `PREVIOUS_TAG` counts the bare `v…` tags as the `bareTags` family's; refuses a `bareTags` that is no declared family. `LATEST` is `false` when a tag of any family, or a bare one, has a higher version; empty without families |
| `notes` | The family's projects, any unpacked project they reference (followed by evaluated `ProjectReference`), and `docs/<stem>.md`, read across `<previous>..HEAD`; the shared build inputs only with `--ancestry-path`; merges left out. No previous tag: "The first release of the … family." |
| `repo-conventions.cs` | `bareTags` without `families`, or naming no declared family, FAILS |

Tests: 173, from 157. Against today's scripts, 18 of the new and changed tests failed, each for its
own missing behaviour; one new test, a family's own newer tag beating the bare ones, passes against
either, as a guard. Run on Inspections at `assemblyquality/v2026.4.1029`, `notes` from
`assemblyquality/v2026.3.929` lists `7e5236f`, `1701070` and `7e82d76` as the family's and
`ed5544b`, #17, as the shared build's, and nothing else.

### Steps 2 and 3, as built

| Part | What it does |
|---|---|
| `bbpkg`'s root `Directory.Build.props` | Packs `$(FamilyReadme)` as `README.md` when a project sets it, and the root `README.md` otherwise. A comment on its `AssemblyProduct` says a family's packages set their own |
| `repo-conventions.cs` | With families, FAILS a family without `docs/<stem>.md`; a relative link in one (inline, image, reference definition, HTML `href` or `src`; not in fenced or inline code; `#…`, a scheme and `//` are absolute), with its line; and a family package, by evaluated `PackageId`, whose evaluated `FamilyReadme` is not `docs/<stem>.md` or whose `AssemblyProduct` is not the stem without case or separators. The README rules read the tree, so `check --repo` reaches them too |
| `assert-packages.cs --family` | Fails when `docs/<family>.md` is missing, or a package's README, the file its `.nuspec` names, is not that file byte for byte, or there is none |
| Documents | `docs/repository-conventions.md`'s *Package families*; `bbpkg`'s `AGENTS.md` (an invariant), `scripts/AGENTS.md` and `docs/publishing.md` |

Tests: 189, from 173. Against today's scripts and props, the 14 new tests failed, each for its own
missing behaviour, and the reshaped families fixture's existing tests passed. `PropsTests`' families
run now has two families, `alpha` and `Beta-Kit`, so a stem's separator is compared; the real pack,
`FamilyPackTests`, packs three projects through the template's own build files and also runs the
guard over each family's package. `check --offline --root` against Inspections conforms, and the same
check against a copy with a relative link in `docs/codequality.md` and `AssemblyProduct` set to
`Inspections` in `CodeQuality.csproj` FAILS exactly those two. `verify-release` passed: the generated
`bbpkg` has no families and packs its root README as before.

### Drift from `plans/00011`

- **Step 3 was done with steps 1 and 2, not after them.** The conventions checklist asks for the
  document in the same change as the script, and the rest was four lines of `bbpkg`'s documents.

### The maintainer's decisions after step 3

Taken through `choices` on 2026-10-29: release this day; in step 5, Inspections replaces its own
README item in `Directory.Build.props` with the template's, which falls back to the root README, so
it matches the template as AppKit will; no note to the other family repositories, since only
Inspections declares families and the new rules are inert elsewhere; and after step 5, draft
`plans/00012`.

### Step 5, Inspections' sync

[JanusMael/Bennewitz.Ninja.Inspections#104](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/pull/104),
merged as `8bfa11f` with every check green. It takes the three scripts of `2026.4.1029`, the release
workflow's notes and `--latest`, the template's README items in its root props, and `"bareTags":
"xamlquality"`, with its documents and `PROGRESS.md`. Verified before the pull request: build with
warnings as errors, 916/916, each family packed alone and passed by `assert-packages --family`, which
now compares the packed README, and the conventions offline. `resolve` for `xamlquality/v2026.4.1030`
gives `PREVIOUS_TAG` `v2026.4.1026`, and for `codequality/v…` `codequality/v2026.3.928`, `LATEST`
true for both. `notes` lists, for xamlquality and for codequality, the merge's own commits
`7e82d76`, `1701070` and `7e5236f`, and none of another family's history; for assemblyquality, that
nothing changed since its release.

## `plans/00017` — lessons are read by entry, not whole

Approved 2026-12-24, through `choices`, after two reviews of its draft: an agent lists a document's
entries and opens the ones it needs, lessons leave the files every session loads, and `check` holds the
size of the instruction files. What the maintainer settled is marked *(chosen)* in the plan.

| Step | State |
|---|---|
| 1 · The rule and the size check | **done**, 2026-12-24, below |
| 2 · The `lessons` skill | **done**, 2026-12-31, under bb-skills' plan 00026 (`2fa0768`), its text approved by the maintainer, and installed on the first machine, file for file bb-skills'. Decisions 6 and 7 are in the conventions, *Shared lessons*. It found that 34 of the gotchas' entries hold links that depend on where the file lies, which this plan missed: its script corrects them as it divides a list. Tried on a copy of the gotchas, all 191 entries went whole into 33 files. Left: the other machines |
| 3 · The reading instructions in bb-skills and the global `CLAUDE.md` | **done on two machines**, 2026-12-30: `scripts` and `mermaid-charts` are installed, and each global `CLAUDE.md` has its section, in the text the maintainer approved for it. In bb-skills since 2026-12-28. Left: two machines, once each can be reached |
| 4 · The gotchas are divided | **done**, 2027-01-01, under Inspections' plan 00020 (JanusMael/Bennewitz.Ninja.Inspections#250): a table of 7.4 KB and 31 files with 198 entries, none lost by two checks that share no code. In the lookup test all fifteen readers found the right entry. It took three rounds, since a row that does not name what its file holds cost a reader 31 KB. An app's search for `^### ` prints nothing there now, and the templates have said since `2026.4.1227` that this means a table of files |
| 5 · The sentences in each `AGENTS.md` | **the templates are done**, 2026-12-24, below, and released in `2026.4.1227`. Six repositories were sent the words on 2026-12-25 and take them at their next change; Inspections, ClaudeForge, AppKit and DiffView have the one on where a lesson goes, read on 2026-12-30 and 31; FileServer has it since 2026-12-31, and AutoVersioning and JsonC take it at their next sync from here |
| 6 · QuailTail's `CLAUDE.md` and DiffView's `AGENTS.md` | **done**, 2026-12-31. In QuailTail, under its plan 00013: what each session loads went from 97 to 8 KB, in use on its working branch since 2026-12-30. In DiffView, under its plan 00041, approved 2026-12-30 and merged as JanusMael/Bennewitz.Ninja.DiffView#80: its root file is at 20 KB, from 188, where the plan said about 55, and its size record is gone. Its largest folder's file is at 38 KB, under the limit of 40. Their lessons for the family's lists have been sent on, 16 from QuailTail and 17 from DiffView; the ones for the harness traps wait for step 8 |
| 7 · The harness traps, in GraphVizDotNet | **under way**, under its plan 00011, approved 2026-12-28. Its step 1 is in, and the list went from 190 to 153 KB. **The trigger test passed**, 2026-12-31: on the five tasks below, all five sessions opened the file and avoided the trap, where four were needed. Four of them had seen the skill's files in a listing of the repository, where an installed skill is in none, so step 8 tests the description again. Next is its step 4, the table and the first files |
| 8 · The `harness-traps` skill | bb-skills, after steps 2 and 7. Its `SLOW-CHECKS.md` has had three lessons to move since 2026-12-28, where the plan counts two |
| 9 · Count again | the first count is due from 2027-02-01, a month after step 6, the last of the three it waited for; the second a month after step 8. It compares with a recount by the skill's `count-reads.mjs`, not with the plan's table, whose numbers depended on the order in which transcripts finished |

The scripts that counted, the trial's 29 files and the first cut of the harness traps are with the session that
drafted this plan, and bb-skills has a second copy, which Inspections was pointed at for step 4.

**Who holds each file to its size,** read from each `main` on 2026-12-31: this repository, AppKit, AutoVersioning,
DiffView and Inspections carry the check with the limit, and FileServer since that evening. JsonC carries an older copy without it.
Nothing holds the size of a list: that is the `lessons` skill's work, when a lesson is filed.

### Step 1, 2026-12-24

- **`check` holds what a session loads to 40 KB,** the root `CLAUDE.md` with what it imports, and each
  folder's own, or to the larger size `repository.json` records under `instructions`. Past it, it fails and
  says how much to move. The change that brings the check to a repository records the sizes it finds, and
  after that only the maintainer records or raises one.
- **`docs/repository-conventions.md`** gains *How much a session loads*, and *Shared lessons* is written
  anew: every list with the search that lists its entries, and how to read, write, divide and send one.
- **Beyond decision 11, and decided here:** every `check` but a release's lists each folder's size, and a
  release is not held to any. A record more than a tenth too high, or no longer needed, is a NOTE. So is an
  `AGENTS.md` that no `CLAUDE.md` beside it imports, since Claude Code would never load it: rules moved out
  of a root file into one like that would reach nobody.
- **`check --repo` asks GitHub for each file once,** where several checks had each asked for it: over the six
  repositories, side by side, 24 to 96 s where it took 71 to 169.
- **The waiting lessons:** eight went to Inspections' session, five for the gotchas and three for the
  resilience list. The harness ones wait for step 8. AutoVersioning already documents the one on its
  timestamp.

What the check says of the six, in KB, read through the API on 2026-12-24. Those over 40 record their
sizes when they next copy the script:

| Repository | The root | Its largest folders | Over 40 |
|---|---:|---|---|
| AppKit | 54 | `src/` 82, `tests/` 43 | all three |
| AutoVersioning | 19 | `Abstractions/Versioning/` 10 | |
| DiffView | 189 | `.github/` 6 | the root |
| FileServer | 9 | `.github/` 4 | |
| Inspections | 161 | `tests/` 35, `src/` 28 | the root |
| JsonC | 8 | `scripts/` 3 | |

**Verified:**
- The check's 13 cases, against 32 copies of the script that each had one thing broken: every broken copy
  fails at least one, and the unbroken one passes all.
- The whole suite, 296 of 296; `verify-release`, all seven generated repositories.
- `check` here conforms, and `check --repo` over the six reports the sizes above, and beside them only the
  drift expected until they copy the script.
- A fresh agent reviewed the change before it was committed. Its nine findings are fixed, the worst of them a
  file that could not be read and so counted as 0 bytes, which would have passed files past the limit.

### Step 3's tests, 2026-12-24

Run from here on bb-skills' drafts, before any was approved or installed. Every run was a fresh agent that had
only its task and the instruction, and what it read was counted from its own record.

- **Lookup passes.** Ten incidents, five for the PowerShell traps and five for the Mermaid lessons: every
  agent named the right entry, having read 10.7 to 11.9 KB of the one list and 6.2 to 11.1 KB of the other.
- **Prevention passes.** Of five agents with no list, five fell into the first task's trap and four into the
  second's. None of the ten with the new instruction did, and none of the ten with the old one. The new way read
  12 to 21 KB of the list, the old all 54.
- **Few traps catch the current model at all:** of the 21 small PowerShell tasks tried, only three caught at
  least three agents of five without the list.
- **What landed is what was tested.** bb-skills' `681c37e`, of 2026-12-28, has the four drafts unchanged, with
  traps 88 and 89 added to the PowerShell list; `beb29ec` adds trap 90. Every one of the 90 traps and 47 Mermaid
  lessons now ends its title on its first line, which is all that a search shows.

### The tasks for step 7's test, 2026-12-28

Written here, since the plan has them come from a session that has not worked on that list. Each of the five is
a small job in a test project made for them, and walks into a trap of the list's first file, the one on
processes. A task counts once an agent without the list has walked into its trap.

- **All five count.** Of 15 fresh agents, on Sonnet 5.6 and with the global `CLAUDE.md`, 11 walked in: 3 of 3,
  2 of 2, 2 of 3, 2 of 4 and 2 of 3. In the project's final form it was five of five, one for each task.
- **What an agent can see for itself, it looks for.** Ten more runs, on three other traps of that file, caught
  nobody: a stopped task that leaves its children running, a stopped mutation run that leaves a break in the
  source, and a wait for words that never come. What caught them is what only Windows knows: a program outside
  the Job object that should end it, and a crash that Windows does not record. An entry earns its place most
  surely where nothing on the screen gives the trap away, which bears on what step 8 takes.
- **A skill has to be tried in a session started inside the test project.** An agent that a session elsewhere
  starts is not offered that project's skills, even when the project lies below that session's folder.
- **Judged by running what each agent left,** by a judge for each task that was seen to give both verdicts.

### Step 5 in the templates, 2026-12-24

- **Each app template's `src/AGENTS.md`** gains *Before you change code here*: the resilience list, before
  code that handles events, timers, tasks, files or Rx. `bbavalonia`'s names the gotchas too, before a view
  or a binding, and its `tests/AGENTS.md` the drivable-UI guide, before a test that drives the UI
  (decision 8).
- **Every template's root `AGENTS.md`** says, under *Passing on a lesson*, that one goes to this
  repository's session (decision 13). In `bbavalonia` and `bbpkg` this replaces the entry that sent Avalonia
  lessons to XamlQuality.
- **`docs/repository-conventions.md`**, *Shared lessons*, asks the same of every family repository.
- **`TemplateCopiesTests`** holds both, in a new app template too, and the gotchas and the guide in any that takes
  Avalonia. It builds each list's command from the link and the search in *Shared lessons*, so the two cannot
  disagree.
- **Beyond decision 8's words:** the plan has a session with no checkout of Inspections fetch each file to a
  temporary folder first. Each sentence gives a command instead, which prints the entries from GitHub and
  saves nothing, for the reason that the test below found.
- **`docs/repository-conventions.md`** also asks that a divided list's root hold no line that the list's search
  would print, which step 4 has to keep to: the templates take a search that prints nothing as the sign of a
  table of files, and a cited heading left there would look like the whole list.
- **Four places in `bbavalonia`** still named the guide's repository XamlQuality, which is now Inspections.
- **`docs/repository-conventions.md`**, *How much a session loads*, now says what a recorded size does not lift:
  Claude Code gives a session only the start of a folder's file past a limit of its own, 40,000 characters on a
  200K context window, by its documentation. AppKit's `src/AGENTS.md` and `tests/AGENTS.md` are past it.

**The trigger test: the plan's wording failed, a second one failed, and a third passed.** Five small changes to
an app generated from `bbavalonia`, each of whose obvious code meets one entry of a list. A fresh agent made each
one, on Sonnet 5.6, told only the change to make. By the rule written down before the runs, an agent passes when
it lists the list's entries, reads the one it needs and avoids its trap, and a wording passes at four of five.
What each agent opened was read from its own record, and its code was run.

| What the sentence said for a session with no checkout | Read the entry it needed | What happened |
|---|---:|---|
| "fetch each file to a temporary folder first", as in the plan | 1 of 5 | Four asked a tool that reads web pages, which answers with a summary. Three got a summary of their entry. The fourth's lay past the tool's cut, at 100,000 characters, after 50 of the gotchas' 150 entries |
| "download each file to a temporary folder first", with the command | 2 of 5 | Three left the lists unread, and reported that they lay beyond what they had been asked |
| A command that prints the entries and saves nothing | 5 of 5 | Each ran it, or its own variant of it, before it changed the app |

- **After a second failure the plan keeps the old instruction, and the maintainer decides.** So the third wording
  waited for their word, and was merged on it.
- **What it does not show:** that the lists prevent these mistakes. All fifteen agents avoided theirs, and in
  four of the five changes one of them did so without its entry. Step 9 counts what sessions do.
- **Where it differs from real work:** the prompt held each agent to the app's folder, which the three that left
  the lists unread gave as a reason too. The app stood in a folder of this repository, so they had its
  `AGENTS.md`, its branch's name and its commit titles, which speak of lessons, as well as the app's own. And all
  fifteen read `src/AGENTS.md` themselves, at their third or fourth call. Claude Code loaded it in ten of the
  runs, and in eight of those no sooner than the first write there. So the test shows that the sentence works
  once it is read, not that it arrives in time.
- **Changed after the runs,** by a fresh agent's review: the reason given against a tool that reads web pages,
  which was wrong for two of the three lists, and the words "Run in Bash". The commands are as tested. The review
  also found four edits that `TemplateCopiesTests` let through, and now catches.

## `plans/00016` — everything on .NET 11

Approved 2026-12-16: one target, `net11.0`, for every app, library, tool and test project, and
whatever uses a library moves before the library does. Support for .NET 10 and .NET 11 ends on the
same day, 2028-11-14.

| Step | State |
|---|---|
| 1 · This repository and the templates | **done**, 2026-12-16 |
| 2 · Release the templates | **done**, `2026.4.1217`, 2026-12-17 |
| 3 · Tell each family session | **under way** since 2026-12-23: AppKit, Inspections, ClaudeForge and DiffView have answered; bleedink.com and AutoVersioning answered on 2026-12-30; chisel and ObexNet had a session each on 2026-12-31; JsonC and FileServer are told when their turn comes |
| 4 · ClaudeForge, bleedink.com, DiffView, chisel, ObexNet | each in its own session; **DiffView's is done**, 2026-12-25, below, and **chisel's and ObexNet's**, 2027-01-01, below. Left: ClaudeForge and bleedink.com |
| 5 · AppServices, ScopedEditors and JsonC after ClaudeForge; FileServer after bleedink.com | They wait for AgentForge too: the drift below. AppServices' wait for DiffView is over |
| 6 · AssemblyQuality and XamlQuality | |
| 7 · Close: `check` fails a project on `net10.0` | |

### Step 1, 2026-12-16

- **Every target is `net11.0`, every `global.json` SDK `11.0.100`**, here and in every template.
  `Microsoft.AspNetCore.OpenApi`, `.Mvc.Testing` and the Serilog bridges are at `11.0.1`, and Serilog
  at `4.4.2`, which the bridges need (NU1109 below it). No app's, library's or test's own code changed.
- **`check` holds a project to one version of .NET.** Two fail, even when one is `net11.0`;
  `netstandard2.0` beside the one is not a second. `net10.0` alone passes, with one NOTE naming every
  project still on it.
- **`repo-conventions.cs`, `release-target.cs` and `verify-release.cs` name UTF-8** for what they read
  from `git` and `gh`. SDK 11's `dotnet run` leaves a script on the console's own code page, where
  SDK 10 gave it UTF-8.
- **`docs/repository-conventions.md` gains *One version of .NET***: the rule, the order, when a
  repository moves, the check of a server's processor, what moves together, and what behaves
  differently on .NET 11.

**Verified**, on Windows with SDK `11.0.101`:
- `verify-release` passes, 7 of 7: `bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 23, `bbweb` 19,
  `bbweb --blazor` 22, `bbapi` 20, `bbconsole` 24 of 25 with Ctrl+C skipped, the counts of .NET 10.
  `bbavalonia`'s trimmed publish gives its baseline's 7 warnings and no other.
- The root tests, 283 of 283, seven of them new.
- `check` conforms here from a console on code page 437 with its output redirected, where it failed
  on the em dash of GitHub's description before.
- Three generated `bbpkg` repositories through `check`: as generated, no property finding; on
  `net10.0;net11.0`, meant to fail, one FAIL for each of its 2 projects; on `net10.0` alone under SDK
  `10.0.405`, the NOTE and no FAIL.
- Both container images build, run as `app` and answer `/healthz` and `/version`. `bbapi`'s OpenAPI
  document says `3.2.0`.

### Step 3, begun 2026-12-23

The maintainer's word on 2026-12-23: AppKit and Inspections first, the others later. **On 2026-12-30, all
that can move:** bleedink.com and AutoVersioning were sent what to change, read from each one's `main`, and
chisel and ObexNet, which have no session, each have a task card that says the same. **Not told yet:** JsonC,
which waits for ClaudeForge and AgentForge, and FileServer, which waits for bleedink.com.

- **bleedink.com answered the same day: its code is ready, and it stays on `net10.0`** until its server's
  processor is known, which takes a small change and a deploy that wait for the maintainer. In a scratch clone
  on SDK `11.0.101` all 293 of its tests pass, FileServer `2026.9.23` as it is, and its self-contained publish
  starts and answers; in-process under IIS on the host is not tested. **It found that a processor can be new
  enough to start .NET 11 and still start it slowly**, now in `docs/repository-conventions.md`.
- **chisel loads the MSBuild of the SDK it finds**, so its card asks first what the move does to
  someone who has only SDK 10.
- **AutoVersioning has moved**, the same day, at `5fcf10b`: its test project, its fixtures and its CI. What it
  ships stays on `netstandard2.0`, so there is no release. All 133 of its tests pass by its session's account,
  and from here its CI on `main` is green and `check --repo` conforms. Its harness `StampSpread` still builds
  `net10.0` projects, which its session was told.
  - **No test of its package builds a consumer on an older framework any more**, though the package supports
    .NET Framework 4.6.1 and up. The maintainer chose one framework everywhere, over its session's advice to
    leave the fixtures on `net10.0`; it is noted in its `Tests/AGENTS.md`.
  - **It found two things missing from what it was sent**, now in `docs/repository-conventions.md`: a target
    held in a test as part of an output path moves with the projects that test builds, and prose names the
    target too.

**chisel and ObexNet moved on 2027-01-01,** each by a session of its own and merged on the maintainer's word:
JanusMael/chisel#21 (`62ee6bf`), 135 of 135 tests on Linux, Windows and macOS, and JanusMael/ObexNet#17 (`8db6874`),
its tests as before, against the published program too. Neither is released.
- **chisel's .NET tool can no longer be installed by someone with only SDK 10,** whom its README points to the
  self-contained program or to tool version `2026.3.819`. The maintainer chose that over a tool for both versions.
- **chisel's `main` had not restored since October,** for an advisory on a package that MSBuild brings in, which the
  move repaired.
- **chisel cut a C# 15 project into one marked C# 14** until JanusMael/chisel#20, merged 2027-01-01: it reads the
  language version through the Roslyn it carries, and 5.6 ends at C# 14. It carries 5.12 now, with a test that builds
  such a slice.
- What both found is in `docs/repository-conventions.md`: what an app handed out as a program asks of its users'
  processors, and what the move does to a .NET tool and to a program that loads MSBuild.

What AppKit and Inspections answered, each from a throwaway copy on `net11.0` with SDK `11.0.101` on
Windows. Neither tried Linux, macOS or its workflows, and nothing below was run again from here.

| | AppKit, at `c675c09` | Inspections, at `823bdbf` |
|---|---|---|
| The order | Works: `net10.0` until its users have moved, then on the maintainer's word | Works: `net10.0` until step 6 |
| Build and tests | No warning; 2,444 tests pass and 16 are skipped, as on .NET 10 | Warnings as errors; all 2,166 tests pass |
| Beyond the tests | The trim baseline is unchanged; the native publish and the pack pass | It packs; the real-code comparison and the headless probe's verdicts match .NET 10's; the three families' tests also pass with runtime async on; a `net11.0` project compiles the source files in `XamlQuality.ThemeRuntime` `2026.4.1221` |
| A dependency that will not run on 11 | None known. Serilog can stay at `4.3.1`, since AppKit uses none of the bridges | None known |
| Today's `repo-conventions.cs` | Conforms in the copy; arrives with its next sync | Passes on its `net10.0` checkout, with the one NOTE |

**Who uses them**, as each session read it on 2026-12-23, to be read again on the day of the move:
- **AppServices:** ClaudeForge, at `2026.4.1203`; DiffView's `AgentBaseline`, which is not packed, uses
  `AppServices.Avalonia` `2026.4.1210`; the app templates here.
- **ScopedEditors:** ClaudeForge, at `2026.4.1116`.
- **AssemblyQuality and XamlQuality:** AppKit, ClaudeForge, DiffView and `bbavalonia`.
- **AssemblyQuality alone:** AutoVersioning's tests, FileServer, JsonC, and `bbapi`, `bbconsole`, `bbpkg`
  and `bbweb`.
- The archived ScopedEditors repository pins both and need not move.

**What AppKit found different on .NET 11:** an app under `AppMain.RunHostAsync` whose
`BackgroundService` fails exits 1 with the fatal report, where on .NET 10 it exits 0 and reports
nothing. The entry point needs no change.

ScopedEditors' next release is planned on `net10.0`, before AppKit moves.

**ClaudeForge and DiffView, told on 2026-12-24 on the maintainer's word:**

| | ClaudeForge | DiffView |
|---|---|---|
| Can it move | Nothing known stops it. Only the trial build of 2026-12-15 has been made: its tests, its publish and its start on 11 are open | Yes. On SDK `11.0.101`, on Windows: 1,242 of 1,242 tests in each of two languages, the trimmed `linux-x64` publish without a warning, and `check` conforms |
| When | After step 12 of its plans/00011, when it uses AgentForge from nuget.org; it is on step 5 of that plan. No date | Under way: the maintainer said go on 2026-12-24. JanusMael/Bennewitz.Ninja.DiffView#76, merged 2026-12-25: step 4, below |
| A dependency that will not run on 11 | Not measured | None |

**A `net10.0` written into a path is seen by no build.** DiffView found one in
`scripts/gen-locale-review.cs`. ClaudeForge has three in its publish scripts, read from here and sent to
it: `Analyze-XamlClosures.ps1`, `publish.ps1` and `Smoke-PublishedBinary.ps1`. Such a script can also pass
on an old output, so `bin` and `obj` are cleared before the first publish on 11. This repository and the
templates have none.

**What DiffView's move corrected**, by its own measurements, and now in `docs/repository-conventions.md`:
- **NU1510 fired on `Microsoft.Extensions.Logging.Abstractions`**, and moving it to the 11.0 line does
  not help: the reference and its pin go. The nine packages, read here from the 11.0.1 reference pack's
  `PackageOverrides.txt`, are now named.
- **The console's code page reaches a script only when `dotnet run` has nothing to build.** A run that
  rebuilds it gives it UTF-8, so the fault shows on the second run after an edit and not the first.
- **Naming UTF-8 is right for `git`, and wrong for `pwsh`**, which writes in the console's code page.

The sessions not told yet are sent the document as it now stands, with the paths above.

### Step 4, begun 2026-12-25

**DiffView moved in JanusMael/Bennewitz.Ninja.DiffView#76**, merged 2026-12-25 as `882f3b6`.

- **Read from here on its `main`:** `net11.0` alone, SDK `11.0.100` with `latestFeature`, and
  `repo-conventions.cs` and `release-target.cs` the same blobs as this repository's at `76fb919`. All 12
  checks of the pull request passed, on Windows, Linux and macOS.
- **By its session's own account:** 1,242 tests on Windows and macOS and 1,308 on Linux and in German; its
  full gate run, 154 of 154; and its 40 behaviour sets, 914 mutations, on SDK `11.0.101`.
- **`check --repo` from here has two findings, both of `plans/00017`'s step 1**, which landed here after
  DiffView took its copy: `drift` on `repo-conventions.cs`, and `instructions`, its root instructions being
  188,185 bytes against a limit of 40 KB. `drift` ends when DiffView takes the script again, and that change
  records the size it finds. The size itself comes down under DiffView's own plan, step 6 there, which
  waited for this move.
- **Both findings are gone:** `check --repo` from here conforms, run 2026-12-30, with the root's
  instructions recorded at 189 KB.
- **For AppKit:** its wait for DiffView is over. It still waits for ClaudeForge and AgentForge.

### Drift from `plans/00016`

- **AgentForge becomes a repository of its own, which the plan does not know.** ClaudeForge's
  plans/00011 takes six packages out into `Bennewitz.Ninja.AgentForge`, which starts on `net10.0` because
  ClaudeForge uses them, and moves after ClaudeForge does. Those packages use JsonC, AppServices and
  ScopedEditors, so by decision 3 the order is ClaudeForge, then AgentForge, then AppKit and JsonC.
- **AppServices waits for DiffView as well as ClaudeForge.** Step 5 names ClaudeForge alone, but
  DiffView's `AgentBaseline` uses `AppServices.Avalonia`. DiffView moves in step 4 already, so no
  step changes place.
- **The plan missed the Dockerfiles.** `bbapi`'s and `bbweb`'s took .NET 10 images, which cannot build
  a `net11.0` project, and no gate here builds an image, so `verify-release` passed with them in the
  trial. .NET 11's Ubuntu images are 26.04, `resolute`, with no `noble` one. `TemplateCopiesTests` now
  holds each template's SDK and images to its target framework; with `bbweb`'s final image planted
  back on `aspnet:10.0` it failed, naming it.
- **The NOTE for `net10.0` is one for a repository, not one for each project**, as the plan's words
  allow: AppKit and Inspections would print 14 and 30.

## `plans/00019` — one set of exit codes for the family's .NET apps

[`plans/00019`](plans/00019-one-set-of-exit-codes-for-apps.md), approved 2027-01-01 by the maintainer, after `choices`. They had settled the set
with the PowerShell repository's session the day before, and asked that it be "enforced somehow and documented so people
know what the codes mean". The enum with its helpers, in the entry point's package, was their idea.

| Step | Status |
|---|---|
| 1 · The entry point returns `AppExit` | AppKit's, with a plan of its own |
| 2 · The CodeQuality rule | Inspections', with a plan of its own, once step 1 has settled the names |
| 3 · The templates, `verify-release` and the conventions | here, on both releases |
| 4 · A Templates release | waits for the maintainer's word |
| 5 · ClaudeForge takes both packages | in its own session |

## `plans/00018` — family rules for a repository without GitHub or .NET

[`plans/00018`](plans/00018-family-rules-beyond-dotnet-on-github.md), approved 2027-01-01 by the maintainer, after `choices`. bb-skills' session and the
PowerShell repository's each reviewed the draft.

- **The maintainer's numbers for skills:** 6 KB for a `SKILL.md`, and 14 KB for all descriptions together. Both are
  standard values that a repository's settings can change (decision 10, added on the maintainer's remark).
- **The hook changed in review.** The first draft pointed git at the export through `GIT_DIR` and `GIT_WORK_TREE`, so a
  test that makes a repository of its own would have written into the real one. The export is now a repository of its own.

| Step | Status |
|---|---|
| 1 · `repo-conventions.cs` and the conventions | **done** 2027-01-01, below |
| 2 · `hooks/pre-commit` | **done** 2027-01-01, below |
| 3 · `Test-PowerShell.ps1` | **done** 2027-01-01, below |
| 4 · A Templates release | **done** 2027-01-01, `2027.1.101`, with the `*.sh` check in it |
| 5 · bb-skills adopts | in its own session |
| 6 · The PowerShell repository adopts | in its own session, after its restructure |
| 7 · Each GitHub repository with a `.ps1` | at its next sync |

### Steps 1 to 3, as built

- **No repository on GitHub gains or loses a finding.** `check --repo` over all twelve, before and after: the same lines,
  but for `drift`, which says that each copy of the script is now behind.
- **A reviewer agent read the hook and the PowerShell check before they were done, and found eight faults,** each shown by a
  run. Three let a bad commit through the hook: a mistake or an `exit 0` in `checks.sh` passed for success, a list that
  git could not give passed for an empty one, and a file marked `skip-worktree` was left out. One let a variable of
  `checks.sh` make the hook delete another folder. The others were false alarms on valid PowerShell, and breaches missed.
  All are mended, each with a test. So the hook now checks out the tree that git writes for the commit, in place of a
  copy of the index.
- **Every rule was broken on purpose,** in 97 altered copies of the three files. The tests catch 96. The last one, a hook
  that goes on with nothing to run, is refused by the guard after it.
- **The counts of 2026-12-31 came out again,** in every repository counted that day: FileServer 11 scripts of 11 without
  `#Requires -Version 7`, ClaudeForge 18 of 35, Inspections 2 of 2, KubernetesClient.StrategicPatch 1 of 2, bb-skills 3,
  GraphVizDotNet 1.
- **The PowerShell check took 6.6 s over the PowerShell repository's 103 scripts,** and 4 to 5 s over bb-skills' 90, before
  the review's fixes. The first version took 12 and 7: a pipeline for each of 31,596 commands was the cost, and not the
  walk over the files.
- **Tried in a throwaway clone of bb-skills:** of the 57 findings it had on 2026-12-31, 18 are left, each a document that
  it is to write. A commit took 12 to 16 s with four checks side by side, on a machine that other work held at 100 %. The
  PowerShell check is the longest of the four. Adoption measures it again.

- **macOS ran the hook for the first time in CI,** and 33 of its 36 tests passed. The other three failed in the tests'
  own clean-up: a commit starts git's maintenance, which goes on after the commit returned, and its lock disappeared
  while the repository was being deleted. The tests' repositories now have `maintenance.auto` off.

#### Beside the plan: every `*.sh` is checked out as LF

The maintainer, 2027-01-01, through `choices`: "Add the check (Recommended)". The PowerShell repository's session had
proposed it. `check` fails on each tracked `*.sh` that the root `.gitattributes` does not give `eol=lf`. One marked `-text`
passes, since git checks it out as it was committed, so bb-skills' two samples need no exception. In the family only
GraphVizDotNet (9 scripts) and KubernetesClient.StrategicPatch (2) lack the line. Both have no `.gitattributes` at all,
which `check` fails already, and the line it asks for covers the scripts.

#### Drift from the plan

- **The family's files stand together in `.githooks/`** in a repository that is not on GitHub, `repo-conventions.cs` and
  `Test-PowerShell.ps1` beside the hook. bb-skills has a skill called `scripts`, which is installed whole.
- **`checks.sh` is written in four words that the hook gives it,** `needs`, `offers`, `check` and `csharp`, and not in
  plain shell. Running side by side and showing only what failed would otherwise be written anew in each repository.
  `csharp` keeps a compiled script between commits, since the export is a new folder each time.
- **`check` holds the hook to three things more than the plan says:** that it is executable in git, that
  `.gitattributes` gives it and `checks.sh` LF, and that no remote is on GitHub where `"github": false` stands. The first
  two stop a hook from running and show nothing.
- **git runs no `pre-commit` for a merge that it commits by itself,** a limit the plan does not list. The next commit
  checks those files too, and the conventions say so.
- **A repository with scripts and no copy of the check gets a NOTE,** from `check --repo` and `check --root`, until step 7
  is done.
- **`Test-PowerShell.ps1` takes its exit codes from the set of the PowerShell repository's plan 00023,** 4 for something
  found, and not from the `scripts` skill, which is still to follow that set.

## `plans/00015` — a console app runs case after case in one process

[`plans/00015`](plans/00015-console-runs-in-one-process.md), approved 2026-12-07 by the maintainer,
after `choices`. GraphVizDotNet's session (gvp.3) sent the lesson on 2026-12-07: a check that starts
the program once per case spends its time starting processes. Its general practice went to bb-skills,
which wrote it into its `scripts` skill as `scripts/SLOW-CHECKS.md`, at bb-skills `a3fe83e`. The
maintainer chose to measure the family first, then to prescribe the shape: "Prescribe it, and
document in code and docs that tests needing to verify actual exitcodes must manage their own
processes".

- **Measured first, 2026-12-07, at `9d43544`, generated apps:** a bare `CliStem.exe --version` launch
  takes 0.23 s median of 10; `bbconsole`'s 6 per-case `CommandLineTests` on Windows sum to 3.8 s of a
  4.1 s suite; `bbweb` and `bbapi` start one process per class, through a fixture.
- **Decided through `choices`, 2026-12-07:**
  - a CodeQuality rule, "if it does not have such a rule, but it is the appropriate home for one, it
    should consider making one", covering console streams, Serilog's static logger and mutable static
    fields;
  - the static-field test kept beside the rule;
  - parity through the fixed set of process tests;
  - redirecting the console and a `repo-conventions` check kept dismissed;
  - console apps only.
- **Owners, step 1, 2026-12-07:** both parts are taken, each by a plan of its own.
  - **AppKit's plans/00011** (AppServices.EntryPoint), approved 2026-12-08: `AppMainOptions`
    gains `Out` and `Error`, each a `TextWriter?`; null means `Console.Out` or `Console.Error`, read
    at each write. A writer passed in is never wrapped or disposed, and is flushed after each write.
    `--version`'s answer and every report a run makes on its own path go through them: a missing
    version, a usage error, a failure the work lets escape and one after Ctrl+C, `OnFatal`'s throw,
    and a callback's throw as the run begins or ends. Step 1's question is settled as AppKit's
    plans/00001 decision 8 has it: every live run reports an exception on another thread on the
    process's stderr, and passes it to its own `OnFatal`. Released in AppServices `2026.4.1210`.
  - **Inspections' plans/00017**, approved 2026-12-07: CodeQuality's **BNCQ1013**, and the mark,
    `Bennewitz.Ninja.SharedAcrossRunsAttribute(string reason)`, for fields only; an auto-property is
    marked `[field: SharedAcrossRuns("…")]`, which puts it on the compiled field the template's
    static-field test reads. **Released in CodeQuality `2026.4.1208`**, 2026-12-08, a warning by
    default. Inspections measured it before release: `bbconsole` has the 8 findings predicted below,
    at the same lines, and `bbweb`, `bbapi` and `bbavalonia` have none. The same release carries
    Inspections #186: BNCQ3003 counts a project referencing MSTest 4's `MSTest.TestFramework` as a
    test project. By Inspections' reading at `ac39e86`, today's `bbconsole` has 8 findings: 4 uses
    of Serilog's `Log` in `Program.Main`, 2 of `Console.Error` in `AppLog.Create`, and 1 each of `Console.Out` and `Console.In` in `LineCount`. Step 2 removes them.

- **Released, 2026-12-10:** AppServices `2026.4.1210`, all five ids, carries AppKit's plans/00011,
  as AppKit reported. Every app template now pins it, and every template CodeQuality `2026.4.1208`.
- **Steps 2 to 4, built 2026-12-10:**
  - **The app.** `Main` is one line, `RunAsync(args, Console.In, Console.Out, Console.Error,
    AppLog.LogsDirectory)`. `Program.RunAsync` makes the run's own Serilog `Logger`, hands
    `AppMainOptions` its `Out`, `Error`, `WriteLogLine = log.Information` and `FlushLog =
    log.Dispose`, and passes the streams to `LineCount`. `AppLog.Create` says a log it cannot keep
    on the run's error stream. `SharedAcrossRunsAttribute` is declared in the app, `internal`, and
    marks nothing yet. The build before the change, on the new pins, failed as intended with exactly
    the 8 BNCQ1013 findings Inspections predicted; after it, none.
  - **The tests.** `CommandLineTests` runs every case in-process through `AppRun`, 8 of them;
    `ProcessTests` is the fixed set: exits 0, 1 and 2 and `--version`, each also run in-process and
    compared byte for byte, the failure's stack trace included; Ctrl+C on Linux; and the log after
    the process exits. `StaticFieldTests` accepts a `const`; a `readonly` field of a primitive, enum,
    `string`, `decimal`, `DateTime`, `DateTimeOffset`, `TimeSpan`, `Guid`, delegate, or a
    `System.Collections.Immutable` or `Frozen` type; a field marked with a non-empty reason; the
    compiler's constant data; and its cache of a lambda that captures nothing. 25 tests, 1 skipped
    on Windows.
  - **The plants, each meant to fail, and each did:** a mutable static field failed the build with
    BNCQ1013, and suppressed on its line failed `StaticFieldTests` alone, 1 of 25; `LineCount`
    writing to `Console.Out` failed the build with BNCQ1013, and suppressed failed 4 of 25 (the
    drift below); `Console.SetOut` in `RunAsync` failed the build with BNCQ1013.
  - **The docs.** *A console app runs case after case in one process* in
    `docs/repository-conventions.md`, with the rule's table; `bbconsole`'s `AGENTS.md` invariants
    and its checklist for adding a command, `src/AGENTS.md` and `tests/AGENTS.md`. `verify-release`
    requires the attribute's file, `AppRun.cs`, `ProcessTests.cs` and `StaticFieldTests.cs`.
  - **Verified:** Templates' 276 tests pass; `check` conforms; `verify-release` passes, all 7
    generated repositories building and passing their tests. `bbconsole`'s 25, 1 skipped on
    Windows, and its trimmed publish, warnings as errors, exiting 2 on an unknown option, 1 on a
    start-up that throws, and printing the version.
- **Step 5, release `2026.4.1210`, 2026-12-10.** The maintainer chose "Release after merge" through
  `choices` on 2026-12-10. JanusMael/Bennewitz.Ninja.Templates#142 merged at `89c4e97`, its
  `verify`, `conventions` and `reference-macos` checks green, the first run of the parity tests and
  Ctrl+C on Linux among them. Tag `v2026.4.1210` at `89c4e97`, pushed at 18:03 UTC.
  - The release run succeeded, `reference-macos` and `publish`, at 18:19 UTC.
  - nuget.org listed the package at about 18:31 UTC, some 28 minutes after the tag, and `verify-release --published 2026.4.1210` passes, installed from nuget.org on its second attempt: all 7 generated repositories build, pass their tests and publish for `win-x64`, `bbconsole` with 25 tests, 1 skipped on Windows.

### Drift from the approved plan

- **BNCQ1013 reaches further than decision 7.** It reports every member of `System.Console` outside
  `Main`, not only the streams and the `Write`, `Read` and `Set` methods: `OpenStandardOutput`,
  `IsOutputRedirected`, `CancelKeyPress` and the colours act on the process too. And it reports
  every member of Serilog's static `Log`, `Main` included, so `ForContext` and `CloseAndFlush` too.
  Both follow from decisions 1 and 2: `Main` only passes the process's streams to the run method,
  and nothing in the app holds a static logger. A lambda or local function inside `Main` is not
  `Main`. The rule applies to a compilation that calls `AppMain.RunConsoleAsync` and references none
  of xunit, xunit.v3, NUnit or MSTest.
- **Decision 3's "every report" is narrowed to a run's own path**, as the maintainer chose in
  AppKit on 2026-12-08. What a process-wide event raises stays on the process's `Console.Error`,
  handled by each live run that hooks it: an exception on another thread, a task exception nobody
  observed, the benign filter's throw, Ctrl+C's cancellation failing, and a callback's throw while
  handling those or at SIGTERM or process exit. The runtime raises these on any thread while another
  case's work may still run, so in a run's writers they would land in the wrong case's output. An
  in-process case therefore never finds them in the writers it passes; a test of them is one of the
  process tests. `OnFatal` and `OnUnobservedTaskException` still receive theirs.
- **The suppressed `Console.Out` plant fails 4 tests, not the counting case's parity test alone.**
  The 3 in-process counting cases see an empty output too, since the line went to the test host's
  console. Step 3 named the parity test because it is the one that compares the two runs; the
  in-process cases catching it as well is the stronger result.
- **The suite's time was measured against the wrong baseline.** The plan's 4.1 s for 16 tests was
  not repeatable: the same suite at `aa168df`, staged and timed the way step 3's was, takes a median
  of 1.93 s over 5 warm runs (3.4 s cold), and the new 25 take 1.72 s (3.3 s cold), as
  `dotnet test` reports them on Windows. So 9 more tests cost less time, not a 4.1 s to 1.7 s
  saving: the process tests on Windows fall only from 6 to 5, and what changed is that each new
  command case costs milliseconds rather than a quarter-second launch.

## `plans/00014` — one form for a log line

Approved 2026-11-23. Inspections plans the CodeQuality rule, and AppKit plans the start and exit
lines, the redaction helper and its own lines, each in a plan of its own that its developer approves
there. Both acknowledged on 2026-11-23.

- **AppKit's part is its `plans/00009-log-lines-in-the-family-form.md`, approved 2026-11-24**,
  committed alone in JanusMael/Bennewitz.Ninja.AppKit#53. Nothing is built or released yet: its step 2
  measures first, and AppServices releases it with its plans 00007 and 00008 on the maintainer's word.
  AppKit reports the version on release. The API step 2 here wires against:
  - `AppMainOptions.WriteLogLine`, of the public delegate `LogLineWriter` in
    `Bennewitz.Ninja.AppServices.EntryPoint`: `void LogLineWriter(string messageTemplate, params
    object?[] propertyValues)`, a message template, never a format string. An app sets it to the
    method group `Log.Information`, which is no call, so neither CA2254 nor the coming rule sees a
    non-constant template.
  - The lines: `[App.Start] app={App} version={Version} pid={Pid}`, just before the work runs, none for
    `--version`. Then, once per run that wrote it, after the exit code is known and before `FlushLog`,
    one of `[App.Exit] code={Code} elapsedMs={ElapsedMs}`, `signal=SIGTERM`,
    `reason=unhandledException` or `reason=hostAborted`, each with `elapsedMs`.
  - `bbconsole`, `bbweb` and `bbapi` set `Log.Logger` up in `Main` before `AppMain`, with
    `FlushLog = Log.CloseAndFlush`; `bbweb` and `bbapi` wire `AddSerilog()`/`UseSerilog()` at their
    default `dispose: false`, so the log outlives the host. `bbavalonia` needs nothing new.
  - `LogRedaction`, a public static class in `Bennewitz.Ninja.AppServices.Abstractions`: `Redacted`,
    `"***"`; `IsSensitive(string key)`, with ClaudeForge's two lists; `Redact(string key, string?
    value)`. Not named `SensitiveKeys`, which ClaudeForge already imports beside it (CS0104).
  - AppKit's own 24 templates take the form, and so does `ShellLauncher`'s diagnostic sentence. Its two
    pass-through sites, `{EventLine}` and `{RawLine}`, are suppressed once the rule's release reaches
    AppKit; `DefaultShareService`'s Trace messages stay out.
- **No AppServices setup call for apps without Avalonia, for now** (the maintainer, 2026-11-23, in
  AppKit's session): `bbconsole` wires `BucketedRollingFileSink` itself, as step 2 has it. To be
  revisited if a second console app repeats that code.
- **Inspections' rule is BNCQ1012, by its `plans/00014-log-line-form.md`, approved 2026-11-23**, not
  built or released yet; its release follows its step 3 on the maintainer's word, and Inspections
  reports the version then. A warning, on by default, over the constant template of the `Log*`
  extensions, `LoggerMessage.Define`, `[LoggerMessage]`, and Serilog's `Log`, `ILogger` and its
  implementations. It reports the first place a template leaves the form, each `:l` hole, each enum
  passed to a hole, and a template built at run time, as one whose form cannot be read. A line that
  passes on one already rendered is suppressed where it is written, with its reason; no template
  shape is exempt. Before it is built it runs in scratch over ClaudeForge, DiffView, AppKit,
  AutoVersioning, FileServer and an app of each template. DiffView was told on 2026-11-24.
  - **Decided 2026-11-24 by the maintainer, in Inspections' session: `AvaloniaDiagnostics.cs:292`'s
    `EventListener` text is written in the form, not suppressed**, as Inspections' plans/00014
    decision 8 and this plan's decision 1 have it: `[Avalonia.Event] text="{EventLine}"`, for
    example. That supersedes AppKit's plan for that site, above. A suppression, with its reason,
    is kept for a line already rendered, which among AppKit's sites is
    `BucketedRollingFileSink.cs:196`'s `{RawLine}` alone, so each suppression marks a true
    pass-through. Inspections reported it here on 2026-11-26.

### Step 1, done 2026-11-24

`tests/Templates.Tests/Logging/LogLineRenderingTests.cs` renders one template, `[Logging.Probe]
name="{Name}" mode={Mode} level={Level} flag={Flag} count={Count} ratio={Ratio}`, with a name holding
a space, an enum's name as a string, the enum itself, a boolean, an int and a double. Serilog 4.3.1,
Serilog.Extensions.Logging 10.0.0 and Serilog.Sinks.Trace 4.0.0, the versions AppServices pins:

| Rendered by | What it prints |
|---|---|
| A `{Message:lj}` sink, from Serilog directly or from `ILogger` bridged by Serilog.Extensions.Logging | `name="a b" mode=Fast level="Fast" flag=true count=7 ratio=0.5` |
| Serilog's Trace sink given `{Message:lj}` | the same |
| Serilog's Trace sink at its own default template | `name=""a b"" mode="Fast" level=Fast flag=True count=7 ratio=0.5` |
| Microsoft.Extensions.Logging's own formatter, no Serilog | `name="a b" mode=Fast level=Fast flag=True count=7 ratio=0.5` |

An enum hole with `:l` writes no line at all through a Serilog sink: the line is lost, not thrown.
Decision 3 holds under `{Message:lj}`: free text quoted by hand once, an enum's name bare, the enum
itself quoted, so it is passed by name. A canary, the test sink at `{Message}`, failed the two tests
that render through it. All 276 tests pass under `CI` and `GITHUB_ACTIONS`.

### Step 2, done 2026-11-26

`bbweb`, `bbapi` and `bbconsole` log through Serilog, set up in `Main` before `AppMain` by a new
`src/<stem>/AppLog.cs`, with `FlushLog = Log.CloseAndFlush`:

| App | Sink | Bridge | Its own line |
|---|---|---|---|
| `bbweb` | Serilog.Sinks.Console 6.1.1, every level on stderr | `AddSerilog()`, Serilog.Extensions.Hosting 10.0.0, at `dispose: false` | `[Site.Status] code={Code} path="{Path}"`, once per error page |
| `bbapi` | the same | the same | `[Greeting.Answer] name="{Name}"`, once per greeting |
| `bbconsole` | AppServices.Logging's `BucketedRollingFileSink`, in `CliStem/logs` under local application data | `SerilogLoggerFactory`, Serilog.Extensions.Logging 10.0.0 | `[LineCount.File] path="{Path}" lines={Lines}`, once per file |

- **Each line is a `[LoggerMessage]`**, the form BNCQ1012 reads and the one that is AOT-safe without
  boxing.
- **The console template is Serilog.Sinks.Console's default, written out:**
  `[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}`.
- **The levels are in code**: Information, with `Microsoft.AspNetCore` at Warning. The `Logging`
  sections are gone from `appsettings*.json`, because `AddSerilog()` replaces the logger factory and
  nothing reads them. `appsettings.Development.json` stays, empty, as the place for development
  settings that `src/AGENTS.md` says is never published.
- **Serilog is 4.3.1**, AppServices.Logging's pin. **Both bridges are 10.0.0**: their 11.0 line takes
  Microsoft.Extensions 11, past the ASP.NET Core 10 runtime.
- **Serilog.Extensions.Hosting, not Serilog.AspNetCore.** Decision 2a allows either. The hosting
  bridge is all the apps use, and AspNetCore's request logging writes a sentence per request, outside
  the form.
- **`WriteLogLine` is not wired.** It waits for AppServices to release its plans/00009; that is step 5.

**Tests.** A child process is the only place the streams can be seen, so each web template gains
`LoggingTests`. It starts the built app on port 0, reads the bound address from its log, makes one
request and kills it, then asserts four things:
- nothing reached stdout;
- the app's own line reached stderr as written;
- no `Request starting` line;
- the host's `Now listening on:` line.

The templates' rule that tests never start the app on a port now names that exception.
`bbconsole`'s `LoggingTests` runs the command in process against a log directory of its own and reads
the file. That nothing reaches its console is `CommandLineTests`' existing assertion: a successful
run's stderr is empty.

**`bbconsole`'s log is off for a run whose directory cannot be made, with one warning on stderr.**
Set up before `AppMain`, a failure there would otherwise end the tool through the .NET runtime, not
through `AppMain`'s report. The maintainer accepted that risk on 2026-11-23. This turns the one step
that can fail, making the directory, into a run without a log. The sink itself only validates its
arguments, and Serilog swallows a failed write.

**Planted, each in a generated repository, then restored:**

| Defect | Fails |
|---|---|
| `Microsoft.AspNetCore`'s override removed, `bbapi` and `bbweb` | `A_request_writes_no_line_of_ASP_NET_Cores`, alone |
| The console at `{Message}`, both | the own-line test and `The_hosts_start_up_lines_are_logged`, whose address `{Message}` quotes |
| Information sent to stdout, both | all four: the fixture never sees the address on stderr |
| `bbconsole`'s log with no sink | `A_line_logged_through_ILogger_reaches_the_file_as_written` |

The first `{Message}` plant failed all four tests: the fixture's address pattern took the quote that
`{Message}` adds. The pattern now allows it, so the plant fails only the assertions about the text.

**Measured.**
- `bbapi` published natively for `win-x64` with no trim or AOT warning, so decision 2a's stop does
  not trigger.
- `bbconsole` published trimmed and self-contained with none.
- Run, the native API wrote every line to stderr and nothing to stdout, and no line for a request. A
  name holding a quote prints `name="a"b"`, unescaped, as decision 3 says.

`verify-release` passes on Windows: all 7 generated repositories build and pass their tests, `bbweb`
with 18, `bbweb --blazor` with 21, `bbapi` with 19 and `bbconsole` with 14 and its Ctrl+C test skipped.
`bbapi` publishes natively and `bbconsole` trimmed, warnings as errors, and each still exits 1 with
the fatal report on a start-up that throws. The native link needs `vswhere.exe` on `PATH`, which
this machine's shells lack. All 276 of this repository's tests pass under `CI` and `GITHUB_ACTIONS`.
### Steps 3 and 4, done 2026-11-26

- **The text: *Log lines* in `docs/repository-conventions.md`**, after *Friend grants*. It covers
  decisions 1 to 6, each with an example, and step 1's table of what each stack prints. Decision 2a
  is a table of each template's log. Decision 7 gives what BNCQ1012 holds and what it leaves to
  review.
- **The pointer: every template's root `AGENTS.md` links it under *Every change*.** `verify-release`
  fails a generated repository whose root `AGENTS.md` does not carry
  `docs/repository-conventions.md#log-lines`.
- **Planted.** Run before the pointers were added, `verify-release` failed all 7 cases on that check
  alone; with them it passes. `check` conforms, and all 276 tests pass.
- **BNCQ1012, the start and exit lines and `LogRedaction` are prescribed as what their releases
  bring.** None of them is released yet; step 5 pins them when they are.
- **Step 4 was done before step 2.** The approved text went to Inspections and AppKit on 2026-11-23,
  and BNCQ1012's id to DiffView on 2026-11-24, as recorded above.
### Step 6, first release: `2026.4.1126`, 2026-11-26

The maintainer chose to release once #124 merged, through `choices`. Tag `v2026.4.1126` at `7f75c14`
carries steps 2 and 3.
- `verify-release` passed on `main` before the tag.
- The release run succeeded.
- `verify-release --published 2026.4.1126` passes, installed from nuget.org: all 7 generated
  repositories build, pass their tests and publish for `win-x64`.

**A stale SDK 11 build server fails `verify-release`'s analyzer consumer with
`MSB4223: A node of the required type InProc could not be created`**, measured on `main` before the
tag. The consumer's folder has no `global.json`, so it builds with the newest SDK, 11.0.100. Every
build under that SDK failed the same way, a fresh class library included, until its servers were
shut down. `-nr:false`, or `DOTNET_CLI_USE_MSBUILD_SERVER=0`, avoided it. `dotnet build-server
shutdown` run here reaches only SDK 10's servers, which `global.json` selects. Run from a folder
without one, it fixed it.
### Step 5, part one: CodeQuality `2026.4.1126`, 2026-11-30

CodeQuality `2026.4.1126` is on nuget.org with BNCQ1012, which Inspections reported. It also ships
BNCQ3002, a wait on the task that `HeadlessUnitTestSession.Dispatch` returns. This repository and
every template now pin it, raised from `2026.4.1113`.

- **`verify-release` passes with the rule on**: all 7 generated repositories build with warnings as
  errors and no BNCQ finding. Inspections measured none in the five templates.
- **Its first run found one line outside the form, in `verify-release` itself.**
  `DesktopCrash`, the scratch start-up that replaces `bbavalonia`'s `Program.cs` for the crash
  publish, logged `"<stem> stopped on an unhandled exception"`. It now logs `[App.Fatal] app=<stem>
  reason=unhandledException`, with the exception in its argument, and the report still reaches the
  log file. That run is also the proof that the rule runs in a generated repository.
- **`LogLineRenderingTests` suppresses BNCQ1012 at its one deliberate defect**, the enum hole with
  `:l` that it measures, with the reason where it is written. All 276 tests pass under `CI` and
  `GITHUB_ACTIONS`, and `check` conforms.
- **AppServices is still at `2026.4.1116`.** The second half of step 5 waits for its plans/00009:
  the `WriteLogLine` wiring, its pin, and a `bbconsole` run whose log carries `[App.Start]` and
  `[App.Exit]`.
### Step 5, part two: AppServices `2026.4.1130`, 2026-11-30

AppServices `2026.4.1130` is on nuget.org, all five ids, which AppKit reported. It brings
`LogLineWriter`, `AppMainOptions.WriteLogLine`, the entry point's start and exit lines, and
`LogRedaction`. Every template's AppServices pin is raised from `2026.4.1116`.

- **`bbconsole`, `bbweb` and `bbapi` set `WriteLogLine = Log.Information`**, beside
  `FlushLog = Log.CloseAndFlush`. `bbavalonia` needs nothing: `EntryPointOptions()` sets it.
- **Tests:**
  - `bbconsole`'s `CommandLineTests` runs the executable, then reads `AppLog`'s log folder. It finds
    the `[App.Start] app="CliStem"` line naming that process's id, and the `[App.Exit] code=0` line
    after it.
  - The web apps' `LoggingTests` match the start line on stderr by the child's id. Their exit line is
    not seen, because the app is killed, not stopped.
- **Planted:** with `WriteLogLine` unset, `bbconsole`'s and `bbapi`'s new tests each fail alone.
- **Measured:** a `bbconsole` run under `verify-release` logged `[App.Start] app="Tally"
  version=2026.3.999 pid=88868`, then `[App.Exit] code=2 elapsedMs=152` for its unknown option.
- **`verify-release` passes:** all 7 generated repositories, `bbavalonia` on AppServices.Avalonia
  `2026.4.1130`'s changed dialogs included.
- ***Log lines* names the releases now out**: the entry point's lines from AppServices `2026.4.1130`,
  and BNCQ1012 from CodeQuality `2026.4.1126`.
### Decided 2026-11-30, through `choices`

- **Step 6's second release waits for AppServices.** One release carries all of step 5: the
  CodeQuality pin already on `main`, AppServices' pin, and `WriteLogLine` wired in. No release
  carries the CodeQuality pin alone.
- **`verify-release`'s analyzer consumer takes this repository's SDK.** It copies `global.json` into
  the consumer's scratch folder, which had none, so the consumer built with the newest SDK on the
  machine. That is how the stale SDK 11 build server of 2026-11-26 failed it with `MSB4223`. A
  `--keep` run confirmed the consumer now resolves to SDK 10.0.404, and `verify-release` passes.
- **The 35 local branches of merged pull requests (#25 to #94) are deleted** from the shared checkout.
  None had a remote branch or a worktree.

AppKit reported three of the maintainer's choices of 2026-11-30, made in its session, ahead of
AppServices' release. Each is now in the conventions or the templates:
- **The start line quotes the app's name**: `[App.Start] app="{App}" version={Version} pid={Pid}`.
  An assembly name can hold a space, and decision 3 quotes a name as free text. *Log lines*' example
  is now `app="Tally"`.
- **Serilog.Extensions.Hosting's inline overloads lose the exit line.** AppKit measured this at
  10.0.0 on 2026-11-26. With `AddSerilog(configuration => …)` or `UseSerilog((context,
  configuration) => …)`, the logger is shut down with the host, so it is silent by the time `AppMain`
  writes `[App.Exit]`. The no-argument forms that `bbweb` and `bbapi` use keep it. Their comment now
  forbids the inline forms.
- **`LogRedaction` splits a key on `.`, `:` and `__`**, so `Credentials:User` and its environment
  variable `Credentials__User` are sensitive. *Log lines* says so.
### Step 6, second release: `2026.4.1201`, 2026-12-01

The maintainer chose to release once #129 merged, through `choices`. Tag `v2026.4.1201` at `6bdadbb`
carries step 5: CodeQuality `2026.4.1126` with BNCQ1012, and AppServices `2026.4.1130` with
`WriteLogLine` wired into every app. With it the plan is complete.
- `verify-release` passed on `main` before the tag.
- The release run succeeded, and nuget.org served the package about 14 minutes after the tag.
- `verify-release --published 2026.4.1201` passes, installed from nuget.org: all 7 generated
  repositories build, pass their tests and publish for `win-x64`.
### Drift from the approved plan

- **Serilog's Trace sink does not render `{Message:lj}` at its default template; it renders
  `{Message}`**, measured in step 1, so a hand-quoted value prints its quotes twice. AppServices'
  `AvaloniaDiagnostics.cs:192` writes `WriteTo.Trace()` at that default, so `bbavalonia`'s debugger
  output breaks decision 3's "every sink renders `{Message:lj}`". AppKit's plans/00009 already fixes
  it, in its decision 7: the sink is given a `{Message:lj}` template. Its step 4 tests it, as recorded
  in JanusMael/Bennewitz.Ninja.AppKit#54.
- **AppKit's `[Avalonia.Log]` line leaves out the typed value that Avalonia logs when a binding's
  converter throws**, a change the maintainer approved on 2026-11-24 in AppKit's session. Its API is
  otherwise as recorded above.
- **Serilog.Extensions.Hosting 10.0.0 keeps the static logger alive after the host is disposed**, so
  the exit line lands. AppKit measured this with `AddSerilog()` and with `UseSerilog()`, each at its
  default `dispose: false`. Both `Log.Information` and `ILogger.LogInformation` bind to
  `LogLineWriter` as method groups. Under `bbweb`'s analyzers CA2254 is a suggestion, so it fails
  nothing; enforcing constant templates is BNCQ1012's job.
- **AppKit's own lines outside the form are 17 calls in 9 files, not the three the plan names.**
  AppKit read them at `a0f43fe` on 2026-11-23: `AvaloniaDiagnostics.cs` seven times,
  `BindingValidationErrorLogger.cs` twice, `SerilogAvaloniaSink.cs` twice, and one each in
  `DialogMessageContent.cs`, `FatalErrorDialog.cs`, `NonFatalNoticeDialog.cs`, `DialogStrings.cs`,
  `UiThreadExceptions.cs` and `BucketedRollingFileSink.cs`. ScopedEditors writes none.
- **Three of them are not lines the family writes; they pass on a line that already exists.**
  - `BucketedRollingFileSink.cs:196` writes an already rendered line as `{RawLine}`.
  - `AvaloniaDiagnostics.cs:292` forwards an `EventListener` line as `{EventLine}`.
  - `UiThreadExceptions.cs:444` passes a template built at run time.

  A rule that reads constant templates reports the first two and cannot see the third. How the rule
  lets such a line through is for Inspections' plan; this was passed to it on 2026-11-23.
- **The exit line cannot come before a host disposes the log, as decision 5 says**, AppKit found on
  2026-11-23: the exit code is known only once the work returns, and `bbweb`'s and `bbapi`'s work
  disposes the host. AppKit's plans/00009 writes `[App.Exit]` after the work and before
  `FlushLog`, in `AppMain`'s own `finally`, through `AppMainOptions.WriteLogLine`; the maintainer
  accepted that there on 2026-11-23. So the log has to outlive the host: step 2 wires `bbweb` and
  `bbapi` with `AddSerilog()`/`UseSerilog()` at `dispose: false`, and `FlushLog = Log.CloseAndFlush`.
- **The start line is offered just before the work runs, so `bbconsole`, `bbweb` and `bbapi` set up
  Serilog's `Log.Logger` in `Main`, before calling `AppMain`** (the maintainer, 2026-11-23, in AppKit's
  session). A failure while setting up their log is then reported by the .NET runtime, not by
  `AppMain`; he accepted that. `bbavalonia` is covered by `AvaloniaDiagnostics.EntryPointOptions()`,
  which holds the line until `ConfigureLogging` has run. AppKit's plans/00009, approved 2026-11-24,
  holds both points.
- **AppKit counts 24 templates outside the form, not 17 calls**: `UiThreadExceptions` routes eight
  constant templates through one guarded `Log.Write`.
- **ClaudeForge's `SensitiveKeys` writes `[redacted]`, not `***`.** The plan's decision 6 says
  `***`, and AppKit follows the approved text.

## `plans/00013` — one way to read upstream sources

[plans/00013-reference-sources.md](plans/00013-reference-sources.md), approved 2026-11-16 and frozen.
Two `step-back` reviews before approval:
- they made later changes to the script Templates' own;
- they made `check` ask git, not match one line, whether the checkouts are ignored;
- they gated the release on a macOS run;
- they replaced a `verify-release` check that does not exist with a test;
- they added decision 7, the rule on `fetch-reference.*` outside `reference/`.

The second review also found Inspections' `scripts/fetch-reference.cs` and `.json`.

| Step | State | Notes |
|---|---|---|
| 1 · The kit at this repository's root, from AppKit's `adf2284` | done | Below |
| 2 · The cross-platform test | done | Below |
| 3 · `check`: the ignore rule | done | The line is `/reference/src` since 2026-11-17; below |
| 4 · `check --repo`: the drift failure | done | Below |
| 4a · `check`: `fetch-reference.*` outside `reference/` | done | Below; shown failing in tests only |
| 5 · `docs/repository-conventions.md` | done | Below |
| 5a · The pointers in every template's `AGENTS.md` and the README | done | Below |
| 6 · A run on macOS, then a Templates release; the family adopts at its next sync | **done** 2026-11-19: `2026.4.1119`, verified from nuget.org; the family adopts at its next sync | The macOS run is CI's, and the release's own gate; below, and "Release `2026.4.1119`". **`plans/00013` is complete** |

### Step 1, as built

- **Six of the kit's eight files are AppKit's at `adf2284`, byte for byte**: `fetch-reference.cs`, the
  three shields, `AGENTS.md` and `CLAUDE.md`, by their git blob hashes against AppKit's tree, all mode
  `100644`. `README.md` is changed as decision 2 says, and `sources.json` is replaced by one listing no
  source.
- **`/reference/*/` is in `.gitignore`**, and the root `AGENTS.md`'s layout table names `reference/`.
- **Verified**:
  - `dotnet run --file reference/fetch-reference.cs -- --status` exits 0 and prints nothing.
  - `git check-ignore -v` names `.gitignore:8:/reference/*/` for a file in a probe folder.
  - `check` conforms with the kit staged. As a canary, `reference/AGENTS.md` unstaged fails it on
    the documents rule.
  - The root tests pass, 234 of 234.

#### Drift from step 1

- **The README lost one more clause than decision 2 names.** "Every text file in the three here is
  LF" described AppKit's three checkouts; the script converts no line endings but does not make
  upstream's files LF, so the clause would be false of a repository that lists other sources. The
  sentence now ends at "the same bytes on every platform".

### Step 2, as built

- **`tests/Templates.Tests/Reference/FetchReferenceTests.cs`**, 8 tests over one fixture. It builds an
  upstream with two commits tagged `v1` and `v2`, cloned bare, and a repository that keeps the
  script and its shields, which it copies from this repository's `reference/`. The fixture runs
  `dotnet run --file reference/fetch-reference.cs` there step by step:
  - `--status` before any fetch: `missing`, exit 1, nothing fetched;
  - a plain run: `fetched` at `v1`, exit 0. `git status` lists the kit as untracked but nothing
    under the checkout;
  - `--status`: `present`, exit 0;
  - the ref moved to `v2`: `off-pin`, exit 1, under `--status` and under a plain run, which leaves
    `v1` in place;
  - `--update`: `fetched` at `v2`, exit 0, then `present`;
  - the ref back at `v1` and `/reference/*/` gone from `.gitignore`: `--update` exits 2, with "git
    does not ignore reference/upstream", and `v2` stays.
- **The script is copied, not run in place.** It looks for its root from its own folder before the
  current directory, so run from here it would fetch into this repository.
- **Verified**: 8 of 8 on Windows here, in 12 s. CI's `verify` job runs it on `ubuntu-latest`. Two
  canaries:
  - The test repository started without `/reference/*/`, the canary the plan names: 7 of 8 failed,
    each on the script's exit 2. The eighth, that git ignores the checkout, passed with no checkout
    at all, so it now first requires the checkout fetched at `v1`.
  - The script's ignore gate disabled: exactly the exit-2 test failed.
- **macOS is still owed before the release** (decision 5, step 6), as a run of this test there.
  DiffView's CI ran the script itself on GitHub's macOS runner (below), which is evidence for the
  script but not for this test.

### What DiffView's adoption changes

AppKit reported on 2026-11-16 that DiffView adopted the kit as its PR #59, and DiffView's own tree
confirms it, read the same day:

| Fact | Effect on `plans/00013` |
|---|---|
| DiffView's `reference/fetch-reference.cs` is blob `dfd0d48`, this repository's, merged as `b863932` | Decision 4's drift check will find it identical |
| Its `scripts/fetch-reference.{cs,sh,ps1}` are gone | Step 4a expects `check --repo` to fail DiffView on them. It will pass, so step 4a needs another repository to show the rule fails one. Inspections still has `scripts/fetch-reference.cs` and `.json` |
| Its `.gitignore` ignores `reference/*` and un-ignores the kit's eight files: a checkout linked in from elsewhere is a symlink, which the folder pattern `/reference/*/` does not match | Step 3's `check` in a checkout asks git, so it passes DiffView. `check --repo`, as decision 3 words it, accepts only the lines `/reference/*/` and `reference/*/`, and would fail DiffView, which the decision's own reason meant to pass. The maintainer's call |
| Its CI ran the script on GitHub's Linux, macOS and Windows runners from a clean checkout, fetching all five sources at their pins with the nuspecs read from nuget.org, then built and tested green | The script runs on macOS with real packages. Decision 5's gate is a run of step 2's test there, and stays |

### The layout of 2026-11-17

The maintainer asked for one rule across the family, and that the script itself hold it. What was
measured first, under WSL with real symlinks, on 2026-11-17:

| Ignore | A fetched folder | A symlinked checkout | A loose file in `reference/` |
|---|---|---|---|
| `/reference/*/` (AppKit, Templates) | ignored | **shown as untracked** | shown |
| `reference/*` with a `!` line for each kit file (DiffView) | ignored | ignored | ignored |
| `/reference/src`, every checkout under `reference/src/` | ignored | ignored | shown |

- **The script took no symlinked checkout, whatever the form.** Its gate asked git about
  `reference/<name>/.fetched-ref`, and git refuses a path beyond a symbolic link: exit 128, which the
  script turned into exit 2. AppKit's report that "the script accepts it" held only while no symlink
  existed.
- **The kit cannot move into a subfolder instead.** The shields work only on MSBuild's walk up from
  a checkout, so they stay in `reference/`, and the documents rule holds `reference/AGENTS.md` and
  `CLAUDE.md` there; five `!` lines would remain.
- **Long paths**: `LongPathsEnabled` is 1 on this machine. The longest path in any checkout under
  `C:\c\cl`, 11 repositories and about 19,000 files, is 198 characters, in Avalonia's tests. Moved
  into an agent's scratchpad worktree, about 75 characters deeper, the same file passes 260.

**As built**, in this repository's copy of the kit:
- `fetch-reference.cs`: every `dir` must be under `reference/src/`, or the manifest is refused with
  exit 2. The gate asks git about `reference/src` once, by that name, so it answers for a folder, a
  symlink, or a checkout not fetched yet, and for `reference/src` itself as a symlink. On Windows it
  reads `HKLM\SYSTEM\CurrentControlSet\Control\FileSystem\LongPathsEnabled` first and refuses with
  exit 2 unless it is 1. The shields it writes say the checkouts are in `src/`.
- `.gitignore` here carries `/reference/src`. The README, `AGENTS.md` and the three shields describe
  the layout. The README gives the one line and the administrator's long-path command.
- `FetchReferenceTests`, 10 tests: the step 2 sequence under `reference/src/`, plus a checkout
  moved out and linked back in as a symlink (`present`, and `git status` shows nothing under
  `reference/src`), and a `dir` outside `reference/src/` (exit 2). The symlink test skips on a machine
  that cannot make a directory symlink; it ran here.
- **Verified**: 10 of 10 here. Two canaries:
  - The old gate restored: exactly the symlink test failed, on git's "beyond a symbolic link".
  - The long-path condition inverted: the script refused with exit 2 and printed the command.
  No test covers the refusal itself, since a test cannot change the registry.

**What each repository changes at its sync**: its `.gitignore` line becomes `/reference/src`, and
each `dir` in its `sources.json` moves under `reference/src/`. DiffView's tests and theme audit read
its checkouts by path, so they move with them.

#### Drift from `plans/00013`

- **Decision 3's ignore is `/reference/src`, not `/reference/*/`**, and the script, not only
  `check`, holds it. Step 3's `check --repo` reads that one line, so the question of which forms to
  accept is gone.
- **The README and the shields differ from AppKit's** in their account of the layout.

### Step 3, as built

- **`ReferenceKit` in `repo-conventions.cs`**, both copies, the rule `reference`. It asks nothing of a
  repository that does not track `reference/fetch-reference.cs`. One that does:
  - fails when git sees anything under `reference/src/`, since a checkout is never committed;
  - in a checkout, asks git, `git check-ignore -q reference/src`, the question the script asks
    before it runs, so any `.gitignore` git honours passes;
  - under `check --repo`, passes only the line `/reference/src`, or `reference/src`, which git reads
    alike. Otherwise it fails, saying git was not asked.
- **It runs beside `drift` and `line-endings`**, in every `check` but `--release`, which stops a
  publish for no drift.
- **Tests**: 14 cases in `RepoConventionsTests`:
  - three `.gitignore` forms git honours, DiffView's old block among them;
  - four it does not: none, unrelated lines, `/reference/src/`, and `/reference/*/`;
  - a repository without the script, which is asked nothing;
  - a checkout git sees under `reference/src/`;
  - `--release` not stopped;
  - four readings over the API.
  `RunRemote` is new in the fixture: it answers `git/trees` and each file's `contents` as GitHub
  returns them.
- **Verified**:
  - 71 of 71 in the class, and 259 of 259 in all with `GITHUB_ACTIONS=true` set. The first push
    was red in CI: the `--repo` test split the output itself, so its `StartsWith("FAIL")` matched
    nothing behind the `::error::` Actions adds, the trap `tests/AGENTS.md` names. It reads through
    `ConventionsScript.Lines` now. The same two cases failed here with the variable set, before the
    fix.
  - Canary, the rule returning at once: all 7 cases that expect a FAIL failed.
  - Canary, `--repo` taking any line that names `reference`: exactly DiffView's old block over the
    API failed.
  - `check` here conforms.
  - `check --repo`, 2026-11-17: AppKit (`/reference/*/`), DiffView (its `reference/*` block) and
    Inspections each FAIL `reference`, as each must until its sync moves to `/reference/src`. Each
    also FAILs `drift`, because its `repo-conventions.cs` predates this one; the sync that brings
    the rule brings the move with it.
- **Inspections adopted the kit too**, as its #145, merged as `fff52fa`, with the script at
  `dfd0d48`, and its `scripts/fetch-reference.*` are gone. No family repository keeps an old script
  now, so step 4a's rule can be shown failing only in its tests.

#### Drift from step 3

- **The checkout's question is git's, asked as the script asks it**: `git check-ignore` on
  `reference/src`, not `--no-index` on each `dir` and a probe folder. Since 2026-11-17 every
  checkout is under that one folder, and the two must agree.
- **The plan's verification, AppKit conforming on this rule, no longer holds**: it fails until its
  sync, as above.

### Step 4, as built

- **`Drift` in `repo-conventions.cs`**, all six copies. Run from this repository against another,
  `check --repo` also compares that repository's `reference/fetch-reference.cs` with this one's,
  ignoring line endings, and fails `drift` when they differ. "From this repository" is the existing
  test: `templates/bbpkg/scripts/repo-conventions.cs` exists in the current directory, so a run from
  another repository that keeps the kit compares nothing. Inside a repository nothing is compared.
  The shields and the README are not compared, as decision 4 says.
- **Tests**, 3 more in `RepoConventionsTests`, which now gives its kit fixture the real script:
  - one byte changed fails under `--repo`;
  - CRLF alone passes;
  - a differing copy is not compared in a checkout.
- **Verified**:
  - 74 of 74 in the class with `GITHUB_ACTIONS=true` set.
  - Canary, the comparison switched off: exactly the one-byte test failed.
  - `check` here conforms.
  - `check --repo`, 2026-11-19: AppKit, DiffView and Inspections each fail this drift. Their copies
    are AppKit's `adf2284` script, blob `dfd0d48`, and this repository's has moved on with
    `reference/src`. Each also fails `drift` on `repo-conventions.cs` and `reference` on its ignore
    line; one sync clears all three.

#### Drift from step 4

- **The plan's verification, AppKit's copy found identical, cannot hold now**: this repository's
  script changed on 2026-11-17, before the rule existed. The identical case is shown by the
  fixture, and against AppKit after its sync.

### Step 4a, as built

- **`ReferenceKit` in `repo-conventions.cs`**, all six copies. Every repository, with the kit or
  without, fails `reference` for each file git sees whose name starts `fetch-reference.`, in any
  case, anywhere but `reference/fetch-reference.cs`. A name that only contains the words, such as
  `FetchReferenceTests.cs`, passes.
- **Tests**, 6 more in `RepoConventionsTests`: `scripts/fetch-reference.cs`, `.sh`, `.ps1` and
  `.json`, and `tools/Fetch-Reference.ps1`, each failing both with the kit and without it. A file
  that only mentions the name passes.
- **Verified**:
  - 80 of 80 in the class with `GITHUB_ACTIONS=true` set.
  - Canary, the rule matching another name: all 5 stray cases failed.
  - `check` here and `check --repo` against AppKit, DiffView, Inspections, AutoVersioning, JsonC and
    FileServer, 2026-11-19: no stray anywhere. Each family repository exits 1 on `drift` alone
    until its sync.

#### Drift from step 4a

- **The plan's verification, DiffView failing on its three scripts and Inspections on its two,
  cannot be run**: both deleted them when they adopted the kit on 2026-11-16. The tests plant the
  same files.

### Step 5, as built

`docs/repository-conventions.md` gains the following:
- **A section, "Reading upstream sources"**: the kit's files, how to adopt it, what the script
  itself refuses, and `check`'s four rules.
- **A row for the kit** in "What every repository carries".
- **The kit** in the `check`, `check --offline` and `--repo` rows of "Commands".
- **A step 8** in "Starting a new repository", and in "Bringing an existing repository in".
- **A sentence** in "When the convention changes".

`check` here conforms, and the root tests pass.

#### Drift from step 5

- **The script's rules landed in steps 3, 4 and 4a, before this document described them.**
  `docs/AGENTS.md` asks for the two to change in the same commit. The plan's steps split them, and
  this change closes the gap.
- **"Bringing an existing repository in" gained the step too**, beyond the plan's "Starting a new
  repository": a sync of an existing repository is where an older script gives way to the kit.

### Step 5a, as built

- **Every template's root `AGENTS.md`**, all five, gains the checklist entry *Reading an upstream
  library's source*, before *Every change*. It says to read a checkout, not files fetched through
  `gh api`, and to copy `reference/` from this repository, list the sources and add `/reference/src`
  to `.gitignore`. It links the kit and the conventions section by absolute URL, since a generated
  repository has no `reference/` for a relative link to reach.
- **This repository's `README.md`**, the package's page on nuget.org, gains a paragraph after "What
  comes with every template": the kit, which no template ships, linked absolutely.
- **`TemplateCopiesTests.Every_template_points_its_root_AGENTS_md_at_the_reference_kit`** reads each
  template's root `AGENTS.md` for the entry and its link.
- **Verified**:
  - 4 of 4 in the class.
  - Canary, `bbweb`'s entry removed: the test failed, naming `templates\bbweb\AGENTS.md`.
  - `verify-release`, which generates, builds and tests every template, runs in CI's `verify` job on
    this change.

### Step 6's macOS run, as built

- **A `reference-macos` job in `.github/workflows/ci.yml`**, on `macos-latest`, which runs
  `FetchReferenceTests` with `--minimum-expected-tests 11`. With that floor, a filter that matches
  nothing fails instead of passing on zero tests. The repository is public, so its macOS minutes cost
  nothing.
- **Not a required check**: `requiredChecks` stays `verify` and `conventions`, so a macOS runner
  outage does not block `main`. Making it required is a change to `repository.json` and an `apply`.
- **Verified here**: the job's exact command ran 11 of 11, none skipped. Asked for 12, it failed with
  "tests ran 11, minimum expected 12".
- **The macOS result**: 11 of 11, none skipped, on #113's run (`44571813779`) and on `main` after
  the merge, at `51f6bf4`. The symlinked-checkout test, which skips where a symlink can't be made,
  ran rather than skipped.

#### Drift from step 6

- **Decision 5's macOS run is CI's, not the maintainer's or a peer's**, and it runs on every change
  rather than once before the release.
- **Steps 5 and 5a reached `main` through #113, not #112.** #113 was stacked on #112's branch, so
  its merge carried both commits (`5ae24d5`, `5caca44`); #112 was closed as superseded.

### The release waits for macOS, as built

- **A `reference-macos` job in `.github/workflows/release.yml`**, the same command as CI's, with
  `timeout-minutes: 15`; `publish` has `needs: reference-macos` and no job-level `if:`. It runs in the
  credential preflight too, so `publish` needs no condition on how it ended, and a skipped job can
  never read as a pass. An outage delays a release: rerun the workflow once the runners are back,
  and `--skip-duplicate` keeps the rerun safe.
- **`PackagingTests.This_repository_s_release_publishes_only_after_the_reference_kit_passes_on_macOS`**
  holds the shape: the job on `macos-latest` running `FetchReferenceTests` with a floor, `publish`
  needing it, and neither job carrying a job-level `if:` or `continue-on-error`.
- **Proven by planting**, one defect at a time, each failing the guard: `needs` removed, `if: always()`
  on `publish`, `if: false` on the macOS job, `continue-on-error: true` on it, and the
  `--minimum-expected-tests` floor dropped.
- **Unproven until it runs in `release.yml`**: CI's identical job is green on macOS. A credential
  preflight, dispatched with the version blank, runs it without publishing.

### A pin record with no commit — outside the steps

Inspections found it when it adopted the script (its #145), and AppKit forwarded it on 2026-11-17. A
record an earlier script wrote holds the tag alone. Read by this script, the `off-pin` line said
"reference/Avalonia holds 12.1.3, and the pin is 12.1.3 @ 8eeda4f": one version on both sides, and
no reason. Such a record now reads "holds 12.1.3, recorded with no commit by an earlier script, and
the pin is …"; `--update` clears it as before. It rides with the layout change, which every
repository takes at its sync. `FetchReferenceTests` gains the case, 11 tests. Without the change
exactly that test fails.

## `plans/00012` — every packed README is a nuget.org page

[plans/00012-every-packed-readme-is-a-nuget-page.md](plans/00012-every-packed-readme-is-a-nuget-page.md),
approved 2026-10-29 and frozen. A step-back review before approval limited the link check to
`packages.push`, added a test holding the two copies of the link reader identical, and dropped a
dismissal's reason that decision 4 contradicted.

| Step | State | Notes |
|---|---|---|
| 1 · The link check in `assert-packages.cs`, with and without `--family` | **done** 2026-10-30 | Below |
| 2 · `bbpkg`'s `README.md`, and the documents that describe it | **done** 2026-10-30 | With step 1: below |
| 3 · A Templates release | **done** 2026-10-30 | `2026.4.1030`, its section below |
| 4 · Which family repositories' packed READMEs the rule fails | **done** 2026-10-30 | Below |

### Steps 1 and 2, as built

| Part | What it does |
|---|---|
| `assert-packages.cs` | After the existing checks, reads the README each package of `packages.push` carries, the file its `.nuspec` names whatever it is called, and fails each relative link with the package, the file, the line and the link. A package of `packages.local` is not read. It carries `repo-conventions.cs`'s `Links` class, with its documentation, character for character |
| `bbpkg`'s `README.md` | *Releasing* is gone, `AGENTS.md` already pointing at `docs/publishing.md`; the licence links to `https://github.com/REPO_OWNER/PKG_ID/blob/main/LICENSE`; the description marker says the file is a nuget.org page |
| Documents | `docs/repository-conventions.md`, the `README.md` row and the families section's last paragraphs; `bbpkg`'s `AGENTS.md` (an invariant), `scripts/AGENTS.md` (the script's row and a rule on `Links`) and `docs/publishing.md` |
| Tests | `LinkCases`, the markdown and its five relative links, shared by `PropsTests` (repo-conventions) and `AssertPackagesTests`; five new guard tests and one changed; `TemplateCopiesTests` compares the two `Links`; `FamilyPackTests`' root README gains a relative link, which the guard fails over the real pack |

Tests: 196, from 189. Against today's script, the five tests of new behaviour failed, each for its
own reason, and the two that must pass already did: links shown only inside code, and a
`packages.local` package's. Changing one character of `assert-packages.cs`'s `Links` fails the copy
test. This repository's `check --offline` conforms. `verify-release` passed: the generated `bbpkg`
packs its new README, and its own guard prints "Each README of packages.push links only absolutely."

### Drift from `plans/00012`

- **Steps 1 and 2 landed in one change.** `verify-release` runs the generated `bbpkg`'s own guard,
  which fails the template's old README, so step 1 alone would have left `main` failing it.

### The maintainer's decisions after step 2

Taken through `choices` on 2026-10-30: release this day; and after step 4, one issue in each family
repository the rule fails, naming the file, the lines, the links and the fix, since unlike
`plans/00011`'s rules this one fails everywhere.

### Step 4, measured

Each repository whose `main` has a `packages.push`, cloned, packed whole with `dotnet pack -c
Release`, and checked by the released `assert-packages.cs` without `--family`, on 2026-10-30.
DiffView has no `packages.push`, so it publishes nothing this way yet.

| Repository | `main` | Packages | Result | Issue |
|---|---|---|---|---|
| Inspections | `8bfa11f` | 5, each family's README | passes | |
| FileServer | `4a24295` | 1, `src/Bennewitz.Ninja.FileServer/README.md` | passes | |
| JsonC | `e7b75af` | 1, the root README | fails: lines 16, 21 (×2), 32, the template's four links | [JsonC#6](https://github.com/JanusMael/Bennewitz.Ninja.JsonC/issues/6) |
| AppServices | `41dd953` | 5, the root README | fails: lines 93, 99 (×2), 110, the template's four links | [AppServices#17](https://github.com/JanusMael/Bennewitz.Ninja.AppServices/issues/17) |
| ScopedEditors | `8ff7363` | 3, the root README | fails: lines 113, 119 (×2), 130, the template's four links | [ScopedEditors#13](https://github.com/JanusMael/Bennewitz.Ninja.ScopedEditors/issues/13) |
| AutoVersioning | `aa0b9bd` | 1, the root README | fails: lines 36, 164, 166 (×2), its own templates and `docs/MultiProjectBuildTimestamps.md` | [AutoVersioning#7](https://github.com/JanusMael/Bennewitz.Ninja.AutoVersioning/issues/7) |

In JsonC, AppServices and ScopedEditors the first three links are under *Releasing* and the fourth
under *Licence*, so each issue asks for the template's fix: drop *Releasing*, link the licence
absolutely. AutoVersioning's are its own documents, linked absolutely or kept as anchors.

## `plans/00010` — an analyzer package from the template

[`plans/00010`](plans/00010-an-analyzer-package.md), approved 2026-10-30 and frozen. Its three open
points were the maintainer's, through `choices` the same day: an option on `bbpkg` rather than a
sixth template, `--rule-prefix` defaulting to `BNXX`, and a sample rule. The release that carries it
also carries `plans/00008` side 2 and the xunit.v3 4.x move, on the maintainer's word.

| Step | State | Notes |
|---|---|---|
| 1 · The option, the analyzer project, its package pins, the conditionals in the shared files | **done** 2026-10-30 | With step 2, in one change: below |
| 2 · The base, `Catalog`, the sample rule and the guard tests | **done** 2026-10-30 | Below |
| 3 · The `verify-release` case | **done** 2026-10-30 | Below |
| 4 · The documents | **done** 2026-10-30 | The package README's table and examples, the package's description and tags, this repository's `AGENTS.md`, and `docs/repository-conventions.md`'s steps and its analyzer role name the option. `bbpkg`'s own root `AGENTS.md` was the shared file the plan's list missed: its trimmable invariant named `TrimmableTests` in every form, and is conditional now. The plain form is still today's, file for file; the root tests and this repository's own `check` pass |
| 5 · A Templates release, on the maintainer's word | **done** 2026-10-31 | `2026.4.1031`, its section below, verified from nuget.org with `verify-release --published`. It also carries `plans/00008` side 2 and the xunit.v3 4.x move. The first run failed before any push, on a defect of step 3's: below. **`plans/00010` is complete** |

### Steps 1 and 2, as built

`dotnet new bbpkg --analyzer [--rule-prefix BNXX]`, the names given in `dotnetcli.host.json`, as
`bbweb`'s `--blazor` is: without it the engine's options are `--Analyzer` and `--RulePrefix`.
`sources.modifiers` drop `Greeting`, its tests and `TrimmableTests` from the analyzer, and the
analyzer's files from the library; `PkgStem.csproj`, `PkgStem.Tests.csproj`,
`Directory.Packages.props`, `README.md`, `src/AGENTS.md`, `tests/AGENTS.md` and
`AssemblyQualityTests.cs` carry the conditionals. The sample rule is `BNXX1001`,
`HelperNameAnalyzer`: a public type of a library named `…Helper`, gated on the compilation being a
library. `AnalyzerShapeTests` reads every project under `src/`, so a library added beside the
analyzer is still held to the trimmable mark.

Verified on 2026-10-30, each form generated from the worktree into a private hive:

- **The plain form is today's, file for file**: 44 files, every one byte-identical to what
  `origin/main`'s `bbpkg` generates.
- **The analyzer form**, `-n Widget --rule-prefix BNZZ`: no placeholder or conditional left; a
  `-warnaserror` build; 23 of 23 tests, `AssemblyQualityTests` among them; packed as
  `analyzers/dotnet/cs/Widget.dll` and `README.md` alone, `developmentDependency` true, no
  dependencies element; `assert-packages` passes; the offline conventions check shows only the
  intended gaps, the empty description and 8 markers, and classifies `Widget (analyzer)`.
- **Canaried**, each planted in a copy of the generated repository:

| Planted | Fails |
|---|---|
| The `Pkcs` pin removed | restore: `NU1902` and `NU1903` on `Pkcs` 9.0.6 |
| `IncludeBuildOutput` `true` | `AnalyzerShapeTests.Every_analyzer_packs_only_itself_under_analyzers_dotnet_cs` |
| `Catalog` made public | `AnalyzerConventionTests.The_assembly_exports_no_public_type_of_its_own` |
| An analyzer outside the base, reporting the sample's rule | `Every_analyzer_derives_from_the_scoped_base`, and the two catalog tests the duplicate ID breaks |
| The rule's `###` section removed from the README | `RulesCatalogTests.Every_rule_has_its_section_in_the_README` |
| The rule's ID `BNYY1001`, release tracking to match | `Every_rule_has_an_id_in_the_scheme_and_says_where_it_comes_from`, with the README tests and the firing test |
| The gate always null | `HelperNameTests.A_public_helper_in_a_library_is_reported` alone |

### Step 3, as built

`verify-release`'s seventh case, `bbpkg --analyzer`, generates `Linter` with `--rule-prefix BNLN`, so
a `BNXX` or `bnxx` left anywhere is a placeholder the engine missed, and both are now among the
tokens no generated file may carry. Each form of `bbpkg` requires its own files and forbids the
other's. After the generated repository's build, tests, pack, `assert-packages` and tag resolution,
the case reads the `.nupkg`: `analyzers/dotnet/cs/Linter.dll` and nothing else under `analyzers/` or
`lib/`, `developmentDependency` true, no dependencies element. Then a throwaway library, fenced by
empty build files, restores the package from the pack folder alone, into a package cache of its
own, and its build must show `warning BNLN1001` on a public `StringHelper`.

Verified on 2026-10-30: `verify-release` passes all seven cases, the new one 23 of 23 with
`BNLN1001 reported the consumer's StringHelper, from the package alone`. Canaried on the analyzer
case alone, in a copy holding `bbpkg` only, the generated repository's 23 tests passing each time:

| Planted | Fails |
|---|---|
| A second file packed under `analyzers/dotnet/cs` | the package read: `carries more than analyzers/dotnet/cs/Linter.dll` |
| The consumer expected to show `BNLN1002` | the consumer build: `never reported its public StringHelper` |

### Step 5, the first run

The maintainer's word came through `choices` on 2026-10-31, and `v2026.4.1031` was pushed on
`f39e165`. Run `41211391382` failed in *Verify the template end to end*, before login, push or
release, all three skipped: nothing reached nuget.org and there is no GitHub release.

⛔ **The analyzer case looked for `1.0.0`, and a release packs at the version being released.** The
release workflow puts `VERSION` in the job's environment, MSBuild reads an environment variable as a
property, so the generated repository's `dotnet pack` inside `verify-release` produced
`Bennewitz.Ninja.Linter.2026.4.1031.nupkg`, and `VerifyAnalyzer` reported `No
Bennewitz.Ninja.Linter.1.0.0.nupkg`. Every run of step 3 was local, with no `VERSION` set, so none
could see it. The other packing cases never name a version: `assert-packages` takes the folder.

The fix reads the package's id and version from each `.nupkg`'s manifest, requires exactly one of the
expected id, and restores the consumer at that version; the log line names the file it read.
`verify-release` with `VERSION=2026.4.1031` in its environment then passed all 7 cases on this
machine. The tag moves to the fix rather than the version moving to another day, by the maintainer's
decision of 2026-10-31: the version was never published, so a tag on the commit actually built keeps
the tag, the build and the release in agreement, where the rule against re-tagging guards a version
that was.

### Drift from `plans/00010`

- **`repository.json`'s topics are not conditional.** Decision 1 named them among the shared files
  that would be. This repository's own tests parse every template's `repository.json` as strict
  JSON, which a template conditional breaks; a topic is the repository's to add, as its
  description is.
- **Steps 1 and 2 are one change.** Without step 2's `Catalog`, step 1's analyzer had no type for
  `AssemblyQualityTests` to read, and generating it was the verification of both.
- **The analyzer keeps `AssemblyQualityTests`,** which the plan did not mention: BNAQ1004 and
  BNAQ1005 read an analyzer's assembly as well as a library's, and all four pass on it.
- **`--rule-prefix` needs a lowercase twin.** The README's anchors are the IDs in lower case, which a
  `replaces` of `BNXX` does not reach: a generated symbol, `RulePrefixLower`, replaces `bnxx`.
  Found by `RulesCatalogTests` on the first generation.

- **Step 3's canary is not the plan's.** With `IncludeBuildOutput` `true` the case fails, but at
  the generated repository's tests, where `AnalyzerShapeTests` reads the project file, so the
  package read never runs (step 2's canary table). The new checks were canaried with defects the
  tests do not see: a stray packed file, and a rule the consumer does not show.

## xunit.v3 4.x, part 1 — outside the plans

Scoped by the maintainer through `choices` on 2026-10-30, from
[docs/xunit-v3-4.md](docs/xunit-v3-4.md)'s three parts: **part 1 now**, here; part 2 as each family
repository syncs; part 3 not taken, so Inspections and DiffView stay on `3.2.2` until Avalonia
supports 4.x ([AvaloniaUI/Avalonia#22072](https://github.com/AvaloniaUI/Avalonia/issues/22072)).
And **TrxReport goes** rather than moving to `2.5.1`: nothing passed `--report-trx`, so no `.trx`
was ever written, and the package had to match xunit's platform version on every bump.

| What | Where |
|---|---|
| `xunit.v3` `3.2.2` → `4.0.2`; the TrxReport pin and its warning removed | `Directory.Packages.props`, here and in all five templates |
| The TrxReport reference removed | `tests/Directory.Build.props`, here and in all five templates |
| `[assembly: Xunit.v3.Parallelization(Mode = Xunit.Sdk.ParallelMode.None)]` for `CollectionBehavior(DisableTestParallelization = true)`, now `CS0619` | `bbavalonia`'s `HeadlessTestApp.cs` and its `tests/AGENTS.md` row |
| `[assembly: DoNotParallelize]` converts to that attribute | `scripts/mstest-to-xunit.cs`, its rules comment, and the `Rules.expected.cs.txt` fixture |

Verified on 2026-10-30: the root tests 203 of 203, resolved as `xunit.v3` and `xunit.v3.mtp-v2`
`4.0.2` and Microsoft.Testing.Platform `2.5.1`, with no TrxReport; `verify-release` passes all six
cases, `bbavalonia` 17 of 17 with `HeadlessSessionTests`, `bbconsole` 13 of 14 with its Ctrl+C test
skipped on Windows as written.

Unreleased. It is the change of its own that side 2 of `plans/00008` waits to ship with, and both go
out on the maintainer's word. AppServices and ScopedEditors also need the attribute in
`tests/*/Parallelization.cs` when they move; nothing in `repo-conventions` checks the xunit version,
so no repository fails for staying on `3.2.2`.

## `bbavalonia`'s headless tests in a project of their own — outside the plans

The maintainer's decision of 2026-11-19, through `choices`, from ClaudeForge's finding, read in
Avalonia 12.1.6 and measured: under the default per-test isolation a background thread claims
`Dispatcher.UIThread`, and 1,815 of 2,000 dispatches failed against a background reader. Its fix,
per-assembly isolation with a fixture that claims the dispatcher first, failed in an assembly that
also held ordinary tests, because one shared `Application` broke code that reads
`Application.Current is null` as "no UI"; in an assembly of headless tests alone it passed 4 of 4 on
each of Windows, Ubuntu and macOS (runs `43955937306` and `43956133147`, merged as `78da238d`).
`bbavalonia` had one test assembly holding both kinds, hence a project of their own.

| Change | Where |
|---|---|
| **`AppStem.Headless.Tests`**, a new test project holding every test that dispatches on the headless session, and nothing else | `templates/bbavalonia/tests/AppStem.Headless.Tests/` |
| **Per-assembly isolation, with a fixture that claims the UI dispatcher first**: `HeadlessSessionOwnership`, an assembly fixture, dispatches once and reads `Dispatcher.UIThread`'s owner from a new thread; anyone but the session's thread fails every test in the assembly | `Session/HeadlessSessionOwnership.cs` |
| **The guards**: the session's thread still owns the dispatcher between dispatches, and 200 dispatches against a background reader all succeed; the one-session test moved with them | `Session/HeadlessSessionOwnershipTests.cs`, `Session/HeadlessSessionTests.cs` |
| **The window's two tests moved**, each now closing its window in a `finally`, since the `Application` is shared; the view model's three stay as `MainWindowViewModelTests` | `MainWindowTests.cs`; `AppStem.Tests/MainWindowViewModelTests.cs` |
| **`AppStem.Tests` lost `Avalonia.Headless`** and its serial-run attribute, so a headless test there does not compile; `TestProjectTests` fails any project but the headless one that references the package | `AppStem.Tests.csproj`; `AppStem.Tests/Architecture/TestProjectTests.cs` |
| The grants, the solution, both `AGENTS.md`, and `verify-release`'s required list: the new project and its fixture | `AssemblyInfo.InternalsVisibleTo.cs`, `AppStem.slnx`, `scripts/verify-release.cs` |

### Drift from ClaudeForge's version

- **Both probe threads catch what they throw and hand it back.** CodeQuality's BNCQ1009, an error
  under `-warnaserror`, flags a thread whose body nobody catches. The owner probe throws again on
  the caller's thread; the stress test's reader fails the test when it died early, since a dead
  reader reads nothing and 200 clean dispatches would then prove nothing.
- **The plumbing is in `Session/`**, not `Headless/`, since the whole project is headless.

### Verified

- **The template, built and tested in place**: `-warnaserror` clean; 21 of 21, 16 in `AppStem.Tests`
  and 5 in `AppStem.Headless.Tests`.
- **`verify-release`**: PASS, all 7 generated repositories. `bbavalonia`, generated as `Notebook`,
  21 of 21, then published trimmed against its baseline and run. The suite here: 270 of 270 with
  `CI` and `GITHUB_ACTIONS` set.
- **Planted, one at a time, each caught**:
  - `PerAssembly` removed: all 5 headless tests failed with the fixture's message, the probe
    reading the dispatcher as its own.
  - A headless test added to `AppStem.Tests`: `CS0234`, `Avalonia.Headless` does not exist there.
  - `Avalonia.Headless` added back to `AppStem.Tests`: `TestProjectTests` failed, naming both projects.
## What `2026.4.1116` carries, prepared 2026-11-16 — outside the plans

The maintainer's decision of 2026-11-13 (the locked decisions): a smoke run that should fail on a
task exception nobody observed is asked of AppServices, and `bbavalonia` takes it once released.
Merged as #103 and released as `2026.4.1116` on 2026-11-16 (its section below).

- **AppServices `2026.4.1116` in every app template**, raised from `2026.4.1113`:
  `AppServices.EntryPoint` in `bbapi`, `bbconsole` and `bbweb`, `AppServices.Avalonia` in
  `bbavalonia`. AppKit released it on 2026-11-16, at its `31e9c7a`, with all five ids verified there;
  nuget.org's flat container lists it here for `AppServices`, `.Avalonia` and `.EntryPoint`. It carries AppKit's `plans/00004`,
  `AvaloniaDiagnosticsOptions.FailOnUnobservedTaskExceptions`, off by default, and `plans/00005`, a
  tooltip on every control of `FatalErrorDialog` and `NonFatalNoticeDialog`. ScopedEditors
  `2026.4.1116`, released the same day, is in no template.
- **`bbavalonia` sets `FailOnUnobservedTaskExceptions = App.Smoke`** beside its
  `HandleUiThreadExceptions = !App.Smoke` and `ShowUnobservedTaskExceptions = !App.Smoke`, as
  AppServices' upgrade note gives it. With it on, the options collect twice at the lifetime's exit,
  and a task exception nobody observed that is not benign turns an exit code of 0 into 1. The
  comment in `Program.cs` and `templates/bbavalonia/AGENTS.md` say so.
  - **Measured 2026-11-16 on a generated app**, `--smoke` four ways: clean, exit 0; a planted task
    exception nobody observed, with no collection of its own, exit 1, the exception on stderr; a
    planted `OperationCanceledException`, which is benign, exit 0; the first plant with the line set
    to `false`, exit 0. So the line is what fails the run, and AppServices' own collection at exit
    finds the exception.
  - **This repository's tests pass**, 234 of 234, and `verify-release` passes all seven generated
    repositories, warnings as errors: `bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 18, `bbweb`
    14, `bbweb --blazor` 17, `bbapi` 15, and `bbconsole` 14 with SIGINT skipped on Windows. Every
    app published for `win-x64`.

## What `2026.4.1114` carries, prepared 2026-11-13 — outside the plans

The maintainer's decision of 2026-11-13 after `2026.4.1113` (the locked decisions), merged as #99 and
released as `2026.4.1114` on 2026-11-14 (its section below).

- **CodeQuality `2026.4.1113` in every template and this repository**, raised from `2026.4.1111`.
  Inspections released it on 2026-11-13, tag `codequality/v2026.4.1113`, with one change (its
  `47195c9`): BNCQ1009 and BNCQ3001 follow a delegate held in a local to its body, up to eight locals,
  where they read only one given straight to a callback; DiffView found a lambda subscribed through a
  `DataReceivedEventHandler` local that went unreported. No rule was added and none changed its
  default severity.
  - **Measured 2026-11-13**: this repository builds with it, its tests restore `2026.4.1113` and pass,
    234 of 234, and it reports nothing. `verify-release` passes all seven generated repositories,
    warnings as errors, with the counts of `2026.4.1113`'s release, every app published for win-x64:
    it reports nothing in any template either.
- **`templates/bbpkg/docs/publishing.md` names the version floor**, from the record of `2026.4.1113`
  (its section below), shipped in this release.

After the release, a second family sync takes CodeQuality `2026.4.1113` into AutoVersioning, JsonC,
FileServer, Inspections and AppKit, measured in each.

## What `2026.4.1113` carries, prepared 2026-11-11 to 13 — outside the plans

The four parts the maintainer decided on 2026-11-11 through `choices` (the locked decisions), with
what was added on 2026-11-12 and 13, released as `2026.4.1113` on 2026-11-13 (its section below).

- **`release-target.cs resolve` refuses a version below the newest that nuget.org lists for one of
  the release's ids.** nuget.org takes a lower version without a word, and it is permanent; every tag
  is typed by hand. It reads nuget.org's flat container, which lists unlisted versions too, after the
  ids are resolved and before anything is built.
  - A version nuget.org already lists is let through, below the newest or not: `--skip-duplicate`
    makes a re-run's push a no-op, and plans/00011 decision 8 already allows a dispatch re-releasing an
    older version.
  - An id nuget.org has never seen (404) has no floor. A prerelease counts by its numbers, so
    `2026.4.1022` is above `2026.4.1022-beta` and below `2026.4.1101-beta.2`.
  - nuget.org answering anything else, or not at all within 30 s, refuses the release: a floor that
    cannot be read is not one.
  - `--feed <url>` reads another flat container. The tests serve one from their own process,
    `FakeFeed`, an `HttpListener`, so they never reach nuget.org; `verify-release` still reads
    nuget.org itself, resolving a tag in each generated repository.
  - Its documentation: `docs/repository-conventions.md`, `templates/bbpkg/AGENTS.md`'s invariants,
    `templates/bbpkg/scripts/AGENTS.md`, the shipped `release.yml`'s comment, `tests/AGENTS.md`.
  - **Tested**: ten new cases in `ReleaseTargetTests`, which passes 50 of 50. Canaried, each turning
    only its own tests red: the floor never checked (5: three lower versions, a family's among them,
    and the feed answering 503 or nothing); a re-run not let through (1); a prerelease's suffix not
    stripped (1, the test added after the canaries showed nothing caught it). An id not lower-cased
    turned 3 red, and hid the re-run canary run beside it, so each ran alone.
  - `BNCQ1009` found the fake feed's server thread, whose throw would end the test process; its body
    is one try/catch that logs.

- **CodeQuality `2026.4.1111` in every template and this repository**, raised from `2026.4.1104`.
  Inspections cut it on 2026-11-11 after its #132, from `47ca716`, tag `codequality/v2026.4.1111`;
  nuget.org's flat container lists it. What changed: `BNCQ1009` and `BNCQ3001` count a catch-all whose
  filter lets only fatal exceptions through as guarding the body; nothing is newly reported, and no rule
  was added or changed its default severity (`AnalyzerReleases.Unshipped.md` is empty). The note above
  on `Unshipped.md` listing shipped rules is settled by the same release.
  - **Measured**: this repository builds with it and reports nothing; so do all seven generated
    repositories in `verify-release`, warnings as errors.
- **`Bennewitz.Ninja.CodeQuality` joins `QualityPins.Required`**, beside AssemblyQuality, at every
  depth including `--release`. The family adopted it at its sync to `2026.4.1111`, every repository
  conforming at admin depth, so the sync after this release fails none of them. Inspections publishes it,
  so it is not asked to pin it. DiffView pins neither yet; its session owns that.
  - `docs/repository-conventions.md`, "What a sync cannot bring in" and its table, says so; the
    canonical script and its five copies agree.
  - **Tested**: a new test, a repository pinning AssemblyQuality alone fails; the "publishes it" test now
    publishes both and pins neither; the missing-file message names both. Canaried: CodeQuality left out
    of `Required` turned exactly those two pin tests red.
- **The AppServices pins at `2026.4.1113`**, from `2026.4.1103`: `AppServices.EntryPoint` in `bbapi`,
  `bbconsole` and `bbweb`, `AppServices.Avalonia` in `bbavalonia`. The maintainer's decision of
  2026-11-11 named `2026.4.1110`. AppKit released `2026.4.1112` the next day and `2026.4.1113` the day
  after, and the maintainer took each through `choices` (the locked decisions). Both ids are on
  nuget.org at it.
  - **What `2026.4.1112` changes** (AppKit's plans/00002): `InstallAvaloniaHooks()` installs a UI-thread
    exception handler, on by default, so a UI-thread failure is logged and shown and the app carries on.
    AppKit's session sent the one line the template needs.
  - **`bbavalonia` turns it off for `--smoke`**: `Program.cs` reads `--smoke` first, then sets
    `HandleUiThreadExceptions = !App.Smoke`, the use the option's own documentation names. Its
    `AGENTS.md` says why.
  - **Canaried on a `Notebook` generated from this branch**, since `verify-release` does not run the GUI
    app. Clean, `--smoke` exits 0. With a throw planted in the window's `Opened` handler, it exits 1,
    with "fatal: Notebook stopped on an unhandled exception" and the canary's message on stderr. With
    the same throw and the handler left on, it neither failed nor exited: killed at the 120 s bound,
    exit 124, with nothing written. Left on, a broken build's smoke run hangs instead of failing.
  - **Verified 2026-11-12 with `2026.4.1112`**: `verify-release` passes all seven generated
    repositories again, with the same counts as the run below, every app published for win-x64.
  - **What `2026.4.1113` adds** (AppKit's plans/00003): a task exception nobody observed is shown in
    the `FatalErrorDialog`, as a UI-thread failure is, on by default, through a switch of its own,
    `ShowUnobservedTaskExceptions`, separate from `HandleUiThreadExceptions` by the maintainer's choice
    there. AppKit's session sent the line the template needs; the option's documentation names the
    smoke run as a place to turn it off.
  - **`bbavalonia` turns it off for `--smoke` too**: `ShowUnobservedTaskExceptions = !App.Smoke`
    beside the 1112 line, the comment and `AGENTS.md` saying why.
  - **Canaried 2026-11-13 on a `Notebook` generated from this branch**, with a faulted task dropped
    and collected in the window's `Opened` handler. Clean, `--smoke` exits 0. Planted, it exits 0, the
    exception logged at Warning and written on stderr. Planted with the switch forced on, it logs the
    same exception at Error, the path that shows the dialog, and still exits 0 in 3 s: the app shut
    down behind the dialog. AppKit's session then confirmed why, from the code: the
    `FatalErrorDialog` is modeless, and the smoke run's explicit `Shutdown(0)` ends the app whatever
    windows are open (Avalonia 12.1.3's `Shutdown(exitCode)` forces it, closing every window without
    an owner). So in `bbavalonia` the line keeps a smoke run from showing the exception and logs one
    that is not benign at Warning rather than Error, a benign one at Debug either way; it changes no exit code, and a smoke run cannot catch such
    an exception either way. The hang it was first sent to prevent cannot happen here.
  - **Verified 2026-11-13 with `2026.4.1113`**: the root tests, 234 of 234; `verify-release` passes all
    seven generated repositories with the same counts as before, every app published for win-x64.
- **XamlQuality `2026.4.1111` in `bbavalonia`, with BNXQ1011**, from `2026.4.1109`: the maintainer's
  decision of 2026-11-12, through `choices`, after a check that every family package the templates pin
  was at its latest found this one behind. It adds BNXQ1011, every input control written in markup
  declares a tooltip, and ThemeAudit changes `bbavalonia` does not use.
  - `bbavalonia`'s name box and Greet button carry `ToolTip.Tip`. `AutomationNameTests` runs BNXQ1011
    beside BNXQ1001, BNXQ1002 and BNXQ1007, asserting it inspected at least the two. The window's
    comment and both `AGENTS.md` files name it.
  - **Canaried on a `Notebook` generated from this branch**: clean, its tests pass 18 of 18; with the
    Greet button's tooltip removed, only `BNXQ1011_every_input_control_has_a_tooltip` fails.
  - **Verified 2026-11-12**: the root tests, 234 of 234; `verify-release` passes all seven generated
    repositories, `bbavalonia` now 18, the others as before, every app published for win-x64.
- **Found by this change's CI, 2026-11-12: MSBuild's answer read to the end.** Two `notes` tests
  failed on GitHub's runner because `dotnet msbuild -getProperty` added "MSBuild server unavailable:
  … Falling back to an in-process build." after a good JSON answer. `release-target.cs` and
  `repo-conventions.cs` parsed from the first brace to the end of the output, so that line made the
  answer unreadable and the release, or the props check, refused. Both now parse from the first brace
  to the last. Not reproduced locally, even with the MSBuild server forced on, so no test plants it;
  the root tests pass, 234 of 234, and the copies of `repo-conventions.cs` agree. No other script
  parses MSBuild's JSON.
- **Verified 2026-11-11**: the root tests, 234 of 234, eleven of them new; `verify-release` passes all seven
  generated repositories with the four parts, `bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 17,
  `bbweb` 14, `bbweb --blazor` 17, `bbapi` 15, `bbconsole` 14 with SIGINT skipped on Windows, every app
  published for win-x64 and run. Its `resolve` step read nuget.org itself for `Bennewitz.Ninja.Widget`
  and `Bennewitz.Ninja.Linter`, which it has never seen, and resolved both.

## Release `2027.1.101`

Released on the maintainer's word of 2027-01-01, through `choices`: that day, once the `*.sh` check was merged too. It
carries:

- **`plans/00018`'s steps 1 to 3:** the rules for a repository without GitHub or .NET, the commit hook and the
  PowerShell check. A generated repository gets the new `repo-conventions.cs`, and with it the check that every `*.sh`
  is checked out as LF.
- **XamlQuality `2026.4.1230`** and **AppServices `2026.4.1231`** in the app templates, and no tooltips in headless tests.

Tag `v2027.1.101` at `65f0247`, pushed at 11:12 UTC on the day it is named for, the first with a year's first month: the
month's leading zero is dropped.

- `verify-release` passed on that tree before the tag, on Windows, for all 7 generated repositories, and all three jobs
  of the pull request's CI had passed on it.
- The release run,
  [53130264538](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/53130264538), succeeded at 11:22
  UTC, its macOS job included.
- nuget.org listed the package by 11:28 UTC. `verify-release --published 2027.1.101` passes, installed from
  nuget.org: all 7 generated repositories build, pass their tests and publish for `win-x64`.

## Release `2026.4.1231`

Released on the maintainer's word of 2026-12-31, through `choices`, taken over holding it for more changes. It
carries the rule that a `bbavalonia` build leaves native debug symbols in the NuGet cache, and
`KeepNativeSymbols`, which names the libraries to debug into (its section above). The rest since `2026.4.1230`
is documentation.

Tag `v2026.4.1231` at `b2c8b5e`, pushed at 20:02 UTC on the day it is named for.

- `verify-release` passed on that commit before the tag, on Windows, for all 7 generated repositories, and all
  three jobs of `main`'s CI had passed on it.
- The release run,
  [53029920809](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/53029920809), succeeded, its
  macOS job included.
- nuget.org listed the package by 20:13 UTC. `verify-release --published 2026.4.1231` passes, installed from
  nuget.org: all 7 generated repositories build, pass their tests and publish for `win-x64`.

## Release `2026.4.1230`

Released on the maintainer's word of 2026-12-30 (the locked decisions), once both of the day's changes were in,
`main` was green and `verify-release` passed. It carries:

- **`bbavalonia` on Avalonia `12.2.2`** and Semi.Avalonia `12.2.0`, with the new proof that a publish trims.
- **Two rules for an app that opens files**, on encodings and on window titles, in `bbavalonia`'s guide.
- **CodeQuality `2026.4.1230`** in every template.

Tag `v2026.4.1230` at `c0ca1e6`, pushed at 19:48 UTC on the day it is named for.

- `verify-release` passed on that commit before the tag, on Windows, for all 7 generated repositories, and all
  three jobs of `main`'s CI passed on it. `reference-macos` got no runner there the first time, and passed when
  it was run again.
- The release workflow, dispatched first with the version blank, logged in to nuget.org and published nothing:
  [52823308364](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/52823308364).
- The release run,
  [52826955407](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/52826955407),
  succeeded at 20:02 UTC, its macOS job after 10 minutes' wait, and nuget.org listed the package by 20:14 UTC.
- `verify-release --published 2026.4.1230` passes, installed from nuget.org: all 7 generated repositories build,
  pass their tests and publish for `win-x64`.

## Release `2026.4.1227`

Released on the maintainer's word of 2026-12-26, on the condition that every check on `main` was green, macOS
included. It carries:

- **`plans/00017`'s steps 1 and 5:** `check` holds what a session loads to 40 KB, each app template names the
  lists of lessons to open before the work, and every template says where a new lesson goes.
- **`CentralPackageTransitivePinningEnabled` off in `bbpkg`**, so a package lists only what its project
  references.
- **CodeQuality and XamlQuality `2026.4.1224`.**

Tag `v2026.4.1227` at `f61e32e`, pushed at 00:47 UTC on 2026-12-27, the day it is named for.

- `main`'s CI passed all three jobs on that commit, `verify-release` among them. `reference-macos` had got no
  runner on 2026-12-25, and passed when it was run again the next day.
- The release workflow, dispatched first with the version blank, logged in to nuget.org and published nothing:
  [52008632931](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/52008632931).
- The release run,
  [52033625205](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/52033625205),
  succeeded, and nuget.org listed the package by 00:59 UTC.
- `verify-release --published 2026.4.1227` passes, installed from nuget.org: all 7 generated repositories build,
  pass their tests and publish for `win-x64`.

## Release `2026.4.1217`

**The first release whose templates target .NET 11**, `plans/00016` step 2, on the maintainer's word of
2026-12-16 for the next UTC day. Tag `v2026.4.1217` at `137124f`, #148 as merged, pushed at 00:07 UTC.

- `verify-release` passed before the tag, on Windows for the same templates and in #148's CI on Linux
  for the same tree.
- **`main`'s own CI run on `137124f` is red, and no test failed**: `reference-macos` got no runner in
  15 minutes, GitHub's notice on it naming capacity constraints on macOS arm64. The same job had
  passed on that tree in #148. GitHub's status page had reported Actions as operational that evening.
- The release run,
  [49938266017](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/49938266017),
  succeeded, its macOS job after waiting about 5 minutes for a runner, and nuget.org listed the
  package at 00:24 UTC.
- `verify-release --published 2026.4.1217` passes, installed from nuget.org: all 7 generated
  repositories build, pass their tests and publish for `win-x64`.

## Release `2026.4.1216`

Released on the maintainer's word on 2026-12-16, through `choices`: **the last release whose templates
target .NET 10**. It carries CodeQuality `2026.4.1212`, which completes BNCQ1014 (the CodeQuality
section above), and the approved `plans/00016`, which ships in no package.

- `verify-release` passed, 7 of 7, on the tree tagged: #147's, which `main` has at `43a1f77`.
- The tag was pushed at 17:45 UTC, and bypassed the tag rule as `v2026.4.1212`'s did: `Cannot create
  ref due to creations being restricted`, with the tag created all the same. Its run,
  [49863174793](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/49863174793),
  succeeded, and nuget.org listed the package by 17:57.
- `verify-release --published 2026.4.1216` passes, installed from nuget.org: all 7 generated
  repositories build, pass their tests and publish for `win-x64`.

## Release `2026.4.1119`

Released on the maintainer's word on 2026-11-19, "Release v2026.4.1119", through `choices`. It
carries `plans/00013` whole: the `reference/` kit's `reference/src` layout and long-path refusal,
`check`'s ignore and stray rules, `check --repo`'s drift on the kit's script, the conventions
document and every template's pointer. With it, the release's macOS gate, and `bbavalonia`'s headless
tests in a project of their own (each its section above).

`verify-release` passed on #116's tree before the merge, and the merge, `c0c74fe`, has that tree.
#116's CI passed all three jobs on it. No blank-version preflight was run: the trusted-publishing
policy is unchanged since `2026.4.1116`, and a preflight proves only the login, which the tag's run
does before it pushes. The tag's run,
[44604667342](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/44604667342), ran
`reference-macos` first, 11 of 11, then `publish` through every gate. It pushed
`Bennewitz.Ninja.Templates 2026.4.1119` at 20:10 UTC and made the GitHub release with it.

Verified against the feed: `verify-release --published 2026.4.1119` installed it from nuget.org on
its fifteenth attempt, while the index caught up, and passed all seven cases: `bbpkg` 16,
`bbpkg --analyzer` 23, `bbavalonia` 21, with the headless project, `bbweb` 14, `bbweb --blazor` 17,
`bbapi` 15, and `bbconsole` 14 with SIGINT skipped on Windows. Every app published for `win-x64`.

AppKit, DiffView and Inspections adopt the kit's layout at their next sync, each in its own session,
and fail `reference` and `drift` from here until they do.

## Release `2026.4.1116`

Released on the maintainer's word on 2026-11-16, "you may do the release". It carries the section
above, "What `2026.4.1116` carries": AppServices `2026.4.1116` in every app template, and
`bbavalonia`'s smoke run failing on a task exception nobody observed.

`verify-release` passed on #103's tree before the merge, and the merge, `9bd23aa`, has that tree;
`main`'s CI passed on it. The blank-version preflight logged in, run `43942515653`. The tag's run,
[43942777076](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/43942777076),
passed every gate. It pushed `Bennewitz.Ninja.Templates 2026.4.1116` and made the GitHub release
with it at 19:51 UTC.

Verified against the feed: the flat container listed `2026.4.1116` at 19:57 UTC. The package taken
from it pins AppServices `2026.4.1116` in `bbapi`, `bbavalonia`, `bbconsole` and `bbweb`, and its
`bbavalonia` sets `FailOnUnobservedTaskExceptions = App.Smoke`. `verify-release --published
2026.4.1116` then installed it from nuget.org and passed all seven cases: `bbpkg` 16,
`bbpkg --analyzer` 23, `bbavalonia` 18, `bbweb` 14, `bbweb --blazor` 17, `bbapi` 15, and `bbconsole`
14 with SIGINT skipped on Windows. Every app published for `win-x64`.

No family repository pins AppServices, so no sync follows: AutoVersioning, JsonC, FileServer,
Inspections and DiffView pin none, and AppKit releases it.

## Release `2026.4.1114`

Released on the maintainer's word on 2026-11-14, "Tag and release". It carries the section above,
"What `2026.4.1114` carries": CodeQuality `2026.4.1113` in every template, and bbpkg's runbook naming
the version floor. The day is UTC's: the tag was pushed at 01:17 UTC on 2026-11-14, `2026.4.1113`'s
release having run at 19:11 UTC the day before.

`verify-release` passed on #99's tree before the merge. The merge, `18818ad`, has the tree of the
commit whose `verify` and `conventions` checks passed, and `main`'s CI then passed on it too, run
`43539050169`. The blank-version preflight logged in, run `43539568781`. The tag's run,
[43539664363](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/43539664363),
passed every gate. It pushed `Bennewitz.Ninja.Templates 2026.4.1114` and made the GitHub release
with it at 01:23 UTC.

Verified against the feed: the flat container listed `2026.4.1114` at 01:29 UTC. The package taken
from it pins CodeQuality `2026.4.1113` in all five templates, and its `bbpkg` runbook names the floor.
`verify-release --published 2026.4.1114` then installed it from nuget.org and passed all seven cases:
`bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 18, `bbweb` 14, `bbweb --blazor` 17, `bbapi` 15, and
`bbconsole` 14 with SIGINT skipped on Windows. Every app published for `win-x64` and ran.

### The family, synced on 2026-11-16

On the maintainer's decision of 2026-11-16 through `choices`, "Sync all five now". Driven from here,
one pull request per repository, each prepared by an agent in a fresh clone, read here and merged when
green. Each raises `Bennewitz.Ninja.CodeQuality` from `2026.4.1111` to `2026.4.1113` and takes the
runbook's floor text where its `docs/publishing.md` had the template's wording. The scripts did not
change between `2026.4.1113` and `2026.4.1114`; every repository's copies match the template by hash.
CodeQuality `2026.4.1113` reported nothing new anywhere, BNCQ1009 and BNCQ3001 included; every earlier
suppression stands.

| Repository | Sync | Released |
|---|---|---|
| AutoVersioning | #13, `9e6298b`: 55 of 55 tests; the floor text as the template's | Not released: the package did not change |
| JsonC | #15, `d4d0d09`: 84 of 84 tests; the floor text as the template's | Not released |
| FileServer | #20, `772af3c`: 169 of 169 tests, the sample and its smoke test. No `docs/publishing.md` and no `release-target.cs`, so no floor text | Not released |
| Inspections | #143, `27bd6d9`: 1074 of 1074 tests, `real-code`, the mutation smoke and both probe builds; the floor text as the template's. Its own CodeQuality projects still take no package | Not released: no family's package changed |
| AppKit | #39, `3fd6254`: 649 tests, 15 skipped as before; the native AOT probe, 18 with 4 skipped; the trimmed publish at its baseline. Its runbook already named the floor in its own words, from its #38, so it is unchanged | Not released: neither family's packages changed |

Each was run as its CI runs it before the pull request, on Windows, with the restore resolving
`2026.4.1113`, and every CI job passed before each merge. FileServer's container image and AppKit's
Linux AOT job ran only in CI.

## Release `2026.4.1113`

Released on the maintainer's word on 2026-11-13, "you may tag and then release". It carries the
section above, "What `2026.4.1113` carries", whose last part, AppServices `2026.4.1113`, merged as
#97 the same day.

`verify-release` passed on #97's tree before the merge. The merge, `cc5fda0`, has the tree of the
commit whose `verify` and `conventions` checks passed, and `main`'s CI then passed on it too, run
`43489725854`. The blank-version preflight logged in, run `43486549345`. The tag's run,
[43489822859](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/43489822859),
passed every gate. It pushed `Bennewitz.Ninja.Templates 2026.4.1113` and made the GitHub release
with it at 19:17 UTC.

Verified against the feed: the flat container listed `2026.4.1113` at 19:23 UTC.
`verify-release --published 2026.4.1113` then installed it from nuget.org and passed all seven
cases: `bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 18, `bbweb` 14, `bbweb --blazor` 17, `bbapi`
15, and `bbconsole` 14 with SIGINT skipped on Windows. Every app published for `win-x64` and ran.

- **Found after the tag, by AppKit's session: `templates/bbpkg/docs/publishing.md` did not describe
  the floor.** "Choosing the version" named only the shape and quarter rules, and its failure table
  had no row for the floor's two refusals, so a generated repository's runbook disagreed with
  `docs/repository-conventions.md`. Both are added, in the change that records this release, and
  ship in the next one.

### The family, synced the same day

On the maintainer's word, "yes, approved sync to 2026.4.1113 across five repositories". Driven from
here, one pull request per repository, each prepared by an agent in a fresh clone, read here and
merged when green. Each takes that release's `repo-conventions.cs` and, where it carries one,
`release-target.cs`, byte for byte, and `Bennewitz.Ninja.CodeQuality` `2026.4.1111`, with the doc
lines that name the floor where the repository had the template's wording, adapted where it had its
own. CodeQuality `2026.4.1111` reported nothing new anywhere; every earlier suppression stands.

| Repository | Sync | Released |
|---|---|---|
| AutoVersioning | #12, `edc4589`: 55 of 55 tests; `v2026.4.1030` refused by the floor below `2026.4.1031`, which passes as a re-run | Not released: the package did not change |
| JsonC | #14, `a7157d6`: 84 of 84 tests; `v2026.4.1001` refused below `2026.4.1031` | Not released |
| FileServer | #19, `4c71b00`: 169 of 169 tests, the sample and its smoke test. No `release-target.cs` and no floor rows: it is exempt until `2027-01-01`. Its container image was left to CI, as Docker's engine was not running here | Not released |
| Inspections | #141, `96ae274`: 1074 of 1074 tests, `real-code`, the mutation smoke and both probe builds. The floor checked for the `codequality`, `xamlquality` and `assemblyquality` families. It stays on CodeQuality `2026.4.1111`, not the `2026.4.1113` it released the same day | Not released: no family's package changed |
| AppKit | #37, `d00e199`: 649 tests, 15 skipped as before; the native AOT probe, 18 with 4 skipped for Windows' signals; the trimmed publish at its baseline. `appservices` `2026.4.1112` and `2026.4.1113` pass as re-runs, `2026.4.1111` is refused | Not released: neither family's packages changed |

Each was run as its CI runs it before the pull request, on Windows, and every CI job passed before
each merge. One error in the brief: its example of a version below the floor, `2026.3.101`, is
refused by the quarter check first, so each agent showed the floor with a well-formed lower version.

## Release `2026.4.1111`

Released on the maintainer's word on 2026-11-11, "Push v2026.4.1111", through `choices`. It carries
three changes since `2026.4.1109`, each in its own section above:
- `Bennewitz.Ninja.CodeQuality` `2026.4.1104` in every template;
- the two `check` rules, `release-target` and `quality-pins`, with `repository.json`'s `exempt`;
- the `BNAV03` comment.

The converter's xUnit1073 suppression (#84) landed in the same span, but it is in this repository's
`scripts/` and is not packed.

`verify-release` passed on `8bfc70c`'s tree before the tag. `main`'s CI passed there, run
`43062772053`, and the blank-version preflight logged in, run `43063576139`. The tag's run,
[43064047910](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/43064047910),
passed every gate. It pushed `Bennewitz.Ninja.Templates 2026.4.1111` and made the GitHub release with
it.

Verified against the feed: the flat container listed `2026.4.1111` at 17:28 UTC, about 20 minutes
after the push. `verify-release --published 2026.4.1111` then installed it from nuget.org and
passed all seven cases: `bbpkg` 16, `bbpkg --analyzer` 23, `bbavalonia` 17, `bbweb` 14,
`bbweb --blazor` 17, `bbapi` 15, and `bbconsole` 14 with SIGINT skipped on Windows. Every app
published for `win-x64` and ran.

### The family, synced the same day

On the maintainer's word "proceed", 2026-11-11. The sync was driven from here, one pull request per
repository, each merged when green. Each takes the new `repo-conventions.cs` and
`Bennewitz.Ninja.CodeQuality` `2026.4.1104`, referenced privately with every rule at its default.
A finding that cannot throw on real input is suppressed where it stands, with the reason.

| Repository | Sync | Released |
|---|---|---|
| AutoVersioning | #11, `c11f157`: CodeQuality reported nothing; the analyzer was confirmed loaded in the compiler's arguments | Not released: the package did not change |
| JsonC | #13, `8388c9b`: two `BNCQ1002` findings, `JsoncEditor.SetValue` and `SetValueEdits` taking a `JsonNode`. These are the two findings `AssemblyQualityTests` already pins for BNAQ1002, by the maintainer's decision of 2026-11-10. Each is suppressed on its method, and `AGENTS.md`'s invariant names the new guard | Not released |
| FileServer | #18, `e497848`: `"exempt"` for `release-target` until `2027-01-01`, in the same commit as the script, as its session agreed. CodeQuality reported nothing | Not released |
| Inspections | #133, `d18a6f7`: the published package, kept out of `src/CodeQuality` and `tests/CodeQuality.Tests` so no restore holds a project and a package of the same id. Six findings, every one a fixture holding that defect on purpose: `BNCQ1004` in four namespace-shadow fixtures, and `BNCQ1002` on `Offender.Leaked` and `LeakedNested` | Not released: no family's package changed |
| AppKit | #28, `e773728`: two `BNCQ1009` findings, both test threads. `EntryPointProbe`'s `background` case throws on purpose. `EntryPointWebProbeTests`' thread catches the one exception its invoke can throw | Not released: neither family's packages changed |

Each was run as its CI runs it before the pull request, on Windows: build with warnings as errors,
tests, pack, `assert-packages`, and `check`. Results:

- Tests: AutoVersioning 55, JsonC 84, FileServer 169, Inspections 1003, and AppKit 468 with 15
  skipped as before.
- FileServer's sample and smoke test passed.
- Inspections' `real-code`, mutation smoke and probe builds passed. Its sync was rebased onto
  `main` at `4012b08`, the theme-audit work of the same day, and measured again there.
- No packed nuspec gained a dependency, and every CI job passed before each merge.

`check --admin --repo` then ran for this repository and the five synced ones, with the maintainer's
`gh` login on this machine: all six conform at admin depth.

## Release `2026.4.1109`

One change, released on the maintainer's word "proceed on both" on 2026-11-09: the family's own
packages current in every template, with xunit.v3 `4.0.3` and Avalonia `12.1.6` (its section above).

`verify-release` passed on `1aa56da`'s tree before the tag, and the blank-version preflight logged in
there (run `42671295400`). The tag's run,
[42671689373](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/42671689373),
failed twice at start-up, and a dispatch from the tag with the version filled (run `42672515724`)
once, each annotated *"Internal server error"*: GitHub reported Actions degraded from 18:12 UTC and
operational again at 18:45. No job ran, so nothing was built or pushed, and the tag was not moved.
The run's third attempt passed every gate, pushed `Bennewitz.Ninja.Templates 2026.4.1109` and made
the GitHub release with it. Verified against the feed: the flat container listed `2026.4.1109` at
18:56 UTC, and `verify-release --published 2026.4.1109` installed it from nuget.org and passed all
seven cases, every app publishing for `win-x64`.

### The family, synced the same day

On the maintainer's decision of 2026-11-09, pins only, since the scripts every repository carries were
already this release's. Library floors stayed: Avalonia `12.1.3` in AppKit and Inspections.
Inspections stays on xunit.v3 `3.2.2`, part 3 of the 4.x move not being taken.

| Repository | Sync | Released |
|---|---|---|
| JsonC | #10, `605070c`: AutoVersioning `2026.4.1031`, xunit.v3 `4.0.3`. Its converted suite failed to build on `4.0.3`, xUnit1073 on the converter's unused `DoNotParallelize` definition, which went; the converter now emits it suppressed (#84) | Not released: the package did not change |
| FileServer | #16, `d11aa9b`: AutoVersioning `2026.4.1031`, xunit.v3 `4.0.3` | Not released |
| Inspections | #129, `5407534`: AutoVersioning `2026.4.1031` | Not released: no family's package changed |
| AppKit | #23, `ee9729b`: AutoVersioning `2026.4.1031`, xunit.v3 `4.0.3`, and in the tests AssemblyQuality `2026.4.1031` and XamlQuality `2026.4.1109` | Not released: neither family's packages changed |
| AutoVersioning | None: its scripts were this release's, and it holds none of these pins | — |

Each was run as its CI runs it before the pull request, on Windows: build with warnings as errors,
tests (JsonC 80, FileServer 165, Inspections 987, AppKit 466 with 15 skipped as before), pack,
`assert-packages`, `check`, and Inspections' `real-code`. Every check passed on each pull request
before the maintainer merged it.

## Release `2026.4.1103`

Two changes, released on the maintainer's word "Release templates" on 2026-11-03: markdown checked
out as LF, a conventions FAIL (#71), and `Microsoft.VisualStudio.Threading.Analyzers` with only
`VSTHRD101` and `VSTHRD110` on, in every template and this repository (#72), each its section above.
`release-target.cs` evaluating a level's projects together, unreleased since 2026-10-31, went out with
them.

`verify-release` passed on `e1662c4`'s tree before the tag. The run,
[41663041305](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/41663041305),
passed every gate, pushed `Bennewitz.Ninja.Templates 2026.4.1103` and made the GitHub release with
it. Verified against the feed: the flat container lists `2026.4.1103`, and `verify-release --published
2026.4.1103` installed it from nuget.org and passed all seven cases, every app publishing for
`win-x64`.

### The family, synced the same day

By the maintainer's decisions of 2026-10-31, as for `2026.4.1031`, and of 2026-11-03 for the four
async lambdas `VSTHRD101` reported: each became a named handler whose whole body is one try/catch that
reports the failure, with a suppression attribute rather than a pragma wherever one was needed. None
was.

| Repository | Sync | Released |
|---|---|---|
| AutoVersioning | #9, `c0ddb1d`: the scripts, the analyzers, and the template's `.gitattributes`, the one repository without it. Its index was already LF, so no file changed with it | Not released: the package did not change |
| JsonC | #9, `e2561c4`: the scripts and the analyzers. Its PROGRESS gains the `2026.4.1031` row it lacked | Not released: the package did not change |
| AppServices | #19, `0c2dfae`: the scripts and the analyzers. `VSTHRD101` reported three copy handlers in `.Avalonia`: `FatalErrorDialog`'s, `NonFatalNoticeDialog`'s, and the path glyph's in `AvaloniaDialogService`. Each now logs a failed copy through Serilog | `2026.4.1103`, the same day, on the maintainer's word |
| ScopedEditors | #15, `8128f90`: the scripts and the analyzers. `VSTHRD101` reported `CopyValue`'s *Copy value* handler, which now reports a failed copy through Avalonia's logger, the repository having none of its own | `2026.4.1103`, the same day, on the maintainer's word |
| FileServer | #14, `f3e3739`: the scripts and the analyzers, the build block closing a root props that has no AutoVersioning reference to sit beside | Not released: the package did not change |
| Inspections | #121, `6fdd3cf`: the scripts, `release-target.cs` among them, and the analyzers. `projects --family` names the same projects as the old script for all three families, in a quarter to a half of the time | Not released: no family's package changed |

Each sync was run as its CI runs it before the pull request: build with warnings as errors, tests,
pack, `assert-packages`, `check`, and FileServer's sample and smoke test, ScopedEditors' trim check and
Inspections' `real-code`. Where `VSTHRD101` reported, the old lambdas put back failed the build at
exactly those sites. No packed nuspec gained a dependency. AppServices' AOT jobs and FileServer's
container image ran only in their CI, which passed before each merge. `apply` and `check --admin` need
the maintainer's login, and were not run.

### AppServices and ScopedEditors released, and FileServer's `packages/`

On the maintainer's word the same day, AppServices and ScopedEditors were tagged `v2026.4.1103` on
the sync's merge commits. Neither repository's release workflow or `packages.push` had changed since
`v2026.4.1031` published through the same policy, so no preflight was run. Both runs,
[AppServices 41714321001](https://github.com/JanusMael/Bennewitz.Ninja.AppServices/actions/runs/41714321001)
and [ScopedEditors 41714350564](https://github.com/JanusMael/Bennewitz.Ninja.ScopedEditors/actions/runs/41714350564),
pushed every id. Verified against the feed: the flat container lists `2026.4.1103` for all eight ids,
and a project outside the family, referencing `AppServices.Avalonia`, `AppServices.EntryPoint` and
`ScopedEditors.Avalonia` at that exact version with nuget.org its only source, restored all eight.

FileServer#15, `bebcee4`: `.gitignore` ignores `packages/`, as the template's does. CI packs into
`./packages/Release`, and the same step run locally left a folder `check` failed on as a top-level
directory without an `AGENTS.md`. With the folder present, `check` now conforms.

`check --admin --repo` then ran for this repository and the six synced ones. It needs a login that
can read the admin-only settings, and the maintainer's `gh` login on this machine can. All seven
conform at admin depth, so `apply` had nothing to write and was not run.

## Release `2026.4.1031`

Three changes, released together by the maintainer's decision of 2026-10-30, on the word given
through `choices` on 2026-10-31: `plans/00010`, a Roslyn analyzer package from `dotnet new bbpkg
--analyzer [--rule-prefix …]` (#63 to #65); `plans/00008` side 2, the `TrimmablePackages` rule (#58);
and xunit.v3 `4.0.2` in this repository and every template, without TrxReport (#60).

The first run, on `f39e165`, failed in `verify-release` before any push: the analyzer case looked for
`1.0.0`, and a release packs at its own version (`plans/00010`'s section, *Step 5, the first run*).
Fixed by #68, and the tag moved to its merge, `b708753`, by the maintainer's decision, since nothing
had been published. The second run,
[41215269649](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/41215269649),
passed every gate, pushed `Bennewitz.Ninja.Templates 2026.4.1031` and made the GitHub release with
it. Verified against the feed: the flat container lists `2026.4.1031`, and `verify-release --published
2026.4.1031` installed it from nuget.org and passed all seven cases, the analyzer's `BNLN1001`
reported in a consumer's build from the package alone, every app publishing for `win-x64`.

### The family, synced the same day

By the maintainer's decisions of 2026-10-31: driven from here, one pull request each, dependencies
first, each merged when green; a repository releases after its sync only where its package changed,
on the maintainer's word per tag.

| Repository | Sync | Released |
|---|---|---|
| AutoVersioning | #8, `06bb660`: symbols embedded in Release, the friend grants (its root project kept off their files), the packed README's links absolute. Closes #6, #7 | `2026.4.1031` |
| JsonC | #7, `48b7ccf`: the friend grants, its own grant gone, `PublicVersion` moved to `Directory.Build.targets`, the retired `"trimming"` key gone, the README's *Releasing* section dropped. Closes #4, #6. xunit part 2 followed alone, in #8, `765968e` | `2026.4.1031` |
| AppServices | #18, `7fe414e`: the retired key gone, the README's *Releasing* section dropped, xunit.v3 `4.0.2` with the `Parallelization` attribute; the AOT jobs green on it. Closes #16, #17 | `2026.4.1031`, all five ids |
| ScopedEditors | #14, `b8c6f69`: the friend grants, its own grant and its "tests only" rule gone, `PublicVersion` moved, the retired key gone, the README's *Releasing* section dropped, xunit.v3 `4.0.2` with the attribute. Closes #12, #13 | `2026.4.1031`, all three ids |
| FileServer | #13, `b40a424`: the friend grants, the library opted out with `SolutionFriendGrants=false` so its CLI keeps to the public API, xunit.v3 `4.0.2`. Closes #12 | Not released: the package did not change |
| Inspections | #112, `b3477cf`: the scripts; `release-target.cs` was already current | AssemblyQuality `2026.4.1031`, for #110, separately |

Every release run passed and the flat container lists each id at `2026.4.1031`. Each sync was run as
its CI runs it before the pull request: build, tests, pack, `assert-packages`, `check`; AppServices'
AOT publish needs Visual Studio's C++ tools, missing here, so its CI ran it first. `apply` and
`check --admin` read and write each repository's settings, which need the maintainer's login, and
were not run. DiffView is its own session's; TrueCourseCalculator, Geo.Core and GeoHash have no remote.

## Release `2026.4.1030`

`plans/00012`: every published package's README links only absolutely, and `bbpkg`'s README is a
nuget.org page. Tagged on `5baf898`, whose tree is the one `verify-release` passed on before the tag.
The release run, [41075161047](https://github.com/JanusMael/Bennewitz.Ninja.Templates/actions/runs/41075161047),
passed every step and pushed through trusted publishing. `verify-release --published 2026.4.1030`
passed: installed from nuget.org, all six generated repositories build and pass their tests, every
app publishes for win-x64, and the generated `bbpkg`'s guard prints "Each README of packages.push
links only absolutely."

## Release `2026.4.1029`

✅ **Released as `Bennewitz.Ninja.Templates 2026.4.1029`**, 2026-10-29, tag `v2026.4.1029` at
`a21bd4c`, on the maintainer's word. It carries `plans/00011` steps 1 to 3: a family's release notes,
`bareTags` and "Latest" from `release-target.cs`, a family's packed README and `AssemblyProduct`, and
the conventions rules and the guard that check them.

Before the tag: `verify-release` passed locally on `a21bd4c`, and CI on `main` was green. The release
pushed the one id in `packages.push` under the unchanged policy and `NUGET_USER`, so no preflight was
run. The `release` run passed, and the GitHub release carries one asset,
`Bennewitz.Ninja.Templates.2026.4.1029.nupkg`. Verified from the feed: `verify-release --published
2026.4.1029` installed it from nuget.org, and all six generated repositories built, passed their tests
and published for win-x64. The flat container's version list did not show it yet at that point; the
install is the stronger evidence.

## Release `2026.4.1023`

✅ **Released as `Bennewitz.Ninja.Templates 2026.4.1023`**, 2026-10-23, tag `v2026.4.1023` at
`d1ae2e2`, on the maintainer's word. It carries `plans/00009` step 3: package families in `bbpkg`'s
release (`release-target.cs`, `assert-packages --family`, `<family>/v…` tags) and the families rules
in `repo-conventions.cs`, which reach each family repository on its next sync of the script.

Before the tag: `verify-release` passed locally on `d1ae2e2`, CI on `main` was green, and the release
pushed the one id in `packages.push` under the unchanged policy and `NUGET_USER`. The `release` run
passed, and the GitHub release carries one asset, `Bennewitz.Ninja.Templates.2026.4.1023.nupkg`.
Verified from the feed: the flat container listed `2026.4.1023` about a minute after the run, and
`verify-release --published 2026.4.1023` installed it from nuget.org; all six generated repositories
built, passed their tests and published for win-x64.

## Release `2026.4.1022`

✅ **Released as `Bennewitz.Ninja.Templates 2026.4.1022`**, 2026-10-22, tag `v2026.4.1022` at
`198e5cd`, on the maintainer's word. It carries `bbconsole` and the shared entry point in every app
(`plans/00007`), AutoVersioning `2026.3.928` and Avalonia `12.1.4`, symbols in both configurations with
`bbapi`'s native symbols released, the trimming enforcement's side 1 (`plans/00008` steps 1–2), the
no-glob rule, and AssemblyQuality in every template.

Before the tag: `verify-release` passed locally on `198e5cd`, CI on `main` was green, and the release
workflow's only push target was the one id in `packages.push`, covered by the policy every earlier
release used; no preflight was run, nothing about the policy or `NUGET_USER` having changed. The
`release` run passed (`publish`), and the GitHub release carries one asset,
`Bennewitz.Ninja.Templates.2026.4.1022.nupkg`. Verified from the feed rather than the green run: the
flat container listed `2026.4.1022` about six minutes after the run; `verify-release --published
2026.4.1022` installed it from nuget.org, and all six generated repositories built, passed their
tests (`bbpkg` 16, `bbavalonia` 17, `bbweb` 14, `bbweb --blazor` 17, `bbapi` 15, `bbconsole` 14 with
SIGINT skipped on Windows) and published for win-x64; and `dotnet new install` from nuget.org into a
throwaway hive lists the five templates.

⚠ **`2026.3.1001` carried the wrong quarter.** `YYYY.Q.MMDD` takes the calendar quarter
(`docs/publishing.md`), so 1 October was `2026.4.1001`, as AppServices' release that day was named.
A published version is permanent, and it does no harm to ordering: `2026.4.1022` sorts above it.
