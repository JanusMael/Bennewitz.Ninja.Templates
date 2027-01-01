# 00019 — One set of exit codes for the family's .NET apps

> Status: **approved 2027-01-01**. Supersedes nothing.

On 2026-12-31 the maintainer settled one set of exit codes for the PowerShell repository's scripts, and on 2027-01-01 made
that repository's conventions the family's for scripts. That day they also decided that the .NET apps that start through the
shared entry point take the same set, enforced and documented, though it swaps those apps' 1 and 2. This plan gives those apps the same numbers
with the same meanings, and makes the compiler hold them to it.

## The set

| Code | Name | Means | A caller may rely on |
|---|---|---|---|
| 0 | Done | The work is done, or there was nothing to do | Nothing is left unresolved |
| 1 | Refused | The command line, the input or a precondition is wrong, and the message names it | Nothing was changed |
| 2 | Failed | Some of the work failed, or an error stopped it | Something may have changed |
| 3 | Cannot run here | This account or machine lacks what the run needs: rights, a tool, free space | Nothing was changed |
| 4 | Found | A check found what it looks for | The answer is yes |
| 5 | Could not tell | The answer is incomplete | The answer is unknown, never no |
| 6 | Needs you | Done, but something is left for a person | The work is done; read what it left |
| 64 | Needs a value | A required value is missing, and the message names its option | Nothing ran |
| 130 | Canceled | Ctrl+C, in a console app. Not in the scripts' set; shells give and expect it | |

Where several apply, the lowest wins, and 0 only when nothing else does. But 1 and 3 promise that nothing was changed, so
they become 2 once anything may have been. 7 to 63 stay unused.

## What exists today

| | 1 | 2 |
|---|---|---|
| The entry point, `AppMain` | an unhandled exception | a wrong command line |
| The set | a wrong command line | an unhandled exception that may have changed something |

**The two are the reverse of each other.** So this is a breaking change, and one that must not happen silently.

- `RunConsoleAsync` and `RunDesktop` take the work's code as an `int`, so an app can return any number, and nothing checks it.
- The entry point cannot know whether a failure came before or after the first change, because nothing tells it.
- In the family's repositories, two things start through it: every app template, and ClaudeForge, a desktop app.
- The readers of 1 and 2 found in this repository are `bbconsole`'s tests, its CI, its README, and `verify-release`.
- Four tools have codes of their own and do not use the entry point: chisel 0 to 7, FileServer 0 to 3, the StrategicPatch
  schema tool 64, 66 and 70, and GraphVizDotNet's `Dot2Svg`, which must give what `dot` gives.

## Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **The work returns a type, not a number.** `AppServices.EntryPoint` gains `AppExit`, an enum with the set's codes, and the work given to `RunConsoleAsync` and `RunDesktop` returns it. The `int` forms are removed | The compiler is the enforcement: `return 7;` does not build. And since 1 and 2 swap, an app that updates the package stops building until someone has read why |
| 2 | **Helpers come with the enum,** as extension methods in the same package: see below. The entry point makes the one cast to `int`, and an app makes none | A cast in an app's code would be the way around the type, and every app would otherwise write the same helpers |
| 3 | **Exceptions carry the three refusals:** one for *refused*, one for *cannot run here*, one for *needs a value*. `UsageException` stays, for a wrong command line, and becomes 1 with the usage printed. Web apps and services get the same three | The work can refuse from anywhere. A service whose configuration is wrong then exits 1, and one that crashed 2, which is what a container host needs to know before it restarts one |
| 4 | **An exception nobody expected exits 2,** unless the app has said that it marks its changes | 1 promises that nothing was changed. An app that forgot to say anything must not make that promise |
| 5 | **An app that marks its changes calls the run just before the first one.** Before the mark an unexpected exception exits 1; after it, *refused* and *cannot run here* become 2 | It is the scripts' rule 2, and the entry point applies it, so no app has to. The app's own log is not a change, nor is one the app has undone before it ends, such as a download it refused and deleted: the app then takes its mark back |
| 6 | **The app lists the codes it can give, each with its meaning, in its options.** The entry point prints them under the usage as `Exit codes:`, one a line, starting with the name | One list, in one place, that the help cannot drift from |
| 7 | **A new CodeQuality warning, an error in a template's build,** in an app that starts through the entry point: `Environment.Exit`, `Environment.ExitCode` or `Environment.FailFast`; a number cast to `AppExit`, which is how another program's code slips through; a `Main` that drops `AppMain`'s result; and a code that the app's source gives, by name or through one of the three exceptions, and its list does not | It closes the ways around the type |
| 8 | **A value outside the set at run time exits 2,** with a line on stderr | A cast the warning was silenced for still cannot leave the set |
| 9 | **Ctrl+C stays 130.** An exception on another thread keeps the runtime's own code | 130 is above the set, where shells keep theirs. The runtime ends the process itself, and a caller reads any code outside the set as a failure |

Four rules no mechanism can hold go into the conventions:

- A caller reads the code, and never only whether it is 0: 4, 5 and 6 are no failures.
- Another program's code is never passed on. It is mapped, and named in the message.
- A change the person declined at its question changes no code.
- A dry run that sees a refusal or a failure coming gives 1 or 2, so that its caller learns what the real run will meet.

### The helpers

| Helper | What it is for |
|---|---|
| The name and the one-line meaning of a code | The help, the log and messages, all from one text |
| The outcome of a run's parts: the lowest wins, 0 only when every part gave it, and 1 or 3 becomes 2 beside a part that may have changed something | A run with several parts. Hand-written, a plain `Min` gives 0, done, when one part failed. And one part refused beside one that finished would give 1, *nothing was changed*, which is not true |
| Whether a code promises that nothing was changed | A caller deciding whether a run is safe to repeat |
| Reading a finished program's number as `AppExit`, or as nothing when it is outside the set | A caller of a family app, in place of a cast |

