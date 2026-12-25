namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The review's trie change (the architecture review of 2026-12-04, its trie discussion) separates
// three capabilities a store may have: child lookup by label, child enumeration, and sorted
// enumeration. Enumeration is IEnumeratedTrieChildStore's; this is the sorted one, and it is separate
// because a store can enumerate without its order being the letters' - the hashed stores do. A
// traversal that promises alphabetic order asks for this contract and gets the letter of each rank;
// a store with slot or digit layout that already orders children answers it in O(1) or O(rank).
/// <summary>A trie child store whose rank order is the letters' order, so a rank's letter can be read.</summary>
/// <typeparam name="TSelf">The store type itself.</typeparam>
/// <typeparam name="TNode">The node class the store's children are.</typeparam>
/// <typeparam name="TLetter">The letter labelling each edge, as the store names it.</typeparam>
public interface ISortedTrieChildStore<TSelf, TNode, TLetter> : IEnumeratedTrieChildStore<TSelf, TNode>
    where TSelf : struct, ISortedTrieChildStore<TSelf, TNode, TLetter>
    where TNode : class
{
    /// <summary>Finds the letter on the edge to the child of a given rank.</summary>
    /// <param name="rank">The child's rank, from 0 below <see cref="IEnumeratedTrieChildStore{TSelf, TNode}.Count"/>.</param>
    /// <returns>The letter labelling the edge to that child.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rank"/> is not below the child count.</exception>
    TLetter LetterOfRank(int rank);
}
