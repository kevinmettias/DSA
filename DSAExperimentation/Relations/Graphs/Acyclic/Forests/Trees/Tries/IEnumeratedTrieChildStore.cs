namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The review's trie change (the architecture review of 2026-12-04, its trie discussion): a store's
// children can be enumerated by rank, and that capability is separate from whether the enumeration is
// in the letters' alphabetical order. A tree engine sweeps Get(0) to Get(Count - 1) and needs only
// the enumeration; a traversal that promises alphabetic order is the store's own extra promise.
//
// The rank order is the store's: an alphabet's or a bit trie's slot order is its letters', while a
// hashed store's is its map's. A rank needs no letter type, so this extends the letter-free store
// contract, and an engine walks the nodes of a word trie, a bit trie and a hashed trie alike.
//
// A store answers ChildOfRank in its own cost: slot-backed stores are O(1), while the hashed stores
// walk their map and are O(n) per fetch - the review notes that an allocation-free hash enumeration
// would need its own contract, which is not built here because no consumer has needed it yet.
/// <summary>A trie child store whose children can be enumerated by rank, in the store's own order.</summary>
/// <typeparam name="TSelf">The store type itself.</typeparam>
/// <typeparam name="TNode">The node class the store's children are.</typeparam>
public interface IEnumeratedTrieChildStore<TSelf, TNode> : ITrieChildStore<TSelf, TNode>
    where TSelf : struct, IEnumeratedTrieChildStore<TSelf, TNode>
    where TNode : class
{
    /// <summary>Gets how many children the node has.</summary>
    int Count { get; }

    /// <summary>Fetches the child of a given rank in the store's enumeration order.</summary>
    /// <param name="rank">The child's rank, from 0 below <see cref="Count"/>.</param>
    /// <returns>The child of that rank.</returns>
    TNode ChildOfRank(int rank);
}
