namespace DSAExperimentation.Operations.Semirings.Rings.Polynomials;

// A tropical curve is a metric graph, witnessed by the truncated tropical line (a tripod whose leaves are
// at distance 2L apart), so the geometry reduces to graph-distance content rather than adding coordinate
// machinery.
/// <summary>A tropical curve as a metric graph, with the truncated tropical line.</summary>
public static class TropicalCurve
{
    /// <summary>A finite tropical metric graph: edges of positive length and shortest-path distances.</summary>
    public sealed class MetricGraph
    {
        private readonly int _vertexCount;
        private readonly List<MetricEdge> _edges;

        /// <summary>Builds a finite metric graph.</summary>
        /// <param name="vertexCount">The number of vertices.</param>
        /// <param name="edges">The weighted edges.</param>
        public MetricGraph(int vertexCount, IReadOnlyList<MetricEdge> edges)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(vertexCount);
            ArgumentNullException.ThrowIfNull(edges);
            _vertexCount = vertexCount;
            _edges = [];

            foreach (var edge in edges)
            {
                // Two vertices joined by an edge of length 0 would be one point under two names.
                if (!(edge.Length > 0.0 && double.IsFinite(edge.Length)))
                {
                    throw new ArgumentOutOfRangeException(nameof(edges), "Metric graph edges have a positive, finite length.");
                }

                if (edge.First < 0 || edge.First >= vertexCount || edge.Second < 0 || edge.Second >= vertexCount)
                {
                    throw new ArgumentOutOfRangeException(nameof(edges), "An edge endpoint is outside the graph.");
                }

                _edges.Add(edge);
            }
        }

        /// <summary>The number of graph vertices.</summary>
        public int VertexCount => _vertexCount;

        /// <summary>The weighted edges.</summary>
        public IReadOnlyList<MetricEdge> Edges => _edges;

        /// <summary>Computes the shortest-path distance between two vertices.</summary>
        /// <param name="from">The source vertex.</param>
        /// <param name="to">The target vertex.</param>
        /// <returns>The distance, or positive infinity when disconnected.</returns>
        public double ShortestDistance(int from, int to)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(from);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(from, _vertexCount);
            ArgumentOutOfRangeException.ThrowIfNegative(to);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(to, _vertexCount);
            var distance = new double[_vertexCount];
            var used = new bool[_vertexCount];
            Array.Fill(distance, double.PositiveInfinity);
            distance[from] = 0.0;

            for (var step = 0; step < _vertexCount; step++)
            {
                var current = -1;

                for (var vertex = 0; vertex < _vertexCount; vertex++)
                {
                    if (!used[vertex] && (current < 0 || distance[vertex] < distance[current]))
                    {
                        current = vertex;
                    }
                }

                if (current < 0 || double.IsPositiveInfinity(distance[current]))
                {
                    break;
                }

                used[current] = true;

                foreach (var edge in _edges)
                {
                    var next = edge.First == current ? edge.Second : edge.Second == current ? edge.First : -1;

                    if (next >= 0 && distance[next] > distance[current] + edge.Length)
                    {
                        distance[next] = distance[current] + edge.Length;
                    }
                }
            }

            return distance[to];
        }

        /// <summary>Checks that distances are finite, positive between two vertices, symmetric and keep the triangle inequality.</summary>
        /// <returns>True when the shortest-path distance is a metric, for which the graph has to be connected.</returns>
        public bool SatisfiesMetricAxioms()
        {
            const double Rounding = 1e-12;
            var vertices = Enumerable.Range(0, _vertexCount).ToArray();
            var distances = vertices.Select(from => vertices.Select(to => ShortestDistance(from, to)).ToArray()).ToArray();

            return vertices.All(first => vertices.All(second =>
            {
                var distance = distances[first][second];
                return (first == second ? distance == 0.0 : distance > 0.0 && double.IsFinite(distance))
                    && Math.Abs(distance - distances[second][first]) <= Rounding * distance
                    && vertices.All(third => distance <= (distances[first][third] + distances[third][second]) * (1.0 + Rounding));
            }));
        }
    }

    /// <summary>A weighted edge of a tropical metric graph.</summary>
    /// <param name="First">The first endpoint.</param>
    /// <param name="Second">The second endpoint.</param>
    /// <param name="Length">The positive edge length.</param>
    public readonly record struct MetricEdge(int First, int Second, double Length);

    /// <summary>Builds the truncated tropical line: three rays of the given length meeting at one vertex.</summary>
    /// <param name="rayLength">The positive length of each ray.</param>
    /// <returns>The tripod metric graph.</returns>
    public static MetricGraph TropicalLine(double rayLength)
    {
        if (rayLength <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(rayLength));
        }

        return new MetricGraph(4, [new MetricEdge(0, 1, rayLength), new MetricEdge(0, 2, rayLength), new MetricEdge(0, 3, rayLength)]);
    }
}
