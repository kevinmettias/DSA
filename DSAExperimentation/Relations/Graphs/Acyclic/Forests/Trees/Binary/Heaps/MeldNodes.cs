namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// What a merging heap's tree is made of, and all of it the merge reads: a value and two named child
// positions. The rank one repair keeps is a refinement beside it rather than a field every node carries,
// because a skew heap's balance is its unconditional swap and a rank it never reads would be a promise it
// does not keep - which the plan asks for in as many words (Program Y, proof D).
//
// A node makes itself, because the heap that holds the merge has to make one for each element pushed and
// knows the node type only as a parameter. It is a static member of the contract for the same reason the
// priority order is: the heap needs it without an object to ask.
/// <summary>A node of a heap-ordered binary tree: a value and two children, either of which may be absent.</summary>
/// <typeparam name="TSelf">The node type itself, which its children are.</typeparam>
/// <typeparam name="TElement">The element the node holds.</typeparam>
public interface IMeldNode<TSelf, TElement>
    where TSelf : class, IMeldNode<TSelf, TElement>
{
    /// <summary>Makes a node holding one element and no children.</summary>
    /// <param name="value">The element.</param>
    /// <returns>The new node.</returns>
    static abstract TSelf Of(TElement value);

    /// <summary>The element this node holds.</summary>
    TElement Value { get; }

    /// <summary>The left child, or null where there is none.</summary>
    TSelf? Left { get; set; }

    /// <summary>The right child, or null where there is none.</summary>
    TSelf? Right { get; set; }
}

/// <summary>A node that also keeps its null-path length, for a merge that repairs by rank.</summary>
/// <typeparam name="TSelf">The node type itself, which its children are.</typeparam>
/// <typeparam name="TElement">The element the node holds.</typeparam>
public interface IRankedMeldNode<TSelf, TElement> : IMeldNode<TSelf, TElement>
    where TSelf : class, IRankedMeldNode<TSelf, TElement>
{
    /// <summary>The length of the shortest path from here to a missing child; 0 for a missing node.</summary>
    int Rank { get; set; }
}

/// <summary>A node holding a value and two children, and nothing else.</summary>
/// <typeparam name="TElement">The element the node holds.</typeparam>
/// <param name="value">The element.</param>
public sealed class MeldNode<TElement>(TElement value) : IMeldNode<MeldNode<TElement>, TElement>
{
    /// <inheritdoc/>
    public TElement Value { get; } = value;

    /// <inheritdoc/>
    public MeldNode<TElement>? Left { get; set; }

    /// <inheritdoc/>
    public MeldNode<TElement>? Right { get; set; }

    /// <inheritdoc/>
    public static MeldNode<TElement> Of(TElement value) => new(value);
}

/// <summary>A node holding a value, two children and the rank a merge repairs by.</summary>
/// <typeparam name="TElement">The element the node holds.</typeparam>
/// <param name="value">The element.</param>
public sealed class RankedMeldNode<TElement>(TElement value) : IRankedMeldNode<RankedMeldNode<TElement>, TElement>
{
    /// <inheritdoc/>
    public TElement Value { get; } = value;

    /// <inheritdoc/>
    public int Rank { get; set; }

    /// <inheritdoc/>
    public RankedMeldNode<TElement>? Left { get; set; }

    /// <inheritdoc/>
    public RankedMeldNode<TElement>? Right { get; set; }

    /// <inheritdoc/>
    public static RankedMeldNode<TElement> Of(TElement value) => new(value);
}
