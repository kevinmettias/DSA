using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// Tarjan's algorithm: one recursive DFS pass assigns each node a discovery index and a
// low-link value (the lowest discovery index reachable from it via tree edges plus at most
// one back edge), and a node whose low-link never drops below its own discovery index is the
// root of a strongly connected component - everything still on the call stack above it
// belongs to that same component. Needs only ISuccessors, not a DAG promise - the whole point
// is finding the cycles a DAG promise would rule out.
//
// TarjanState.DiscoveryIndex.Count doubles as the running discovery counter (index assigned =
// count before insertion), so no separate mutable counter needs threading through the
// recursion. The five pieces of per-call mutable state are bundled into one record and passed
// by reference rather than as five separate parameters - the move CycleCheckedFold makes for
// the fold's two scratch structures (completed, inProgress), and the one this gate's own
// check-parameter-count limit forces here once a fifth and sixth piece of state (onStack,
// callStack, components) join discoveryIndex/lowLink.
//
// Real C# recursion, not an explicit stack, matching DepthFirstWalk.cs's engine and
// CheckedFold.cs's own "deliberately recursive-only" precedent: DepthFirstWalk's
// IVisitGuard/IReduceAlgebra engine can't be reused here regardless, since it has no
// per-child-result callback and this needs to fold a child's low-link into its parent's
// immediately after that child's recursive call returns. The SCC-accumulation stack is a
// plain BCL Stack<TVertex>, not this repo's own DataStructures/Sequences/Deques/Stacks - that type is reserved
// for substituting the literal call stack of an iterative traversal (DepthFirstSearch.cs's
// only use of it), and recursion already provides that here; this stack is just
// Operations-internal bookkeeping, the same bucket CycleCheckedFold's HashSet/Dictionary occupy.
//
// The adjacency arrives as a TSuccessors value and the roots as a vertex universe, so a graph
// that carries its context or whose vertices are values reaches the same body; the static
// overloads hand it default(StaticGraphSuccessors<...>). The identity the drain compares and the
// dictionaries key on is EqualityComparer<TVertex>.Default - a class vertex still gets reference
// identity unless it overrides Equals, and a value vertex gets value identity with no box.
//
// Unenforced precondition, the same self-discovering shape ConnectedComponents.Count relies
// on (undocumented there, stated explicitly here): nodes must include a representative from
// every component not reachable from another node already listed, or that component is
// silently absent from the result - there is no reverse-adjacency contract anywhere in
// Graph/Contracts that could notice a missing one.
/// <summary>Strongly connected components of a directed graph, by Tarjan's algorithm.</summary>
public static partial class StronglyConnectedComponents
{
    /// <summary>Finds the nodes' strongly connected components, in <c>TOrder</c>'s child order.</summary>
    /// <param name="nodes">The nodes to search from; every component they reach is found.</param>
    /// <returns>
    /// One member list per component, covering each reachable node exactly once, in no promised order.
    /// </returns>
    public static List<List<TNode>> Tarjan<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => TarjanCore<TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
            HashVertexMap<TNode, int>, HashVertexMap<TNode, int>, HashVertexSet<TNode>>(
            default, nodes, new(new(), new(), new(), new(), new()));

    // In the topology's own child order.
    /// <summary>Finds the nodes' strongly connected components, in the topology's own child order.</summary>
    /// <param name="nodes">The nodes to search from; every component they reach is found.</param>
    /// <returns>
    /// One member list per component, covering each reachable node exactly once, in no promised order.
    /// </returns>
    public static List<List<TNode>> Tarjan<TNode, TTopology, TChildren>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Tarjan<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(nodes);

    /// <summary>Finds a graph universe's strongly connected components, in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>
    /// One member list per component, covering each reachable vertex exactly once, in no promised order.
    /// </returns>
    public static List<List<TVertex>> Tarjan<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => TarjanCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren,
            HashVertexMap<TVertex, int>, HashVertexMap<TVertex, int>, HashVertexSet<TVertex>>(
            successors, Enumerate<TVertex, TVertices>(vertices), new(new(), new(), new(), new(), new()));

    // In the topology's own child order.
    /// <summary>Finds a graph universe's strongly connected components, in the topology's own child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>
    /// One member list per component, covering each reachable vertex exactly once, in no promised order.
    /// </returns>
    public static List<List<TVertex>> Tarjan<TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Tarjan<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(
            successors, vertices);

    // Over a dense universe the three pieces of per-vertex state - discovery index, low-link, on-stack -
    // are DenseVertexMaps and a DenseVertexSet, one array slot each per vertex, so the search hashes
    // nothing. A separate name, not an overload: the IVertices universe overload already takes the same
    // arguments and keeps its weaker requirement.
    /// <summary>
    /// Finds every strongly connected component by Tarjan's algorithm over a dense universe, keeping the
    /// search's per-vertex state in arrays, in the topology's own child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <returns>The components, each in the order Tarjan drains it, in reverse topological order of the condensation.</returns>
    public static List<List<TVertex>> TarjanDense<TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => TarjanCore<TVertex, TSuccessors, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            DenseVertexMap<TVertex, int, TVertices>, DenseVertexMap<TVertex, int, TVertices>, DenseVertexSet<TVertex, TVertices>>(
            successors, Enumerate<TVertex, TVertices>(vertices),
            new(new(vertices), new(vertices), new(vertices), new(), new()));

