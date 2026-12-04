using System.Diagnostics.CodeAnalysis;
using System.Numerics;

using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.ShortestPaths;

// Floyd-Warshall: every pair's distance at once, via a dense V-by-V matrix refined over every
// candidate intermediate vertex - a genuinely different shape from ShortestPath.cs's
// single-source frontier walk, not a tiered refinement of it, so it gets its own file/class
// rather than a fourth method there. Named for what it computes (all-pairs distances), not who
// invented it - unlike BellmanFord.cs, a real descriptive name is available here that doesn't
// collide with anything else in this folder.
//
// This file is the walk itself: the entry point and the relaxation that refines the matrix in
// place. Producing the matrix it refines - the index map, the default cells, the seeded direct
// edges, all of it built from the same IEdgeTopology/IEdges contracts - is a separate
// responsibility with no state in common with the refinement, and lives in
// DenseDistanceMatrix.cs.
/// <summary>Every pair's shortest distance at once, by Floyd-Warshall over a dense distance matrix.</summary>
public static class AllPairsShortestPaths
{
    /// <summary>Computes the shortest distance between every ordered pair of vertices.</summary>
    /// <param name="vertices">Every vertex of the graph; an edge to a vertex outside it is ignored.</param>
    /// <param name="distances">
    /// Receives each reachable pair's distance keyed by (From, To), with every (v, v) present and unreachable
    /// pairs left out.
    /// </param>
    /// <returns>
    /// True when no cycle has negative total weight; false when one does, and the distances are then not
    /// reliable.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// An edge weighs <c>TWeight.MaxValue</c>, which the matrix reserves to mean unreached.
    /// </exception>
    public static bool TryComputeDistances<TNode, TTopology, TEdges, TWeight>(
        IEnumerable<TNode> vertices, out Dictionary<(TNode From, TNode To), TWeight> distances)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        var vertexList = vertices.ToList();
        var index = DenseDistanceMatrix.BuildIndex(vertexList);
        var weighted = default(StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>);
        var matrix = DenseDistanceMatrix.BuildInitialMatrix<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight>(
            weighted, vertexList, index);

        Refine(matrix, vertexList.Count);

        distances = ToDistances<TNode, TWeight>(vertexList, matrix);

