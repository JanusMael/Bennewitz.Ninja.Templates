using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;

namespace Bennewitz.Ninja.AppStem.Headless.Tests.Session;

/// <summary>
/// Guards the setting that keeps tooltips shut in the tests' windows: see <see cref="HeadlessTestApp"/>.
/// </summary>
public sealed class HeadlessTooltipTests
{
    [Fact]
    public Task A_pointer_resting_on_a_control_opens_no_tooltip()
    {
        return HeadlessUnitTestSession.GetOrStartForAssembly(Assembly.GetExecutingAssembly()).Dispatch(() =>
        {
            Button button = new() { Content = "Rest here" };
            ToolTip.SetTip(button, "A tip over whatever lies below the pointer");

            // No delay stands for a rest longer than any delay, so the test needs no sleep.
            ToolTip.SetShowDelay(button, 0);

            Window window = new() { Width = 200, Height = 100, Content = button };
            window.Show();

            try
            {
                window.MouseMove(new Point(100, 50));

                Assert.True(button.IsPointerOver, "The pointer never reached the button, so this proved nothing.");
                Assert.False(ToolTip.GetIsOpen(button));
            }
            finally
            {
                window.Close();
            }
        }, CancellationToken.None);
    }
}
