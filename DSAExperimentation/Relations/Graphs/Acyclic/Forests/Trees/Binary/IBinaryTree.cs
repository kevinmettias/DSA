namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// A tree whose every vertex holds at most two children in positional slots (program S; the owner's
// right-to-left binary tree, 2026-12-08): the tree's successors and each vertex's binary slots in one
// contract. It is the intersection of ITreeSuccessors and IBinaryChildSlotsSource named as a substitution
// boundary - the boundary a binary-tree consumer is written against, and against which a general graph
// configured binary, a tree with its arity left open and a dedicated binary tree are verified and compared.
//
// Law: a vertex's children view enumerates exactly the children its two slots hold, each once. The order is
// not fixed here; IRightToLeftBinaryTree fixes it.
/// <summary>A tree whose vertices hold at most two children, by position.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TChildren">A vertex's children view.</typeparam>
/// <typeparam name="TSlots">A vertex's two positional slots.</typeparam>
public interface IBinaryTree<TVertex, TChildren, TSlots>
    : ITreeSuccessors<TVertex, TChildren>, IBinaryChildSlotsSource<TVertex, TSlots>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
}
