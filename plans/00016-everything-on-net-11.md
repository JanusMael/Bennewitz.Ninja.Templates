# 00016 — Everything on .NET 11

> Status: **approved 2026-12-16**. Supersedes nothing.

On 2026-12-15 the maintainer asked for a plan to move to .NET 11, and set its shape: "I do not want
to target two versions; I would like, when reasonable, to get everything on 11". .NET 11 was
released in November 2026. This plan moves this repository and every template first, then the
family's apps, and each shared library once everything that uses it has moved.

## What exists today

| What | Today |
|---|---|
| This repository and every template | `net10.0`, SDK `10.0.400` rolling forward within 10.0; `bbpkg --analyzer`'s analyzer is `netstandard2.0` |
| `repo-conventions check` | Requires `net10.0` among a project's targets, or `netstandard2.0` for an analyzer. A project on `net10.0` and `net11.0` both would pass |
| AppKit, Inspections, DiffView, JsonC, FileServer, AutoVersioning, ClaudeForge, chisel, ObexNet, bleedink.com | `net10.0`, beside `netstandard2.0` for AutoVersioning's and CodeQuality's shipped assemblies |
| dotnet-autopsy | `net11.0` already |

Microsoft's release index, read on 2026-12-15, supports both versions until 2028-11-14: .NET 10 as
long-term support, .NET 11 as standard-term support. The move gains no support time and loses none.

### Measured

`verify-release` ran on 2026-12-15 in throwaway copies of `aadf60a`, on Windows, with SDK `11.0.101`.
It generates all 7 repositories, builds and tests each with warnings as errors, and publishes and
runs every app.

| Copy | Result |
|---|---|
| SDK 11, every target still `net10.0` | Passes, 7 of 7 |
| Everything on `net11.0`, ASP.NET Core and Serilog bridge packages at `11.0.1` | 3 of 7: `bbweb`, `bbweb --blazor`, `bbapi` and `bbconsole` fail to restore with NU1109, because the Serilog bridges at `11.0.1` need Serilog `4.4.2` and the templates pin `4.3.1` |
| The same, with Serilog `4.4.2` | Passes, 7 of 7, with the same test counts as on .NET 10. `bbavalonia`'s trimmed publish gives the 7 warnings of its baseline and no other, and `bbapi`'s native publish runs |

The switch was 30 lines in 23 files, with no change to any app's, library's or test's source. In
every passing copy the family's packages were today's, built for .NET 10.

This repository's own gates found two more changes:

- **11 of its 276 tests fail until one line moves with the rule.** The projects that
  `PropsTests.cs` makes up target `net10.0`, which the trial's check no longer accepts. With that
  line on `net11.0`, all 276 pass.
- **⚠ `repo-conventions check` fails on Windows under SDK 11, on an em dash.** With its output
  redirected, `dotnet run` on SDK 10 gives the program it starts a UTF-8 console, and on SDK 11 it
  leaves the console's own code page, 437 here, whether the program targets `net10.0` or `net11.0`.
  The script names no encoding for what it reads from `gh`, so GitHub's description arrives garbled
  and no longer matches `repository.json`. It failed 3 times of 3 on SDK 11 and passed 3 of 3 on
  SDK 10. The cause is the SDK's native command path, on by default in 11: with
  `DOTNET_CLI_ENABLEAOT=false` the console is UTF-8 again. With UTF-8 named in the script, the check
  passes on SDK 11 as it comes. `release-target.cs` and `verify-release.cs` name none either;
  `fetch-reference.cs` does.

**ClaudeForge, which uses ten of the family's `net10.0` libraries and so holds back the most, builds on
`net11.0`** with no warning and no error, its tests included, at `ceb2fb1` with two lines changed:
its target and its SDK. Its tests were not run and it was not published.

Microsoft's list of breaking changes for .NET 11 and ASP.NET Core 11, read on 2026-12-15, has these
that reach what the family ships:

