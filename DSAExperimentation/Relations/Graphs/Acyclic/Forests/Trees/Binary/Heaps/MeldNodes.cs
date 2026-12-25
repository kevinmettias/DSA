namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// What the trees of the binary heaps are made of. The rank that one repair reads is a node of its own and not a field that
// every node carries: a skew heap is balanced by its unconditional swap, and a rank it never reads would be a promise it
// does not keep.
/// <summary>A node holding a value and two children, and nothing else.</summary>
/// <typeparam name="TElement">The element the node holds.</typeparam>
/// <param name="value">The element.</param>
public sealed class MeldNode<TElement>(TElement value) : BinaryNode<MeldNode<TElement>, TElement>(value);

/// <summary>A node that also keeps its null-path length, for a merge that repairs by rank.</summary>
/// <typeparam name="TElement">The element the node holds.</typeparam>
/// <param name="value">The element.</param>
public sealed class RankedMeldNode<TElement>(TElement value) : BinaryNode<RankedMeldNode<TElement>, TElement>(value)
{
    /// <summary>Gets or sets how many nodes the shortest way down to a missing child passes, this one included.</summary>
    public int Rank { get; set; } = 1;
}
