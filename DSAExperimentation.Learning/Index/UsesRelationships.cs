using DSAExperimentation.Benchmarks;
using DSAExperimentation.LeetCode.Harness;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// What each enrolled strategy's own IL reaches in the library (ARCHITECTURE 21.4, Derived evidence):
// the walk LibraryCategoryDiscoverer categorises benchmarks by, started from the strategy itself
// rather than from the arm that calls it, and resolving the reached types rather than only their
// namespaces. A strategy that reaches nothing from the library still gets one row saying so, so
// "every enrolled strategy" is a fact the file states rather than an absence to infer.
internal static class UsesRelationships
{
    internal const string NoLibraryType = "(no library type)";

    internal const string Source = "IL reach through the solution tier";

    // One solution's strategies, for the index's walk to run per solution: each solution is
    // independent, so solutions are the unit the walk is parallelised over.
    internal static IEnumerable<IndexRow> OfSolution(Type solution)
    {
        foreach (var strategy in CatalogStrategy.Of(solution))
        {
            var from = StrategyIdentity.Of(solution, strategy.Name);
            var reached = LibraryReach.LibraryTypesReachedFrom(strategy.Method)
                .Select(DefinitionOf)
                .Where(type => type.FullName is not null)
                .Distinct()
                .ToList();

            if (reached.Count == 0)
            {
                yield return new IndexRow(new IndexEnds(from, NoLibraryType), RelationshipKind.Uses, EvidenceClass.Derived, Source);
                continue;
            }

            foreach (var type in reached)
            {
                yield return new IndexRow(new IndexEnds(from, TypeIdentity.Of(type)), RelationshipKind.Uses, EvidenceClass.Derived, Source);
            }
        }
    }

    // A closed library type is named by its definition: a row's identity is the type, not the
    // arguments one strategy happened to instantiate it with.
    private static Type DefinitionOf(Type type) => type.IsGenericType ? type.GetGenericTypeDefinition() : type;
}
