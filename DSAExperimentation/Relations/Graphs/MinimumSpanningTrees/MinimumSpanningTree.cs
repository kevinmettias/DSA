using System.Runtime.InteropServices;
using DSAExperimentation.Products.Sequences;
using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

namespace DSAExperimentation.Relations.Graphs.MinimumSpanningTrees;

// Folder/namespace is plural (MinimumSpanningTrees) while the class stays singular
// (MinimumSpanningTree) - the same split ShortestPaths/ShortestPath already uses,
// and for the same reason: a bare same-named reference from a namespace segment
// with the identical name has no type-argument list to disambiguate it (§10.3),
// unlike KeyedDisjointSet<TKey>'s own arity-based escape.
//
// Reuses ShortestPath's own IEdges contract rather than inventing a new one - both are
// Graph-domain algorithms over the same "weighted edge out of a node" shape, so this is the
// same-domain reuse ARCHITECTURE.md §5 step 5 endorses, not the cross-domain borrowing it forbids.
//
// The edges arrive as a TWeighted value, the instance shape of IEdgeTopology, so a weighted
// topology that carries its context reaches the same body; the static overloads hand it
// default(StaticWeightedSuccessors<...>). The vertex is TVertex : notnull, so a value vertex is
// a KeyedDisjointSet key by EqualityComparer<TVertex>.Default, with no box and no map entry of
// the algorithm's own.
//
// TWeight is only IComparable<TWeight>, not INumber<TWeight> like ShortestPath -
// Kruskal sorts edges by weight but never adds them, so this is the weaker,
// sufficient constraint (the same reasoning behind BinarySearch's default
// IComparable<T> overload). Any INumber type already satisfies IComparable, so
// ShortestPath's own weighted-graph test fixtures work here unmodified.
//
// IEdges is per-node/directed - built for Dijkstra/A*'s single-direction
// relaxation - so a caller storing an undirected graph as symmetric adjacency will
// have each edge discovered twice, once from each endpoint. That only doubles the
// candidate list; it never changes which forest comes out, since the second
// discovery is always rejected by the IsConnected check below - the same
// "changes cost, not output" distinction DisjointSet's own linking policy relies on.
//
// A disconnected input graph is not an error: the scan below naturally produces a
// minimum spanning forest (one tree per connected component) rather than a single
// tree, which is Kruskal's well-known behavior, not a case this needs to guard
// against.
//
// Composes Relations.Graphs.Acyclic.Forests.DisjointSets.KeyedDisjointSet<TKey>, which wraps this
// repo's dense-int-indexed DisjointSet with a key-assignment layer (its own doc
// comment explains the naming/placement). TryUnion's bool result covers a
// discovered edge whose neighbor falls outside the given vertices set (an
// incomplete-vertices precondition violation on the caller's part) - it's simply
// excluded rather than thrown on, the same "unchecked precondition" treatment
// BinarySearch's sortedness gets.
/// <summary>Kruskal's minimum spanning tree, a forest when the graph is disconnected.</summary>
public static class MinimumSpanningTree
{
    private const string UniverseMismatchMessage = "The disjoint sets must cover exactly the universe's indices.";


    /// <summary>Finds a minimum spanning forest of the vertices, one tree per connected component.</summary>
    /// <param name="vertices">Every vertex of the graph; an edge reaching a vertex outside them is left out.</param>
    /// <returns>The forest's edges, each as its two ends and its weight.</returns>
    public static List<(TNode A, TNode B, TWeight Weight)> Kruskal<TNode, TTopology, TEdges, TWeight>(
        IEnumerable<TNode> vertices)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : IComparable<TWeight>
        => KruskalCore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight>(
            default, vertices);

    /// <summary>Finds a minimum spanning forest of a graph's universe, one tree per connected component.</summary>
    /// <param name="vertices">Every vertex of the graph, as its own universe; an edge reaching a vertex outside it is left out.</param>
    /// <returns>The forest's edges, each as its two ends and its weight.</returns>
    public static List<(TNode A, TNode B, TWeight Weight)> Kruskal<TVertices, TNode, TTopology, TEdges, TWeight>(
        TVertices vertices)
        where TVertices : struct, IVertices<TNode>
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : IComparable<TWeight>
        => Kruskal<StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TVertices, TNode, TEdges, TWeight>(
            default, vertices);

    /// <summary>Finds a minimum spanning forest of a graph's universe, given the weighted adjacency.</summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe; an edge reaching a vertex outside it is left out.</param>
    /// <returns>The forest's edges, each as its two ends and its weight.</returns>
    public static List<(TVertex A, TVertex B, TWeight Weight)> Kruskal<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        => KruskalCore<TWeighted, TVertex, TEdges, TWeight>(weighted, VertexEnumeration.Of<TVertex, TVertices>(vertices));

