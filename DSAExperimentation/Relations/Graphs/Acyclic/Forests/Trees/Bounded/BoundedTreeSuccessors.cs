namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A bounded tree as tree successors, its children in the order an injected policy gives (program S): the order
// dimension left open, as the arity is by the tree's own type argument. NaturalChildOrder enumerates by
// position, ReverseChildOrder from the last position to the first.
// Realization (ARCHITECTURE.md §21.7): validated through the wrapped BoundedTree's construction check,
// which lasts because the tree exposes no mutation; this adapter adds no check of its own.
/// <summary>A bounded tree's successors, its children ordered by a policy.</summary>
/// <typeparam name="TArity">The number of child positions per vertex.</typeparam>
/// <typeparam name="TOrder">The order the children are enumerated in.</typeparam>
/// <typeparam name="TOrdered">The ordered children view.</typeparam>
/// <param name="tree">The tree.</param>
public readonly struct BoundedTreeSuccessors<TArity, TOrder, TOrdered>(BoundedTree<TArity> tree) : ITreeSuccessors<int, TOrdered>
    where TArity : struct, IArity
    where TOrder : IChildOrder<int, BoundedTreeChildren<TArity>, TOrdered>
    where TOrdered : struct, IChildren<int>
{
    /// <inheritdoc/>
    public TOrdered Successors(int vertex) => TOrder.Apply(new BoundedTreeChildren<TArity>(tree, vertex));
}
