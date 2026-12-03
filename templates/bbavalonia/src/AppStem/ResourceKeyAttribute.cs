namespace Bennewitz.Ninja;

/// <summary>
/// Marks a parameter whose argument must be one of <see cref="Keys"/>' <c>const string</c> fields: a
/// resource key, named rather than spelt out, so that renaming a key changes every use of it.
/// </summary>
/// <remarks>
/// CodeQuality finds it by its full name. BNCQ3003 fails the build on an Avalonia resource lookup whose
/// key does not come from a parameter marked with it, and BNCQ1011 on a key given to one that is not a
/// named constant of its class. No package ships it, so it is declared here, once: a second
/// declaration in a project that references this one is CS0436.
/// </remarks>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class ResourceKeyAttribute(Type keys) : Attribute
{
    public Type Keys { get; } = keys;
}
