using System.Reflection;
using System.Text.RegularExpressions;
using Bennewitz.Ninja.AppStem.Tests.Support;
using Bennewitz.Ninja.AssemblyQuality;
using Bennewitz.Ninja.AssemblyQuality.Rules;

namespace Bennewitz.Ninja.AppStem.Tests.Architecture;

/// <summary>
/// AssemblyQuality's rules over the app's compiled assembly, read the way it ships.
/// </summary>
/// <remarks>
/// Each rule is held to AssemblyQuality's checks: it skipped nothing, it found nothing, and, where
/// the app gives it a candidate, it inspected something. Findings alone cannot fail a rule that never
/// looked. BNAQ1001 counts only methods that take a token, which a new app has none of.
/// BNAQ1003, the layering rule, is left out: it needs a table of which project may reference what,
/// and a one-project app has no layers yet. Add it with the second project.
/// </remarks>
public sealed class AssemblyQualityTests
{
    private static readonly Assembly Shipped = typeof(App).Assembly;

    /// <summary>
    /// BNAQ1005: every grant compiled into the app names an assembly the repository's two grant files
    /// allow: the generated list of its own assemblies, and the hand-written External file's names.
    /// </summary>
    /// <remarks>
    /// Read from the compiled assembly, so a grant from anywhere else (a stray attribute, a project
    /// item, a generator) fails here even when the conventions check cannot see it. BNAQ1005 loads
    /// nothing, so it never fills Skipped, and that assertion is left out.
    /// </remarks>
    [Fact]
    public void BNAQ1005_every_grant_names_an_allowed_assembly()
    {
        string[] allowed =
        [
            .. GrantedNames("AssemblyInfo.InternalsVisibleTo.cs"),
            .. GrantedNames("AssemblyInfo.InternalsVisibleTo.External.cs"),
        ];

        AssemblyRuleResult result = new FriendGrantRule(allowed).Analyze(AssemblyScanContext.Of(Shipped));

        Assert.True(result.Inspected > 0, "BNAQ1005 inspected no grant, so it proved nothing.");
        Assert.Empty(result.Findings);
    }

    /// <summary>The names a grant file grants to, comment lines left out.</summary>
    private static IEnumerable<string> GrantedNames(string file) =>
        File.ReadLines(Path.Combine(RepoPaths.Root, file))
            .Where(line => !line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            .SelectMany(line => Regex.Matches(line, "InternalsVisibleTo\\(\"([^\"]+)\"\\)").Select(m => m.Groups[1].Value));

    /// <summary>BNAQ1001: no public method takes a <c>CancellationToken</c> with a default.</summary>
    [Fact]
    public void BNAQ1001_no_public_method_takes_a_defaulted_cancellation_token()
    {
        AssemblyRuleResult result = new CancellationTokenRule().Analyze(AssemblyScanContext.Of(Shipped));

        Assert.Empty(result.Skipped);
        Assert.Empty(result.Findings);
    }

    /// <summary>
    /// BNAQ1002: no type from the family's app services or from Serilog reaches the public surface,
    /// such as the entry point's options or a logger in a view model's constructor. The rule's default
    /// namespaces are serializer DOMs this app does not reference, so with them it could never fire
    /// and would report that it inspected nothing. Add each library the app comes to reference
    /// directly whose types should stay inside it.
    /// </summary>
    /// <remarks>
    /// ⚠ Serilog alone inspected nothing once the entry point moved to AppServices: the app stopped
    /// calling <c>Log</c> itself, so it no longer references Serilog directly. AppServices is what it
    /// references now.
    /// </remarks>
    [Fact]
    public void BNAQ1002_no_referenced_implementation_type_appears_in_the_public_surface()
    {
        AssemblyRuleResult result = SurfaceLeakRule.Only(["Bennewitz.Ninja.AppServices", "Serilog"]).Analyze(AssemblyScanContext.Of(Shipped));

        Assert.True(result.Inspected > 0, "BNAQ1002 inspected nothing, so it proved nothing.");
        Assert.Empty(result.Skipped);
        Assert.Empty(result.Findings);
    }

    /// <summary>
    /// BNAQ1004: no namespace segment shadows a referenced root. A segment named <c>Avalonia</c>
    /// inside this assembly would make <c>Avalonia.Media</c> resolve to it, failing with CS0234.
    /// </summary>
    [Fact]
    public void BNAQ1004_no_namespace_segment_shadows_a_referenced_root()
    {
        AssemblyRuleResult result = new NamespaceShadowRule().Analyze(AssemblyScanContext.Of(Shipped));

        Assert.True(result.Inspected > 0, "BNAQ1004 inspected nothing, so it proved nothing.");
        Assert.Empty(result.Skipped);
        Assert.Empty(result.Findings);
    }

    /// <summary>
    /// BNAQ1011: every key a parameter marked <c>[ResourceKey]</c> is given is a constant of its key
    /// class, and every constant of the class is given to one, so no key outlives its last use.
    /// CodeQuality's BNCQ1011 holds the calls to it at build; only the compiled app shows every call.
    /// </summary>
    [Fact]
    public void BNAQ1011_every_resource_key_is_a_constant_of_its_class_and_every_constant_is_used()
    {
        AssemblyRuleResult result = new HelperKeyRule().Analyze(AssemblyScanContext.Of(Shipped));

        Assert.True(result.Inspected > 0, "BNAQ1011 inspected no call to a marked parameter, so it proved nothing.");
        Assert.Empty(result.Skipped);
        Assert.Empty(result.Findings);
    }
}
