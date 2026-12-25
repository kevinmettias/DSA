using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// How to *compute* a fold, not what it means. Interchangeable for every algebra that
// keeps IFoldAlgebra's one rule - a pure Combine - since the strategies differ only in
// the order they call it.
//
// The member is written on the successor chain (ARCHITECTURE.md §3.2): the tree arrives as an
// ITreeSuccessors value, so a strategy has one body whatever carries the tree. A caller holding a
// static ITreeTopology witness hands it default(StaticTreeSuccessors<...>), as TreeFold's strategy
// overloads and each strategy's own reference-node Evaluate do.
/// <summary>How a tree fold is computed; for a pure algebra every strategy gives the same result.</summary>
public interface IFoldEvaluationStrategy<TVertex>
    where TVertex : notnull
{
    /// <summary>Folds the tree under a root, combining each vertex once, after all of its children.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root of the tree to fold, never null.</param>
    /// <param name="algebra">
    /// The algebra to combine with, handed each vertex's child results in <c>TOrder</c>'s order.
    /// </param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    static abstract TResult Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>;
}