    // The workspace form (round 9, I2; the ledger's G5, option (a)): the three pieces of per-vertex state
    // are the caller's, so a caller running Tarjan over many graphs on one universe allocates them once,
    // and stamped maps and a stamped set reset in O(1) between runs. ARCHITECTURE.md's workspace rule
    // applies: each starts empty; on return the maps hold every vertex's discovery index and low-link and
    // the on-stack set is empty again, until the caller clears them; after a run that throws, all three
    // are unspecified until cleared. The call stack and the component lists are the run's own.
    /// <summary>
    /// Finds every strongly connected component by Tarjan's algorithm, keeping the search's per-vertex state in
    /// caller-supplied property maps, in the topology's own child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <param name="discoveryIndex">A map with no value set, which the search fills with each vertex's discovery index.</param>
    /// <param name="lowLink">A map with no value set, which the search fills with each vertex's low-link.</param>
    /// <param name="onStack">An empty set, which the search fills and empties again.</param>
    /// <returns>The components, each in the order Tarjan drains it, in reverse topological order of the condensation.</returns>
    public static List<List<TVertex>> Tarjan<TSuccessors, TVertices, TVertex, TChildren, TIndex, TLow, TOnStack>(
        TSuccessors successors, TVertices vertices, TIndex discoveryIndex, TLow lowLink, TOnStack onStack)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
        => TarjanCore<TVertex, TSuccessors, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, TIndex, TLow, TOnStack>(
            successors, Enumerate<TVertex, TVertices>(vertices), new(discoveryIndex, lowLink, onStack, new(), new()));

    // The discovery index, low-link and on-stack state are vertex property maps (TIndex, TLow, TOnStack):
    // hashed for the general overloads, dense for TarjanDense, the caller's for the workspace overload.
    private static List<List<TVertex>> TarjanCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TIndex, TLow, TOnStack>(
        TSuccessors successors, IEnumerable<TVertex> nodes, TarjanState<TVertex, TIndex, TLow, TOnStack> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
    {
        foreach (var node in nodes)
        {
            if (!state.DiscoveryIndex.TryGetValue(node, out _))
            {
                StrongConnect<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TIndex, TLow, TOnStack>(successors, node, state);
            }
        }

        return state.Components;
    }

    private static void StrongConnect<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TIndex, TLow, TOnStack>(
        TSuccessors successors, TVertex node, TarjanState<TVertex, TIndex, TLow, TOnStack> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
    {
        Initialize(node, state);
        VisitChildren<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TIndex, TLow, TOnStack>(successors, node, state);

        if (Read(state.LowLink, node) == Read(state.DiscoveryIndex, node))
        {
            var component = DrainComponent(node, state);
            state.Components.Add(component);
        }
    }

    private static void Initialize<TVertex, TIndex, TLow, TOnStack>(TVertex node, TarjanState<TVertex, TIndex, TLow, TOnStack> state)
        where TVertex : notnull
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
    {
        var index = state.NextIndex++;
        state.DiscoveryIndex.Set(node, index);
        state.LowLink.Set(node, index);
        state.CallStack.Push(node);
        state.OnStack.Add(node);
    }

    // A vertex's index or low-link, which the search has always set before it reads one.
    private static int Read<TVertex, TMap>(TMap map, TVertex vertex)
        where TVertex : notnull
        where TMap : struct, IVertexMap<TVertex, int>
    {
        _ = map.TryGetValue(vertex, out var value);
        return value;
    }

    private static List<TVertex> DrainComponent<TVertex, TIndex, TLow, TOnStack>(TVertex root, TarjanState<TVertex, TIndex, TLow, TOnStack> state)
        where TVertex : notnull
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
    {
        var component = new List<TVertex>();
        TVertex member;

        do
        {
            member = state.CallStack.Pop();
            state.OnStack.Remove(member);
            component.Add(member);
        } while (!EqualityComparer<TVertex>.Default.Equals(member, root));

        return component;
    }

    private static void VisitChildren<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TIndex, TLow, TOnStack>(
        TSuccessors successors, TVertex node, TarjanState<TVertex, TIndex, TLow, TOnStack> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
    {
        var children = TOrder.Apply(successors.Successors(node));

        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);

            if (!state.DiscoveryIndex.TryGetValue(child, out var childDiscoveryIndex))
            {
                StrongConnect<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TIndex, TLow, TOnStack>(successors, child, state);
                state.LowLink.Set(node, Math.Min(Read(state.LowLink, node), Read(state.LowLink, child)));
            }
            else if (state.OnStack.Contains(child))
            {
                state.LowLink.Set(node, Math.Min(Read(state.LowLink, node), childDiscoveryIndex));
            }
        }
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

    private sealed record TarjanState<TVertex, TIndex, TLow, TOnStack>(
        TIndex DiscoveryIndex,
        TLow LowLink,
        TOnStack OnStack,
        Stack<TVertex> CallStack,
        List<List<TVertex>> Components)
        where TVertex : notnull
        where TIndex : struct, IVertexMap<TVertex, int>
        where TLow : struct, IVertexMap<TVertex, int>
        where TOnStack : struct, IVertexSet<TVertex>
    {
        // The next discovery index: how many vertices the search has entered so far.
        public int NextIndex { get; set; }
    }
}
