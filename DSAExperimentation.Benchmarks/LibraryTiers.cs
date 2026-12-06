using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Benchmarks;

// The library tiers a relationship's end and a benchmark's categories may name (ARCHITECTURE 21.1,
// 21.4): the types under DataStructures, Algorithms, Mechanisms and Domain in the library assembly.
// The solution tier, the catalog and the harnesses are where a reach starts, not what it is looking
// for. The reach walk and the learning project's index both ask this one type which names count, so
// the two never disagree about what the library is.
internal static class LibraryTiers
{
    internal const string RepositoryPrefix = "DSAExperimentation.";

    // The character a namespace's segments are joined by, shared with the category discoverer's
    // prefix walk so one spelling of the separator exists in the project.
    internal const char NamespaceSeparator = '.';

    private static readonly string[] Tiers = ["DataStructures", "Algorithms", "Mechanisms", "Domain"];

    // Whether a type is one of the library's own: DSAExperimentation.DataStructures.Associative -> yes;
    // DSAExperimentation.LeetCode.Solutions.X -> no; System.Int32 -> no.
    internal static bool IsLibraryType(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        return type.Assembly == typeof(Reduce).Assembly && NamespaceOf(type) is not null;
    }

    // DSAExperimentation.DataStructures.Associative -> DataStructures.Associative; anything outside the library tiers
    // has none.
    internal static string? NamespaceOf(Type type)
    {
        var typeNamespace = type.Namespace;

        if (typeNamespace is null || !typeNamespace.StartsWith(RepositoryPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var relative = typeNamespace[RepositoryPrefix.Length..];

        return Tiers.Contains(relative.Split(NamespaceSeparator)[0]) ? relative : null;
    }
}