    // Kruskal over a dense universe: the components are the array DisjointSet indexed by each vertex's own
    // universe index, where the general form keys a KeyedDisjointSet by the vertex and hashes every
    // lookup. Same candidate edges in the same sorted order, so the same forest; a separate name because
    // the IVertices universe overload already takes these arguments and keeps its weaker requirement.
    /// <summary>
    /// Finds a minimum spanning forest by Kruskal'''s algorithm over a dense universe, tracking components in an
    /// index-keyed disjoint set.
    /// </summary>
    /// <param name="weighted">The graph'''s weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex'''s identity.</param>
    /// <returns>The forest'''s edges, in the order Kruskal accepts them.</returns>
    public static List<(TVertex A, TVertex B, TWeight Weight)> KruskalDense<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        => KruskalDense<TWeighted, TVertices, TVertex, TEdges, TWeight, DisjointSet>(weighted, vertices, new DisjointSet(vertices.Count));

    // Kruskal over a dense universe with its components a strategy (program S): any IDisjointSets the caller
    // makes empty over the universe's indices - the hard-coded DisjointSet the overload above passes, the
    // union-find forest under any policies, quick-find or the reachability partition - so the partition
    // structure inside a real algorithm is a measured surface. Every implementation accepts the same edges in the
    // same order, since only the partition's answers decide.
    /// <summary>
    /// Finds a minimum spanning forest by Kruskal's algorithm over a dense universe, tracking components in the
    /// caller's disjoint sets.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <param name="components">Disjoint sets over the universe's indices, every index in a set of its own.</param>
    /// <returns>The forest's edges, in the order Kruskal accepts them.</returns>
    /// <exception cref="ArgumentException">The disjoint sets do not cover exactly the universe.</exception>
    public static List<(TVertex A, TVertex B, TWeight Weight)> KruskalDense<TWeighted, TVertices, TVertex, TEdges, TWeight, TSets>(
        TWeighted weighted, TVertices vertices, TSets components)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        where TSets : IDisjointSets
    {
        if (components.Count != vertices.Count)
        {
            throw new ArgumentException(UniverseMismatchMessage, nameof(components));
        }

        var candidates = WeightedEdgeCollection.Collect<TWeighted, TVertex, TEdges, TWeight>(
            weighted, [.. VertexEnumeration.Of<TVertex, TVertices>(vertices)]);
        candidates.Sort((left, right) => left.Weight.CompareTo(right.Weight));

        var spanningEdges = new List<(TVertex A, TVertex B, TWeight Weight)>();

        JoinWhatIsApart(CollectionsMarshal.AsSpan(candidates), vertices, components, spanningEdges);

        return spanningEdges;
    }

    // Each edge in turn, where its ends are still in different trees.
    private static void JoinWhatIsApart<TVertices, TVertex, TWeight, TSets>(
        ReadOnlySpan<(TVertex From, TVertex To, TWeight Weight)> edges,
        TVertices vertices,
        TSets trees,
        List<(TVertex A, TVertex B, TWeight Weight)> forest)
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TSets : IDisjointSets
    {
        foreach (var edge in edges)
        {
            var (one, other) = (vertices.IndexOf(edge.From), vertices.IndexOf(edge.To));

            if (!trees.IsConnected(one, other))
            {
                trees.Union(one, other);
                forest.Add(edge);
            }
        }
    }

    private static List<(TVertex A, TVertex B, TWeight Weight)> KruskalCore<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, IEnumerable<TVertex> vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
    {
        var vertexList = vertices.ToList();
        var candidates = WeightedEdgeCollection.Collect<TWeighted, TVertex, TEdges, TWeight>(weighted, vertexList);
        candidates.Sort((left, right) => left.Weight.CompareTo(right.Weight));

        var components = new KeyedDisjointSet<TVertex>(vertexList);
        var spanningEdges = new List<(TVertex A, TVertex B, TWeight Weight)>();

        foreach (var edge in candidates)
        {
            if (components.IsConnected(edge.From, edge.To))
            {
                continue;
            }

            if (components.TryUnion(edge.From, edge.To))
            {
                spanningEdges.Add(edge);
            }
        }

        return spanningEdges;
    }

    // Prim's algorithm, the alternative strategy to Kruskal: grow each tree from a root, always taking the
    // cheapest edge that leaves it. The frontier is an IndexedHeap keyed by the universe's dense index,
    // holding each outside vertex once at its cheapest known connecting edge and lowering it in place
    // when a cheaper one appears, so the heap never exceeds the vertex count - O(E log V) - where Kruskal
    // sorts every edge. A disconnected graph yields a spanning forest, one tree per component, as
    // Kruskal's does; like Kruskal it expects an undirected graph stored as symmetric adjacency. Ties
    // may choose different edges from Kruskal's, but the total weight is the same. The frontier is a
    // dimension of its own (program S, S7): the second form takes any empty IIndexedPriorityQueue keyed by
    // the universe's index, and this one is that form closed over a fresh IndexedHeap, as it always was.
    /// <summary>
    /// Finds a minimum spanning forest by Prim's algorithm over a dense universe, growing each tree by its
    /// cheapest outgoing edge.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <returns>The forest's edges, each as (the vertex already in the tree, the vertex it joined, the edge's weight).</returns>
    public static List<(TVertex A, TVertex B, TWeight Weight)> Prim<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        => Prim<TWeighted, TVertices, TVertex, TEdges, TWeight, IndexedHeap<TWeight, MinHeapOrder<TWeight>>>(
            weighted, vertices, new IndexedHeap<TWeight, MinHeapOrder<TWeight>>(vertices.Count));

