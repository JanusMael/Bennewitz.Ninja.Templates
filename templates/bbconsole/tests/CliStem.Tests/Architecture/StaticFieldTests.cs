using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Bennewitz.Ninja.CliStem.Tests.Architecture;

/// <summary>
/// Nothing a run sets outlives it: every static field in the compiled app is one a second run in the
/// same process can share with the first.
/// </summary>
/// <remarks>
/// <para>
/// CodeQuality's BNCQ1013 holds the app's source to the same list at build. This reads the compiled
/// assembly, which also holds what the compiler and source generators add, and so is a second net.
/// </para>
/// <para>
/// A field is accounted for when it is a <c>const</c>; <c>readonly</c> and of an immutable type; marked
/// <see cref="SharedAcrossRunsAttribute"/>, with a reason; constant data the compiler lays out in the
/// image; or the compiler's cache of a lambda that captures nothing.
/// </para>
/// </remarks>
public sealed class StaticFieldTests
{
    private const string SharedAcrossRuns = "Bennewitz.Ninja.SharedAcrossRunsAttribute";

    [Fact]
    public void Every_static_field_is_constant_immutable_or_marked_as_shared_across_runs()
    {
        FieldInfo[] fields =
        [
            .. typeof(Program).Assembly.GetTypes().SelectMany(type => type.GetFields(
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)),
        ];

        string[] unaccounted =
        [
            .. fields.Where(field => !IsAccountedFor(field)).Select(field => $"{field.DeclaringType}.{field.Name} ({field.FieldType})"),
        ];

        Assert.True(fields.Length > 0, "The app has no static field, so the check proved nothing.");
        Assert.True(unaccounted.Length == 0, "Static fields a second run would inherit:\n" + string.Join("\n", unaccounted));
    }

    private static bool IsAccountedFor(FieldInfo field) =>
        field.IsLiteral
        || (field.IsInitOnly && IsImmutable(field.FieldType))
        || IsMarkedShared(field)
        || (field.IsInitOnly && field.Attributes.HasFlag(FieldAttributes.HasFieldRVA))
        || IsLambdaCache(field);

    private static bool IsMarkedShared(FieldInfo field) =>
        field.CustomAttributes.Any(attribute =>
            attribute.AttributeType.FullName == SharedAcrossRuns
            && attribute.ConstructorArguments is [{ Value: string reason }]
            && !string.IsNullOrWhiteSpace(reason));

    private static bool IsImmutable(Type type) =>
        type.IsPrimitive
        || type.IsEnum
        || type == typeof(string)
        || type == typeof(decimal)
        || type == typeof(DateTime)
        || type == typeof(DateTimeOffset)
        || type == typeof(TimeSpan)
        || type == typeof(Guid)
        || typeof(Delegate).IsAssignableFrom(type)
        || type.Namespace == typeof(ImmutableArray).Namespace
        || type.Namespace == typeof(FrozenSet).Namespace;

    // The compiler caches a lambda that captures nothing in a static field of a nested class named
    // <>c, whose single instance, <>9, holds no state. The cache is filled once with an equal delegate,
    // whichever run fills it.
    private static bool IsLambdaCache(FieldInfo field) =>
        field.DeclaringType is { Name: "<>c" } type
        && type.IsDefined(typeof(CompilerGeneratedAttribute))
        && (field is { Name: "<>9", IsInitOnly: true } || (field.Name.StartsWith("<>9__", StringComparison.Ordinal) && typeof(Delegate).IsAssignableFrom(field.FieldType)));
}
