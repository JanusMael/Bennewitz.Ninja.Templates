using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Bennewitz.Ninja.AppStem.Theme;

/// <summary>
/// The keys of the brushes <c>App.axaml</c> declares, and the one way code looks them up. Each
/// constant equals an <c>x:Key</c> there; <c>PaletteTests</c> fails when one finds nothing.
/// </summary>
/// <remarks>
/// A resource key is a string nothing checks: misspelt or renamed, the lookup finds nothing and falls
/// back without a word. So code never looks a resource up itself. It calls <see cref="Brush"/> with a
/// constant of this class, which CodeQuality's BNCQ3003 and BNCQ1011 hold it to at build.
/// </remarks>
internal static class Palette
{
    /// <summary>The greeting before anyone has been greeted.</summary>
    internal const string GreetingPrompt = "AppStem.Greeting.Prompt";

    /// <summary>The greeting once someone has been.</summary>
    internal const string GreetingDone = "AppStem.Greeting.Done";

    /// <summary>The brush the app's resources hold under <paramref name="key"/>.</summary>
    /// <remarks>
    /// Resolved against the theme variant in effect when it is called, and not again: a brush that
    /// must follow a change of theme while it is shown belongs in markup, as a <c>DynamicResource</c>.
    /// </remarks>
    internal static IBrush Brush([ResourceKey(typeof(Palette))] string key) =>
        Application.Current?.FindResource(key) as IBrush ?? Brushes.Gray;
}