### Where each part is enforced

| What could go wrong | Caught by | When |
|---|---|---|
| A number outside the set | The type | Build |
| A way around the type | The CodeQuality rule | Build |
| A refusal after a change, reported as *nothing was changed* | The entry point | Run |
| A help text that names other codes than the app gives | The entry point prints it from the one list | Run |
| The codes as a caller sees them | `bbconsole`'s tests and its CI, and `verify-release` on the published app | Test |

### Where people read what a code means

The maintainer's words, 2027-01-01: "it should be enforced somehow and documented so people know what the codes mean".

| Reader | Where | Kept true by |
|---|---|---|
| Someone running a console app | `--help`, and the usage after a wrong command line: every code the app can give, its name and what it means in this app | The entry point prints it from the app's own list |
| Someone who finds only a number, in a log or a scheduler | The app's exit line in its log and its message on stderr both name the code, such as `1 refused` | The entry point writes them |
| Someone reading about an app | A table in the README of each app, which every app template brings | A test in the app compares the table with the app's list |
| Someone writing an app | The description of each `AppExit` value, shown by the editor, and the AppServices guide | One source, in the package |
| Anyone in the family | One section in `docs/repository-conventions.md`: the set, its rules for apps and for callers, and that scripts follow the same one | `check` compares nothing here; the enum's own test in AppKit pins names and numbers |

## What an app looks like

The names are for AppKit's plan to settle, `AppExit` included.

```csharp
return await AppMain.RunConsoleAsync(typeof(Program).Assembly, args, RunAsync, new AppMainOptions
{
    Usage = "Usage: Sync <folder>",
    ExitCodes =
    {
        [AppExit.Done] = "every file is in step",
        [AppExit.Refused] = "the folder does not exist",
        [AppExit.Failed] = "some files were not copied; the summary names them",
        [AppExit.NeedsValue] = "no folder was given",
    },
    MarksChanges = true,
});

static async Task<AppExit> RunAsync(AppRun run, string[] args)
{
    if (args.Length == 0)
    {
        throw new ValueNeededException("<folder>");      // 64
    }

    Plan plan = await ReadAsync(args[0], run.Canceled);  // an exception here is 1
    run.ChangesBegin();
    return await CopyAsync(plan) ? AppExit.Done : AppExit.Failed;  // an exception here is 2
}
```

## Scope

**In:** the entry point, the CodeQuality rule, the four app templates, `verify-release`, the conventions, and ClaudeForge,
which uses the entry point.

**Out:**
- **Tools that do not start through the entry point.** Whether chisel, FileServer, ObexNet and the schema tool should is each
  one's own decision, since their users read their codes today. `Dot2Svg` keeps `dot`'s.
- **The file-based scripts,** such as `repo-conventions.cs`, which gives 1 for findings and 2 for a wrong command line. They
  follow in a change of their own, since a copy lives in every repository.
- **The PowerShell scripts,** which their own plan moves.

## Steps

| # | Step | Owner | Verified by |
|---|---|---|---|
| 1 | The entry point: decisions 1 to 6, 8 and 9, with a plan of AppKit's own. Released | AppKit | A test for each code, in-process, and a set of process tests. A throw on each side of the mark reads 1 and 2. A refusal after the mark reads 2, and so does a refused part beside a finished one. A caller written for the old form fails to build. An Avalonia smoke run that counted an unobserved exception gives 2, where it gives 1 today |
| 2 | The CodeQuality rule, decision 7, with a plan of Inspections' own. BNCQ1013, which looks for `RunConsoleAsync`, knows its new form. Released | Inspections | A plant and a clean sample for each way around. Run over ClaudeForge, it finds what is known there: one `Environment.Exit` |
| 3 | The templates on both releases. `bbconsole` lists its codes, gives 64 for a missing file name and 1 for an unknown option, and has a test for each code it lists. The conventions gain the set and the callers' rules | Templates | The build before the change fails on the type, as intended. `verify-release` passes, with the published app checked for 0, 1, 2 and 64 |
| 4 | A Templates release, on the maintainer's word | Templates | `verify-release --published` |
| 5 | ClaudeForge takes both packages | ClaudeForge | Its build, its tests and a smoke run |

Steps 1 and 2 need the names settled first. After that they run side by side.

## Alternatives dismissed

| Alternative | Why not |
|---|---|
| Keep `int`, and let only the CodeQuality rule check it | It can follow a constant, and not a number that was computed |
| Keep today's numbers for .NET, 1 for a failure and 2 for a wrong command line | One machine would have scripts and apps whose 1 and 2 mean the reverse of each other |
| Keep the `int` forms beside the new ones, marked obsolete | An app that ignores the warning changes its meaning of 1 and 2 without noticing |
| A `repo-conventions` check | It reads files and not code, and would guess |
| An unexpected exception is always 1, as now | It would promise that nothing was changed |
| An unexpected exception is always 2 | Simpler, with no mark. But a caller could not tell a run that is safe to repeat |

## Risks

| Risk | What holds it |
|---|---|
| Someone outside the family reads an app's 2 as a wrong command line | No app in the family's repositories uses the console form yet. The upgrade notes say it first |
| An app marks its first change too late, and a 1 is then false | Marking is asked for only from an app that says it does it. `bbconsole`'s documents say where the mark goes, and a test throws on both sides of it |
| The set changes while the PowerShell scripts move to it, which has not begun | Numbers and meanings are settled in an approved plan there. A change would come to both at once, and until step 4 no app has them |
