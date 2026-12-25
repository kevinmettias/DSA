namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The bridge from a slots witness to the tree tier: a vertex's successors are its slots seen through
// P2.4's compacting ChildSlotsChildren, slot 0 before slot 1, absent slots skipped. It is how the
// dedicated binary tree reaches the graph, DAG and tree algorithms through one adapter, and it is the
// dedicated derivation's successor value in phase 3's comparison.
//
// The tree promise is the structure's, not this adapter's: it adds no check, so it carries whichever
// realization the nodes behind the slots have (ARCHITECTURE.md §21.7) - validated for a
// BinaryTreeForm's slots (the form validated and copied its arrays), and the caller's precondition for
// a BinaryTreeNode, whether hand-wired or built by BinaryTreeForm.ToBinaryTreeNode (D15), whose Left
// and Right stay mutable.
/// <summary>A slots witness seen as a tree successor topology, through the compacting slot view.</summary>
/// <typeparam name="TVertex">The node type whose slots these are.</typeparam>
/// <typeparam name="TSlots">The slot witness of one vertex.</typeparam>
/// <typeparam name="TSource">Makes a vertex's slot witness.</typeparam>
/// <param name="source">The value that makes each vertex's slot view.</param>
public readonly struct SlotTreeSuccessors<TVertex, TSlots, TSource>(TSource source)
    : ITreeSuccessors<TVertex, ChildSlotsChildren<TVertex, TSlots>>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
{
    /// <inheritdoc/>
    public ChildSlotsChildren<TVertex, TSlots> Successors(TVertex vertex) => new(source.SlotsOf(vertex));
}
