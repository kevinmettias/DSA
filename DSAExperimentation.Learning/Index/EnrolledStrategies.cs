using DSAExperimentation.LeetCode.Harness;

namespace DSAExperimentation.Learning.Index;

// The strategies the catalog harness enrolls, found by its own rule (ARCHITECTURE 17.13, 21.2): a
// solution class carrying [LeetCodeQuestion], and the strategy methods CatalogStrategy discovers on
// it. The index's strategy ends and its tests read this one discovery, so no list of strategies is
// kept by hand.
internal static class EnrolledStrategies
{
    internal static IReadOnlyList<Type> Solutions() => CatalogStrategy.EnrolledSolutions();

    internal static IReadOnlyList<string> NamesOf(Type solution) =>
        [.. CatalogStrategy.Of(solution).Select(strategy => strategy.Name)];
}
