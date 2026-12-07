using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// Proof of the multi-root Reduce.Graph overload: counting components needs one
// visited-set carried across several separate top-level walks - a node reached from
// an earlier root has to be skipped when it later turns up as its own root, or every
// node in a component gets double-counted as a component of its own. The single-root
// overloads can't express this, since each constructs its own guard fresh, internally,
// per call.
//
// The adjacency arrives as a TSuccessors value and the roots as a vertex universe, so a graph
// that carries its context or whose vertices are values reaches the same body; the static
// overloads hand it default(StaticGraphSuccessors<...>) and the universe is enumerated into the
// enumerable body. The vertex is TVertex : notnull, so the visited set is keyed by
// EqualityComparer<TVertex>.Default with no box.
/// <summary>Counts, or reduces one by one, the connected components of an undirected graph stored as symmetric adjacency.</summary>
public static class ConnectedComponents
{
    // TOrderStrategy generic rather than hardcoded to depth-first: which order
    // Reduce.Graph explores a component in never changes the count, so the choice
    // costs nothing either way - proof that the multi-root overload underneath is
    // already just as BFS-compatible as any other Reduce.Graph call.
    /// <summary>Counts the components holding the nodes, in <c>TOrder</c>'s child order.</summary>
    /// <param name="nodes">
    /// The nodes whose components are counted, each component once however many of them it holds.
    /// </param>
    /// <returns>The number of distinct components, 0 when there are no nodes.</returns>
    public static int Count<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        => CountCore<
            TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
            TOrderStrategy, HashVertexSet<TNode>>(default, nodes, new HashVertexSet<TNode>());

    // In the topology's own child order.
    /// <summary>Counts the components holding the nodes, in the topology's own child order.</summary>
    /// <param name="nodes">
    /// The nodes whose components are counted, each component once however many of them it holds.
    /// </param>
    /// <returns>The number of distinct components, 0 when there are no nodes.</returns>
    public static int Count<TNode, TTopology, TChildren, TOrderStrategy>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        => Count<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren, TOrderStrategy>(nodes);

    /// <summary>Counts the components of a graph's universe, in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>The number of distinct components, 0 when the universe is empty.</returns>
    public static int Count<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        => CountCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TOrderStrategy, HashVertexSet<TVertex>>(
            successors, Enumerate<TVertex, TVertices>(vertices), new HashVertexSet<TVertex>());

    // In the topology's own child order.
    /// <summary>Counts the components of a graph's universe, in the topology's own child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>The number of distinct components, 0 when the universe is empty.</returns>
    public static int Count<TSuccessors, TVertices, TVertex, TChildren, TOrderStrategy>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        => Count<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TOrderStrategy>(successors, vertices);

    // Each component reduced on its own, in the order the nodes first reach one: the walk Count
    // rides, with the caller's algebra in place of the no-op and every component starting from
    // the same seed - what a per-island area, total or flag needs. The seed is copied into each
    // walk, so a value seed keeps the components apart, and a seed holding a reference hands
    // every component the same object.
    /// <summary>Reduces every component the nodes reach, each from the same seed.</summary>
    /// <param name="nodes">The candidate roots, each starting a component unless an earlier walk reached it.</param>
    /// <param name="seed">The state each component's walk starts from.</param>
    /// <returns>Each component's reduced state, in the order its first node appears in <paramref name="nodes"/>.</returns>
    public static List<TState> ReduceEach<TNode, TTopology, TChildren, TOrderStrategy, TAlgebra, TState>(
        IEnumerable<TNode> nodes, TState seed)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => ReduceEachCore<
            TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrderStrategy, TAlgebra, TState>(
            default, nodes, seed);

