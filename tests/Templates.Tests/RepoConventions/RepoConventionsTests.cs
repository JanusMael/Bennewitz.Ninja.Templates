using System.Text.Json.Nodes;

namespace Templates.Tests.RepoConventions;

/// <summary>
/// <c>scripts/repo-conventions.cs</c>, run with the arguments CI passes, over a repository built in a
/// temp directory and GitHub's answers read from fixture files.
/// </summary>
/// <remarks>
/// <para>
/// ⭐ <b>One conforming repository, broken one way per test.</b> <see cref="Conforming"/> passes at
/// admin depth; every other test changes exactly one thing and asserts the finding it causes, so a
/// check that stops firing fails its own test rather than hiding behind another's.
/// </para>
/// <para>
/// ⚠ <b>The ruleset fixtures are written as GitHub returns them</b>, with the fields a response
/// carries and a create request does not (<c>id</c>, <c>source</c>, <c>current_user_can_bypass</c>),
/// and NOT generated from the script's own baseline. Generated, they would agree with the script
/// by construction and could never catch it building the wrong ruleset.
/// </para>
/// <para>
/// ⓘ The script is built once and launched as a program (<see cref="ConventionsScript"/>), so this
/// class runs in parallel with the other conventions classes. One test still runs it exactly as a
/// person does.
/// </para>
/// </remarks>
public sealed class RepoConventionsTests
{
    /// <remarks>
    /// ⛔ The one launch through <c>dotnet run --file</c>, so the script as a person runs it, compiled
    /// by the SDK from the file, is still proven to start. Every other test runs the built copy.
    /// </remarks>
    [Fact]
    public void The_script_runs_as_a_person_runs_it()
    {
        (int exit, string output) = ConventionsScript.Execute("dotnet", RepoRoot(),
            "run", "--file", Path.Combine("scripts", "repo-conventions.cs"), "--", "check", "--offline", "--repo", "o/r");

        Assert.Equal(2, exit);
        Assert.Contains("--offline checks a checkout", output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_conforming_repository_passes_at_admin_depth()
    {
        Result result = Conforming().Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.Contains("conforms (check, admin depth)", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Token_depth_notes_what_it_cannot_read_and_still_passes()
    {
        Result result = WithoutAdminFields().Run("check");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.Contains("NOTE settings:", result.Output, StringComparison.Ordinal);
        Assert.Contains("NOTE rulesets: Ruleset \"main\": who may bypass it needs admin rights", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Token_depth_checks_the_feature_toggles_a_workflow_token_can_read()
    {
        Fixture fixture = WithoutAdminFields();
        fixture.Api["repo"]!["has_wiki"] = true;

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL settings: \"has_wiki\" is true; the family baseline is false.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Admin_depth_fails_on_anything_it_could_not_read()
    {
        Result result = WithoutAdminFields().Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("UNVERIFIED settings: \"allow_merge_commit\" was not returned", result.Output, StringComparison.Ordinal);
        Assert.Contains("UNVERIFIED security: Dependabot security updates were not returned", result.Output, StringComparison.Ordinal);
        Assert.Contains("UNVERIFIED rulesets: Ruleset \"release-tags\": who may bypass it could not be read", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void An_empty_description_fails_even_at_release_depth()
    {
        Fixture fixture = Conforming();
        fixture.Api["repo"]!["description"] = "";

        Result result = fixture.Run("check", "--release");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL description: The GitHub description is empty.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Release_depth_does_not_stop_a_publish_for_drifted_settings_or_topics()
    {
        Fixture fixture = Conforming();
        fixture.Api["repo"]!["topics"] = new JsonArray("csharp");
        fixture.Api["repo"]!["allow_merge_commit"] = true;
        fixture.Api.Remove("rulesets");

        Result result = fixture.Run("check", "--release");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    [Fact]
    public void Release_depth_still_stops_a_publish_for_a_missing_document()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove("PROGRESS.md");

        Result result = fixture.Run("check", "--release");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL docs: PROGRESS.md is missing", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Every_top_level_directory_needs_its_documents_including_one_added_later()
    {
        Fixture fixture = Conforming();
        fixture.Files["trimcheck/Program.cs"] = "// a directory nobody listed anywhere";

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL docs: trimcheck/AGENTS.md is missing", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL docs: trimcheck/CLAUDE.md is missing", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void An_exemption_with_a_reason_excuses_its_directory()
    {
        Fixture fixture = Conforming();
        fixture.Files["publish/app.txt"] = "build output";
        fixture.Config["undocumented"] = new JsonObject { ["publish"] = "Build output the release attaches; nothing is written by hand." };

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    [Fact]
    public void An_exemption_without_a_reason_fails()
    {
        Fixture fixture = Conforming();
        fixture.Files["publish/app.txt"] = "build output";
        fixture.Config["undocumented"] = new JsonObject { ["publish"] = " " };

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("\"undocumented\" exempts \"publish\" without a reason", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_template_marker_fails_with_its_line_but_not_under_shipped_content()
    {
        Fixture fixture = Conforming();
        fixture.Files["src/AGENTS.md"] = "# src\n\n<!-- bbpkg: describe what src/ holds -->\n";

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL docs: src/AGENTS.md:3 still carries a template marker", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("templates/bbpkg/AGENTS.md", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Prose_that_mentions_the_marker_syntax_is_not_a_marker()
    {
        Fixture fixture = Conforming();
        fixture.Files["src/AGENTS.md"] = "# src\n\nReplace every `<!-- bbpkg: … -->` marker before the first release.\n";

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    [Fact]
    public void A_pointer_file_that_says_anything_else_fails()
    {
        Fixture fixture = Conforming();
        fixture.Files["src/CLAUDE.md"] = "@AGENTS.md\n\nAlso: prefer records.\n";

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL docs: src/CLAUDE.md must be exactly `@AGENTS.md`", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// What a session loads, from the root when it starts and from a folder once it opens a file there, is
    /// held to 40 KB of 1,000 bytes (plans/00017 decision 11), and the last byte passes: in the root, in a
    /// folder, in a nested one without a <c>CLAUDE.md</c>, and in a checkout with CRLF line endings, which
    /// measures what every other checkout does.
    /// </summary>
    [Fact]
    public void Instructions_of_40_KB_pass()
    {
        Fixture fixture = Conforming();
        fixture.Files["AGENTS.md"] = OfSize(40_000 - "@AGENTS.md\n".Length);
        fixture.Files["src/AGENTS.md"] = OfSize(40_000 - "@AGENTS.md\n".Length);
        fixture.Files["src/Core/AGENTS.md"] = OfSize(40_000);
        fixture.Files["src/CrLf/AGENTS.md"] = string.Concat(Enumerable.Repeat("rule\r\n", 8_000));

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    /// <remarks>Each file opens with a three-byte ⛔, so a check that counted characters would pass them.</remarks>
    [Fact]
    public void Instructions_one_byte_past_40_KB_fail()
    {
        Fixture fixture = Conforming();
        fixture.Files["AGENTS.md"] = OfSize(40_001 - "@AGENTS.md\n".Length);
        fixture.Files["src/AGENTS.md"] = OfSize(40_001 - "@AGENTS.md\n".Length);
        fixture.Files["src/Core/AGENTS.md"] = OfSize(40_001);

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Collection(Failures(result),
            root => Assert.StartsWith("FAIL instructions: The root CLAUDE.md and what it imports are 40,001 bytes, 1 past the 40 KB limit. Every session carries them", root, StringComparison.Ordinal),
            folder => Assert.StartsWith("FAIL instructions: src/CLAUDE.md and what it imports are 40,001 bytes, 1 past the 40 KB limit. A session carries them from the first file it opens there.", folder, StringComparison.Ordinal),
            nested => Assert.StartsWith("FAIL instructions: src/Core/AGENTS.md and what it imports are 40,001 bytes, 1 past the 40 KB limit.", nested, StringComparison.Ordinal));
        Assert.All(Failures(result), failure => Assert.EndsWith(
            "The change that brings this check to a repository records the sizes it finds; after that, only the maintainer records one.", failure, StringComparison.Ordinal));
    }

    /// <summary>Everything imported counts with the file that imports it, once each, and a cycle ends.</summary>
    [Fact]
    public void What_the_instructions_import_counts_with_them_once()
    {
        Fixture fixture = Conforming();
        fixture.Files["AGENTS.md"] = "# Fixture\n\n@src/rules.md\n@src/more.md\n" + OfSize(20_000);
        fixture.Files["src/rules.md"] = "@more.md and @../AGENTS.md\n" + OfSize(15_000);
        fixture.Files["src/more.md"] = "@rules.md\n" + OfSize(10_000);
        int bytes = new[] { "CLAUDE.md", "AGENTS.md", "src/rules.md", "src/more.md" }.Sum(f => System.Text.Encoding.UTF8.GetByteCount(fixture.Files[f]));

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.StartsWith(
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"FAIL instructions: The root CLAUDE.md and what it imports are {bytes:N0} bytes, {bytes - 40_000:N0} past the 40 KB limit."),
            Assert.Single(Failures(result)), StringComparison.Ordinal);
    }

    /// <summary>
    /// What Claude Code imports, up to four files deep and into every folder that names it, and what only
    /// looks like an import: linked, shown in code, written another way, or naming no file of this repository.
    /// </summary>
    /// <remarks>Each case is a folder of its own beside a 40 KB file, so its line loads that file exactly when the folder fails.</remarks>
    [Fact]
    public void Only_what_Claude_Code_imports_is_loaded()
    {
        (string Folder, string Text, bool Loaded)[] cases =
        [
            ("Alone", @"@the\ rules.md", true),
            ("InAList", @"- First @./the\ rules.md and then the rest.", true),
            ("RoundAbout", @"@../RoundAbout/the\ rules.md", true),
            ("AfterAFence", "```\nshown\n```\n@the\\ rules.md", true),
            ("AfterABashFence", "```bash\nshown\n```\n@the\\ rules.md", true),
            ("SharedByOne", "@../shared.md", true),
            ("SharedByTwo", "@../shared.md", true),
            ("FourDeep", "@1.md", true),
            ("FiveDeep", "@1.md", false),
            ("FiveDeepAndTwo", "@1.md and @4.md", true),
            ("Linked", "See [the rules](the%20rules.md).", false),
            ("InACodeSpan", @"Write `See @the\ rules.md for the rest.` to import it.", false),
            ("InAFence", "```\n@the\\ rules.md\n```", false),
            ("InABashFence", "```bash\n@the\\ rules.md\n```", false),
            ("InAListsFence", "1. Run:\n\n     ```bash\n     @the\\ rules.md\n     ```", false),
            ("InALongerFence", "~~~~\n~~~\n@the\\ rules.md\n~~~~", false),
            ("WithAComma", @"First @the\ rules.md, then the rest.", false),
            ("AfterAWord", @"someone@the\ rules.md", false),
            ("WithABackslash", @"@..\WithABackslash\the\ rules.md", false),
            ("FromTheDiskRoot", @"@/the\ rules.md", false),
            ("FromHome", @"@~/the\ rules.md", false),
            ("FromOutside", @"@../../../src/FromOutside/the\ rules.md", false),
        ];
        Fixture fixture = Conforming();
        fixture.Files["src/shared.md"] = OfSize(40_000);
        foreach ((string folder, string text, _) in cases)
        {
            fixture.Files[$"src/{folder}/AGENTS.md"] = $"# {folder}\n\n{text}\n";
            fixture.Files[$"src/{folder}/the rules.md"] = OfSize(40_000);
        }
        // A home of its own, so that a check that dropped the ~ would find the file.
        fixture.Files["src/FromHome/~/the rules.md"] = OfSize(40_000);
        foreach ((string folder, int depth) in ((string, int)[])[("FourDeep", 4), ("FiveDeep", 5), ("FiveDeepAndTwo", 5)])
        {
            for (int hop = 1; hop < depth; hop++)
            {
                fixture.Files[$"src/{folder}/{hop}.md"] = hop == depth - 1 ? "@the\\ rules.md\n" : $"@{hop + 1}.md\n";
            }
        }

        Result result = fixture.Run("check", "--admin");

        string[] failures = Failures(result);
        Assert.All(failures, failure => Assert.StartsWith("FAIL instructions: src/", failure, StringComparison.Ordinal));
        Assert.Equal(
            cases.Where(c => c.Loaded).Select(c => c.Folder).Order(StringComparer.Ordinal),
            failures.Select(failure => failure.Split('/')[1]));
    }

    /// <summary>
    /// Below a root <c>CLAUDE.md</c>, Claude Code reads no <c>AGENTS.md</c> by name, so rules moved into a nested
    /// one that no <c>CLAUDE.md</c> imports would reach no session. That is a note, and a large one that is only
    /// linked fails nothing.
    /// </summary>
    [Fact]
    public void A_nested_AGENTS_md_that_nothing_imports_is_a_note()
    {
        Fixture fixture = Conforming();
        fixture.Files["src/Alone/AGENTS.md"] = "# Alone\n";
        fixture.Files["src/Linked/CLAUDE.md"] = "See [the rules](AGENTS.md).\n";
        fixture.Files["src/Linked/AGENTS.md"] = OfSize(50_000);
        fixture.Files["src/Imported/CLAUDE.md"] = "@AGENTS.md\n";
        fixture.Files["src/Imported/AGENTS.md"] = "# Imported\n";

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.Collection(ConventionsScript.Lines(result.Output).Where(l => l.StartsWith("NOTE instructions: Claude Code does not load", StringComparison.Ordinal)),
            alone => Assert.StartsWith("NOTE instructions: Claude Code does not load src/Alone/AGENTS.md: no CLAUDE.md beside it imports it", alone, StringComparison.Ordinal),
            linked => Assert.EndsWith("Make src/Linked/CLAUDE.md the single line `@AGENTS.md`.", linked, StringComparison.Ordinal));
    }

    /// <summary>
    /// A file that could not be read is not one of 0 bytes. What its folder loads is not known, which
    /// <c>--admin</c> fails, and nothing says that the folder's record is too high.
    /// </summary>
    [Fact]
    public void Instructions_that_cannot_be_read_do_not_count_as_empty()
    {
        Fixture fixture = Conforming();
        fixture.Files["src/Core/CLAUDE.md"] = "@AGENTS.md\n";
        fixture.Files["src/Core/AGENTS.md"] = OfSize(81_000);
        fixture.Config["instructions"] = new JsonObject { ["src/Core"] = Recorded(82) };
        fixture.Unreadable.Add("src/Core/AGENTS.md");

        Result result = fixture.RunRemote("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(
            ["UNVERIFIED instructions: src/Core/AGENTS.md could not be read, so what a session loads from src/Core is not known."],
            ConventionsScript.Lines(result.Output).Where(l => l.Contains("src/Core", StringComparison.Ordinal)));
    }

    /// <summary>
    /// A size repository.json records, with its reason, is the limit for its own folder and no other, the root
    /// recorded as <c>"."</c>. One that has become more than a tenth too high is a note to lower it, one the
    /// family's limit covers a note to remove it, and so is one for a folder without instructions.
    /// </summary>
    [Fact]
    public void A_recorded_size_is_the_limit_for_its_folder()
    {
        Fixture fixture = Conforming();
        (string Folder, int Bytes, int? Recorded)[] folders =
        [
            ("src/AtIt", 45_000, 45),
            ("src/PastIt", 45_001, 45),
            ("src/WithoutOne", 45_000, null),
            ("src/ATenthBelow", 44_000, 48),
            ("src/MoreThanATenthBelow", 44_000, 49),
            ("src/WithinTheLimit", 40_000, 41),
        ];
        JsonObject records = new() { ["."] = Recorded(188), ["src/Gone"] = Recorded(45) };
        fixture.Files["AGENTS.md"] = OfSize(188_000);
        foreach ((string folder, int bytes, int? recorded) in folders)
        {
            fixture.Files[folder + "/AGENTS.md"] = OfSize(bytes);
            if (recorded is { } kilobytes)
            {
                records[folder] = Recorded(kilobytes);
            }
        }
        fixture.Config["instructions"] = records;

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Collection(Failures(result),
            root => Assert.StartsWith("FAIL instructions: The root CLAUDE.md and what it imports are 188,011 bytes, 11 past the 188 KB that repository.json records.", root, StringComparison.Ordinal),
            past => Assert.StartsWith("FAIL instructions: src/PastIt/AGENTS.md and what it imports are 45,001 bytes, 1 past the 45 KB that repository.json records.", past, StringComparison.Ordinal),
            without => Assert.StartsWith("FAIL instructions: src/WithoutOne/AGENTS.md and what it imports are 45,000 bytes, 5,000 past the 40 KB limit.", without, StringComparison.Ordinal));
        Assert.EndsWith("Only the maintainer raises a recorded size.", Failures(result)[0], StringComparison.Ordinal);
        Assert.Equal(
            [
                "NOTE repository.json: \"instructions\" records 49 KB for src/MoreThanATenthBelow, which is down to 44. Lower the record to 44.",
                "NOTE repository.json: \"instructions\" records 41 KB for src/WithinTheLimit, which is down to 40, within the family's 40. Remove the record.",
                "NOTE repository.json: \"instructions\" records a size for \"src/Gone\", which has no CLAUDE.md or AGENTS.md here. Remove the record.",
            ],
            ConventionsScript.Lines(result.Output).Where(l => l.StartsWith("NOTE repository.json:", StringComparison.Ordinal)));
    }

    /// <summary>
    /// A record without a reason fails, one that is no whole number of KB above the family's limit, and
    /// records that are not kept by folder.
    /// </summary>
    [Fact]
    public void A_malformed_record_fails()
    {
        Fixture fixture = Conforming();
        fixture.Config["instructions"] = new JsonObject
        {
            ["NoReason"] = new JsonObject { ["kb"] = 45, ["reason"] = " " },
            ["NotAbove"] = new JsonObject { ["kb"] = 40, ["reason"] = "Within the limit already." },
            ["NotWhole"] = new JsonObject { ["kb"] = 44.5, ["reason"] = "Not a whole number." },
            ["NotANumber"] = new JsonObject { ["kb"] = "45", ["reason"] = "Not a number." },
            ["NoSize"] = new JsonObject { ["reason"] = "No size." },
            ["NotARecord"] = 45,
        };

        Result result = fixture.Run("check", "--admin");
        fixture.Config["instructions"] = new JsonArray { Recorded(45) };
        Result list = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Collection(Failures(result),
            failure => Assert.Equal("FAIL repository.json: \"instructions\" records 45 KB for \"NoReason\" without a reason.", failure),
            failure => Assert.StartsWith("FAIL repository.json: \"instructions\" needs a size above 40 for \"NotAbove\", in whole KB", failure, StringComparison.Ordinal),
            failure => Assert.StartsWith("FAIL repository.json: \"instructions\" needs a size above 40 for \"NotWhole\", in whole KB", failure, StringComparison.Ordinal),
            failure => Assert.StartsWith("FAIL repository.json: \"instructions\" needs a size above 40 for \"NotANumber\", in whole KB", failure, StringComparison.Ordinal),
            failure => Assert.StartsWith("FAIL repository.json: \"instructions\" needs a size above 40 for \"NoSize\", in whole KB", failure, StringComparison.Ordinal),
            failure => Assert.StartsWith("FAIL repository.json: \"instructions\" needs a size above 40 for \"NotARecord\", in whole KB", failure, StringComparison.Ordinal));
        Assert.Equal(1, list.ExitCode);
        Assert.StartsWith("FAIL repository.json: \"instructions\" must name each folder with its record", Assert.Single(Failures(list)), StringComparison.Ordinal);
    }

    /// <summary>
    /// Every check but a release's lists what each folder loads, CI's plain one among them, so
    /// <c>check --repo</c> shows a family repository's sizes and records from here. Shipped content is
    /// neither listed nor held.
    /// </summary>
    [Theory]
    [InlineData("", false)]
    [InlineData("--offline", false)]
    [InlineData("--admin", false)]
    [InlineData("--admin", true)]
    public void Check_lists_what_each_folder_loads(string depth, bool remote)
    {
        Fixture fixture = Conforming();
        fixture.Files["src/AGENTS.md"] = OfSize(44_100);
        fixture.Files["templates/bbpkg/AGENTS.md"] += OfSize(50_000);
        fixture.Config["instructions"] = new JsonObject { ["src"] = Recorded(46) };
        string[] arguments = depth.Length == 0 ? ["check"] : ["check", depth];

        Result result = remote ? fixture.RunRemote(arguments) : fixture.Run(arguments);

        Assert.True(result.ExitCode == 0, result.Output);
        string line = Assert.Single(ConventionsScript.Lines(result.Output), l => l.StartsWith("NOTE instructions:", StringComparison.Ordinal));
        Assert.EndsWith("each held to 40: the root 1, .github 1, scripts 1, src 45 (recorded: 46), templates 1.", line, StringComparison.Ordinal);
    }

    /// <summary>A publish is not stopped for what a session loads, as it is not for any other drift.</summary>
    [Fact]
    public void Release_depth_does_not_stop_a_publish_for_long_instructions()
    {
        Fixture fixture = Conforming();
        fixture.Files["AGENTS.md"] = OfSize(50_000);

        Result result = fixture.Run("check", "--release");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    [Fact]
    public void A_required_check_that_no_job_reports_fails()
    {
        Fixture fixture = Conforming();
        fixture.Config["requiredChecks"]!.AsArray().Add("lint");

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL required checks: \"lint\" is required but no job reports it.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_ruleset_loosened_on_github_fails()
    {
        Fixture fixture = Conforming();
        Rule(fixture.Api["rulesets-1"]!, "pull_request")["parameters"]!["required_review_thread_resolution"] = false;

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Ruleset \"main\" conversation resolution: wanted [true], GitHub has [false]", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_bypass_only_inside_pull_requests_fails_because_it_blocks_direct_pushes()
    {
        Fixture fixture = Conforming();
        fixture.Api["rulesets-1"]!["bypass_actors"]![0]!["bypass_mode"] = "pull_request";

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Ruleset \"main\" bypass: wanted [RepositoryRole:5:always], GitHub has [RepositoryRole:5:pull_request]", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_missing_ruleset_fails()
    {
        Fixture fixture = Conforming();
        fixture.Api["rulesets"] = new JsonArray(new JsonObject { ["id"] = 1, ["name"] = "main" });

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL rulesets: Ruleset \"release-tags\" does not exist.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_setting_off_the_family_baseline_fails_at_admin_depth()
    {
        Fixture fixture = Conforming();
        fixture.Api["repo"]!["allow_merge_commit"] = true;

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL settings: \"allow_merge_commit\" is true; the family baseline is false.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Classic_branch_protection_beside_the_ruleset_fails_at_admin_depth()
    {
        Fixture fixture = Conforming();
        fixture.Api["branches-main-protection"] = new JsonObject { ["url"] = "https://api.github.com/repos/o/r/branches/main/protection" };

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("main still has classic branch protection", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Topics_missing_a_family_topic_fail_even_without_repository_json()
    {
        Fixture fixture = Conforming();
        fixture.WriteConfig = false;
        fixture.Api["repo"]!["topics"] = new JsonArray("csharp", "dotnet");

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL repository.json: .github/repository.json is missing.", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL topics: GitHub's topics lack \"nuget\"", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_repository_that_publishes_needs_the_nuget_topic_in_repository_json()
    {
        Fixture fixture = Conforming();
        fixture.Config["topics"] = new JsonArray("csharp", "dotnet", "fixture");

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains(
            "FAIL repository.json: \"topics\" lacks \"nuget\", which every repository that publishes to nuget.org carries",
            result.Output,
            StringComparison.Ordinal);
    }

    /// <summary>
    /// An app, site or API packs nothing, so it is not a NuGet package and the topic would mislead.
    /// A <c>packages.push</c> of comments alone, as the app templates ship it, publishes nothing.
    /// </summary>
    [Fact]
    public void A_repository_that_publishes_nothing_needs_no_nuget_topic()
    {
        Fixture fixture = Conforming();
        fixture.Files["packages.push"] = "# Empty: an app is run, not referenced.\n\n";
        fixture.Config["topics"] = new JsonArray("csharp", "dotnet", "fixture");
        fixture.Api["repo"]!["topics"] = new JsonArray("csharp", "dotnet", "fixture");

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.DoesNotContain("\"nuget\"", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_repository_that_publishes_nothing_still_needs_the_other_family_topics()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove("packages.push");
        fixture.Config["topics"] = new JsonArray("dotnet", "fixture");

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL repository.json: \"topics\" lacks \"csharp\", which every family repository carries.", result.Output, StringComparison.Ordinal);
    }

    /// <remarks>
    /// AutoVersioning's release as it stood on 2026-10-22: the push and the GitHub release both glob.
    /// ⛔ At release depth, so the preflight stops the publish rather than CI merely reporting it.
    /// </remarks>
    [Fact]
    public void A_release_that_pushes_a_package_glob_fails_at_release_depth()
    {
        Fixture fixture = Conforming();
        fixture.Files[".github/workflows/release.yml"] =
            """
            name: Release
            on:
              push:
                tags: ['v*']
            jobs:
              release:
                runs-on: ubuntu-latest
                steps:
                  - name: Push to NuGet.org
                    run: dotnet nuget push ./packages/Release/*.nupkg --api-key ${{ steps.nuget-login.outputs.NUGET_API_KEY }} --source https://api.nuget.org/v3/index.json --skip-duplicate
                  - name: Create GitHub Release
                    run: |
                      gh release create "${{ env.TAG }}" \
                        --generate-notes \
                        ./packages/Release/*.nupkg
            """;

        Result result = fixture.Run("check", "--release");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL release: .github/workflows/release.yml:10 publishes a package glob, `./packages/Release/*.nupkg`", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL release: .github/workflows/release.yml:15 publishes a package glob, `./packages/Release/*.nupkg`", result.Output, StringComparison.Ordinal);
    }

    /// <remarks>
    /// Geo.Core's shape: the glob sits on a line of its own inside a folded <c>run: &gt;</c>, apart from
    /// the <c>nuget push</c> it belongs to, so a check of the command's own line would miss it.
    /// </remarks>
    [Fact]
    public void A_glob_on_a_folded_line_of_a_publishing_workflow_fails()
    {
        Fixture fixture = Conforming();
        fixture.Files[".github/workflows/release.yml"] =
            """
            name: Release
            on: workflow_dispatch
            jobs:
              publish:
                runs-on: ubuntu-latest
                steps:
                  - name: Push to NuGet.org
                    run: >
                      dotnet nuget push
                      "artifacts/Fixture.*.snupkg"
                      --source https://api.nuget.org/v3/index.json
            """;

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL release: .github/workflows/release.yml:10 publishes a package glob, `artifacts/Fixture.*.snupkg`", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// The template's release, by exact file per id, passes; so does a glob in a workflow that
    /// publishes nothing, and one in a comment.
    /// </summary>
    [Fact]
    public void Exact_files_and_a_glob_that_publishes_nothing_pass()
    {
        Fixture fixture = Conforming();
        fixture.Files[".github/workflows/release.yml"] =
            """
            name: Release
            on: workflow_dispatch
            jobs:
              publish:
                runs-on: ubuntu-latest
                steps:
                  - run: dotnet run scripts/release-target.cs -- resolve
                  # Never ./packages/Release/*.nupkg: a glob publishes whatever the build produced.
                  - run: |
                      targets=()
                      while IFS= read -r id; do
                        targets+=("./packages/Release/${id}.${VERSION}.nupkg")
                      done < packages.push
                      dotnet nuget push "${targets[@]}" --source https://api.nuget.org/v3/index.json
            """;
        fixture.Files[".github/workflows/packages.yml"] =
            """
            name: Packages
            on: [push]
            jobs:
              list:
                runs-on: ubuntu-latest
                steps:
                  - run: ls -l ./artifacts/*.nupkg
            """;

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.DoesNotContain("FAIL release", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// A repository without families keeps the one tag pattern it always had (plans/00009 decision 12):
    /// the include list is compared exactly, so a second pattern for everyone would fail every
    /// single-family repository on its next sync.
    /// </summary>
    [Fact]
    public void A_single_family_repository_s_tag_ruleset_is_unchanged()
    {
        Result result = Conforming().Run("apply", "--dry-run");

        Assert.True(result.ExitCode == 0, result.Output);
        string tags = Assert.Single(Lines(result.Output), l => l.StartsWith("PUT repos/o/r/rulesets/2 ", StringComparison.Ordinal));
        Assert.Contains("\"include\":[\"refs/tags/v*\"]", tags, StringComparison.Ordinal);
    }

    /// <summary>A ruleset's <c>*</c> stops at a slash, so <c>refs/tags/v*</c> leaves a family's tags unprotected.</summary>
    [Fact]
    public void A_repository_with_families_protects_their_tags_too()
    {
        Fixture fixture = Conforming();
        fixture.Config["families"] = new JsonObject { ["widgets"] = new JsonArray("Fixture.Widget") };
        // The family's README (plans/00011), and the documents its directory needs.
        fixture.Files["docs/widgets.md"] = "# Widgets\n\nWhat a widget is.\n";
        fixture.Files["docs/AGENTS.md"] = "# docs\n\nEach family's README.\n";
        fixture.Files["docs/CLAUDE.md"] = "@AGENTS.md\n";

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL rulesets: Ruleset \"release-tags\" branches or tags: wanted [refs/tags/*/v*, refs/tags/v*], GitHub has [refs/tags/v*]. Run `apply`.", result.Output, StringComparison.Ordinal);

        fixture.Api["rulesets-2"]!["conditions"]!["ref_name"]!["include"] = new JsonArray("refs/tags/v*", "refs/tags/*/v*");
        Result applied = fixture.Run("check", "--admin");

        Assert.True(applied.ExitCode == 0, applied.Output);
    }

    /// <summary>
    /// <c>packages.push</c> says what publishes and <c>families</c> what releases together, so their ids
    /// are the same set. At release depth, so the preflight stops a publish.
    /// </summary>
    [Fact]
    public void Families_must_name_exactly_the_ids_packages_push_names()
    {
        Fixture fixture = Conforming();
        fixture.Files["packages.push"] = "Fixture.Widget\nFixture.Gadget\n";
        fixture.Config["families"] = new JsonObject { ["widgets"] = new JsonArray("Fixture.Widget", "Fixture.Unlisted") };

        Result result = fixture.Run("check", "--release");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL families: packages.push names Fixture.Gadget, which no family does, so no release would publish it.", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL families: The families name Fixture.Unlisted, which packages.push does not.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_family_declared_twice_or_unfit_for_a_tag_fails()
    {
        Fixture fixture = Conforming();
        fixture.Config["families"] = JsonNode.Parse("""{ "Widgets": ["Fixture.Widget"], "widgets": ["Fixture.Widget"], "wid gets": ["Fixture.Widget"] }""");

        Result result = fixture.Run("check", "--offline");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL families: The family \"widgets\" is declared twice; its tags are lower-case", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL families: The family \"wid gets\" cannot be part of a tag", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// <c>bareTags</c> names the family whose releases a grown repository's bare tags were (plans/00011
    /// decision 7), so it must be one of the families, and there must be families at all.
    /// </summary>
    [Fact]
    public void Bare_tags_must_name_a_declared_family()
    {
        Fixture fixture = Conforming();
        fixture.Config["families"] = new JsonObject { ["widgets"] = new JsonArray("Fixture.Widget") };
        fixture.Config["bareTags"] = "gadgets";

        Result result = fixture.Run("check", "--offline");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL families: \"bareTags\" is \"gadgets\", which is not a declared family; the families are widgets.", result.Output, StringComparison.Ordinal);

        fixture.Config["bareTags"] = "widgets";
        Result named = fixture.Run("check", "--offline");

        Assert.DoesNotContain("bareTags", named.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Bare_tags_without_families_fail()
    {
        Fixture fixture = Conforming();
        fixture.Config["bareTags"] = "widgets";

        Result result = fixture.Run("check", "--offline");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL families: \"bareTags\" names the family whose releases the bare v… tags were, but there are no families", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_copy_of_the_script_that_differs_from_the_template_fails()
    {
        Fixture fixture = Conforming();
        fixture.Files["scripts/repo-conventions.cs"] = "// an older copy";

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL drift: scripts/repo-conventions.cs differs from the template's", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// Markdown is checked out as LF, read from the root .gitattributes as git reads it, for a markdown
    /// file at the root and one in a directory. Each verdict is git's own, from <c>git check-attr</c>
    /// on the same text, measured 2026-11-03.
    /// </summary>
    [Theory]
    [InlineData("* text=auto eol=lf\n", true)]
    [InlineData("*.md text eol=lf\n", true)]
    [InlineData("**/*.md text eol=lf\n", true)]
    [InlineData("* text=auto\n", false)]
    [InlineData("* text=auto eol=lf\n*.md -text\n", false)]
    [InlineData("* text=auto eol=lf\n*.md eol=crlf\n", false)]
    [InlineData("/*.md text eol=lf\n", false)]
    public void Markdown_is_checked_out_as_LF_or_the_check_fails(string gitattributes, bool passes)
    {
        Fixture fixture = Conforming();
        fixture.Files[".gitattributes"] = gitattributes;

        Result result = fixture.Run("check", "--admin");

        if (passes)
        {
            Assert.True(result.ExitCode == 0, result.Output);
        }
        else
        {
            Assert.Equal(1, result.ExitCode);
            Assert.Contains("FAIL line-endings: .gitattributes gives ", result.Output, StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// sh cannot run a script with CRLF, so each tracked one is pinned to LF, by any line that reaches it. One that
    /// is <c>-text</c> is checked out as it was committed.
    /// </summary>
    [Theory]
    [InlineData("*.md text eol=lf\n", "a.sh, tools/b.sh, tools/c.sh and 1 more")]
    [InlineData("*.md text eol=lf\n/*.sh text eol=lf\n", "tools/b.sh, tools/c.sh, tools/d.sh")]
    [InlineData("* text=auto eol=lf\ntools/c.sh eol=crlf\n", "tools/c.sh")]
    [InlineData("* text=auto eol=lf\ntools/c.sh -text\n", null)]
    [InlineData("*.md text eol=lf\n*.sh text eol=lf\n", null)]
    public void Every_shell_script_is_checked_out_as_LF_or_the_check_fails(string gitattributes, string? named)
    {
        Fixture fixture = Conforming();
        fixture.Files[".gitattributes"] = gitattributes;
        foreach (string script in (string[])["a.sh", "tools/b.sh", "tools/c.sh", "tools/d.sh"])
        {
            fixture.Files[script] = "#!/usr/bin/env sh\n";
        }
        fixture.Files["tools/AGENTS.md"] = "# tools\n";
        fixture.Files["tools/CLAUDE.md"] = "@AGENTS.md\n";

        Result result = fixture.Run("check", "--admin");

        if (named is null)
        {
            Assert.True(result.ExitCode == 0, result.Output);
        }
        else
        {
            Assert.Equal(1, result.ExitCode);
            Assert.Contains($"FAIL line-endings: .gitattributes does not give {named} eol=lf, ", result.Output, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void A_missing_gitattributes_fails_offline_too()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove(".gitattributes");

        Result result = fixture.Run("check", "--offline");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL line-endings: .gitattributes is missing", result.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("bin/\nobj/\n/reference/src\n")]
    [InlineData("reference/src\n")]
    // DiffView's form before 2026-11-17: everything in reference/ but the kit's files. Git ignores
    // reference/src by it, and in a checkout git is what is asked.
    [InlineData("reference/*\n!reference/fetch-reference.cs\n!reference/AGENTS.md\n!reference/CLAUDE.md\n")]
    public void A_repository_with_the_reference_kit_passes_when_git_ignores_reference_src(string gitignore)
    {
        Result result = WithReferenceKit(gitignore).Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("bin/\nobj/\n")]
    // A folder pattern: before reference/src exists git cannot tell it is a folder, and a symlink never is one.
    [InlineData("/reference/src/\n")]
    // The form AppKit and this repository had before 2026-11-17.
    [InlineData("/reference/*/\n")]
    public void A_repository_with_the_reference_kit_fails_when_git_does_not_ignore_reference_src(string? gitignore)
    {
        Result result = WithReferenceKit(gitignore).Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL reference: reference/fetch-reference.cs is tracked, and git does not ignore reference/src", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_repository_without_the_reference_kit_is_asked_nothing_about_reference_src()
    {
        Fixture fixture = Conforming();
        fixture.Files["reference/AGENTS.md"] = "# reference\n";
        fixture.Files["reference/CLAUDE.md"] = "@AGENTS.md\n";
        fixture.Files["reference/src/Upstream/Widget.cs"] = "// Not the kit's: no fetch-reference.cs beside it.\n";

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.DoesNotContain("reference:", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_checkout_git_sees_under_reference_src_fails()
    {
        Fixture fixture = WithReferenceKit("bin/\nobj/\n");
        fixture.Files["reference/src/Upstream/Widget.cs"] = "// An upstream file nobody ignored.\n";

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL reference: git sees reference/src/Upstream/Widget.cs:", result.Output, StringComparison.Ordinal);
    }

    /// <summary>A publish is not stopped for the reference/ ignore, as it is not for any other drift.</summary>
    [Fact]
    public void Release_depth_does_not_stop_a_publish_for_the_reference_ignore()
    {
        Result result = WithReferenceKit(null).Run("check", "--release");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    /// <remarks>
    /// Through the API git cannot be asked, so only the line itself passes: DiffView's earlier form,
    /// which git honours, fails here and says why.
    /// </remarks>
    [Theory]
    [InlineData("/reference/src\n", true)]
    [InlineData("bin/\r\nreference/src\r\n", true)]
    [InlineData("reference/*\n!reference/fetch-reference.cs\n!reference/AGENTS.md\n!reference/CLAUDE.md\n", false)]
    [InlineData(null, false)]
    public void Check_repo_reads_the_reference_ignore_line_through_the_api(string? gitignore, bool passes)
    {
        Result result = WithReferenceKit(gitignore).RunRemote("check", "--admin");

        Assert.Contains("NOTE props: Build properties are evaluated from a checkout", result.Output, StringComparison.Ordinal);
        // ConventionsScript.Lines strips the ::error:: GitHub Actions puts before a FAIL; split here,
        // a StartsWith("FAIL") would match nothing in CI.
        string[] failures = [.. ConventionsScript.Lines(result.Output).Where(l => l.StartsWith("FAIL reference:", StringComparison.Ordinal))];
        if (passes)
        {
            Assert.True(result.ExitCode == 0, result.Output);
            Assert.Empty(failures);
        }
        else
        {
            Assert.Equal(1, result.ExitCode);
            Assert.Contains("git was not asked", Assert.Single(failures), StringComparison.Ordinal);
        }
    }

    /// <remarks>plans/00013 decision 4: one byte changed in a copy of the kit's script is drift.</remarks>
    [Fact]
    public void Check_repo_from_this_repository_fails_a_reference_script_that_differs()
    {
        Fixture fixture = WithReferenceKit("/reference/src\n");
        string script = fixture.Files["reference/fetch-reference.cs"];
        int at = script.IndexOf("fetches", StringComparison.Ordinal);
        fixture.Files["reference/fetch-reference.cs"] = script[..at] + "fetchez" + script[(at + "fetches".Length)..];

        Result result = fixture.RunRemote("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL drift: reference/fetch-reference.cs differs from Bennewitz.Ninja.Templates' reference/fetch-reference.cs.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Check_repo_takes_a_reference_script_that_differs_only_in_line_endings()
    {
        Fixture fixture = WithReferenceKit("/reference/src\n");
        fixture.Files["reference/fetch-reference.cs"] = fixture.Files["reference/fetch-reference.cs"].ReplaceLineEndings("\r\n");

        Result result = fixture.RunRemote("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    /// <remarks>
    /// plans/00018 decision 9: from here a checkout's copy is compared as <c>check --repo</c> compares one.
    /// Inside a repository there is nothing to compare with, which <see cref="WithoutGitHubTests"/> covers.
    /// </remarks>
    [Fact]
    public void Check_of_a_checkout_from_this_repository_compares_the_reference_script_too()
    {
        Fixture fixture = WithReferenceKit("/reference/src\n");
        fixture.Files["reference/fetch-reference.cs"] += "// A repository's own line.\n";

        Result result = fixture.Run("check", "--admin");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL drift: reference/fetch-reference.cs differs from Bennewitz.Ninja.Templates'", result.Output, StringComparison.Ordinal);
    }

    /// <remarks>
    /// plans/00013 decision 7: DiffView kept scripts/fetch-reference.cs, .sh and .ps1, and Inspections
    /// scripts/fetch-reference.cs and .json, until each adopted the kit on 2026-11-16.
    /// </remarks>
    [Theory]
    [InlineData("scripts/fetch-reference.cs")]
    [InlineData("scripts/fetch-reference.sh")]
    [InlineData("scripts/fetch-reference.ps1")]
    [InlineData("scripts/fetch-reference.json")]
    [InlineData("tools/Fetch-Reference.ps1")]
    public void A_fetch_script_outside_the_kit_fails_with_the_kit_or_without(string path)
    {
        foreach (Fixture fixture in (Fixture[])[Conforming(), WithReferenceKit("/reference/src\n")])
        {
            fixture.Files[path] = "# An earlier fetch script.\n";
            if (path.StartsWith("tools/", StringComparison.Ordinal))
            {
                fixture.Files["tools/AGENTS.md"] = "# tools\n";
                fixture.Files["tools/CLAUDE.md"] = "@AGENTS.md\n";
            }

            Result result = fixture.Run("check", "--admin");

            Assert.Equal(1, result.ExitCode);
            Assert.Contains($"FAIL reference: {path} is a fetch script outside the kit.", result.Output, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void A_file_that_only_mentions_fetch_reference_passes()
    {
        Fixture fixture = WithReferenceKit("/reference/src\n");
        fixture.Files["tests/FetchReferenceTests.cs"] = "// Tests the kit's script.\n";
        fixture.Files["tests/AGENTS.md"] = "# tests\n";
        fixture.Files["tests/CLAUDE.md"] = "@AGENTS.md\n";
        fixture.Files["docs/how-fetch-reference.md"] = "# Reading upstream\n";
        fixture.Files["docs/AGENTS.md"] = "# docs\n";
        fixture.Files["docs/CLAUDE.md"] = "@AGENTS.md\n";

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    /// <summary>The conforming repository keeping the reference/ kit, with <paramref name="gitignore"/> as its .gitignore, or none.</summary>
    private static Fixture WithReferenceKit(string? gitignore)
    {
        Fixture fixture = Conforming();
        // The kit's own script: run from this repository, check --repo compares a copy with it.
        fixture.Files["reference/fetch-reference.cs"] = File.ReadAllText(Path.Combine(RepoRoot(), "reference", "fetch-reference.cs"));
        fixture.Files["reference/AGENTS.md"] = "# reference\n";
        fixture.Files["reference/CLAUDE.md"] = "@AGENTS.md\n";
        if (gitignore is not null)
        {
            fixture.Files[".gitignore"] = gitignore;
        }
        return fixture;
    }

    /// <summary>A publish is not stopped for line endings, as it is not for any other drift.</summary>
    [Fact]
    public void Release_depth_does_not_stop_a_publish_for_line_endings()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove(".gitattributes");

        Result result = fixture.Run("check", "--release");

        Assert.True(result.ExitCode == 0, result.Output);
    }

    [Fact]
    public void Apply_writes_the_baseline_and_updates_an_existing_ruleset_in_place()
    {
        Result result = Conforming().Run("apply", "--dry-run");

        Assert.True(result.ExitCode == 0, result.Output);
        string[] lines = [.. Lines(result.Output)];

        string patch = Assert.Single(lines, l => l.StartsWith("PATCH repos/o/r ", StringComparison.Ordinal));
        Assert.Contains("\"description\":\"Fixture package.\"", patch, StringComparison.Ordinal);
        Assert.Contains("\"allow_merge_commit\":false", patch, StringComparison.Ordinal);
        Assert.Contains("\"has_wiki\":false", patch, StringComparison.Ordinal);

        Assert.Contains(lines, l => l.StartsWith("PUT repos/o/r/topics ", StringComparison.Ordinal) && l.Contains("\"fixture\"", StringComparison.Ordinal));
        Assert.Contains("PUT repos/o/r/vulnerability-alerts", lines);
        Assert.Contains("PUT repos/o/r/automated-security-fixes", lines);

        string main = Assert.Single(lines, l => l.StartsWith("PUT repos/o/r/rulesets/1 ", StringComparison.Ordinal));
        Assert.Contains("\"bypass_mode\":\"always\"", main, StringComparison.Ordinal);
        Assert.Contains("{\"context\":\"Build (ubuntu-latest)\"}", main, StringComparison.Ordinal);
        Assert.Contains("\"required_approving_review_count\":0", main, StringComparison.Ordinal);
        Assert.Single(lines, l => l.StartsWith("PUT repos/o/r/rulesets/2 ", StringComparison.Ordinal));
        Assert.DoesNotContain(lines, l => l.StartsWith("POST ", StringComparison.Ordinal));
    }

    [Fact]
    public void Apply_creates_a_ruleset_that_does_not_exist_yet()
    {
        Fixture fixture = Conforming();
        fixture.Api["rulesets"] = new JsonArray();

        Result result = fixture.Run("apply", "--dry-run");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.Equal(2, Lines(result.Output).Count(l => l.StartsWith("POST repos/o/r/rulesets ", StringComparison.Ordinal)));
    }

    [Fact]
    public void Apply_refuses_to_require_a_check_that_no_job_reports()
    {
        Fixture fixture = Conforming();
        fixture.Config["requiredChecks"]!.AsArray().Add("lint");

        Result result = fixture.Run("apply", "--dry-run");

        Assert.Equal(1, result.ExitCode);
        Assert.DoesNotContain(Lines(result.Output), l => l.StartsWith("PATCH ", StringComparison.Ordinal));
    }

    /// <remarks>
    /// AutoVersioning as it stood until 2026-11-11: it published, and its release resolved nothing
    /// through the script, which a pins-only sync never delivered. ⛔ At release depth.
    /// </remarks>
    [Fact]
    public void A_publishing_repository_without_release_target_fails_at_release_depth()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove("scripts/release-target.cs");

        Result result = fixture.Run("check", "--release");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL release: scripts/release-target.cs is missing.", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("does not resolve its release", result.Output, StringComparison.Ordinal);
    }

    /// <summary>The script on disk is not enough: the release must run it, and a comment runs nothing.</summary>
    [Fact]
    public void A_release_that_does_not_resolve_through_release_target_fails()
    {
        Fixture fixture = Conforming();
        fixture.Files[".github/workflows/release.yml"] =
            """
            name: Release
            on: workflow_dispatch
            jobs:
              release:
                runs-on: ubuntu-latest
                steps:
                  # dotnet run scripts/release-target.cs -- resolve
                  - run: echo "IDS=$(grep -v '^#' packages.push)" >> "$GITHUB_ENV"
            """;

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL release: .github/workflows/release.yml does not resolve its release through scripts/release-target.cs", result.Output, StringComparison.Ordinal);
    }

    /// <summary>An app, which publishes nothing to nuget.org, has no release-target.cs to carry.</summary>
    [Fact]
    public void A_repository_that_publishes_nothing_needs_no_release_target()
    {
        Fixture fixture = Conforming();
        fixture.Files["packages.push"] = "# Nothing is published.\n";
        fixture.Files.Remove("scripts/release-target.cs");
        fixture.Files.Remove(".github/workflows/release.yml");

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.DoesNotContain("release-target", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// Inspections' shape: a comment names AssemblyQuality and pins nothing, and a comment is not a pin.
    /// </summary>
    [Fact]
    public void A_repository_that_does_not_pin_AssemblyQuality_fails()
    {
        Fixture fixture = Conforming();
        fixture.Files["Directory.Packages.props"] =
            """
            <Project>
              <ItemGroup>
                <!-- <PackageVersion Include="Bennewitz.Ninja.AssemblyQuality" Version="2026.4.1031" /> -->
                <PackageVersion Include="Bennewitz.Ninja.CodeQuality" Version="2026.4.1111" />
              </ItemGroup>
            </Project>
            """;

        Result result = fixture.Run("check", "--release");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL quality: Directory.Packages.props does not pin Bennewitz.Ninja.AssemblyQuality.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_repository_without_Directory_Packages_props_fails_the_pin()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove("Directory.Packages.props");

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL quality: Directory.Packages.props is missing, so nothing pins Bennewitz.Ninja.AssemblyQuality, Bennewitz.Ninja.CodeQuality.", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// CodeQuality is required since the family adopted it (the maintainer's decision of 2026-11-11):
    /// a repository pinning AssemblyQuality alone fails.
    /// </summary>
    [Fact]
    public void A_repository_that_does_not_pin_CodeQuality_fails()
    {
        Fixture fixture = Conforming();
        fixture.Files["Directory.Packages.props"] =
            """
            <Project>
              <ItemGroup>
                <PackageVersion Include="Bennewitz.Ninja.AssemblyQuality" Version="2026.4.1031" />
              </ItemGroup>
            </Project>
            """;

        Result result = fixture.Run("check", "--release");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL quality: Directory.Packages.props does not pin Bennewitz.Ninja.CodeQuality.", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("does not pin Bennewitz.Ninja.AssemblyQuality", result.Output, StringComparison.Ordinal);
    }

    /// <summary>Inspections builds both, and its tests take them by project, so it pins neither.</summary>
    [Fact]
    public void A_repository_that_publishes_the_quality_packages_need_not_pin_them()
    {
        Fixture fixture = Conforming();
        fixture.Files["packages.push"] = "Fixture.Widget\nBennewitz.Ninja.AssemblyQuality\nBennewitz.Ninja.CodeQuality\n";
        fixture.Files["Directory.Packages.props"] = "<Project>\n  <ItemGroup />\n</Project>\n";

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.DoesNotContain("FAIL quality", result.Output, StringComparison.Ordinal);
    }

    /// <summary>
    /// FileServer's exemption: until the day given, what the rule would fail is a NOTE that carries
    /// the reason, so it stays in sight without turning CI red.
    /// </summary>
    [Fact]
    public void An_exemption_sets_a_rule_aside_and_says_so()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove("scripts/release-target.cs");
        fixture.Config["exempt"] = new JsonObject
        {
            ["release-target"] = new JsonObject { ["reason"] = "Its tags keep their old shape for now.", ["until"] = "2999-01-01" },
        };

        Result result = fixture.Run("check", "--release");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.Contains("NOTE release-target: Exempt until 2999-01-01 by repository.json: Its tags keep their old shape for now. Otherwise: scripts/release-target.cs is missing.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void An_exemption_lapses_on_its_until_day()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove("Directory.Packages.props");
        fixture.Config["exempt"] = new JsonObject
        {
            ["quality-pins"] = new JsonObject { ["reason"] = "Adopting it next.", ["until"] = "2020-01-01" },
        };

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL quality: Directory.Packages.props is missing", result.Output, StringComparison.Ordinal);
        Assert.Contains("NOTE repository.json: The exemption from \"quality-pins\" lapsed on 2020-01-01: Adopting it next.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void An_exemption_a_repository_no_longer_needs_is_a_note()
    {
        Fixture fixture = Conforming();
        fixture.Config["exempt"] = new JsonObject
        {
            ["release-target"] = new JsonObject { ["reason"] = "Not adopted yet." },
        };

        Result result = fixture.Run("check", "--admin");

        Assert.True(result.ExitCode == 0, result.Output);
        Assert.Contains("NOTE repository.json: \"exempt\" sets \"release-target\" aside, but this repository meets it. Remove the exemption.", result.Output, StringComparison.Ordinal);
    }

    /// <summary>An exemption with no reason, from a rule no exemption covers, or with no date for its end, exempts nothing.</summary>
    [Fact]
    public void A_malformed_exemption_fails_and_exempts_nothing()
    {
        Fixture fixture = Conforming();
        fixture.Files.Remove("scripts/release-target.cs");
        fixture.Config["exempt"] = new JsonObject
        {
            ["release-target"] = new JsonObject { ["reason"] = " " },
            ["quality-pins"] = new JsonObject { ["reason"] = "Soon.", ["until"] = "next year" },
            ["docs"] = new JsonObject { ["reason"] = "Not a rule an exemption covers." },
        };

        Result result = fixture.Run("check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("FAIL repository.json: \"exempt\" sets \"release-target\" aside without a reason", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL repository.json: \"exempt\"'s \"quality-pins\" has \"until\" \"next year\", which is not a date, YYYY-MM-DD.", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL repository.json: \"exempt\" names \"docs\", which no exemption covers", result.Output, StringComparison.Ordinal);
        Assert.Contains("FAIL release: scripts/release-target.cs is missing.", result.Output, StringComparison.Ordinal);
    }

    /// <summary>The findings that fail, as a person reads them.</summary>
    private static string[] Failures(Result result) =>
        [.. ConventionsScript.Lines(result.Output).Where(l => l.StartsWith("FAIL ", StringComparison.Ordinal))];

    /// <summary>Text of exactly <paramref name="bytes"/> bytes in UTF-8, its first character three of them.</summary>
    private static string OfSize(int bytes) => "⛔" + new string('x', bytes - 4) + "\n";

    /// <summary>A folder's record under <c>"instructions"</c> in repository.json.</summary>
    private static JsonObject Recorded(int kilobytes) => new() { ["kb"] = kilobytes, ["reason"] = "Its size when the check came." };

    private static IEnumerable<string> Lines(string text) =>
        text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim());

    private static JsonNode Rule(JsonNode ruleset, string type) =>
        ruleset["rules"]!.AsArray().Single(r => r!["type"]!.GetValue<string>() == type)!;

    /// <summary>
    /// The conforming repository as a workflow's read-only GITHUB_TOKEN sees it: exactly the fields
    /// a probe run found absent (plans/00003 step 2) are taken away, and the feature toggles stay.
    /// </summary>
    private static Fixture WithoutAdminFields()
    {
        Fixture fixture = Conforming();
        JsonObject repo = fixture.Api["repo"]!.AsObject();
        foreach (string field in (string[])["allow_merge_commit", "allow_squash_merge", "allow_rebase_merge", "allow_auto_merge",
                     "delete_branch_on_merge", "allow_update_branch", "security_and_analysis"])
        {
            repo.Remove(field);
        }
        fixture.Api["rulesets-1"]!.AsObject().Remove("bypass_actors");
        fixture.Api["rulesets-2"]!.AsObject().Remove("bypass_actors");
        return fixture;
    }

    private static Fixture Conforming()
    {
        string script = File.ReadAllText(Path.Combine(RepoRoot(), "scripts", "repo-conventions.cs"));

        Dictionary<string, string> files = new(StringComparer.Ordinal)
        {
            ["README.md"] = "# Fixture\n",
            ["PROGRESS.md"] = "# Progress\n",
            // The family's own form: a later `*.md text` keeps the eol=lf the first line gives.
            [".gitattributes"] = "* text=auto eol=lf\n*.md text\n",
            // Names an id, so this repository publishes to nuget.org and must carry the nuget topic.
            ["packages.push"] = "# Published ids.\n\nFixture.Widget\n",
            ["AGENTS.md"] = "# Fixture\n\nThe conventions are in docs/repository-conventions.md.\n",
            ["CLAUDE.md"] = "@AGENTS.md\n",
            [".github/AGENTS.md"] = "# .github\n",
            [".github/CLAUDE.md"] = "@AGENTS.md\n",
            [".github/copilot-instructions.md"] = "Read AGENTS.md at the repository root.\n",
            [".github/workflows/ci.yml"] =
                """
                name: CI
                on: [push, pull_request]
                jobs:
                  build:
                    name: Build (${{ matrix.os }})
                    runs-on: ${{ matrix.os }}
                    strategy:
                      matrix:
                        os: [ubuntu-latest, windows-latest]
                    steps:
                      - run: dotnet build
                  conventions:
                    runs-on: ubuntu-latest
                    steps:
                      - run: dotnet run --file scripts/repo-conventions.cs -- check
                """,
            ["src/AGENTS.md"] = "# src\n",
            ["src/CLAUDE.md"] = "@AGENTS.md\n",
            ["src/Widget.cs"] = "namespace Fixture;\n",
            ["scripts/AGENTS.md"] = "# scripts\n",
            ["scripts/CLAUDE.md"] = "@AGENTS.md\n",
            ["scripts/repo-conventions.cs"] = script,
            // It publishes, so its release resolves through release-target.cs; only the file's presence is read.
            ["scripts/release-target.cs"] = "// The template's release-target.cs.\n",
            [".github/workflows/release.yml"] =
                """
                name: Release
                on:
                  push:
                    tags: ['v*']
                jobs:
                  release:
                    runs-on: ubuntu-latest
                    steps:
                      - name: Resolve the release
                        run: dotnet run scripts/release-target.cs -- resolve --event "$GITHUB_EVENT_NAME" --ref "$GITHUB_REF_NAME"
                """,
            ["Directory.Packages.props"] =
                """
                <Project>
                  <ItemGroup>
                    <PackageVersion Include="Bennewitz.Ninja.AssemblyQuality" Version="2026.4.1031" />
                    <PackageVersion Include="Bennewitz.Ninja.CodeQuality" Version="2026.4.1111" />
                  </ItemGroup>
                </Project>
                """,
            ["templates/AGENTS.md"] = "# templates\n\nEverything beneath is shipped content.\n",
            ["templates/CLAUDE.md"] = "@AGENTS.md\n",
            ["templates/bbpkg/AGENTS.md"] = "<!-- bbpkg: describe the generated repository -->\n",
            ["templates/bbpkg/scripts/repo-conventions.cs"] = script,
        };

        JsonObject config = new()
        {
            ["description"] = "Fixture package.",
            ["homepage"] = "",
            ["topics"] = new JsonArray("csharp", "dotnet", "nuget", "fixture"),
            ["requiredChecks"] = new JsonArray("Build (ubuntu-latest)", "conventions"),
            ["content"] = new JsonArray("templates/bbpkg"),
        };

        Dictionary<string, JsonNode?> api = new(StringComparer.Ordinal)
        {
            ["repo"] = JsonNode.Parse(
                """
                {
                  "id": 1, "name": "r", "full_name": "o/r", "default_branch": "main",
                  "description": "Fixture package.", "homepage": "",
                  "topics": ["csharp", "dotnet", "fixture", "nuget"],
                  "allow_merge_commit": false, "allow_squash_merge": true, "allow_rebase_merge": true,
                  "allow_auto_merge": false, "delete_branch_on_merge": true, "allow_update_branch": true,
                  "has_issues": true, "has_wiki": false, "has_projects": false, "has_discussions": false,
                  "security_and_analysis": {
                    "secret_scanning": { "status": "enabled" },
                    "dependabot_security_updates": { "status": "enabled" }
                  }
                }
                """),
            ["rulesets"] = JsonNode.Parse(
                """
                [
                  { "id": 1, "name": "main", "target": "branch", "source_type": "Repository", "source": "o/r", "enforcement": "active" },
                  { "id": 2, "name": "release-tags", "target": "tag", "source_type": "Repository", "source": "o/r", "enforcement": "active" }
                ]
                """),
            ["rulesets-1"] = JsonNode.Parse(
                """
                {
                  "id": 1, "name": "main", "target": "branch", "source_type": "Repository", "source": "o/r",
                  "enforcement": "active", "current_user_can_bypass": "always",
                  "bypass_actors": [ { "actor_id": 5, "actor_type": "RepositoryRole", "bypass_mode": "always" } ],
                  "conditions": { "ref_name": { "exclude": [], "include": ["~DEFAULT_BRANCH"] } },
                  "rules": [
                    { "type": "non_fast_forward" },
                    { "type": "deletion" },
                    { "type": "required_status_checks", "parameters": {
                        "strict_required_status_checks_policy": true, "do_not_enforce_on_create": false,
                        "required_status_checks": [ { "context": "conventions" }, { "context": "Build (ubuntu-latest)" } ] } },
                    { "type": "pull_request", "parameters": {
                        "required_approving_review_count": 0, "dismiss_stale_reviews_on_push": false,
                        "require_code_owner_review": false, "require_last_push_approval": false,
                        "required_review_thread_resolution": true, "automatic_copilot_code_review_enabled": false,
                        "allowed_merge_methods": ["squash", "rebase"] } }
                  ]
                }
                """),
            ["rulesets-2"] = JsonNode.Parse(
                """
                {
                  "id": 2, "name": "release-tags", "target": "tag", "source_type": "Repository", "source": "o/r",
                  "enforcement": "active", "current_user_can_bypass": "always",
                  "bypass_actors": [ { "actor_id": 5, "actor_type": "RepositoryRole", "bypass_mode": "always" } ],
                  "conditions": { "ref_name": { "exclude": [], "include": ["refs/tags/v*"] } },
                  "rules": [ { "type": "deletion" }, { "type": "creation" }, { "type": "update" } ]
                }
                """),
            // GitHub answers 204 with no body when vulnerability alerts are on.
            ["vulnerability-alerts"] = null,
        };

        return new Fixture(files, config, api);
    }

    private static string RepoRoot() => ConventionsScript.RepoRoot();

    private sealed record Result(int ExitCode, string Output);

    /// <summary>A repository's files, its repository.json, and GitHub's answers, written out per run.</summary>
    private sealed class Fixture(Dictionary<string, string> files, JsonObject config, Dictionary<string, JsonNode?> api)
    {
        public Dictionary<string, string> Files { get; } = files;

        public JsonObject Config { get; } = config;

        /// <summary>Keyed by fixture name: "repo", "rulesets", "rulesets-1", …; a null value answers 204.</summary>
        public Dictionary<string, JsonNode?> Api { get; } = api;

        /// <summary>False leaves .github/repository.json out of the tree.</summary>
        public bool WriteConfig { get; set; } = true;

        /// <summary>Files that <see cref="RunRemote"/>'s tree lists and whose contents no request returns.</summary>
        public HashSet<string> Unreadable { get; } = new(StringComparer.Ordinal);

        /// <summary>Runs the script over the tree as a checkout, with <c>--root</c>.</summary>
        public Result Run(params string[] arguments) => Execute(remote: false, arguments);

        /// <summary>
        /// Runs the script over the tree as <c>check --repo</c> reads one, through the API: the tree and
        /// each file's contents answered from fixtures written as GitHub returns them.
        /// </summary>
        public Result RunRemote(params string[] arguments) => Execute(remote: true, arguments);

        private Result Execute(bool remote, string[] arguments)
        {
            string directory = Path.Combine(Path.GetTempPath(), "repo-conventions-" + Guid.NewGuid().ToString("N"));
            string tree = Path.Combine(directory, "tree");
            string answers = Path.Combine(directory, "api");
            Directory.CreateDirectory(tree);
            Directory.CreateDirectory(answers);

            try
            {
                Dictionary<string, string> written = new(Files, StringComparer.Ordinal);
                if (WriteConfig)
                {
                    written[".github/repository.json"] = Config.ToJsonString();
                }
                foreach ((string path, string text) in written)
                {
                    string target = Path.Combine(tree, path);
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    File.WriteAllText(target, text);
                }
                foreach ((string name, JsonNode? answer) in Api)
                {
                    File.WriteAllText(Path.Combine(answers, name + ".json"), answer?.ToJsonString() ?? "");
                }

                if (remote)
                {
                    // GET git/trees/main?recursive=1, and GET contents/<path>?ref=main for each file,
                    // its content base64 as GitHub sends it.
                    JsonArray entries = [];
                    foreach ((string path, string text) in written)
                    {
                        entries.Add(new JsonObject { ["path"] = path, ["type"] = "blob" });
                        if (Unreadable.Contains(path))
                        {
                            continue;
                        }
                        JsonObject content = new() { ["content"] = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text)) };
                        File.WriteAllText(Path.Combine(answers, "contents-" + path.Replace('/', '-') + ".json"), content.ToJsonString());
                    }
                    File.WriteAllText(Path.Combine(answers, "git-trees-main.json"), new JsonObject { ["tree"] = entries }.ToJsonString());

                    (int remoteExit, string remoteOutput) = ConventionsScript.Run(RepoRoot(),
                        [.. arguments, "--repo", "o/r", "--api-fixtures", answers]);
                    return new Result(remoteExit, remoteOutput);
                }

                (int initExit, string initOutput) = ConventionsScript.Execute("git", tree, "init", "-q");
                Assert.True(initExit == 0, initOutput);

                (int exit, string output) = ConventionsScript.Run(RepoRoot(),
                    [.. arguments, "--root", tree, "--repo", "o/r", "--api-fixtures", answers]);
                return new Result(exit, output);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