    /// <summary>
    /// Finds a minimum spanning forest by Prim's algorithm over a dense universe, growing each tree by its
    /// cheapest outgoing edge drawn from a caller-supplied indexed priority queue.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <param name="frontier">
    /// An empty queue that accepts every index of the universe as a key, which the search fills and leaves empty.
    /// </param>
    /// <returns>The forest's edges, each as (the vertex already in the tree, the vertex it joined, the edge's weight).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="frontier"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> holds keys.</exception>
    public static List<(TVertex A, TVertex B, TWeight Weight)> Prim<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertices vertices, TFrontier frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>
    {
        ArgumentNullException.ThrowIfNull(frontier);

        EmptyStart.Require(frontier.Count, nameof(frontier));

        var joined = new DenseVertexMap<TVertex, TWeight, TVertices>(vertices);
        var joinedFrom = new DenseVertexMap<TVertex, TVertex, TVertices>(vertices);
        var tree = new TreeEdges<TVertex, TWeight, TVertices>(joinedFrom, []);
        var open = new IndexedVertices<TVertex, TWeight, int, DenseKeying<TVertex, TVertices>, MinHeapOrder<TWeight>, TFrontier, DenseVertexMap<TVertex, TWeight, TVertices>>(
            frontier, new(vertices), joined);

        for (var root = 0; root < vertices.Count; root++)
        {
            // A root joins by no edge, so the weight it is offered at is never read. One already in a tree is refused, and
            // then there is nothing to grow.
            open.Offer(vertices.VertexAt(root), default!);

            GraphSearch.Run<
                TVertex, TEdges, TWeight, TWeight, TWeighted, LastWeight<TWeight>,
                IndexedVertices<TVertex, TWeight, int, DenseKeying<TVertex, TVertices>, MinHeapOrder<TWeight>, TFrontier, DenseVertexMap<TVertex, TWeight, TVertices>>,
                TreeEdges<TVertex, TWeight, TVertices>, DenseVertexMap<TVertex, TVertex, TVertices>>(weighted, default, ref open, ref tree, joinedFrom);
        }

        return tree.Edges;
    }

    // Boruvka's algorithm: every tree of the forest takes the lightest edge that leaves it, all of them in one pass over the
    // edges, so each pass at least halves the number of trees. Two trees may take the same edge, or edges of one weight that
    // would close a cycle, so an edge is added only while its ends are still apart.
    /// <summary>
    /// Finds a minimum spanning forest of an undirected graph over a dense universe by joining every tree to its nearest
    /// neighbour at once, pass after pass.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, each edge stored from both of its ends.</param>
    /// <param name="vertices">The universe that numbers every vertex.</param>
    /// <returns>The forest's edges, one tree for each connected part.</returns>
    public static List<(TVertex A, TVertex B, TWeight Weight)> Boruvka<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
    {
        var edges = WeightedEdgeCollection.Collect<TWeighted, TVertex, TEdges, TWeight>(
            weighted, VertexEnumeration.Of<TVertex, TVertices>(vertices));
        var trees = new DisjointSet(vertices.Count);
        var forest = new List<(TVertex A, TVertex B, TWeight Weight)>();

        while (true)
        {
            var lightest = new Dictionary<int, (TVertex From, TVertex To, TWeight Weight)>();

            foreach (var edge in edges)
            {
                var (one, other) = (trees.Find(vertices.IndexOf(edge.From)), trees.Find(vertices.IndexOf(edge.To)));

                if (one != other)
                {
                    Take(one, edge);
                    Take(other, edge);
                }
            }

            if (lightest.Count == 0)
            {
                return forest;
            }

            JoinWhatIsApart([.. lightest.Values], vertices, trees, forest);

            void Take(int tree, (TVertex From, TVertex To, TWeight Weight) edge)
            {
                if (!lightest.TryGetValue(tree, out var known) || edge.Weight.CompareTo(known.Weight) < 0)
                {
                    lightest[tree] = edge;
                }
            }
        }
    }

    // Writes down the edge by which each vertex joined. A root joined by none.
    private readonly struct TreeEdges<TVertex, TWeight, TVertices>(
        DenseVertexMap<TVertex, TVertex, TVertices> joinedFrom, List<(TVertex A, TVertex B, TWeight Weight)> edges)
        : ISearchVisitor<TVertex, TWeight>
        where TVertex : notnull
        where TVertices : struct, IDenseVertices<TVertex>
    {
        private readonly DenseVertexMap<TVertex, TVertex, TVertices> _joinedFrom = joinedFrom;

        public List<(TVertex A, TVertex B, TWeight Weight)> Edges { get; } = edges;

        public bool Visit(TVertex vertex, TWeight value)
        {
            if (_joinedFrom.TryGetValue(vertex, out var from))
            {
                Edges.Add((from, vertex, value));
            }

            return true;
        }
    }
}
