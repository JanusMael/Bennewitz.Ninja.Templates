using System.Text.RegularExpressions;

namespace Templates.Tests;

/// <summary>
/// Files that every template ships as an exact copy of one canonical file.
/// </summary>
/// <remarks>
/// ⚠ This repository's drift check compares only <c>scripts/repo-conventions.cs</c> with the
/// canonical copy in <c>templates/bbpkg</c>. A second template's copy is invisible to it, so without
/// this a repository generated from that template would ship an older script, and its first CI run
/// would fail on drift for a reason that is the template's, not its own.
/// </remarks>
public sealed class TemplateCopiesTests
{
    private static readonly string Canonical = Path.Combine("templates", "bbpkg", "scripts", "repo-conventions.cs");

    [Fact]
    public void Every_template_ships_the_canonical_repo_conventions_script()
    {
        string root = RepoRoot();
        string canonical = File.ReadAllText(Path.Combine(root, Canonical));

        string[] templates = [.. Directory.GetDirectories(Path.Combine(root, "templates"))
            .Where(directory => Directory.Exists(Path.Combine(directory, ".template.config")))];

        // bbpkg and at least one other: with bbpkg alone the comparison is the file against itself.
        Assert.True(templates.Length >= 2, "Expected bbpkg and at least one other template, found " + templates.Length);

        List<string> differing = [];

        foreach (string template in templates)
        {
            string copy = Path.Combine(template, "scripts", "repo-conventions.cs");
            string relative = Path.GetRelativePath(root, copy);

            if (!File.Exists(copy))
            {
                differing.Add(relative + " is missing");
            }
            else if (File.ReadAllText(copy) != canonical)
            {
                differing.Add(relative + " differs");
            }
        }

        Assert.True(
            differing.Count == 0,
            "Copy " + Canonical + " over each: " + string.Join("; ", differing));
    }

    /// <summary>
    /// No template ships the <c>reference/</c> kit, so every template's root <c>AGENTS.md</c>, the
    /// first file an agent reads in a generated repository, points to it (plans/00013 decision 1a),
    /// by absolute URL: the generated repository has no <c>reference/</c> for a relative link to reach.
    /// </summary>
    [Fact]
    public void Every_template_points_its_root_AGENTS_md_at_the_reference_kit()
    {
        const string Entry = "**Reading an upstream library's source:**";
        const string Link = "(https://github.com/JanusMael/Bennewitz.Ninja.Templates/tree/main/reference)";
        string root = RepoRoot();

        string[] templates = [.. Directory.GetDirectories(Path.Combine(root, "templates"))
            .Where(directory => Directory.Exists(Path.Combine(directory, ".template.config")))];
        Assert.True(templates.Length >= 2, "Expected bbpkg and at least one other template, found " + templates.Length);

        string[] lacking = [.. templates
            .Select(template => Path.Combine(template, "AGENTS.md"))
            .Where(path => !File.Exists(path) || File.ReadAllText(path) is var text && !(text.Contains(Entry, StringComparison.Ordinal) && text.Contains(Link, StringComparison.Ordinal)))
            .Select(path => Path.GetRelativePath(root, path))];

        Assert.True(lacking.Length == 0, $"Each needs the checklist entry {Entry} with the link {Link}: {string.Join(", ", lacking)}");
    }

