using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Relations.Graphs.Connectivity;

// Connected components as partition maintenance: every vertex starts in a set of its own and every edge unites the
// sets of its ends. Nothing is walked, so it wants no traversal order and no visited set, and it asks nothing of an
// edge but its two ends: one listed from a single end counts all the same, where ConnectedComponents, which walks,
// needs both.
//
// What it gives back is the partition itself, over the vertices' numbers: whether two vertices are connected, how
// many components there are (PartitionReadings.SetCount), and further unions as edges are added. Which disjoint sets
// keep it is the caller's.
/// <summary>The connected components of a graph, by uniting the ends of every edge.</summary>
public static class EdgeUnions
{
    /// <summary>Unites the ends of every edge of a graph.</summary>
    /// <typeparam name="TSuccessors">How a vertex's neighbours are found.</typeparam>
    /// <typeparam name="TVertices">The numbered vertices.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The neighbours of one vertex.</typeparam>
    /// <param name="successors">The edges, in either direction or both.</param>
    /// <param name="vertices">The vertices.</param>
    /// <returns>The components, over the vertices' numbers.</returns>
    public static DisjointSet Of<TSuccessors, TVertices, TVertex, TChildren>(TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Of<TSuccessors, TVertices, TVertex, TChildren, DisjointSet>(successors, vertices, new DisjointSet(vertices.Count));

    /// <summary>Unites the ends of every edge of a graph in the caller's disjoint sets.</summary>
    /// <typeparam name="TSuccessors">How a vertex's neighbours are found.</typeparam>
    /// <typeparam name="TVertices">The numbered vertices.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The neighbours of one vertex.</typeparam>
    /// <typeparam name="TSets">The disjoint sets.</typeparam>
    /// <param name="successors">The edges, in either direction or both.</param>
    /// <param name="vertices">The vertices.</param>
    /// <param name="sets">One element for each vertex, keeping whatever unions it already holds.</param>
    /// <returns><paramref name="sets"/>, holding the components over the vertices' numbers.</returns>
    public static TSets Of<TSuccessors, TVertices, TVertex, TChildren, TSets>(
        TSuccessors successors, TVertices vertices, TSets sets)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSets : IDisjointSets
    {
        for (var from = 0; from < vertices.Count; from++)
        {
            var neighbours = successors.Successors(vertices.VertexAt(from));

            for (var index = 0; index < neighbours.Count; index++)
            {
                sets.Union(from, vertices.IndexOf(neighbours.Get(index)));
            }
        }

        return sets;
    }
}
