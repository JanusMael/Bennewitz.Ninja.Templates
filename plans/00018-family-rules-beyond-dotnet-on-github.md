# 00018 — Family rules for a repository without GitHub or .NET

> Status: **approved 2027-01-01**. Supersedes nothing.

The family's conventions were written for .NET repositories on GitHub. Two of its repositories are neither:
bb-skills, which holds agent skills, and the PowerShell repository, the home of the family's reusable PowerShell. Both
have no hosted remote and no CI. On 2026-12-31 the maintainer counted both in the family: bb-skills "follows rules
relevant to agent skills", and the PowerShell repository gets an exemption "to not require .net conventions that aren't
useful here yet". This plan says which rules hold for them and what checks them, and adds a check for PowerShell scripts
in every repository that has some.

## What exists today

| | bb-skills | The PowerShell repository |
|---|---|---|
| Holds | skills and some 90 PowerShell scripts, no .NET project | some 100 PowerShell scripts, no .NET project |
| `check --offline` today | 57 findings, 42 of them for `AGENTS.md` and `CLAUDE.md` in skill folders | 19 findings |
| Already kept | README, `PROGRESS.md`, numbered plans, Conventional Commits | the same, and every markdown file LF |
| Own checks | `Test-Skills.ps1` 1.7 s, `lessons.mjs check` 1.0 s, test suites of 8 s to minutes | a conventions suite, 78 s without its smoke runs |
| What runs them | nothing but a session | nothing but a session |

PowerShell scripts elsewhere in the family have no check at all. Seven repositories have scripts that do not say
`#Requires -Version 7`.

## Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **A rule applies because of what a repository holds,** read from its tracked files: the .NET rules once it tracks a project, the release rules once `packages.push` names an id, the PowerShell rules once it tracks a `.ps1` | Nothing to declare, and nothing to remember: the day the PowerShell repository gains a .NET module, the .NET rules begin to hold |
| 2 | **One thing is declared:** `"github": false` in `.github/repository.json`, for a repository without a GitHub remote. Its settings, rulesets, required checks, topics and Copilot pointer are then not asked for | A missing remote looks the same as a clone that lost it |
| 3 | **Everything else holds for both:** README, `PROGRESS.md`, `AGENTS.md` with its one-line `CLAUDE.md` at the root and in each top-level folder that has no recorded reason to go without, markdown as LF, what a session loads, plans, commits, the line on where lessons go | These are about agents and people, not about .NET |
| 4 | **A top-level folder with a `SKILL.md` needs no `AGENTS.md`** and no `CLAUDE.md`. An `AGENTS.md` that a skill ships is listed under `content`, and asks for no `CLAUDE.md` beside it | `SKILL.md` is its guidance, and the installer would copy the others to every machine |
| 5 | **A commit hook runs the checks where there is no CI.** One `pre-commit` file, kept in Templates and identical in each repository's `.githooks/`; what it runs is the repository's own `.githooks/checks.sh` | The checks exist and only the running is missing |
| 6 | **The hook checks what is being committed, not the folder** | Several sessions share these checkouts, and one's unfinished file must not stop another's commit |
| 7 | **One PowerShell check for the family,** `Test-PowerShell.ps1`, kept in Templates and copied like the reference kit, only to repositories that track a `.ps1`. On GitHub it runs in the `conventions` job, elsewhere in the hook | Twelve repositories have PowerShell, and a rule in one place is a rule once |
| 8 | **What only one repository has, it checks itself.** The rules for skills below go into bb-skills' own checker, and the PowerShell repository keeps its suite | The family's script would otherwise grow for one repository |
| 9 | **Templates checks such a repository by its folder:** `check --root <path>` also reports a copy of a family script that is behind | `check --repo` reads through GitHub and cannot see them |
| 10 | **A limit is a setting, not a number in a script.** Each limit in this plan has a standard value. The repository's own settings file can set another one: for the whole repository, or for one skill. Each change carries its reason, and only the maintainer makes or raises one. The check prints the value it used and where it came from. Lowering one needs no permission | The maintainer, 2027-01-01: the values "might need to be configurable on different cases/projects/scenario" |

### Rules for skills, which bb-skills checks

| Rule | Number | Now |
|---|---|---|
| The size of a skill's own `SKILL.md`, test samples left out | 6 KB, and a larger one recorded with its reason and its own ceiling | Four of 20 need a record: two of 7 to 8 KB and two of 42 to 45 KB |
| All descriptions together | 14 KB, since a session loads every one | 11.5 KB for 20 skills, and three changes already planned bring it to about 12.7 |
| Nothing of one machine or person in a skill: absolute paths, host names, private repositories | A recorded count, which only goes down | No check exists. One list has it on 13 lines, most of them saying where a trap was found |
| A skill that ships code has tests, and altered copies that they must catch | every one | 12 of 12 |
| An installed copy that differs from the source | reported, never failed | Not reported |

### Rules for a PowerShell script

The numbers are those of the family's list of PowerShell traps.

| Rule | A breach |
|---|---|
| It parses; traps 18, 59, 61, 69 and 72 | Fails. None was found on 2026-12-31 |
| `#Requires -Version 7` or later | Fails above a recorded count, which only goes down |
| It never starts `powershell.exe` or `cmd` | Fails, unless a reason is recorded, as for a test that needs Windows PowerShell itself |
| An automatic variable is assigned, trap 23 | Fails. `$null` is excepted, and so is `$LASTEXITCODE`, which a test's stand-in for a program sets on purpose |
| Traps 26, 64 and 83 | A note |