    /// <summary>
    /// Every template folder is shipped content in <c>.github/repository.json</c>. Otherwise this
    /// repository's own conventions check reads the template's placeholder markers as this
    /// repository's unfinished documents, and evaluates the template's projects as its own.
    /// </summary>
    [Fact]
    public void Every_template_is_declared_shipped_content()
    {
        string root = RepoRoot();
        System.Text.Json.Nodes.JsonNode config =
            System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(root, ".github", "repository.json")))!;
        HashSet<string> content =
        [
            .. config["content"]!.AsArray().Select(node => node!.GetValue<string>().TrimEnd('/')),
        ];

        string[] templates = [.. Directory.GetDirectories(Path.Combine(root, "templates"))
            .Where(directory => Directory.Exists(Path.Combine(directory, ".template.config")))
            .Select(directory => "templates/" + Path.GetFileName(directory))];

        Assert.NotEmpty(templates);
        string[] missing = [.. templates.Where(template => !content.Contains(template))];
        Assert.True(missing.Length == 0, "Add to \"content\" in .github/repository.json: " + string.Join(", ", missing));
    }

    /// <summary>
    /// A template's SDK and container images are its target framework's version. <c>verify-release</c>
    /// builds no image, so a Dockerfile left on the version before passes everything here and fails
    /// first in a generated repository's CI (plans/00016).
    /// </summary>
    [Fact]
    public void Every_template_s_SDK_and_images_are_its_target_framework_s_version()
    {
        string root = RepoRoot();
        List<string> differing = [];
        int images = 0;

        foreach (string template in Directory.GetDirectories(Path.Combine(root, "templates"))
            .Where(directory => Directory.Exists(Path.Combine(directory, ".template.config"))))
        {
            string name = Path.GetFileName(template);
            string props = File.ReadAllText(Path.Combine(template, "Directory.Build.props"));
            string version = Regex.Match(props, @"<TargetFramework>net(\d+\.\d+)</TargetFramework>").Groups[1].Value;
            Assert.True(version.Length > 0, name + "'s Directory.Build.props sets no TargetFramework this test can read.");

            string sdk = Regex.Match(File.ReadAllText(Path.Combine(template, "global.json")), @"""version"":\s*""(\d+\.\d+)\.").Groups[1].Value;
            if (sdk != version)
            {
                differing.Add($"{name}'s global.json is on SDK {sdk}, its projects on {version}");
            }

            string dockerfile = Path.Combine(template, "Dockerfile");
            if (!File.Exists(dockerfile))
            {
                continue;
            }
            foreach (Match image in Regex.Matches(File.ReadAllText(dockerfile), @"^FROM mcr\.microsoft\.com/dotnet/([\w-]+):(\d+\.\d+)", RegexOptions.Multiline))
            {
                images++;
                if (image.Groups[2].Value != version)
                {
                    differing.Add($"{name}'s Dockerfile takes {image.Groups[1].Value}:{image.Groups[2].Value}, its projects are on {version}");
                }
            }
        }

        // bbapi and bbweb, each a build image and a final one: fewer, and the pattern stopped matching.
        Assert.True(images >= 4, $"Expected at least 4 .NET images in the templates' Dockerfiles, read {images}.");
        Assert.True(differing.Count == 0, string.Join("; ", differing));
    }

    /// <summary>
    /// The link reader is one rule in two scripts (plans/00012 decision 3): <c>assert-packages.cs</c>
    /// carries <c>repo-conventions.cs</c>'s <c>Links</c>, with its documentation, character for
    /// character. Each script is copied into a repository on its own, so neither can reference the other.
    /// </summary>
    [Fact]
    public void Assert_packages_carries_the_conventions_link_reader_unchanged()
    {
        string scripts = Path.Combine(RepoRoot(), "templates", "bbpkg", "scripts");

        string conventions = LinksClass(File.ReadAllText(Path.Combine(scripts, "repo-conventions.cs")));
        string packages = LinksClass(File.ReadAllText(Path.Combine(scripts, "assert-packages.cs")));

        Assert.True(conventions == packages, "Copy repo-conventions.cs's Links class, with its documentation, over assert-packages.cs's.");
    }

    // The Links class with the documentation above it, to the brace that closes it at the start of a line.
    private static string LinksClass(string source)
    {
        string[] lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        int start = Array.IndexOf(lines, "static class Links");
        Assert.True(start >= 0, "No `static class Links` at the start of a line.");
        int first = start;
        while (first > 0 && lines[first - 1].StartsWith("///", StringComparison.Ordinal))
        {
            first--;
        }
        int end = Array.IndexOf(lines, "}", start);
        Assert.True(end > start, "`static class Links` never closes at the start of a line.");
        return string.Join('\n', lines[first..(end + 1)]);
    }

    private static string RepoRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Bennewitz.Ninja.Templates.csproj")))
        {
            directory = directory.Parent;
        }
        Assert.NotNull(directory);
        return directory.FullName;
    }
}
