# AGENTS.md — `tests/`

One project, `Templates.Tests`, which reads this repository's files and runs its scripts. It has
no `ProjectReference`: the packaging project compiles nothing, so there is no assembly to test.

| Folder | What it guards |
|---|---|
| `Packaging/` | Both package lists and both release workflows, this repository's and the shipped one, read by path |
| `RepoConventions/` | `scripts/repo-conventions.cs`, run over a repository built in a temp directory with GitHub's answers as fixtures, and the conventions steps in the shipped workflows |
| `Hooks/` | `hooks/pre-commit`, run by git itself in repositories built in a temp directory. On macOS too, in the `reference-macos` job |
| `PowerShell/` | `scripts/Test-PowerShell.ps1`, run over one repository that breaks every rule and one that only looks as if it did |
| `Release/` | The release scripts `bbpkg` ships, `release-target.cs` and `assert-packages.cs`, run over repositories and packages built in a temp directory, and `release-target.cs`'s version floor read from `FakeFeed`, a NuGet flat container this process serves, never nuget.org |
| `Reference/` | `reference/fetch-reference.cs`, copied with its shields into a repository built in a temp directory and run with `dotnet run --file`, fetching from a bare repository beside it through a `file://` url: no network, no package |
| `Logging/` | What a log line in the family's form prints as (plans/00014 step 1): Serilog at the version the templates pin, through a `{Message:lj}` sink, directly and bridged from Microsoft.Extensions.Logging, through the Trace sink at `{Message:lj}` and at its own default, and Microsoft.Extensions.Logging's own formatter. Measurements of Serilog, not of this repository's code |
| `MstestToXunit/` | `scripts/mstest-to-xunit.cs`, run over fixtures whose expected output was read line by line |

## Rules

| Rule | Why |
|---|---|
| Fixtures for GitHub's answers are written as GitHub returns them, never generated from the script under test | Generated, they agree with the script by construction and cannot catch it being wrong |
| A test that runs a script runs the program, with the arguments a person passes, and asserts on its output | The scripts are the product; a test of their internals would pass on a script that no longer runs |
| `repo-conventions.cs` is built once per test run, `--no-incremental`, and launched as a program through `ConventionsScript`; one test still runs it with `dotnet run --file` | `dotnet run --file` costs about 0.5 s a launch, and parallel builds of one file contend for its output, which forced every conventions class into one serial collection. A forced build also reads the file as it is, where the file-based cache trusts timestamps and ran a stale build under a canary |
| A script `bbpkg` ships is built through `ShippedScript`, from a copy outside this repository | Built in place it would compile under `templates/bbpkg`'s own `Directory.Build.props`, which is template content with placeholders. `verify-release` runs it under a generated repository's real one |
| Tests that run the same script with `dotnet run --file` stay in one class | xUnit runs classes in parallel, and parallel builds of one file-based app contend for its output |
| A conventions test reads the script's output lines through `ConventionsScript.Lines`, never by splitting it itself | Under GitHub Actions a failing finding is printed `::error::FAIL …`; split by hand, a `StartsWith("FAIL")` matches nothing in CI, and an assertion that no FAIL exists passes whatever the script found |
| A new guard is proven by planting the defect it catches and watching it fail | A test that has never failed has not been shown to test anything. `PROGRESS.md` records each round |

`tests/Directory.Build.props` imports the root props explicitly and makes the project an xUnit v3
test executable on Microsoft.Testing.Platform.
