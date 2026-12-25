namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The refinement rank and selection need (program S, R6): a summary from which the subtree's number of values can
// be read. It adds one reading and no other law, so a size can be one part of a richer summary - a size and a sum,
// say - and the order-statistic tree still descends by it.
/// <summary>An augmentation whose summary tells how many values its subtree holds.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TSummary">The summary type.</typeparam>
public interface ICountingAugmentation<TValue, TSummary> : ISubtreeAugmentation<TValue, TSummary>
{
    /// <summary>Reads how many values a subtree holds from its summary.</summary>
    /// <param name="summary">The subtree's summary; the identity for an absent subtree.</param>
    /// <returns>The number of values, zero for the identity.</returns>
    static abstract int CountOf(TSummary summary);
}
