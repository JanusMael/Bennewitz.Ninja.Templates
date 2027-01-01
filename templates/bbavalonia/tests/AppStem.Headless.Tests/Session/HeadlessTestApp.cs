using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Styling;
using Bennewitz.Ninja.AppStem.Headless.Tests.Session;

[assembly: AvaloniaTestApplication(typeof(HeadlessTestApp))]

// Tests in this assembly run one at a time: one headless session drives one dispatcher and, under
// PerAssembly isolation, one Application for the whole process. Two tests running at once would
// interleave on both. HeadlessSessionTests guards the one-session premise.
[assembly: Xunit.v3.Parallelization(Mode = Xunit.Sdk.ParallelMode.None)]

namespace Bennewitz.Ninja.AppStem.Headless.Tests.Session;

/// <summary>
/// Builds the app's REAL <see cref="App"/> on the headless platform, so every test runs under the
/// theme and resources a user gets. <see cref="App.OnFrameworkInitializationCompleted"/> opens no
/// window here: the headless platform has no desktop lifetime.
/// </summary>
/// <remarks>
/// <para>
/// Built once for the whole process, because the assembly is isolated per assembly: see
/// <see cref="HeadlessSessionOwnership"/>.
/// </para>
/// <para>
/// ⚠ <b>The one thing it changes: no window opens a tooltip.</b> A tooltip opens on the real clock even in a
/// test that never waits, so on a slow machine one opened below the pointer and took the next click, meant
/// for the control under it. A test about a tip reads <see cref="ToolTip.GetTip"/>, which still answers.
/// </para>
/// </remarks>
public static class HeadlessTestApp
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = true })
            .AfterSetup(builder => builder.Instance!.Styles.Add(NoTooltips()));

    /// <summary>ServiceEnabled is inherited, so setting it on the window reaches every control in it.</summary>
    private static Style NoTooltips() =>
        new(selector => selector.Is<Window>()) { Setters = { new Setter(ToolTip.ServiceEnabledProperty, false) } };
}
