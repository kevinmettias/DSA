using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Algorithms.Graphs.Paths;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Floyd-Warshall: every pair's distance at once, via a dense V-by-V matrix refined over every
// candidate intermediate vertex - a genuinely different shape from ShortestPath.cs's
// single-source frontier walk, not a tiered refinement of it, so it gets its own file/class
// rather than a fourth method there. Named for what it computes (all-pairs distances), not who
// invented it - unlike BellmanFord.cs, a real descriptive name is available here that doesn't
// collide with anything else in this folder.
//
// Weights are integers, as MinPlus asks: with rounded sums the closure's cells would drift wherever a cycle is worth
// nothing, and a last digit lost on the diagonal would read as a negative cycle (AlgebraicPathClosure).
//
// This file is the entry point: the refinement itself is the semiring path closure
// (AlgebraicPathClosure) over min-plus, whose saturating addition keeps an unreached cell or an
// overflowing sum unreached, and this file reads the negative-cycle signal it leaves on the
// diagonal. Producing the matrix it refines - the index map, the default cells, the seeded direct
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
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
    {
        var dense = new ListDenseVertices<TNode>(vertices.ToList());
        var weighted = default(StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>);

        return TryComputeDistances<StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, ListDenseVertices<TNode>, TNode, TEdges, TWeight>(
            weighted, dense, out distances);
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
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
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
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
    {
        var matrix = DenseDistanceMatrix.BuildInitialMatrix<TWeighted, TNode, TEdges, TWeight, TVertices>(
            weighted, vertices);

        AlgebraicPathClosure.Close<MinPlus<TWeight>, TWeight>(matrix);

        distances = ToDistances<TNode, TWeight, TVertices>(vertices, matrix);

        return !HasNegativeDiagonal(matrix, vertices.Count);
    }

    private static bool HasNegativeDiagonal<TWeight>(TWeight[,] matrix, int count)
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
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

    // The enumeration form is a dense universe over its list: VertexAt reads the list and IndexOf
    // reads the list's index map, with -1 for a vertex outside it, so the list and universe paths
    // share the matrix construction and distance read. (v, v) is kept even when it's the negative-cycle
    // signal itself (a negative diagonal), not just on success - only ever omitted (like any other pair)
    // once it's the TWeight.MaxValue "still unreached" sentinel, which a self-pair never is.
    private readonly struct ListDenseVertices<TNode> : IDenseVertices<TNode>
        where TNode : notnull
    {
        private readonly List<TNode> _vertices;

        private readonly Dictionary<TNode, int> _index;

        public ListDenseVertices(List<TNode> vertices)
        {
            _vertices = vertices;
            _index = new Dictionary<TNode, int>();

            for (var i = 0; i < vertices.Count; i++)
            {
                _index[vertices[i]] = i;
            }
        }

        public int Count => _vertices.Count;

        public TNode VertexAt(int index)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _vertices.Count);

            return _vertices[index];
        }

        public int IndexOf(TNode vertex) => _index.TryGetValue(vertex, out var index) ? index : -1;
    }

    // The universe form reads each cell's ends off the universe's own identity, so the dense path
    // builds no vertex-to-index map; the matrix's rows and columns are already its indices.
    private static Dictionary<(TVertex From, TVertex To), TWeight> ToDistances<TVertex, TWeight, TVertices>(
        TVertices vertices, TWeight[,] matrix)
        where TVertex : notnull
        where TVertices : struct, IVertices<TVertex>
        where TWeight : IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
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
