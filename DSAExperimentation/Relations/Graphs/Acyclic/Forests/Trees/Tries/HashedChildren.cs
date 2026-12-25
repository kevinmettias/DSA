using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// Children keyed by any character, in this repo's HashMap: the store a trie injects when its keys are
// drawn from no alphabet small enough to slot. A child is found in O(1) on average, the hash map's own
// caveat. The map keeps no letter order, but its children can still be enumerated, so a hashed trie
// has a tree-topology witness; a rank fetch walks the map and is O(n), and the order is the map's
// (the architecture review of 2026-12-04, its trie discussion). The walk reads the map's live view,
// so it copies nothing: until round 7 it read the Values snapshot, which copied every child on each
// fetch, so sweeping a node's children rank by rank allocated O(n^2).
/// <summary>A trie node's children keyed by any character, in a hash map.</summary>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
public readonly struct HashedChildren<TValue>
    : ILetteredTrieChildStore<HashedChildren<TValue>, TrieNode<HashedChildren<TValue>, TValue>, char>,
      IEnumeratedTrieChildStore<HashedChildren<TValue>, TrieNode<HashedChildren<TValue>, TValue>>
{
    private readonly HashMap<char, TrieNode<HashedChildren<TValue>, TValue>> _children;

    private HashedChildren(HashMap<char, TrieNode<HashedChildren<TValue>, TValue>> children) => _children = children;

    /// <summary>Gets how many children the node has.</summary>
    public int Count => _children.Count;

    /// <summary>
    /// Starts a one-pass sweep over the children, in the order <see cref="ChildOfRank"/> numbers them; adding or
    /// removing a child during the sweep ends it.
    /// </summary>
    /// <returns>A cursor at the first child.</returns>
    public HashedChildrenCursor<TValue> Sweep() => new(_children.LiveEntries.GetEnumerator());

    /// <summary>The position before the first child, for a walk that stores its place and resumes it (C1).</summary>
    /// <returns>A position <see cref="TryNext"/> moves through the children in <see cref="ChildOfRank"/>'s order.</returns>
    public HashMapPosition Start() => _children.StartPosition();

    /// <summary>Moves a stored position to the next child; adding or removing a child since it started throws.</summary>
    /// <param name="position">The position, advanced in place.</param>
    /// <param name="child">The next child, or null when none is left.</param>
    /// <returns>True while a child remains.</returns>
    public bool TryNext(ref HashMapPosition position, out TrieNode<HashedChildren<TValue>, TValue> child) =>
        _children.TryAdvance(ref position, out _, out child);

    /// <summary>Fetches the child of a given rank in the map's enumeration order, walking the map.</summary>
    /// <param name="rank">The child's rank, from 0 below <see cref="Count"/>.</param>
    /// <returns>The child of that rank.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rank"/> is not below the child count.</exception>
    public TrieNode<HashedChildren<TValue>, TValue> ChildOfRank(int rank)
    {
        var index = 0;
        foreach (var (_, child) in _children.LiveEntries)
        {
            if (index == rank)
            {
                return child;
            }

            index++;
        }

        throw new ArgumentOutOfRangeException(nameof(rank), rank, "The rank must be below the child count.");
    }

    /// <inheritdoc/>
    public static HashedChildren<TValue> Empty() => new(new HashMap<char, TrieNode<HashedChildren<TValue>, TValue>>());

    /// <inheritdoc/>
    public TrieNode<HashedChildren<TValue>, TValue>? ChildFor(char key)
    {
        if (!_children.TryGetValue(key, out var child))
        {
            return null;
        }

        return child;
    }

    /// <inheritdoc/>
    public TrieNode<HashedChildren<TValue>, TValue> GetOrAddChildFor(char key)
    {
        if (_children.TryGetValue(key, out var child))
        {
            return child;
        }

        var added = new TrieNode<HashedChildren<TValue>, TValue>();
        _children.Set(key, added);

        return added;
    }
}
