namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// A tree that promises its children enumerate right to left (program S; the owner's right-to-left binary
// tree, 2026-12-08). It is a structural guarantee of the tree, told apart from ReverseChildOrder, the policy
// an engine injects to walk any tree that way: a consumer constrained on this contract may take the first
// child it is given to be the rightmost, which no injected policy lets it assume of the tree itself.
//
// Law: a vertex's children view takes its children from the last position to the first.
/// <summary>A tree whose children views enumerate each vertex's children from the rightmost position to the leftmost.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TChildren">A vertex's children view, right to left.</typeparam>
public interface IRightToLeftTree<TVertex, TChildren> : ITreeSuccessors<TVertex, TChildren>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
{
}
