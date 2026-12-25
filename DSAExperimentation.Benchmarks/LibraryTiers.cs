using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Benchmarks;

// The library types a relationship's end and a benchmark's categories may name (ARCHITECTURE 21.1,
// 21.4): every named type of the library assembly, under whichever family it sits. The assembly is
// asked rather than a list of families, because a family left out of a list disappears from the
// index without a word. The solution tier, the catalog and the harnesses are where a reach starts,
// not what it is looking for. The reach walk and the learning project's index both ask this one type
// which names count, so the two never disagree about what the library is.
internal static class LibraryTiers
{
    internal const string RepositoryPrefix = "DSAExperimentation.";

    // The character a namespace's segments are joined by, shared with the category discoverer's
    // prefix walk so one spelling of the separator exists in the project.
    internal const char NamespaceSeparator = '.';

    // Whether a type is one of the library's own: DSAExperimentation.DataStructures.Associative -> yes;
    // DSAExperimentation.LeetCode.Solutions.X -> no; System.Int32 -> no.
    internal static bool IsLibraryType(Type type) => NamespaceOf(type) is not null;

    // DSAExperimentation.DataStructures.Associative -> DataStructures.Associative; anything outside the library
    // assembly has none.
    internal static string? NamespaceOf(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (type.Assembly != typeof(Reduce).Assembly || type.Namespace is not { } typeNamespace)
        {
            return null;
        }

        var isUnderTheRoot = typeNamespace.StartsWith(RepositoryPrefix, StringComparison.Ordinal);

        return isUnderTheRoot ? typeNamespace[RepositoryPrefix.Length..] : null;
    }
}
