using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs.Dags;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Folding;

// The trusted counterpart to CheckedFold: IDagTopology already promises acyclicity,
// so there's nothing to defend against - no inProgress tracking, no cycle check, just
// memoization for the (still real, still expected) case of a shared descendant. That
// is the whole difference from the other tiers, and it is the policy this entry point
// hands FoldRecursion: MemoizedFold, over a hashed memo or, given a dense universe, an
// array one. If the promise turns out to be false, this
// stack-overflows or hangs, the same way RecursiveFoldEvaluation would on a non-tree
// ITreeTopology - CheckedFold is the checked fallback for when you can't vouch for
// acyclicity yourself.
//
// Evaluation is a dimension of its own (program S, S10): FoldIteratively runs the same policy over
// FoldIteration, the recursion's walk with an explicit frame stack, so a DAG too deep for the call stack
// still folds - the same TryRecall, TryOpen, Combine and Close sequence, the same result, each vertex
// combined once.
/// <summary>Folds a graph its topology promises is acyclic, combining a shared descendant only once.</summary>
public static class DagFold
{
    /// <summary>Folds a DAG with a default algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TNode? root)
        where TNode : class
        where TTopology : struct, IDagTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(root, default);

    // In the topology's own child order.
    /// <summary>Folds a DAG with a default algebra and the topology's own child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TAlgebra, TResult>(
        TNode? root)
        where TNode : class
        where TTopology : struct, IDagTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren, TAlgebra, TResult>(root);

    /// <summary>Folds a DAG with the given algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TNode? root, TAlgebra algebra)
        where TNode : class
        where TTopology : struct, IDagTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => root is null
            ? algebra.Empty
            : FoldRecursion.Visit<
                TNode, StaticDagSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
                MemoizedFold<TNode, TResult, HashVertexMap<TNode, TResult>>, TAlgebra, TResult>(
                root, default, new MemoizedFold<TNode, TResult, HashVertexMap<TNode, TResult>>(new()), algebra, new FoldStack<TResult>());

    // In the topology's own child order.
    /// <summary>Folds a DAG with the given algebra and the topology's own child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <returns>The folded result, or the algebra's Empty when <paramref name="root"/> is null.</returns>
    public static TResult Fold<TNode, TTopology, TChildren, TAlgebra, TResult>(
        TNode? root, TAlgebra algebra)
        where TNode : class
        where TTopology : struct, IDagTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Fold<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TAlgebra, TResult>(
            root, algebra);

    /// <summary>Folds a DAG held as a topology value, with the given algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => FoldRecursion.Visit<
            TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, MemoizedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>>, TAlgebra, TResult>(
            root, successors, new MemoizedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>>(new()), algebra, new FoldStack<TResult>());

    // In the topology's own child order.
    /// <summary>Folds a DAG held as a topology value, with the given algebra and the topology's own child order.</summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => Fold<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, root, algebra);

    // The memo is the policy's property map; over a dense universe it is a DenseVertexMap, one array
    // slot per vertex and no hash, the same shape Reduce's universe overloads give the visited set.
    /// <summary>
    /// Folds a DAG over a dense universe, memoizing each vertex's result in its own array slot, with the given
    /// algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the fold can reach.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertices vertices, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => FoldRecursion.Visit<
            TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren,
            MemoizedFold<TVertex, TResult, DenseVertexMap<TVertex, TResult, TVertices>>, TAlgebra, TResult>(
            root, successors,
            new MemoizedFold<TVertex, TResult, DenseVertexMap<TVertex, TResult, TVertices>>(
                new DenseVertexMap<TVertex, TResult, TVertices>(vertices)),
            algebra, new FoldStack<TResult>());

    // In the topology's own child order.
    /// <summary>
    /// Folds a DAG over a dense universe, memoizing each vertex's result in its own array slot, with the given
    /// algebra and the topology's own child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the fold can reach.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    public static TResult Fold<TSuccessors, TVertices, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertices vertices, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => Fold<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, vertices, root, algebra);

    /// <summary>
    /// Folds a DAG held as a topology value without recursion, so a deep DAG cannot overflow the stack, with the given
    /// algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>, what <c>Fold</c> returns.</returns>
    public static TResult FoldIteratively<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => FoldIteration.Visit<
            TVertex, TSuccessors, TChildren, OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>, MemoizedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>>, TAlgebra, TResult>(
            root, successors, new MemoizedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>>(new()), algebra, new FoldStack<TResult>());

    // In the topology's own child order.
    /// <summary>
    /// Folds a DAG held as a topology value without recursion, so a deep DAG cannot overflow the stack, with the given
    /// algebra and the topology's own child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>, what <c>Fold</c> returns.</returns>
    public static TResult FoldIteratively<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => FoldIteratively<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, root, algebra);

    /// <summary>
    /// Folds a DAG over a dense universe without recursion, memoizing each vertex's result in its own array slot, with
    /// the given algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the fold can reach.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>, what <c>Fold</c> returns.</returns>
    public static TResult FoldIteratively<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertices vertices, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => FoldIteration.Visit<
            TVertex, TSuccessors, TChildren, OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>,
            MemoizedFold<TVertex, TResult, DenseVertexMap<TVertex, TResult, TVertices>>, TAlgebra, TResult>(
            root, successors,
            new MemoizedFold<TVertex, TResult, DenseVertexMap<TVertex, TResult, TVertices>>(
                new DenseVertexMap<TVertex, TResult, TVertices>(vertices)),
            algebra, new FoldStack<TResult>());

    // In the topology's own child order.
    /// <summary>
    /// Folds a DAG over a dense universe without recursion, memoizing each vertex's result in its own array slot, with
    /// the given algebra and the topology's own child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the fold can reach.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <returns>The folded result for <paramref name="root"/>, what <c>Fold</c> returns.</returns>
    public static TResult FoldIteratively<TSuccessors, TVertices, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertices vertices, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => FoldIteratively<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, vertices, root, algebra);

    // The workspace form (program S, S13): the memo and the result stack are the caller's. The memo is presumed
    // empty - a stamped map clears in O(1) between folds - and on return holds every reached vertex's result,
    // so each sub-DAG's fold is readable as well as the root's.
    /// <summary>
    /// Folds a DAG held as a topology value into a caller's memo on a caller's reusable workspace, with the given
    /// algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="memo">A map with no value set, which the fold fills with every reached vertex's result.</param>
    /// <param name="workspace">The result stack the fold borrows and leaves as it found it.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="workspace"/> is null.</exception>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TMemo, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, TMemo memo, FoldWorkspace<TResult> workspace)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TMemo : struct, IVertexMap<TVertex, TResult>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        ArgumentNullException.ThrowIfNull(workspace);

        return FoldRecursion.Visit<
            TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, MemoizedFold<TVertex, TResult, TMemo>, TAlgebra, TResult>(
            root, successors, new MemoizedFold<TVertex, TResult, TMemo>(memo), algebra, workspace.Stack);
    }

    // In the topology's own child order.
    /// <summary>
    /// Folds a DAG held as a topology value into a caller's memo on a caller's reusable workspace, with the given
    /// algebra and the topology's own child order.
    /// </summary>
    /// <param name="successors">The DAG's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="memo">A map with no value set, which the fold fills with every reached vertex's result.</param>
    /// <param name="workspace">The result stack the fold borrows and leaves as it found it.</param>
    /// <returns>The folded result for <paramref name="root"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="workspace"/> is null.</exception>
    public static TResult Fold<TSuccessors, TVertex, TChildren, TMemo, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, TMemo memo, FoldWorkspace<TResult> workspace)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TMemo : struct, IVertexMap<TVertex, TResult>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => Fold<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, TMemo, TAlgebra, TResult>(
            successors, root, algebra, memo, workspace);
}