    /// <summary>Reduces every component of a graph's universe, each from the same seed.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <param name="seed">The state each component's walk starts from.</param>
    /// <returns>Each component's reduced state, in universe order.</returns>
    public static List<TState> ReduceEach<TSuccessors, TVertices, TVertex, TChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertices vertices, TState seed)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => ReduceEachCore<TVertex, TSuccessors, TChildren, TOrderStrategy, TAlgebra, TState>(
            successors, Enumerate<TVertex, TVertices>(vertices), seed);

    // Over a dense universe the visited set shared by every walk is a PackedDenseVertexSet, one bit per
    // vertex, so counting the components of a large graph touches an eighth of the memory a bool per vertex
    // would and hashes nothing. A separate name: the IVertices universe overload already takes the same
    // arguments and keeps its weaker requirement.
    /// <summary>
    /// Counts the components of a graph's dense universe, sharing one bit-packed visited set across the walks,
    /// in <c>TOrder</c>'s child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <returns>How many components the universe falls into.</returns>
    public static int CountDense<TSuccessors, TVertices, TVertex, TChildren, TOrderStrategy>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        => CountCore<TVertex, TSuccessors, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, TOrderStrategy,
            PackedDenseVertexSet<TVertex, TVertices>>(
            successors, Enumerate<TVertex, TVertices>(vertices), new PackedDenseVertexSet<TVertex, TVertices>(vertices));

    // The caller's visited set (round 9, I2; the ledger's G5, option (a)), so one set serves the counts of
    // many graphs on one universe, a stamped set reset in O(1) between them. Its contract accumulates, as
    // Reduce.Graph's visited set does, which ARCHITECTURE.md's workspace rule allows when stated: a vertex
    // already in the set counts as walked by an earlier call, so its component is neither entered nor
    // counted; on return every vertex is in the set, until the caller clears it.
    /// <summary>
    /// Counts the components of a graph's universe not already walked, sharing the caller's visited set across
    /// the walks, in the topology's own child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">Every vertex, as the graph's universe.</param>
    /// <param name="visited">
    /// The vertices walked so far, which the walks extend: a component holding one of them is not counted, and on
    /// return every vertex of the universe is in it.
    /// </param>
    /// <returns>How many components the walks entered: the universe's components holding no vertex visited before.</returns>
    public static int Count<TSuccessors, TVertices, TVertex, TChildren, TOrderStrategy, TVisited>(
        TSuccessors successors, TVertices vertices, TVisited visited)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TVisited : struct, IVertexSet<TVertex>
        => CountCore<TVertex, TSuccessors, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, TOrderStrategy, TVisited>(
            successors, Enumerate<TVertex, TVertices>(vertices), visited);

    // The visited set shared by every walk is a vertex property map (TVisited): hashed for the general
    // overloads, bit-packed for CountDense, the caller's for the workspace overload.
    private static int CountCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TVisited>(
        TSuccessors successors, IEnumerable<TVertex> nodes, TVisited visited)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TVisited : struct, IVertexSet<TVertex>
    {
        var count = 0;

        foreach (var node in nodes)
        {
            if (visited.Contains(node))
            {
                continue;
            }

            Reduce.Graph<
                TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren,
                TOrderStrategy, NoOpReduceAlgebra<TVertex>, Unit, TVisited>(successors, node, default, visited);

            count++;
        }

        return count;
    }

    private static List<TState> ReduceEachCore<TVertex, TSuccessors, TChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, IEnumerable<TVertex> nodes, TState seed)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
    {
        var visited = new HashVertexSet<TVertex>();
        var states = new List<TState>();

        foreach (var node in nodes)
        {
            if (!visited.Contains(node))
            {
                var component = Reduce.Graph<TSuccessors, TVertex, TChildren, TOrderStrategy, TAlgebra, TState, HashVertexSet<TVertex>>(
                    successors, node, seed, visited);
                states.Add(component);
            }
        }

        return states;
    }

    // A universe's indices are its enumeration: one vertex per index below Count, in its order.
    private static IEnumerable<TVertex> Enumerate<TVertex, TVertices>(TVertices vertices)
        where TVertex : notnull
        where TVertices : struct, IVertices<TVertex>
    {
        for (var index = 0; index < vertices.Count; index++)
        {
            yield return vertices.VertexAt(index);
        }
    }

    // Marks a component's nodes as visited via the walk itself; the count comes
    // from how many times a fresh root was found above, not from anything this
    // algebra computes.
    private readonly struct NoOpReduceAlgebra<TNode> : IReduceAlgebra<TNode, Unit>
        where TNode : notnull
    {
        public static Unit Seed => default;
    }
}
