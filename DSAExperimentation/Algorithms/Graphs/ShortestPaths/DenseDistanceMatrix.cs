using System.Numerics;
using DSAExperimentation.DataStructures.Graphs;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Builds the starting matrix of the Floyd-Warshall walk in AllPairsShortestPaths.cs: a dense
// V-by-V grid carrying zero on the diagonal and the "still unreached" sentinel in every other
// cell, seeded from the graph's own direct edges before the first candidate intermediate vertex
// is tried. Refining that matrix is the walk's own responsibility and stays with it; this type
// holds no state and no refinement step, only the construction of what the walk starts from.
//
// The edges arrive as a TWeighted value, the instance shape of IEdgeTopology, so a weighted
// topology that carries its context is seeded the same way; the static overloads hand it
// default(StaticWeightedSuccessors<...>). The matrix is built over an IDenseVertices universe:
// the enumeration entry point adapts its list and index map to that contract, so one seed-and-read
// path serves both forms. Refine is shared, and neither form duplicates it.
//
// The matrix itself is Operations-internal scratch state, the same bucket ShortestPath's own Heap
// frontier is in, not a second Representation competing for its own interface. The index map is
// local scratch state too - the same bucket ShortestPath.Distances and TopologicalSort.inDegree
// already occupy - so it's a plain Dictionary<TNode,int>, not this repo's own HashMap.
internal static class DenseDistanceMatrix
{
    private const string ReservedEdgeWeightMessage = "An edge weight equal to TWeight.MaxValue is reserved to mean \"still unreached\" and cannot be a real edge weight.";

    internal static TWeight[,] BuildInitialMatrix<TWeighted, TNode, TEdges, TWeight, TVertices>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TNode, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TNode>
        where TNode : notnull
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
    {
        var count = vertices.Count;
        var matrix = new TWeight[count, count];

        for (var i = 0; i < count; i++)
        {
            for (var j = 0; j < count; j++)
            {
                matrix[i, j] = i == j ? TWeight.Zero : TWeight.MaxValue;
            }
        }

        for (var i = 0; i < count; i++)
        {
            SeedRow<TWeighted, TNode, TEdges, TWeight, TVertices>(weighted, vertices.VertexAt(i), matrix, vertices);
        }

        return matrix;
    }

    private static void SeedRow<TWeighted, TNode, TEdges, TWeight, TVertices>(
        TWeighted weighted, TNode vertex, TWeight[,] matrix, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TNode, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TNode>
        where TNode : notnull
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
    {
        var from = vertices.IndexOf(vertex);
        var neighbors = weighted.Successors(vertex);

        for (var i = 0; i < neighbors.Count; i++)
        {
            var (weight, neighbor) = neighbors.Get(i);

            RelaxEdge(matrix, vertices, new PendingEdge<TNode, TWeight>(from, weight, neighbor));
        }
    }

    private static void RelaxEdge<TNode, TWeight, TVertices>(
        TWeight[,] matrix, TVertices vertices, PendingEdge<TNode, TWeight> edge)
        where TVertices : struct, IDenseVertices<TNode>
        where TNode : notnull
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
    {
        if (edge.Weight == TWeight.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(edge), ReservedEdgeWeightMessage);
        }

        var to = vertices.IndexOf(edge.Neighbor);

        // An edge whose target lies outside the universe is silently skipped, not an exception -
        // the same "wrong/incomplete answer, never a throw" convention TopologicalSort's
        // GetValueOrDefault-guarded child lookup already uses for an analogous caller-omitted-vertex
        // precondition. A dense universe answers a negative index for a vertex it does not have,
        // and a negative row or column is not a cell of the matrix.
        if (to < 0)
        {
            return;
        }

        if (edge.Weight < matrix[edge.From, to])
        {
            matrix[edge.From, to] = edge.Weight;
        }
    }

    // One direct edge as the seeding pass hands it to the cell it fills: the row it starts
    // from, its weight, and the vertex it reaches. Nested rather than namespace-level
    // because this is the only type that constructs or reads one.
    private readonly record struct PendingEdge<TNode, TWeight>(int From, TWeight Weight, TNode Neighbor)
        where TNode : notnull
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>;
}