        return !HasNegativeDiagonal(matrix, vertexList.Count);
    }

    /// <summary>Computes the shortest distance between every ordered pair of a graph's universe.</summary>
    /// <param name="vertices">
    /// Every vertex of the graph, as its own universe whose index is each vertex's identity; an edge to a
    /// vertex outside it is ignored.
    /// </param>
    /// <param name="distances">
    /// Receives each reachable pair's distance keyed by (From, To), with every (v, v) present and unreachable
    /// pairs left out.
    /// </param>
    /// <returns>
    /// True when no cycle has negative total weight; false when one does, and the distances are then not
    /// reliable.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// An edge weighs <c>TWeight.MaxValue</c>, which the matrix reserves to mean unreached.
    /// </exception>
    public static bool TryComputeDistances<TVertices, TNode, TTopology, TEdges, TWeight>(
        TVertices vertices, out Dictionary<(TNode From, TNode To), TWeight> distances)
        where TVertices : struct, IDenseVertices<TNode>
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        => TryComputeDistances<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TVertices, TNode, TEdges, TWeight>(
            default, vertices, out distances);

    /// <summary>Computes the shortest distance between every ordered pair of a graph's universe, given the weighted adjacency.</summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">
    /// Every vertex of the graph, as its own universe whose index is each vertex's identity; an edge to a
    /// vertex outside it is ignored.
    /// </param>
    /// <param name="distances">
    /// Receives each reachable pair's distance keyed by (From, To), with every (v, v) present and unreachable
    /// pairs left out.
    /// </param>
    /// <returns>
    /// True when no cycle has negative total weight; false when one does, and the distances are then not
    /// reliable.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// An edge weighs <c>TWeight.MaxValue</c>, which the matrix reserves to mean unreached.
    /// </exception>
    public static bool TryComputeDistances<TWeighted, TVertices, TNode, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices, out Dictionary<(TNode From, TNode To), TWeight> distances)
        where TWeighted : struct, IWeightedSuccessors<TNode, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TNode>
        where TNode : notnull
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        var matrix = DenseDistanceMatrix.BuildInitialMatrix<TWeighted, TNode, TEdges, TWeight, TVertices>(
            weighted, vertices);

        Refine(matrix, vertices.Count);

        distances = ToDistances<TNode, TWeight, TVertices>(vertices, matrix);

        return !HasNegativeDiagonal(matrix, vertices.Count);
    }

    private static bool HasNegativeDiagonal<TWeight>(TWeight[,] matrix, int count)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        for (var i = 0; i < count; i++)
        {
            if (matrix[i, i] < TWeight.Zero)
            {
                return true;
            }
        }

        return false;
    }

    private static void Refine<TWeight>(TWeight[,] matrix, int count)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        for (var k = 0; k < count; k++)
        {
            for (var i = 0; i < count; i++)
            {
                RelaxRow(matrix, i, k, count);
            }
        }
    }

    private static void RelaxRow<TWeight>(TWeight[,] matrix, int sourceIndex, int intermediateIndex, int count)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        // Guards against TWeight.MaxValue + TWeight.MaxValue, which would otherwise
        // silently overflow under generic math and corrupt the matrix with a
        // wrapped-around value that reads as a real (very wrong) distance instead of
        // "still unreached." Forced purely by the dense matrix needing every cell to
        // hold some value - not a caller-facing precondition the way non-negative
        // weights is for ShortestPath.cs.
        if (matrix[sourceIndex, intermediateIndex] == TWeight.MaxValue)
        {
            return;
        }

        for (var j = 0; j < count; j++)
        {
            RelaxCell(matrix, sourceIndex, intermediateIndex, j);
        }
    }

    private static void RelaxCell<TWeight>(TWeight[,] matrix, int sourceIndex, int intermediateIndex,
                                          int destinationIndex)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        if (matrix[intermediateIndex, destinationIndex] == TWeight.MaxValue)
        {
            return;
        }

        if (!TryAddChecked(matrix[sourceIndex, intermediateIndex],
                           matrix[intermediateIndex, destinationIndex], out var candidate))
        {
            return;
        }

        UpdateIfShorter(matrix, sourceIndex, destinationIndex, candidate);
    }

    // [MaybeNullWhen(false)] is what lets the overflow branch assign `default` rather than
    // `default!`: it declares in the signature that `sum` is only read when this returns
    // true, which is exactly the contract the assignment used to assert.
    private static bool TryAddChecked<TWeight>(TWeight first, TWeight second,
                                              [MaybeNullWhen(false)] out TWeight sum)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        // Two finite (non-sentinel) weights can still sum past TWeight's own
        // representable range - e.g. two large-magnitude negative edges, which
        // negative-cycle detection makes a legitimate input here - and silently
        // wrap into a value that reads as a real (very wrong) distance instead of
        // "still unreached." checked() only has an effect for TWeight instances
        // that supply a checked addition operator (int/long do); for others this
        // behaves exactly as before.
        try
        {
            sum = checked(first + second);

            return true;
        }
        catch (OverflowException)
        {
            sum = default;

            return false;
        }
    }

    private static void UpdateIfShorter<TWeight>(TWeight[,] matrix, int sourceIndex, int destinationIndex,
                                                 TWeight candidate)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        if (candidate < matrix[sourceIndex, destinationIndex])
        {
            matrix[sourceIndex, destinationIndex] = candidate;
        }
    }

    private static Dictionary<(TNode From, TNode To), TWeight> ToDistances<TNode, TWeight>(
        List<TNode> vertices, TWeight[,] matrix)
        where TNode : class
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        var distances = new Dictionary<(TNode From, TNode To), TWeight>();

        for (var i = 0; i < vertices.Count; i++)
        {
            for (var j = 0; j < vertices.Count; j++)
            {
                // (v, v) is kept even when it's the negative-cycle signal itself (a negative
                // diagonal), not just on success - only ever omitted (like any other pair) once
                // it's the TWeight.MaxValue "still unreached" sentinel, which a self-pair never is.
                if (matrix[i, j] == TWeight.MaxValue)
                {
                    continue;
                }

                distances[(vertices[i], vertices[j])] = matrix[i, j];
            }
        }

        return distances;
    }

    // The universe form reads each cell's ends off the universe's own identity, so the dense path
    // builds no vertex-to-index map; the matrix's rows and columns are already its indices.
    private static Dictionary<(TVertex From, TVertex To), TWeight> ToDistances<TVertex, TWeight, TVertices>(
        TVertices vertices, TWeight[,] matrix)
        where TVertex : notnull
        where TVertices : struct, IVertices<TVertex>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        var distances = new Dictionary<(TVertex From, TVertex To), TWeight>();

        for (var i = 0; i < vertices.Count; i++)
        {
            for (var j = 0; j < vertices.Count; j++)
            {
                if (matrix[i, j] == TWeight.MaxValue)
                {
                    continue;
                }

                distances[(vertices.VertexAt(i), vertices.VertexAt(j))] = matrix[i, j];
            }
        }

        return distances;
    }
}
