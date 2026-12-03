using System.Reflection;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Bennewitz.Ninja.AppStem.Theme;

namespace Bennewitz.Ninja.AppStem.Headless.Tests;

/// <summary>
/// Every key of <see cref="Palette"/> names a brush the app's resources hold. CodeQuality holds code
/// to the constants; only the running app can say that a constant still equals its <c>x:Key</c> in
/// <c>App.axaml</c>, since a lookup that finds nothing falls back without a word.
/// </summary>
public sealed class PaletteTests
{
    private static HeadlessUnitTestSession Session =>
        HeadlessUnitTestSession.GetOrStartForAssembly(Assembly.GetExecutingAssembly());

    [Fact]
    public Task Every_palette_key_names_a_brush_in_the_app_resources()
    {
        return Session.Dispatch(() =>
        {
            string[] keys =
            [
                .. typeof(Palette)
                    .GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .Where(field => field is { IsLiteral: true } && field.FieldType == typeof(string))
                    .Select(field => (string)field.GetRawConstantValue()!),
            ];

            // Read by reflection, so a test that found no keys would pass on nothing.
            Assert.Contains(Palette.GreetingPrompt, keys);
            Assert.Contains(Palette.GreetingDone, keys);

            string[] missing =
            [
                .. keys.Where(key => !(Application.Current!.TryGetResource(key, null, out object? value) && value is IBrush)),
            ];

            Assert.Empty(missing);
        }, CancellationToken.None);
    }
}
