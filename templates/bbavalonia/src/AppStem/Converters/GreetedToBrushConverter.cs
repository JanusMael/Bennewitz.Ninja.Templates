using System.Globalization;
using Avalonia.Data.Converters;
using Bennewitz.Ninja.AppStem.Theme;

namespace Bennewitz.Ninja.AppStem.Converters;

/// <summary>
/// Whether someone has been greeted, as the greeting's brush. The lookup goes through
/// <see cref="Palette.Brush"/>, one call per key.
/// </summary>
internal sealed class GreetedToBrushConverter : IValueConverter
{
    /// <summary>The one instance, for <c>{x:Static}</c> in markup.</summary>
    public static GreetedToBrushConverter Instance { get; } = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? Palette.Brush(Palette.GreetingDone) : Palette.Brush(Palette.GreetingPrompt);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException("The greeting's brush is shown, never edited.");
}