`Test-PowerShell.ps1` itself asks for PowerShell 7.4 and carries readable help, so that it passes the PowerShell
repository's stricter suite where it is copied.

Traps 3 and 22 are left out, because nearly all they found was harmless. Most other traps show only when a script runs.

### Pushing without a host

`docs/repository-conventions.md` gains one rule, naming no machine: a repository without a hosted remote is pushed over
SSH to a checkout that takes pushes, `receive.denyCurrentBranch` being `updateInstead`; never with `--force`; and its
`AGENTS.md` says where its copies are listed. The templates say nothing of it.

## The hook

It writes the index to a temporary folder with `git checkout-index`, makes that folder a repository of its own with a copy
of the index, clears git's variables, and runs `.githooks/checks.sh` there. So every check, in any language, reads the files
being committed, and no git command that a check starts can reach the repository being committed to.

Tried on 2027-01-01 in a scratch clone of bb-skills and in a worktree of it, on Windows:

- A commit of one file passed while another file in the folder was broken. A commit of the broken file was refused, by path
  and staged.
- A check that made a repository and committed to it left no trace in the real one.
- bb-skills' three quick checks and `check --offline`, side by side, took 7.0 s in all, the export included.
- The export needs `core.longpaths`. Without it, on Windows, a long path in the repository stops it.

| Known limit | What answers it |
|---|---|
| A fresh clone has the hook off, and git says nothing | `check` fails it where `"github": false`, and the root `AGENTS.md` gives the one command that turns it on |
| A worktree on a branch older than `.githooks/` commits without it | Accepted: the next commit after its merge is checked whole |
| The export has no history | A check that compares with an earlier commit stays with the session |
| PowerShell or Node.js is missing where a check needs it | The hook refuses, in one sentence that names the tool |
| The .NET SDK is missing, in a repository with no .NET project | The other checks run, and one line says that the family's conventions were not checked. `check --root` from Templates still finds a breach |
| An agent passes `--no-verify` | The root `AGENTS.md` forbids it without the maintainer's word |
| A check is slow | `checks.sh` runs what takes seconds, side by side. Suites stay with the session that changes their code |

## Scope

**In:** the conventions document, `repo-conventions.cs`, the hook, `Test-PowerShell.ps1`, and the adoption in bb-skills,
in the PowerShell repository and in the repositories that track a `.ps1`.

**Out:**
- How a script behaves, its dry run and exit codes: bb-skills' `scripts` skill says it, by the maintainer's decision of
  2027-01-01.
- Dividing the PowerShell traps, which bb-skills does, and bringing the PowerShell repository's instructions under 40 KB,
  which its own plan does. Until then their size is recorded, as the conventions allow.
- New names, hosted remotes, and a template for either kind of repository.

## Steps

| # | Step | Verified by |
|---|---|---|
| 1 | Templates: decisions 1 to 4 and 9 in `repo-conventions.cs`, and the document opening with "every repository of the family" and a table of what makes each rule apply | Tests for each decision, and a broken copy of the script for each that they catch. `verify-release` passes. `check --repo` on every family repository on GitHub gives the findings it gave before |
| 2 | Templates: `hooks/pre-commit`, with its tests | In a scratch repository on Windows and Linux: a commit by path beside a broken file, a broken file, a check that makes a repository of its own, a missing tool, a worktree, a long path. On macOS by CI |
| 3 | Templates: `Test-PowerShell.ps1`, walking each file once | A plant and a clean sample for each rule. Under 10 s over the PowerShell repository's scripts. The counts of 2026-12-31 come out again |
| 4 | A Templates release with steps 1 to 3, on the maintainer's word | `verify-release --published` |
| 5 | bb-skills adopts: the root `AGENTS.md`, `repository.json`, the hook, and its rules for skills in its own checker. Its session does it, and the maintainer approves any skill's text | `check --root` from Templates finds nothing, and a planted breach of each rule for skills fails |
| 6 | The PowerShell repository adopts the same, after its own restructure. Its suite gets a quick mode for the hook. Its session does it | `check --root` from Templates finds nothing, its suite passes, and the quick mode is timed |
| 7 | Each GitHub repository with a `.ps1` takes `Test-PowerShell.ps1` with its counts recorded, at its next sync | Its `conventions` job runs the check and is green |

Steps 1 to 3 do not depend on each other. Steps 5, 6 and 7 may run side by side once 4 is done. Nothing changes in
bb-skills or the PowerShell repository before this plan is approved.

## Alternatives dismissed

| Alternative | Why not |
|---|---|
| Each repository names its kind, such as `"kind": "powershell"` | A repository can be two kinds, and the name stays when the content changes |
| Exemptions, rule by rule, in `repository.json` | A dozen reasons that all say the same, and a new .NET rule would need one more |
| The hook checks the folder | The first session to leave a file half done stops every other |
| A scheduled check in place of the hook | It reports a mistake after it is pushed to the other machines |
| The PowerShell rules inside `repo-conventions.cs` | C# would need PowerShell's own parser, a package of its own, to read a script |
| The PowerShell check in the PowerShell repository | It has no hosted copy, so the repositories on GitHub could not be compared with it |

## Risks

| Risk | What holds it |
|---|---|
| A .NET repository loses a rule, because rules now follow from content | Step 1's comparison of findings before and after, over every repository on GitHub |
| Commits become slow, and sessions look for a way around the hook | `checks.sh` stays within about 10 s, measured at adoption |
| The PowerShell check finds much in a repository that is busy with other work | Counts are recorded as they are, and only go down |
| Two sessions edit bb-skills' checker or README at once | Its own session makes the change, and Templates tells it first |
