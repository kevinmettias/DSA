namespace DSAExperimentation.DataStructures.Graphs;

// Every weighted edge out of a universe's vertices, flattened once for the algorithms that relax or sort
// the whole edge set (Bellman-Ford, Kruskal). One helper so the two cannot drift on edge order or shape.
internal static class WeightedEdgeCollection
{
    internal static List<(TVertex From, TVertex To, TWeight Weight)> Collect<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, IEnumerable<TVertex> vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
    {
        var edges = new List<(TVertex From, TVertex To, TWeight Weight)>();

        foreach (var vertex in vertices)
        {
            var neighbors = weighted.Successors(vertex);

            for (var i = 0; i < neighbors.Count; i++)
            {
                var (weight, neighbor) = neighbors.Get(i);
                edges.Add((vertex, neighbor, weight));
            }
        }

        return edges;
    }
}
