using Bennewitz.Ninja.AppStem.Tests.Support;
using Bennewitz.Ninja.XamlQuality;
using Bennewitz.Ninja.XamlQuality.Rules;

namespace Bennewitz.Ninja.AppStem.Tests.Accessibility;

/// <summary>
/// XamlQuality's naming rules over the app's markup: what an automation client, a screen reader or
/// an agent driving the app reads out must be there. See docs/ai-drivable-ui.md in
/// Bennewitz.Ninja.Inspections.
/// </summary>
/// <remarks>
/// ⛔ Each test asserts how much it inspected as well as what it found. A rule that inspected
/// nothing finds nothing, so a moved folder or an unparsed file would otherwise pass in silence.
/// </remarks>
public sealed class AutomationNameTests
{
    private static XamlScanContext Markup()
    {
        XamlScanContext context = XamlScanContext.Load(RepoPaths.App);
        Assert.True(context.Files.Count > 0, $"No markup found under {RepoPaths.App}.");
        return context;
    }

    /// <summary>BNXQ1002: every interactive control carries an automation Name.</summary>
    [Fact]
    public void BNXQ1002_every_interactive_control_is_named()
    {
        XamlRuleResult result = new InteractiveAutomationNameRule().Analyze(Markup());

        // The template's window has two: the name box and Greet. Raise this as the app grows.
        Assert.True(result.Inspected >= 2, $"BNXQ1002 inspected {result.Inspected} controls; expected at least 2.");
        Assert.True(result.Findings.Count == 0, string.Join(Environment.NewLine, result.Findings));
    }

    /// <summary>
    /// BNXQ1007: every interactive control declares an explicit AutomationId, the handle a test or an
    /// agent searches by. <c>x:Name</c> does not count: a renamed field would break every test.
    /// </summary>
    [Fact]
    public void BNXQ1007_every_interactive_control_has_an_automation_id()
    {
        XamlRuleResult result = new InteractiveAutomationIdRule().Analyze(Markup());

        // The name box, Greet and the Expander. Raise this as the app grows.
        Assert.True(result.Inspected >= 3, $"BNXQ1007 inspected {result.Inspected} controls; expected at least 3.");
        Assert.True(result.Findings.Count == 0, string.Join(Environment.NewLine, result.Findings));
    }

    /// <summary>
    /// BNXQ1011: every input control written in markup declares a tooltip, what it does for the person
    /// pointing at it, which neither its automation Name nor its AutomationId shows them.
    /// </summary>
    [Fact]
    public void BNXQ1011_every_input_control_has_a_tooltip()
    {
        XamlRuleResult result = new InputTooltipRule().Analyze(Markup());

        // The name box and Greet. Raise this as the app grows.
        Assert.True(result.Inspected >= 2, $"BNXQ1011 inspected {result.Inspected} controls; expected at least 2.");
        Assert.True(result.Findings.Count == 0, string.Join(Environment.NewLine, result.Findings));
    }

    /// <summary>
    /// BNXQ1023: a tooltip placed above or below its control sets <c>ToolTip.VerticalOffset</c>. Its default of
    /// 20 is made for a tip at the pointer, and moves one placed elsewhere over the control it explains.
    /// </summary>
    /// <remarks>
    /// ⚠ The one rule here that may rightly inspect nothing: it counts tooltips that set a placement, and the
    /// template's two are shown at the pointer. So it asserts that every file was read instead.
    /// </remarks>
    [Fact]
    public void BNXQ1023_no_placed_tooltip_covers_its_control()
    {
        XamlScanContext markup = Markup();
        XamlRuleResult result = new TooltipOffsetRule().Analyze(markup);

        Assert.Equal(markup.Files.Count, markup.ParsedFiles.Count());
        Assert.True(result.Findings.Count == 0, string.Join(Environment.NewLine, result.Findings));
    }

    /// <summary>
    /// BNXQ1001: every Expander carries an automation Name, which its header does not supply: a
    /// screen reader announces an unnamed Expander as just "expander".
    /// </summary>
    [Fact]
    public void BNXQ1001_every_expander_is_named()
    {
        XamlRuleResult result = new ExpanderAutomationNameRule().Analyze(Markup());

        Assert.True(result.Inspected > 0, "BNXQ1001 inspected no Expander, so it proved nothing.");
        Assert.True(result.Findings.Count == 0, string.Join(Environment.NewLine, result.Findings));
    }
}
