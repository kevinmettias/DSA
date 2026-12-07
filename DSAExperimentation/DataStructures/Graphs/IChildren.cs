namespace DSAExperimentation.DataStructures.Graphs;

// An indexable view over a node's children. Implementations are thin structs
// wrapping a concretely-typed backing collection (see ListChildren) - once
// JIT-specialized for a concrete TChildren, Count/Get resolve to direct,
// non-virtual calls all the way down to the backing storage. No interface
// dispatch, no boxing, unlike IReadOnlyList<TNode> - Get is a named lookup
// rather than an indexer precisely so this stays a non-collection contract.
// rather than an indexer precisely so this stays a non-collection contract.
//
// Get carries no complexity law, unlike IRandomAccessSequence's O(1) Get: a view may compute its child
// (a grid's popcount over its open steps) or walk to it (a hashed trie's rank fetch is O(n)).
/// <summary>An indexed view over one node's children.</summary>
public interface IChildren<TNode>
{
    /// <summary>The number of children the node has.</summary>
    int Count { get; }

    /// <summary>Returns the child at a 0-based position below <see cref="Count"/>.</summary>
    /// <param name="index">The position, from 0 to <see cref="Count"/> - 1.</param>
    /// <returns>The child at that position.</returns>
    TNode Get(int index);
}
