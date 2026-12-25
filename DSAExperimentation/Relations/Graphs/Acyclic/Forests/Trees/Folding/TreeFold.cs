using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Cursors;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// Each shape comes in two forms: (root) folds with the algebra's default value, which is all a
// stateless algebra needs; (root, algebra) hands over an algebra carrying runtime values.
/// <summary>Folds a tree bottom-up, combining each node with its children's results.</summary>
public static class TreeFold
{
    // Defaults to recursive evaluation. Safe to override TStrategy with
    // IterativeFoldEvaluation only when TAlgebra is pure - see IFoldAlgebra.
    /// <summary>Folds a tree recursively with a default algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(root, default);

    // In the topology's own child order.
    /// <summary>Folds a tree recursively with a default algebra and the topology's own child order.</summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TAlgebra, TResult>(TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren, TAlgebra, TResult>(root);

    /// <summary>Folds a tree recursively with the given algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(TNode? root, TAlgebra algebra)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<
            TNode, TTopology, TChildren, TOrder, TOrderedChildren,
            RecursiveFoldEvaluation<TNode>, TAlgebra, TResult>(root, algebra);

    // In the topology's own child order.
    /// <summary>Folds a tree recursively with the given algebra and the topology's own child order.</summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TAlgebra, TResult>(TNode? root, TAlgebra algebra)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TAlgebra, TResult>(
            root, algebra);

    /// <summary>
    /// Folds a tree using <c>TStrategy</c> with a default algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TStrategy, TAlgebra, TResult>(
        TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TStrategy : struct, IFoldEvaluationStrategy<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TStrategy, TAlgebra, TResult>(root, default);

    // In the topology's own child order.
    /// <summary>
    /// Folds a tree using <c>TStrategy</c> with a default algebra and the topology's own child order.
    /// </summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TStrategy, TAlgebra, TResult>(
        TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TStrategy : struct, IFoldEvaluationStrategy<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TStrategy, TAlgebra, TResult>(
            root);

    /// <summary>
    /// Folds a tree using <c>TStrategy</c> with the given algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TStrategy, TAlgebra, TResult>(
        TNode? root, TAlgebra algebra)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TStrategy : struct, IFoldEvaluationStrategy<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => root is null
            ? algebra.Empty
            : Fold<
                StaticTreeSuccessors<TTopology, TNode, TChildren>, TNode, TChildren, TOrder, TOrderedChildren,
                TStrategy, TAlgebra, TResult>(default, root, algebra);

    // In the topology's own child order.
    /// <summary>
    /// Folds a tree using <c>TStrategy</c> with the given algebra and the topology's own child order.
    /// </summary>
    /// <param name="root">The root of the tree to fold, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TStrategy, TAlgebra, TResult>(
        TNode? root, TAlgebra algebra)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TStrategy : struct, IFoldEvaluationStrategy<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TStrategy, TAlgebra, TResult>(
            root, algebra);

    /// <summary>Folds a tree held as a topology value, with the given algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => TreeFoldRecursion.Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
            root, successors, algebra, new FoldStack<TResult>());

    // In the topology's own child order.
    /// <summary>Folds a tree held as a topology value, with the given algebra and the topology's own child order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => Fold<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, root, algebra);

    /// <summary>
    /// Folds a tree held as a topology value using <c>TStrategy</c>, with the given algebra and <c>TOrder</c>'s
    /// child order.
    /// </summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TStrategy, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TStrategy : struct, IFoldEvaluationStrategy<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => TStrategy.Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(successors, root, algebra);

    // In the topology's own child order.
    /// <summary>
    /// Folds a tree held as a topology value using <c>TStrategy</c>, with the given algebra and the topology's
    /// own child order.
    /// </summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TStrategy, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TStrategy : struct, IFoldEvaluationStrategy<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => Fold<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TStrategy, TAlgebra, TResult>(successors, root, algebra);

    // The workspace form (program S, S13): the result stack is the caller's, so repeated folds reuse it.
    /// <summary>
    /// Folds a tree held as a topology value on a caller's reusable workspace, with the given algebra and
    /// <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="workspace">The result stack the fold borrows and leaves as it found it.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="workspace"/> is null.</exception>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, FoldWorkspace<TResult> workspace)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        ArgumentNullException.ThrowIfNull(workspace);

        return TreeFoldRecursion.Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
            root, successors, algebra, workspace.Stack);
    }

    // In the topology's own child order.
    /// <summary>
    /// Folds a tree held as a topology value on a caller's reusable workspace, with the given algebra and the
    /// topology's own child order.
    /// </summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="workspace">The result stack the fold borrows and leaves as it found it.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="workspace"/> is null.</exception>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, FoldWorkspace<TResult> workspace)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => Fold<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, TAlgebra, TResult>(
            successors, root, algebra, workspace);

    // The cursor form (program S, S14): the tree walked over FoldIteration's explicit frames, each keeping its
    // place in a vertex's children with a frame cursor. A resumed or carried position reads a view whose index
    // read costs O(i) - a hashed trie's - in one pass per vertex, where Fold's recursion reads it rank by rank,
    // O(k^2) for k children; and a tree too deep for the call stack still folds. Children come in the order
    // the cursor gives them, which for every cursor C1 built is Get(0) to Get(Count - 1).
    /// <summary>
    /// Folds a tree held as a topology value without recursion, reading each vertex's children through a frame cursor.
    /// </summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult FoldByCursor<TSuccessors, TVertex, TChildren, TCursor, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => FoldIteration.Visit<TVertex, TSuccessors, TChildren, TCursor, UnmemoizedFold<TVertex, TResult>, TAlgebra, TResult>(
            root, successors, default, algebra, new FoldStack<TResult>());
}
