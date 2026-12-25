namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The balance dimension of the composed search tree (program S, R6). A policy owns three things: the balance
// word of a fresh leaf; the repair of a subtree one of whose children has just changed; and the removal of a
// found node. Removal is the policy's because strategies preserve different things: AVL splices the successor
// into the node's place and repairs the path, while the treap merges the node's children by priority - splicing
// would keep heap order but pair the successor's value with a priority known to be smaller than its own, which
// the treap's expected-depth argument does not cover. The policy never rotates by itself: it asks the rotator,
// which refreshes what it rewires. A policy is a struct type argument, so its members compile into the tree.
/// <summary>A balance policy of the composed search tree: fresh words, repair after a change, and removal.</summary>
public interface ISearchTreeBalance
{
    /// <summary>Gives the balance word of a leaf about to be added.</summary>
    /// <returns>The word, such as a height of one or a random priority.</returns>
    int Fresh();

    /// <summary>Recomputes a node's balance word from its children's, for a policy whose word depends on them.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <typeparam name="TSummary">The summary type.</typeparam>
    /// <param name="node">The node, whose children's words are current.</param>
    void RefreshWord<TValue, TSummary>(SearchTreeNode<TValue, TSummary> node);

    /// <summary>Restores the policy's invariant at a refreshed node one of whose children has just changed.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <typeparam name="TSummary">The summary type.</typeparam>
    /// <typeparam name="TRotator">The engine's rotator.</typeparam>
    /// <param name="node">The node, refreshed after its child changed.</param>
    /// <param name="rotator">The rotations and refresh the engine lends.</param>
    /// <returns>The subtree's root after the repair.</returns>
    SearchTreeNode<TValue, TSummary> Repair<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary>;

    /// <summary>Removes a found node, returning the subtree that takes its place.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <typeparam name="TSummary">The summary type.</typeparam>
    /// <typeparam name="TRotator">The engine's rotator.</typeparam>
    /// <param name="node">The node holding the value being removed.</param>
    /// <param name="rotator">The rotations and refresh the engine lends.</param>
    /// <returns>The subtree in the node's place, every node in it refreshed and repaired; null when it is empty.</returns>
    SearchTreeNode<TValue, TSummary>? Remove<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary>;
}
