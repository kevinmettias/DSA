namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two union orders the disjoint-sets experiment runs (program S): random pairs, the typical case, and a chain
// that unites each element with the next - the order that builds a path when linking is naive and that every
// query then climbs.
/// <summary>The order in which a disjoint-sets workload unites its elements.</summary>
public enum UnionScript
{
    /// <summary>Random pairs, each followed by a random query.</summary>
    RandomPairs,

    /// <summary>Each element united with the next, each union followed by a query from element 0.</summary>
    Chain,
}
