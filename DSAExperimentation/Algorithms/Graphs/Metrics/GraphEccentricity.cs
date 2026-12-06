using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Algorithms.Graphs.Metrics;

// Every vertex's eccentricity - the most edges to the vertex it reaches last - by one breadth-first
// search from each vertex of a dense universe, O(V(V + E)) for an unweighted graph. The diameter is the
// largest eccentricity and the radius the smallest. A vertex that does not reach every vertex has no
// eccentricity (its distance to some vertex is infinite), so the graph's diameter is undefined unless
// every vertex reaches every other.
//
// It is the algorithm the review's reusable-workspace track asks for: V searches over one universe
// share one StampedDenseVertexSet for visited vertices and one StampedDenseVertexMap for distances,
// cleared in O(1) between searches, so no per-vertex state is allocated after the first search and no
// O(V) reset is paid per search.
/// <summary>Eccentricity, diameter and radius of an unweighted graph, by a breadth-first search from every vertex.</summary>
public static class GraphEccentricity
{
    /// <summary>Finds each vertex's eccentricity: the most edges from it to any vertex.</summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <returns>
    /// Each vertex's eccentricity by universe index, or <c>null</c> for a vertex that does not reach every vertex.
    /// </returns>
    public static int?[] Eccentricities<TSuccessors, TVertices, TVertex, TChildren>(TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
    {
        var visited = new StampedDenseVertexSet<TVertex, TVertices>(vertices);
        var distances = new StampedDenseVertexMap<TVertex, int, TVertices>(vertices);
        var eccentricities = new int?[vertices.Count];

        for (var index = 0; index < vertices.Count; index++)
        {
            visited.Clear();
            distances.Clear();

            _ = Reduce.Graph<
                TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
                BreadthFirstReduceOrder<TVertex>,
                VertexMapDistanceAlgebra<TVertex, StampedDenseVertexMap<TVertex, int, TVertices>>,
                StampedDenseVertexMap<TVertex, int, TVertices>, StampedDenseVertexSet<TVertex, TVertices>>(
                successors, vertices.VertexAt(index), distances, visited);

            eccentricities[index] = Farthest<TVertices, TVertex>(vertices, distances);
        }

        return eccentricities;
    }

    /// <summary>Finds the graph's diameter: the largest eccentricity.</summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <returns>The diameter, or <c>null</c> when some vertex does not reach every vertex or the graph is empty.</returns>
    public static int? Diameter<TSuccessors, TVertices, TVertex, TChildren>(TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
    {
        var eccentricities = Eccentricities<TSuccessors, TVertices, TVertex, TChildren>(successors, vertices);
        return eccentricities.Length == 0 || eccentricities.Contains(null) ? null : eccentricities.Max();
    }

    /// <summary>Finds the graph's radius: the smallest eccentricity.</summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <returns>The radius, or <c>null</c> when no vertex reaches every vertex.</returns>
    public static int? Radius<TSuccessors, TVertices, TVertex, TChildren>(TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Eccentricities<TSuccessors, TVertices, TVertex, TChildren>(successors, vertices).Min();

    // The largest distance the search recorded, or null when some vertex was never reached.
    private static int? Farthest<TVertices, TVertex>(TVertices vertices, StampedDenseVertexMap<TVertex, int, TVertices> distances)
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
    {
        var farthest = 0;

        for (var index = 0; index < vertices.Count; index++)
        {
            if (!distances.TryGetValue(vertices.VertexAt(index), out var distance))
            {
                return null;
            }

            farthest = Math.Max(farthest, distance);
        }

        return farthest;
    }
}
