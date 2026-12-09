namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two rooted trees the lowest-common-ancestor experiment runs over (program S): a random recursive tree, each node
// hanging off a uniformly drawn earlier one, which is shallow; and a chain, each node the previous one's child, the
// deepest tree there is, where climbing pays for every level.
/// <summary>The shape of a rooted tree a workload is built over.</summary>
public enum RootedTreeShape
{
    /// <summary>Each node after the root hangs off a uniformly drawn earlier node.</summary>
    Random,

    /// <summary>Each node after the root hangs off the node before it.</summary>
    Chain,
}
