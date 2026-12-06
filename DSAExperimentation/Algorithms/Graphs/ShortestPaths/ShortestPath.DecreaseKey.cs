using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Dijkstra's textbook decrease-key form, the alternative strategy to the shared lazy core in
// ShortestPath.cs: the frontier is an IndexedHeap keyed by the universe's dense index, holding each
// unsettled vertex once at its best known distance and lowering it in place, so the heap never exceeds
// the vertex count and no stale entry is ever popped and skipped. The lazy core pushes a fresh entry per
// improvement instead - a heap up to the edge count, but any priority queue will do - which is why it is
// the general engine and this is the specialized form, for a dense universe only. Both settle vertices
// in the same order and give the same distances; non-negative weights are the caller's precondition, as
// for every Dijkstra here.
public static partial class ShortestPath
{
    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches by decrease-key Dijkstra over a dense
    /// universe, correct only when no edge weight is negative.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the search can reach.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <returns>
    /// A map giving each vertex reachable from <paramref name="source"/>, the source itself at zero, its shortest
    /// distance; a vertex the source does not reach has no value.
    /// </returns>
    public static DenseVertexMap<TVertex, TWeight, TVertices> DijkstraByDecreaseKey<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices, TVertex source)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        var distances = new DenseVertexMap<TVertex, TWeight, TVertices>(vertices);
        var frontier = new IndexedHeap<TWeight, MinHeapOrder<TWeight>>(vertices.Count);
        var settled = new bool[vertices.Count];
        frontier.Push(vertices.IndexOf(source), TWeight.Zero);

        while (frontier.TryPop(out var index, out var distance))
        {
            settled[index] = true;
            var vertex = vertices.VertexAt(index);
            distances.Set(vertex, distance);

            var edges = weighted.Successors(vertex);

            for (var i = 0; i < edges.Count; i++)
            {
                var (weight, neighbor) = edges.Get(i);
                var next = vertices.IndexOf(neighbor);

                if (settled[next])
                {
                    continue;
                }

                var candidate = distance + weight;

                if (!frontier.Contains(next))
                {
                    frontier.Push(next, candidate);
                }
                else if (candidate < frontier.PriorityOf(next))
                {
                    frontier.Update(next, candidate);
                }
            }
        }

        return distances;
    }
}
