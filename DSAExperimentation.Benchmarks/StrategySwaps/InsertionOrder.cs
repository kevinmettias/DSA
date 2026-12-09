namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two orders the ordered-set experiment inserts values in (program S): at random, the typical case, and ascending,
// the order that builds an unbalanced search tree into a list and makes every sorted-array insertion an append.
/// <summary>The order in which an ordered-set workload inserts its values.</summary>
public enum InsertionOrder
{
    /// <summary>Each value drawn at random.</summary>
    Random,

    /// <summary>Each value one more than the last.</summary>
    Ascending,
}