| Change | What it means here |
|---|---|
| An x64 processor needs `x86-64-v2`, which Windows 11 requires already | A published app does not start on an older one, or in a virtual machine that presents one |
| A host whose `BackgroundService` fails now throws from `RunAsync` | No template has one. An app that adds one exits with a failure code when it fails, where on .NET 10 it exits 0 |
| The OpenAPI document is version 3.2 by default | `bbapi`'s `/openapi/v1.json` changes version under whatever reads it |
| Nine `Microsoft.Extensions` packages are part of the framework, and a direct reference to one warns (NU1510) | An error where warnings are errors. No template and no ClaudeForge project has such a reference; a library may |
| Kestrel is stricter about the HTTP protocol | A client that breaks the protocol may be refused by `bbweb`, `bbapi` and FileServer |

## Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **One target, `net11.0`, for every app, library, tool and test project.** No project targets both `net10.0` and `net11.0`, not even during the move | The maintainer's words. Two targets also have to be proved built: ClaudeForge's build files record a second target that was declared and never compiled, because a shared `TargetFramework` had already settled the matter, and every family repository sets one the same way |
| 2 | **An analyzer stays on `netstandard2.0`**, and its tests move to `net11.0` | Visual Studio loads analyzers into a .NET Framework process, which can load neither `net10.0` nor `net11.0` |
| 3 | **Whatever uses a library moves before the library does.** The order is this repository and the templates, then the apps, then the libraries, and last the libraries that tests use | A `net11.0` project can use a `net10.0` library, as the measurement shows; a `net10.0` project cannot use a `net11.0` one. In this order nothing in the family is ever cut off, and no library needs two targets |
| 4 | **"Reasonable" means three things are true**: everything in the family that uses the repository's packages is on 11; its third-party dependencies restore and run on 11; and its own tests, publish and CI pass on 11. A repository for which one is false stays on `net10.0` until it is true | It gives each repository's session a test to apply, in place of a date |
| 5 | **`check` holds every project to one .NET version.** Two fail, from step 1 on. `net10.0` alone passes with a NOTE that it has still to move, until step 7, when it fails. A `netstandard2.0` target beside the one version is not a second version | Today's rule would pass the very thing decision 1 rules out. Failing `net10.0` at once would ask the repositories that have to wait last, AppKit with 14 projects and Inspections with 30, for an exemption per project, and then for a change to remove each |
| 6 | **SDK `11.0.100`, rolling forward within 11.0**, in every `global.json` | The same form as today. CI installs whatever `global.json` names |
| 7 | **Packages tied to the framework move with it**: `Microsoft.AspNetCore.OpenApi` and `.Mvc.Testing`, and the Serilog bridges, to their 11.0 line, and Serilog to at least what the bridges need | They are kept on the runtime's line today, and the comments beside the pins say so |
| 8 | **A script that reads `git` or `gh` names UTF-8** for what it reads and writes, as `fetch-reference.cs` does, **and every shared script runs on SDK 10 and SDK 11** until step 7 | Both write UTF-8 whatever the console is set to. It is the one behaviour the measurement found to differ, and it reaches every family repository, since each carries `repo-conventions.cs` and most carry `release-target.cs`. A repository that waits runs the same copy on SDK 10 |
| 9 | **Someone outside the family who stays on .NET 10 keeps the last version built for it.** Each library's first `net11.0` release says in its release notes which version that is | It is the cost of a single target. Published versions stay on nuget.org, so nobody's build breaks |
| 10 | **Before an app that runs on an x64 server moves, its session confirms that the server's processor is `x86-64-v2`.** On Linux, `/proc/cpuinfo` then lists `cx16`, `lahf_lm`, `popcnt`, `pni`, `sse4_1`, `sse4_2` and `ssse3`. An app whose server is not stays on `net10.0`, as decision 4 has it | The maintainer accepted the requirement on 2026-12-16, with this check first. A virtual machine can present an older processor than the one it runs on, and the app would fail to start only once deployed |

### Dismissed

- **Targeting both versions.** It would let the libraries move first and keep every .NET 10 user. The
  maintainer does not want it.
- **Moving only the SDK, and leaving the targets.** All 7 generated repositories pass that way, but it
  already changes the compiler under every project, since the family builds with `LangVersion`
  `preview`, and it already needs decision 8. It is most of the risk with none of the result, so
  decision 6 comes with decision 1.
- **Moving every repository at once.** It needs every release in one day, in order, with no way to
  stop halfway. Decision 3's order reaches the same end one repository at a time.
- **Failing `net10.0` at once, with an exemption for each project that waits.** Decision 5 says what it
  costs.
