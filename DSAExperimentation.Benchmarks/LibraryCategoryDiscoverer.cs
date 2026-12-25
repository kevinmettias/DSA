using System.Collections.Concurrent;
using System.Reflection;
using BenchmarkDotNet.Running;

namespace DSAExperimentation.Benchmarks;

// Categorises every benchmark without a [BenchmarkCategory] on any of them: an arm's categories
// are the folder its class sits in and every library namespace any arm of its class reaches, so
// `--anyCategories Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment` runs every benchmark that exercises a segment tree,
// and `--anyCategories StrategySwaps` runs the strategy-swap suites. The reach is the whole
// class's, not the arm's own, because BenchmarkDotNet filters arm by arm: categorised alone, the
// segment-tree arm would run without the BCL baseline it exists to be compared with. A tag written by hand on
// 1,100 classes would drift from the code the moment a solution changed primitive; this reads the
// relationship from the IL, so it cannot.
//
// Reach is followed through the benchmark, the solution tier and the library itself, so an arm
// that calls a solution that runs Dijkstra is also categorised by the heap Dijkstra uses.
// Constructing an object of one of those assemblies' types reaches all of that type's methods,
// because a design problem's arm calls its strategy through an interface the IL cannot see past.
// Every namespace prefix is a category of its own - DataStructures, DataStructures.Graph,
// Relations.Graphs.Grids - so a filter can be as broad or as narrow as the question.
//
// Categories BenchmarkDotNet's own discoverer finds, from [BenchmarkCategory], are kept.
internal sealed class LibraryCategoryDiscoverer : ICategoryDiscoverer
{
    private readonly ConcurrentDictionary<Type, SortedSet<string>> _classCategories = new();

    public static LibraryCategoryDiscoverer Instance { get; } = new();

    public string[] GetCategories(MethodInfo method)
    {
        var categories = new SortedSet<string>(DefaultCategoryDiscoverer.Instance.GetCategories(method), StringComparer.Ordinal);

        if (method.DeclaringType is { } benchmark)
        {
            categories.UnionWith(_classCategories.GetOrAdd(benchmark, CategoriesOfClass));
        }

        return [.. categories];
    }

    private static SortedSet<string> CategoriesOfClass(Type benchmark)
    {
        var categories = new SortedSet<string>(StringComparer.Ordinal);

        if (FolderOf(benchmark) is { } folder)
        {
            categories.Add(folder);
        }

        foreach (var arm in benchmark.GetMethods().Where(method => method.IsDefined(typeof(BenchmarkAttribute))))
        {
            foreach (var reachedNamespace in LibraryNamespacesReachedFrom(arm))
            {
                categories.UnionWith(PrefixesOf(reachedNamespace));
            }
        }

        return categories;
    }

    // DSAExperimentation.Benchmarks.ProblemSolutions -> ProblemSolutions; a class at the
    // project's root has no folder.
    private static string? FolderOf(Type benchmark)
    {
        var rootNamespace = typeof(LibraryCategoryDiscoverer).Namespace;
        var benchmarkNamespace = benchmark.Namespace;

        if (rootNamespace is null)
        {
            return null;
        }

        if (benchmarkNamespace is null)
        {
            return null;
        }

        if (!IsUnder(benchmarkNamespace, rootNamespace))
        {
            return null;
        }

        return benchmarkNamespace[(rootNamespace.Length + 1)..];
    }

    private static bool IsUnder(string benchmarkNamespace, string rootNamespace) =>
        benchmarkNamespace.StartsWith(rootNamespace + LibraryTiers.NamespaceSeparator, StringComparison.Ordinal);

    private static SortedSet<string> LibraryNamespacesReachedFrom(MethodInfo arm)
    {
        var reached = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var type in LibraryReach.LibraryTypesReachedFrom(arm))
        {
            if (LibraryTiers.NamespaceOf(type) is { } libraryNamespace)
            {
                reached.Add(libraryNamespace);
            }
        }

        return reached;
    }

    private static IEnumerable<string> PrefixesOf(string libraryNamespace)
    {
        for (var end = libraryNamespace.IndexOf(LibraryTiers.NamespaceSeparator);
            end > 0;
            end = libraryNamespace.IndexOf(LibraryTiers.NamespaceSeparator, end + 1))
        {
            yield return libraryNamespace[..end];
        }

        yield return libraryNamespace;
    }
}
