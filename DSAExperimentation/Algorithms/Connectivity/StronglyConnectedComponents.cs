using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.Connectivity;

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
// plain BCL Stack<TVertex>, not this repo's own DataStructures/Stack - that type is reserved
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
public static class StronglyConnectedComponents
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
        => TarjanCore<TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren>(
            default, nodes);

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
        => TarjanCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
            successors, Enumerate<TVertex, TVertices>(vertices));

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

    private static List<List<TVertex>> TarjanCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, IEnumerable<TVertex> nodes)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var state = new TarjanState<TVertex>(new(), new(), new(), new(), new());

        foreach (var node in nodes)
        {
            if (!state.DiscoveryIndex.ContainsKey(node))
            {
                StrongConnect<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, node, state);
            }
        }

        return state.Components;
    }

    private static void StrongConnect<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex node, TarjanState<TVertex> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        Initialize(node, state);
        VisitChildren<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, node, state);

        if (state.LowLink[node] == state.DiscoveryIndex[node])
        {
            var component = DrainComponent(node, state);
            state.Components.Add(component);
        }
    }

    private static void Initialize<TVertex>(TVertex node, TarjanState<TVertex> state)
        where TVertex : notnull
    {
        var index = state.DiscoveryIndex.Count;
        state.DiscoveryIndex[node] = index;
        state.LowLink[node] = index;
        state.CallStack.Push(node);
        state.OnStack.Add(node);
    }

    private static List<TVertex> DrainComponent<TVertex>(TVertex root, TarjanState<TVertex> state)
        where TVertex : notnull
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

    private static void VisitChildren<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex node, TarjanState<TVertex> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var children = TOrder.Apply(successors.Successors(node));

        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);

            if (!state.DiscoveryIndex.TryGetValue(child, out var childDiscoveryIndex))
            {
                StrongConnect<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, child, state);
                state.LowLink[node] = Math.Min(state.LowLink[node], state.LowLink[child]);
            }
            else if (state.OnStack.Contains(child))
            {
                state.LowLink[node] = Math.Min(state.LowLink[node], childDiscoveryIndex);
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

    private sealed record TarjanState<TVertex>(
        Dictionary<TVertex, int> DiscoveryIndex,
        Dictionary<TVertex, int> LowLink,
        HashSet<TVertex> OnStack,
        Stack<TVertex> CallStack,
        List<List<TVertex>> Components)
        where TVertex : notnull;
}
