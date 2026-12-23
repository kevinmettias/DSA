namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite combinatorial Dirac operator index = topological Euler characteristic.</summary>
public static class DiracIndexSpine
{
    /// <summary>Builds the Hodge-Dirac matrix D = d + d* on vertices and edges of a graph.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected graph edges.</param>
    /// <returns>The (V+E)×(V+E) Dirac matrix.</returns>
    public static double[,] DiracMatrix(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        var edgeCount = edges.Count;
        var matrix = new double[vertexCount + edgeCount, vertexCount + edgeCount];
        for (var edgeIndex = 0; edgeIndex < edgeCount; edgeIndex++)
        {
            var (first, second) = edges[edgeIndex];
            if (first < 0 || first >= vertexCount || second < 0 || second >= vertexCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            var edgeRow = vertexCount + edgeIndex;
            matrix[first, edgeRow] = -1;
            matrix[second, edgeRow] = 1;
            matrix[edgeRow, first] = -1;
            matrix[edgeRow, second] = 1;
        }

        return matrix;
    }

    /// <summary>Computes the Dirac index as dim ker D+ minus dim ker D− and compares to χ = V−E.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected graph edges.</param>
    /// <returns>The Dirac index and topological Euler characteristic.</returns>
    public static (int DiracIndex, int EulerCharacteristic) Compute(
        int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var incidence = new double[edges.Count, vertexCount];
        for (var edgeIndex = 0; edgeIndex < edges.Count; edgeIndex++)
        {
            var (first, second) = edges[edgeIndex];
            incidence[edgeIndex, first] = -1;
            incidence[edgeIndex, second] = 1;
        }

        var rank = Rank(incidence);
        var kernelVertex = vertexCount - rank;
        var kernelEdge = edges.Count - rank;
        return (kernelVertex - kernelEdge, vertexCount - edges.Count);
    }

    /// <summary>Computes the simplicial Hodge-Dirac index for vertices, edges and faces.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected 1-simplices.</param>
    /// <param name="triangles">Oriented 2-simplices as vertex triples.</param>
    /// <returns>The Dirac index from even/odd matrix ranks and the Euler characteristic V−E+F.</returns>
    public static (int DiracIndex, int EulerCharacteristic) ComputeSimplicial(
        int vertexCount, IReadOnlyList<(int First, int Second)> edges, IReadOnlyList<(int A, int B, int C)> triangles)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(triangles);
        var edgeIndex = new Dictionary<(int, int), (int Index, bool Forward)>();
        for (var index = 0; index < edges.Count; index++)
        {
            var (first, second) = edges[index];
            var key = first <= second ? (first, second) : (second, first);
            edgeIndex[key] = (index, first <= second);
        }

        // D_plus maps even cochains (0- and 2-forms) to odd cochains (1-forms).
        var evenCount = vertexCount + triangles.Count;
        var oddCount = edges.Count;
        var dPlus = new double[oddCount, evenCount];
        for (var edge = 0; edge < edges.Count; edge++)
        {
            var (first, second) = edges[edge];
            if (first >= 0 && first < vertexCount)
            {
                dPlus[edge, first] = -1;
            }

            if (second >= 0 && second < vertexCount)
            {
                dPlus[edge, second] = 1;
            }
        }

        for (var triangle = 0; triangle < triangles.Count; triangle++)
        {
            var (a, b, c) = triangles[triangle];
            AddBoundaryEdge(dPlus, edgeIndex, triangle, vertexCount, a, b);
            AddBoundaryEdge(dPlus, edgeIndex, triangle, vertexCount, b, c);
            AddBoundaryEdge(dPlus, edgeIndex, triangle, vertexCount, c, a);
        }

        var rank = RankCopy(dPlus);
        var evenKernel = evenCount - rank;
        var oddKernel = oddCount - rank;
        return (evenKernel - oddKernel, vertexCount - edges.Count + triangles.Count);
    }

    private static void AddBoundaryEdge(
        double[,] dPlus,
        Dictionary<(int, int), (int Index, bool Forward)> edgeIndex,
        int triangle,
        int vertexCount,
        int from,
        int to)
    {
        var key = from <= to ? (from, to) : (to, from);
        if (!edgeIndex.TryGetValue(key, out var info))
        {
            throw new ArgumentException("Triangle boundary references an unknown edge.");
        }

        var matchesStoredOrientation = (from <= to) == info.Forward;
        dPlus[info.Index, vertexCount + triangle] += matchesStoredOrientation ? 1 : -1;
    }

    private static int RankCopy(double[,] source)
    {
        var copy = (double[,])source.Clone();
        return Rank(copy);
    }

    private static int Rank(double[,] matrix)
    {
        var rows = matrix.GetLength(0);
        var columns = matrix.GetLength(1);
        var rank = 0;
        for (var column = 0; column < columns && rank < rows; column++)
        {
            var pivot = rank;
            for (var row = rank + 1; row < rows; row++)
            {
                if (Math.Abs(matrix[row, column]) > Math.Abs(matrix[pivot, column]))
                {
                    pivot = row;
                }
            }

            if (Math.Abs(matrix[pivot, column]) < 1e-12)
            {
                continue;
            }

            for (var inner = 0; inner < columns; inner++)
            {
                (matrix[rank, inner], matrix[pivot, inner]) = (matrix[pivot, inner], matrix[rank, inner]);
            }

            var scale = matrix[rank, column];
            for (var row = rank + 1; row < rows; row++)
            {
                var factor = matrix[row, column] / scale;
                if (Math.Abs(factor) < 1e-15)
                {
                    continue;
                }

                for (var inner = column; inner < columns; inner++)
                {
                    matrix[row, inner] -= factor * matrix[rank, inner];
                }
            }

            rank++;
        }

        return rank;
    }
}
