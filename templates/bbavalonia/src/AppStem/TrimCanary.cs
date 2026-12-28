using System.Diagnostics.CodeAnalysis;

namespace Bennewitz.Ninja.AppStem;

/// <summary>
/// One deliberate trim hazard, never called, so that every trimmed publish has a warning to report.
/// </summary>
/// <remarks>
/// ⭐ No dependency warns any more, so without this a publish whose warnings were switched off, or
/// whose wording changed, would look exactly like a clean one. <c>trim-warnings.txt</c> expects this
/// method's warning, and <c>scripts/check-trim-warnings.cs</c> fails when it is missing. The trimmer
/// analyses this assembly whole, so the method needs no caller; giving it one would make it a bug.
/// </remarks>
internal static class TrimCanary
{
    // The pragma quiets the compiler's analyser only. ILLink ignores it, which is the point: an
    // [UnconditionalSuppressMessage] here would silence ILLink too.
#pragma warning disable IL2026
    [SuppressMessage("Style", "IDE0051", Justification = "Never called: ILLink's warning about it is its use.")]
    private static Type? Hazard(string name) => typeof(TrimCanary).Assembly.GetType(name);
#pragma warning restore IL2026
}
