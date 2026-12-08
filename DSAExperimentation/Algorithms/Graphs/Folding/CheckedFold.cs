using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Folding;

// Fold generalized to an untrusted IGraphTopology: memoizes each node's result (so a
// shared descendant is combined once, not once per incoming path) and detects true
// cycles - a node still on the current recursion path being reached again. A cycle is
// this fold's own reason to exist rather than a caller bug (see IFoldAlgebra's
// purity/well-foundedness note) - the caller reached for IGraphTopology specifically
// because it couldn't vouch for acyclicity itself, so TryFold reports a cycle as
// false rather than throwing. No throwing Fold convenience: whether the structure is
// cyclic is exactly the thing an external caller reached for this type to find out,
// so it can't be presumed away the way an empty-container check can - TryFold is the
// only public surface for it. See DagFold for the trusted counterpart that skips the
// cycle defense entirely once IDagTopology promises it's unnecessary.
//
// The recursion itself is FoldRecursion's, shared with the DAG tier; what
// makes this the graph tier is the policy it hands that recursion, CycleCheckedFold.
// A cycle aborts the walk at once - no later sibling is visited and nothing on the
// cyclic path is combined - and the result is meaningful only when TryFold returns true,
// the TryGetValue/TryParse out-parameter convention.
//
// TryFoldIteratively (program S, S10) runs the same policy over FoldIteration, the recursion's walk with
// an explicit frame stack, so a graph too deep for the call stack is still folded or found cyclic. No
// topological sort is needed after all: reverse breadth-first discovery, IterativeFoldEvaluation's order,
// is a valid combine order only for trees, since a DAG edge can skip levels, but the frame stack replays
// the depth-first post-order, which is one - and meets a cycle exactly where the recursion would.
/// <summary>Folds a possibly cyclic graph, combining shared nodes once and failing on a cycle.</summary>
public static class CheckedFold
{
    /// <summary>Tries to fold a graph with a default algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <param name="result">
    /// The folded result, the algebra's Empty for a null root; valid only when this returns true.
    /// </param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TNode? root, out TResult result)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => TryFold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(root, default, out result);

    // In the topology's own child order.
    /// <summary>Tries to fold a graph with a default algebra and the topology's own child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <param name="result">
    /// The folded result, the algebra's Empty for a null root; valid only when this returns true.
    /// </param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TNode, TTopology, TChildren, TAlgebra, TResult>(
        TNode? root, out TResult result)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => TryFold<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TAlgebra, TResult>(
            root, out result);

    /// <summary>Tries to fold a graph with the given algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <param name="result">
    /// The folded result, the algebra's Empty for a null root; valid only when this returns true.
    /// </param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TNode? root, TAlgebra algebra, out TResult result)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
    {
        if (root is null)
        {
            result = algebra.Empty;
            return true;
        }

        var memo = new CycleCheckedFold<TNode, TResult, HashVertexMap<TNode, TResult>, HashVertexSet<TNode>>(new(), new());

        result = FoldRecursion.Visit<
            TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
            CycleCheckedFold<TNode, TResult, HashVertexMap<TNode, TResult>, HashVertexSet<TNode>>, TAlgebra, TResult>(
            root, default, memo, algebra, new FoldStack<TResult>());

        return !memo.Aborted;
    }

    // In the topology's own child order.
    /// <summary>Tries to fold a graph with the given algebra and the topology's own child order.</summary>
    /// <param name="root">The node to fold from, which may be null.</param>
    /// <param name="algebra">The algebra that combines each node with its children's results.</param>
    /// <param name="result">
    /// The folded result, the algebra's Empty for a null root; valid only when this returns true.
    /// </param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TNode, TTopology, TChildren, TAlgebra, TResult>(
        TNode? root, TAlgebra algebra, out TResult result)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => TryFold<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TAlgebra, TResult>(
            root, algebra, out result);

    /// <summary>Tries to fold a graph held as a topology value, with the given algebra and <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="result">The folded result; valid only when this returns true.</param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, out TResult result)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var memo = new CycleCheckedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>, HashVertexSet<TVertex>>(new(), new());

        result = FoldRecursion.Visit<
            TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, CycleCheckedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>, HashVertexSet<TVertex>>, TAlgebra, TResult>(
            root, successors, memo, algebra, new FoldStack<TResult>());

        return !memo.Aborted;
    }

    // In the topology's own child order.
    /// <summary>Tries to fold a graph held as a topology value, with the given algebra and the topology's own child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="result">The folded result; valid only when this returns true.</param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, out TResult result)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => TryFold<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, root, algebra, out result);

    // The memo and the recursion path are the policy's property maps; over a dense universe they are a
    // DenseVertexMap and a DenseVertexSet, one array slot per vertex and no hash, as DagFold's universe
    // overloads and Reduce's give their own state.
    /// <summary>
    /// Tries to fold a graph over a dense universe, keeping the memo and the recursion path in arrays indexed by
    /// the universe, with the given algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the fold can reach.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="result">The folded result; valid only when this returns true.</param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertices vertices, TVertex root, TAlgebra algebra, out TResult result)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var memo = new CycleCheckedFold<TVertex, TResult, DenseVertexMap<TVertex, TResult, TVertices>, DenseVertexSet<TVertex, TVertices>>(
            new DenseVertexMap<TVertex, TResult, TVertices>(vertices), new DenseVertexSet<TVertex, TVertices>(vertices));

        result = FoldRecursion.Visit<
            TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren,
            CycleCheckedFold<TVertex, TResult, DenseVertexMap<TVertex, TResult, TVertices>, DenseVertexSet<TVertex, TVertices>>,
            TAlgebra, TResult>(
            root, successors, memo, algebra, new FoldStack<TResult>());

        return !memo.Aborted;
    }

    // In the topology's own child order.
    /// <summary>
    /// Tries to fold a graph over a dense universe, keeping the memo and the recursion path in arrays indexed by
    /// the universe, with the given algebra and the topology's own child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the fold can reach.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="result">The folded result; valid only when this returns true.</param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFold<TSuccessors, TVertices, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertices vertices, TVertex root, TAlgebra algebra, out TResult result)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => TryFold<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, vertices, root, algebra, out result);

    /// <summary>
    /// Tries to fold a graph held as a topology value without recursion, so a deep graph cannot overflow the stack,
    /// with the given algebra and <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="result">The folded result, what <c>TryFold</c> gives; valid only when this returns true.</param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFoldIteratively<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, out TResult result)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var memo = new CycleCheckedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>, HashVertexSet<TVertex>>(new(), new());

        result = FoldIteration.Visit<
            TVertex, TSuccessors, TChildren, OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>, CycleCheckedFold<TVertex, TResult, HashVertexMap<TVertex, TResult>, HashVertexSet<TVertex>>, TAlgebra, TResult>(
            root, successors, memo, algebra, new FoldStack<TResult>());

        return !memo.Aborted;
    }

    // In the topology's own child order.
    /// <summary>
    /// Tries to fold a graph held as a topology value without recursion, so a deep graph cannot overflow the stack,
    /// with the given algebra and the topology's own child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to fold from, which is always visited.</param>
    /// <param name="algebra">The algebra that combines each vertex with its children's results.</param>
    /// <param name="result">The folded result, what <c>TryFold</c> gives; valid only when this returns true.</param>
    /// <returns>False when a cycle is reachable from <paramref name="root"/>; true otherwise.</returns>
    public static bool TryFoldIteratively<TSuccessors, TVertex, TChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra, out TResult result)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => TryFoldIteratively<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TAlgebra, TResult>(successors, root, algebra, out result);
}
