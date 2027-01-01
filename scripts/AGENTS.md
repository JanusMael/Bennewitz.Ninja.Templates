# AGENTS.md — `scripts/`

File-based C# apps, and one PowerShell script. Run every C# one with `dotnet run --file`: from this root, a bare
`dotnet run <file.cs>` binds to `Bennewitz.Ninja.Templates.csproj` instead. Each is compiled with
this repository's `Directory.Build.props`, so warnings are errors, and compiled trimmed.

| Script | What it does | Tested by |
|---|---|---|
| `verify-release.cs` | The release gate: pack, install from the `.nupkg` into a template hive of its own, then generate every template, `bbweb` in both variants, and for each assert the tree, build, test and check the conventions offline; `bbpkg`'s is also packed and guarded, and each app is published for this machine, trimmed against its baseline or run and asked for `/healthz` and `/version`. `--published <version>` installs from nuget.org instead. It never touches the global template registration | CI's `verify` job runs it on every push |
| `assert-packages.cs` | The packed-versus-declared guard, run by this repository's release | `PackagingTests` covers the workflow that calls it |
| `repo-conventions.cs` | Checks and applies the family's repository conventions. **A copy**: the canonical file is `templates/bbpkg/scripts/repo-conventions.cs` | `RepoConventionsTests` |
| `Test-PowerShell.ps1` | The family's check of PowerShell scripts, by their syntax alone. **The original**: every repository with a `.ps1` keeps a copy. Its rules and settings are in its help and in the conventions | `TestPowerShellTests`, a breach and a look-alike for each rule |
| `mstest-to-xunit.cs` | Converts an MSTest suite to xUnit v3 by syntax tree, listing what it refuses to guess | `MstestToXunitTests` |
| `xunit1051-fix.cs` | Run AFTER converting, once the suite is on xUnit v3: gives every call xUnit1051 flags `TestContext.Current.CancellationToken`, which `dotnet format` cannot (xUnit's fixer has no Fix All). Exact spans from an injected SARIF log; the compiler picks the parameter name for a named token | `Xunit1051FixTests` |
| `mstest-areequal-scan.cs` | Run BEFORE converting: finds the `AreEqual` calls a conversion would weaken, which only the compiler can see — a collection MSTest compares by reference and xUnit by elements. Builds an analyzer and injects it into the target's build; no scanned file changes | `MstestAreEqualScanTests` |

## Rules

| Rule | Why |
|---|---|
| **`repo-conventions.cs` is changed in `templates/bbpkg/scripts/` and copied here**, never edited here first | This repository's `check` fails on a copy that differs, and every family repository follows the template's copy |
| Build JSON with `System.Text.Json.Nodes`, and a `JsonArray` through its constructor | Reflection-based serialisation, a collection expression, or `Add(JsonObject)` binds to trim-unsafe overloads and fails the build with `IL2026` |
| `Test-PowerShell.ps1` finds a kind of node through a delegate on its type, and loops over what it finds without a pipeline | The commit hook runs it. A script block for each node, or a pipeline for each command, took more than ten seconds over a hundred scripts |
| A script's output is asserted on its content, never only on its exit code | A template that flattened still exits 0 at every step. `verify-release` exists because of that |
