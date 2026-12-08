using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Algorithms.Graphs.Paths;

// Dijkstra generalized over the algebra: from one source, every vertex's best path value under a
// selective semiring - the shortest path under min-plus, the widest (bottleneck) path under max-min,
// reachability under or-and. A path's value is the Multiply of its edges, the source's is One, and the
// best of two is the one Add selects; the frontier is an IndexedHeap ranked by SemiringOrder, holding
// each vertex once and lowering it in place, so the best unsettled vertex is settled next.
//
// Exact when extending a path never makes it better - Add(a, Multiply(a, w)) is a for every edge value w
// - which is Dijkstra's non-negative-weight condition under min-plus and holds for max-min and or-and
// always. ShortestPath's numeric Dijkstra is the specialized form of this for min-plus over INumber
// weights; AlgebraicPathClosure answers every pair at once where this answers one source.
//
// A vertex is settled when it is popped, which is exactly when its best value is written, so the
// best-value map is also the settled set: a vertex with a value is never entered again. The search's
// whole state is that map and the indexed heap. The allocating overload makes both per call; the
// workspace overload (round 9, I3; the ledger's G5, options (a) and (c)) takes both from the caller - the
// heap sized once for the universe, a fixed bound, so a search with a stamped map allocates nothing.
//
// The frontier is a strategy surface (program S, S2): the search is written once against
// IIndexedPriorityQueue and a keying that turns a vertex into its frontier key. The dense overloads key by
// the universe's index over IndexedHeap, as before, and the dense frontier form (S7) over any queue keyed
// by that index - a KeyedIndexedHeap on stamped dense maps, say, cleared in O(1) between searches;
// FromSourceByKey keys a vertex by itself, so a graph whose vertices have no dense numbering runs over a
// KeyedIndexedHeap on hashed maps, or any other implementation of the contract.
/// <summary>Single-source best path values over a selective semiring: shortest, widest or reachable, by one search.</summary>
public static class SemiringPathSearch
{
    private const string FrontierNotEmptyMessage = "The frontier must start empty.";
    private const string FrontierTooSmallMessage = "The frontier's capacity must cover every index of the universe.";

    /// <summary>Finds every vertex's best path value from the source under the semiring.</summary>
    /// <param name="weighted">The graph's adjacency, each edge carrying its semiring value.</param>
    /// <param name="vertices">The universe that numbers every vertex the search can reach.</param>
    /// <param name="source">The vertex every path starts at, whose value is the semiring's One.</param>
    /// <returns>A map giving each vertex the source reaches its best path value; an unreached vertex has no value.</returns>
    public static DenseVertexMap<TVertex, Element, TVertices> FromSource<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element>(
        TWeighted weighted, TVertices vertices, TVertex source)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
    {
        var best = new DenseVertexMap<TVertex, Element, TVertices>(vertices);
        Search<TSemiring, TWeighted, TVertex, TEdges, Element, int, DenseKeying<TVertex, TVertices>,
            IndexedHeap<Element, SemiringOrder<TSemiring, Element>>, DenseVertexMap<TVertex, Element, TVertices>>(
            weighted, new DenseKeying<TVertex, TVertices>(vertices), source,
            new IndexedHeap<Element, SemiringOrder<TSemiring, Element>>(vertices.Count), best);

        return best;
    }

    // The workspace form: the frontier and the best values are the caller's. ARCHITECTURE.md's workspace
    // rule applies: the heap starts empty and covers the universe's indices, or it is refused, and the map
    // starts with no value set; on return the heap is empty again and the map holds every reached
    // vertex's best value until the caller clears it; after a search that throws - a CheckedMinPlus sum
    // the type cannot hold - both are unspecified until cleared (IndexedHeap.Clear, the map's own reset).
    /// <summary>
    /// Fills a caller-supplied map with every vertex's best path value from the source under the semiring, drawing
    /// candidates from a caller-supplied indexed heap.
    /// </summary>
    /// <param name="weighted">The graph's adjacency, each edge carrying its semiring value.</param>
    /// <param name="vertices">The universe that numbers every vertex the search can reach.</param>
    /// <param name="source">The vertex every path starts at, whose value is the semiring's One.</param>
    /// <param name="frontier">An empty indexed heap whose capacity covers the universe, which the search fills and empties.</param>
    /// <param name="best">
    /// A map with no value set, which the search fills: each vertex the source reaches gets its best path value, and
    /// an unreached vertex stays unset. It doubles as the settled set, so it must be readable.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="frontier"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="frontier"/> holds keys, or its capacity is below the universe's vertex count.
    /// </exception>
    public static void FromSource<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element, TBest>(
        TWeighted weighted, TVertices vertices, TVertex source, IndexedHeap<Element, SemiringOrder<TSemiring, Element>> frontier, TBest best)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
        where TBest : struct, IVertexMap<TVertex, Element>
    {
        ArgumentNullException.ThrowIfNull(frontier);

        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        if (frontier.Capacity < vertices.Count)
        {
            throw new ArgumentException(FrontierTooSmallMessage, nameof(frontier));
        }

        Search<TSemiring, TWeighted, TVertex, TEdges, Element, int, DenseKeying<TVertex, TVertices>,
            IndexedHeap<Element, SemiringOrder<TSemiring, Element>>, TBest>(
            weighted, new DenseKeying<TVertex, TVertices>(vertices), source, frontier, best);
    }

