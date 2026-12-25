namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The right-to-left binary tree as one contract (program S; the owner's directive of 2026-12-08): a binary
// tree whose children enumerate right to left, the intersection of IBinaryTree and IRightToLeftTree. It adds
// no member. It exists as the substitution and experimentation boundary at which implementations of very
// different internal generality are interchangeable to a consumer and compared: a general positional graph
// configured as a right-to-left binary tree (topology, arity and order all configurable, bound here), a
// bounded tree with its arity and order configurable, and the dedicated RightToLeftBinaryTree with nothing
// configurable. Each declares the contract itself or through a configuration struct whose forwarding is part
// of that arm's cost (ARCHITECTURE 21.10).
//
// Law, both parents' together: a vertex's children view holds its right slot's child first, when there is
// one, and then its left slot's.
/// <summary>A binary tree whose children views enumerate each vertex's right child before its left.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TChildren">A vertex's children view, right child first.</typeparam>
/// <typeparam name="TSlots">A vertex's two positional slots.</typeparam>
public interface IRightToLeftBinaryTree<TVertex, TChildren, TSlots>
    : IBinaryTree<TVertex, TChildren, TSlots>, IRightToLeftTree<TVertex, TChildren>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
}
