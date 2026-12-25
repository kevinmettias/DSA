using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The augmentation dimension of the composed search tree (program S, R6): each node keeps a summary of its subtree,
// Combine(Combine(left, Lift(value)), right), with Identity standing for an absent child. It has to be a monoid: a
// rotation regroups the in-order sequence without reordering it, so exactly an associative summary survives every
// rotation, and the identity lets a leaf be summarized like any node. Commutativity is not needed, since the
// sequence's order is kept. Like IMonoid, the witness is static and compiles into the tree's instantiation.
/// <summary>A summary each node of the composed search tree keeps of its subtree, combined in order.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TSummary">The summary type, a monoid under the witness.</typeparam>
public interface ISubtreeAugmentation<TValue, TSummary> : IMonoid<TSummary>
{
    /// <summary>Summarizes a single value, the node's own contribution between its two subtrees.</summary>
    /// <param name="value">The node's value.</param>
    /// <returns>The value's summary.</returns>
    static abstract TSummary Lift(TValue value);
}