    // The dense frontier form (S7): keyed by the universe's index, like the workspace form, over any
    // IIndexedPriorityQueue that accepts every index as a key. The workspace rule applies as for the
    // workspace form; a queue with no capacity to compare is refused only when it holds keys.
    /// <summary>
    /// Fills a caller-supplied map with every vertex's best path value from the source under the semiring, drawing
    /// candidates from a caller-supplied indexed priority queue keyed by the universe's index.
    /// </summary>
    /// <param name="weighted">The graph's adjacency, each edge carrying its semiring value.</param>
    /// <param name="vertices">The universe that numbers every vertex the search can reach.</param>
    /// <param name="source">The vertex every path starts at, whose value is the semiring's One.</param>
    /// <param name="frontier">An empty queue that accepts every index of the universe as a key, which the search fills and empties.</param>
    /// <param name="best">A map with no value set, which the search fills; it doubles as the settled set.</param>
    /// <exception cref="ArgumentNullException"><paramref name="frontier"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> holds keys.</exception>
    public static void FromSource<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element, TFrontier, TBest>(
        TWeighted weighted, TVertices vertices, TVertex source, TFrontier frontier, TBest best)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
        where TFrontier : class, IIndexedPriorityQueue<int, Element, SemiringOrder<TSemiring, Element>>
        where TBest : struct, IVertexMap<TVertex, Element>
    {
        ArgumentNullException.ThrowIfNull(frontier);

        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        Search<TSemiring, TWeighted, TVertex, TEdges, Element, int, DenseKeying<TVertex, TVertices>, TFrontier, TBest>(
            weighted, new DenseKeying<TVertex, TVertices>(vertices), source, frontier, best);
    }

    // The keyed form (S2): no universe; each vertex is its own frontier key, so the frontier is any
    // IIndexedPriorityQueue over vertices - a KeyedIndexedHeap on hashed maps for a vertex type with no dense
    // numbering. The workspace rule applies as for the dense form: the frontier starts empty and the map
    // with no value set, and on return the frontier is empty again.
    /// <summary>
    /// Fills a caller-supplied map with every vertex's best path value from the source under the semiring, drawing
    /// candidates from a caller-supplied indexed priority queue keyed by the vertices themselves.
    /// </summary>
    /// <param name="weighted">The graph's adjacency, each edge carrying its semiring value.</param>
    /// <param name="source">The vertex every path starts at, whose value is the semiring's One.</param>
    /// <param name="frontier">An empty queue keyed by vertex, which the search fills and empties.</param>
    /// <param name="best">A map with no value set, which the search fills; it doubles as the settled set.</param>
    /// <exception cref="ArgumentNullException"><paramref name="frontier"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> holds keys.</exception>
    public static void FromSourceByKey<TSemiring, TWeighted, TVertex, TEdges, Element, TFrontier, TBest>(
        TWeighted weighted, TVertex source, TFrontier frontier, TBest best)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
        where TFrontier : class, IIndexedPriorityQueue<TVertex, Element, SemiringOrder<TSemiring, Element>>
        where TBest : struct, IVertexMap<TVertex, Element>
    {
        ArgumentNullException.ThrowIfNull(frontier);

        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        Search<TSemiring, TWeighted, TVertex, TEdges, Element, TVertex, SelfKeying<TVertex>, TFrontier, TBest>(
            weighted, default, source, frontier, best);
    }

    // The search over any frontier and keying: a vertex becomes a frontier key and back through TKeying.
    private static void Search<TSemiring, TWeighted, TVertex, TEdges, Element, TKey, TKeying, TFrontier, TBest>(
        TWeighted weighted, TKeying keying, TVertex source, TFrontier frontier, TBest best)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
        where TKey : notnull
        where TKeying : struct, IFrontierKeying<TVertex, TKey>
        where TFrontier : class, IIndexedPriorityQueue<TKey, Element, SemiringOrder<TSemiring, Element>>
        where TBest : struct, IVertexMap<TVertex, Element>
    {
        frontier.Push(keying.KeyOf(source), TSemiring.One);

        while (frontier.TryPop(out var key, out var value))
        {
            var vertex = keying.VertexOf(key);
            best.Set(vertex, value);

            var edges = weighted.Successors(vertex);

            for (var i = 0; i < edges.Count; i++)
            {
                var (edgeValue, neighbor) = edges.Get(i);

                // A vertex with a best value was popped, so it is settled and never entered again.
                if (best.TryGetValue(neighbor, out _))
                {
                    continue;
                }

                var next = keying.KeyOf(neighbor);
                var candidate = TSemiring.Multiply(value, edgeValue);

                // Zero is no path at all - an edge that annihilates, or a min-plus sum past the type - so
                // it never reaches the vertex.
                if (EqualityComparer<Element>.Default.Equals(candidate, TSemiring.Zero))
                {
                    continue;
                }

                if (!frontier.Contains(next))
                {
                    frontier.Push(next, candidate);
                }
                else if (SemiringOrder<TSemiring, Element>.HasPriority(candidate, frontier.PriorityOf(next)))
                {
                    frontier.Update(next, candidate);
                }
            }
        }
    }
}