- **`DOTNET_CLI_ENABLEAOT=false` in place of decision 8.** It would have to be set on every machine and
  in every workflow, and it turns off something Microsoft expects everyone to have on.
- **Waiting for .NET 12.** It would be the next long-term release, in November 2027. Support ends on
  the same day for 10 and 11, so waiting protects nothing, and the move to 12 is smaller from 11.

## Scope

**In:** this repository, its templates, its conventions and its check; telling each family session
what to move and when; the record of which repositories have moved.

**Out:**
- **Every other repository's own change.** Each is made, reviewed and released in its own session.
- **Using anything new in .NET 11 or its C# version.** This plan changes what the code is built for,
  not how it is written.
- **Whether a package goes on shipping `netstandard2.0`.** Geo.Core, GeoHash and
  TrueCourseCalculator do, beside `net10.0`. That is decided in their own repositories; only their
  `net10.0` is this plan's business.

## Steps

| # | Step | Shown to work by |
|---|---|---|
| 1 | **This repository and the templates.** Every target, `global.json` and framework package moves, with the comments that name the 10.0 line. `repo-conventions.cs`, its copies and `docs/repository-conventions.md` take decision 5's rule, and the document gains decisions 3 to 5 and 10 and the table of breaking changes as the checklist for moving a repository. The scripts of decision 8 name UTF-8 | `verify-release`, all 7, here on Windows and in CI on Linux, where nothing has been measured yet; the root tests; `check` conforms on SDK 11 from a console on code page 437, its output redirected, and the same copy runs on SDK 10 in a repository still on it. Two generated projects, through `check`: one on both versions, a plant meant to fail, and one on `net10.0` alone, which passes with the NOTE |
| 2 | **Release the templates**, on the maintainer's word | `verify-release --published <version>` |
| 3 | **Tell each family session**, with decision 4's test, decision 10's check, its place in the order, the Serilog and console encoding findings, and the table of breaking changes | Each session's answer, recorded in `PROGRESS.md` |
| 4 | **The repositories whose packages nothing else in the family uses move**, each in its own session, in any order: ClaudeForge, which uses the most family packages and so frees the most, bleedink.com, DiffView, chisel and ObexNet | For an app that runs on an x64 server, decision 10's check, made before the move. Each repository's own tests, publish and release; for a family repository, `check --repo` from here |
| 5 | **The shared libraries move**, each once its users have: AppKit's AppServices and ScopedEditors, and JsonC, after ClaudeForge; FileServer after bleedink.com | No known user left on `net10.0`, read from each repository's project files on the day; each library's own gates; then, for AppServices, every template pins and is built on the new packages |
| 6 | **The test-time libraries move last**: Inspections' AssemblyQuality and XamlQuality, which nearly every family repository's tests use | The same reading, over every repository that pins them, AutoVersioning's tests among them; then every template pins and is built on them |
| 7 | **Close the plan** | `check` fails a project on `net10.0`, which a plant shows, and `check --repo` passes for every family repository, or `PROGRESS.md` names each one that stays and why |

What AutoVersioning and CodeQuality ship is `netstandard2.0` and does not change. AutoVersioning's
tests use AssemblyQuality, so they move at any time before step 6. GraphVizDotNet and
KubernetesClient.StrategicPatch use no family library and have no family user, so they can move on any
day. So can Geo.Core and the two that use it, GeoHash and TrueCourseCalculator: a user still on
.NET 10 gets the `netstandard2.0` build.

## Risks

| Risk | What holds it |
|---|---|
| The language changes with the SDK, because `LangVersion` is `preview` | Warnings are errors in every template and every family repository, so a change the compiler can see stops the build. None did in the measurement |
| Something else behaves differently on 11 and no build shows it, as the console encoding did | Each repository's tests, and its app published and run, before its release; what one session finds is sent here and on to the rest |
| One app that cannot move holds back every library it uses | ClaudeForge, the one that could hold back the most, already builds on 11. Otherwise decision 4 keeps the library on `net10.0`, which costs the rest of the family nothing: they use it from 11 as it is, and the NOTE keeps the wait visible |
| A library moves while something still uses it on .NET 10 | Steps 5 and 6 read the users' project files on the day. If one is missed, its restore fails with the new version and the version it had still works |
