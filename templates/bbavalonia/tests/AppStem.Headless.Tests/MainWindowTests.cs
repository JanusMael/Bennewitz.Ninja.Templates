using System.Reflection;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.VisualTree;
using Bennewitz.Ninja.AppStem.ViewModels;
using Bennewitz.Ninja.AppStem.Theme;
using Bennewitz.Ninja.AppStem.Views;
using Semi.Avalonia;

namespace Bennewitz.Ninja.AppStem.Headless.Tests;

/// <summary>
/// The main window, driven through its controls on the headless platform. Its view model without
/// one is <c>MainWindowViewModelTests</c>, in AppStem.Tests.
/// </summary>
/// <remarks>
/// ⛔ The body handed to <c>Dispatch</c> is synchronous. An <c>async</c> lambda there becomes a task
/// nothing awaits, and the test passes whatever the body does. Every window a test opens, it closes:
/// the Application is shared by the whole assembly.
/// </remarks>
public sealed class MainWindowTests
{
    private static HeadlessUnitTestSession Session =>
        HeadlessUnitTestSession.GetOrStartForAssembly(Assembly.GetExecutingAssembly());

    [Fact]
    public Task Typing_a_name_and_pressing_Greet_shows_the_greeting_in_its_colour()
    {
        return Session.Dispatch(() =>
        {
            MainWindowViewModel viewModel = new();
            MainWindow window = new() { DataContext = viewModel };
            window.Show();

            try
            {
                // Found by AutomationId, the handle an automation client uses, rather than by x:Name.
                TextBox input = Find<TextBox>(window, "NameInput");
                Button greet = Find<Button>(window, "GreetButton");
                TextBlock greeting = Find<TextBlock>(window, "GreetingText");

                // The converter's brushes, read from the resources rather than through Palette.Brush,
                // which falls back to grey on a key that finds nothing.
                Assert.True(Application.Current!.TryGetResource(Palette.GreetingPrompt, null, out object? prompt));
                Assert.True(Application.Current!.TryGetResource(Palette.GreetingDone, null, out object? done));
                Assert.Same(prompt, greeting.Foreground);

                input.Text = "Ada";
                Assert.Equal("Ada", viewModel.Name);
                Assert.True(greet.IsEffectivelyEnabled);

                greet.Command!.Execute(greet.CommandParameter);
                window.UpdateLayout();

                Assert.Equal("Hello, Ada.", greeting.Text);
                Assert.Same(done, greeting.Foreground);
            }
            finally
            {
                window.Close();
            }
        }, CancellationToken.None);
    }

    /// <summary>
    /// The window renders under the app's own theme. Without it every control is template-less, and
    /// a test that finds its controls would still pass against a window no user would recognise.
    /// </summary>
    [Fact]
    public Task The_window_renders_under_the_Semi_theme()
    {
        return Session.Dispatch(() =>
        {
            Assert.Contains(Application.Current!.Styles, style => style is SemiTheme);

            MainWindow window = new() { DataContext = new MainWindowViewModel() };
            window.Show();

            try
            {
                Button greet = Find<Button>(window, "GreetButton");
                Assert.NotNull(greet.Template);
                Assert.NotEmpty(greet.GetVisualChildren());
            }
            finally
            {
                window.Close();
            }
        }, CancellationToken.None);
    }

    private static T Find<T>(Window window, string automationId)
        where T : Control
    {
        T[] matches =
        [
            .. window.GetVisualDescendants()
                .OfType<T>()
                .Where(control => AutomationProperties.GetAutomationId(control) == automationId),
        ];

        return Assert.Single(matches);
    }
}
