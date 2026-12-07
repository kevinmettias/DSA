using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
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
// weights; AlgebraicPathClosure answers every pair at once where this answers one source.
//
// Each call allocates its own state - the best-value map, the indexed heap and the settled array - so
// a caller cannot yet supply a reusable workspace (the L12 workspace objective).
/// <summary>Single-source best path values over a selective semiring: shortest, widest or reachable, by one search.</summary>
public static class SemiringPathSearch
{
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
        var frontier = new IndexedHeap<Element, SemiringOrder<TSemiring, Element>>(vertices.Count);
        var settled = new bool[vertices.Count];
        frontier.Push(vertices.IndexOf(source), TSemiring.One);

        while (frontier.TryPop(out var index, out var value))
        {
            settled[index] = true;
            var vertex = vertices.VertexAt(index);
            best.Set(vertex, value);

            var edges = weighted.Successors(vertex);

            for (var i = 0; i < edges.Count; i++)
            {
                var (edgeValue, neighbor) = edges.Get(i);
                var next = vertices.IndexOf(neighbor);

                if (settled[next])
                {
                    continue;
                }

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

        return best;
    }
}
