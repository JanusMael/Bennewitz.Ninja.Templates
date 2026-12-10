namespace Bennewitz.Ninja;

/// <summary>
/// Marks a static field that the app's runs may share by design, such as a cache that is safe across
/// runs, with the reason it is. Every other static field is a <c>const</c>, or <c>readonly</c> and
/// holds an immutable value, so that a second run in the same process starts from what the first did.
/// </summary>
/// <remarks>
/// CodeQuality finds it by its full name: BNCQ1013 reports a static field that is neither of those
/// nor marked, and the tests' static-field check reads the same mark on the compiled field. An
/// auto-property is marked <c>[field: SharedAcrossRuns("…")]</c>, which puts it on the field the
/// compiler makes. No package ships it, so it is declared here, once: a second declaration in a
/// project that references this one is CS0436.
/// </remarks>
[AttributeUsage(AttributeTargets.Field)]
internal sealed class SharedAcrossRunsAttribute(string reason) : Attribute
{
    /// <summary>Why the runs may share the field.</summary>
    public string Reason { get; } = reason;
}
