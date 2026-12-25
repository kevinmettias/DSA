namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Any binary representation configured as a right-to-left binary tree (program S; the binary-tree-general arm):
// the topology a tree and the arity two, both already the representation's - it reaches its vertices only
// through a binary slots source - while the representation stays open and the order is bound to
// ReverseChildOrder over SlotTreeAsBinaryTree's left-before-right children. One generic struct covers every slots
// source: linked BinaryTreeNodes, the arena BinaryTreeForm, any other. Against the dedicated arm it keeps the
// slot view, the compacting children view over it and the reversing view over that; against the tree-general
// bounded arm it drops the arity witness, since binary is the representation's shape, not a parameter. C# cannot
// make SlotTreeAsBinaryTree implement IRightToLeftBinaryTree for one order alone, so this struct declares the
// contract and forwards; the forwarding is part of the arm's cost (ARCHITECTURE 21.10). The tree promise is the
// representation's, as SlotTreeSuccessors states: validated for a BinaryTreeForm's slots (whose copy the form
// validated at construction), and the caller's precondition for BinaryTreeNode nodes, hand-wired or built by
// BinaryTreeForm.ToBinaryTreeNode.
/// <summary>A binary tree reached through any slots source, whose children enumerate right to left.</summary>
/// <typeparam name="TVertex">The vertex type the source reaches.</typeparam>
/// <typeparam name="TSlots">A vertex's two slots.</typeparam>
/// <typeparam name="TSource">The representation's slots source.</typeparam>
/// <param name="source">The slots source.</param>
public readonly struct SlotTreeAsRightToLeftBinaryTree<TVertex, TSlots, TSource>(TSource source)
    : IRightToLeftBinaryTree<TVertex, ReversedChildren<TVertex, ChildSlotsChildren<TVertex, TSlots>>, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
{
    private readonly SlotTreeAsBinaryTree<TVertex, TSlots, TSource> _tree = new(source);

    /// <inheritdoc/>
    public ReversedChildren<TVertex, ChildSlotsChildren<TVertex, TSlots>> Successors(TVertex vertex) =>
        ReverseChildOrder<TVertex, ChildSlotsChildren<TVertex, TSlots>>.Apply(_tree.Successors(vertex));

    /// <inheritdoc/>
    public TSlots SlotsOf(TVertex vertex) => _tree.SlotsOf(vertex);
}
