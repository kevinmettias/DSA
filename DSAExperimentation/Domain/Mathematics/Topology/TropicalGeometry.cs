using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Tropical geometry is algebra over U1's selective semiring (for example MinPlus, where Add is min
// and Multiply is +): a tropical polynomial is a finite Add of monomials built by Multiply. A tropical
// curve is a metric graph, witnessed by the truncated tropical line (a tripod whose leaves are at
// distance 2L apart), so the geometry reduces to the semiring and graph-distance content rather than
// adding coordinate machinery.
/// <summary>Tropical polynomial evaluation and the tropical-line metric graph.</summary>
public static class TropicalGeometry
{
    /// <summary>Evaluates a tropical polynomial at a point using a selective semiring witness.</summary>
    /// <typeparam name="TSemiring">The selective semiring witness.</typeparam>
    /// <typeparam name="TElement">The semiring element type.</typeparam>
    /// <param name="coefficients">The coefficients from constant term upward.</param>
    /// <param name="point">The evaluation point.</param>
    /// <returns>The Add of coefficient_i · point^i.</returns>
    public static TElement EvaluatePolynomial<TSemiring, TElement>(
        IReadOnlyList<TElement> coefficients,
        TElement point)
        where TSemiring : struct, ISelectiveSemiring<TElement>
    {
        ArgumentNullException.ThrowIfNull(coefficients);

        if (coefficients.Count == 0)
        {
            return TSemiring.Zero;
        }

        var result = coefficients[^1];

        for (var index = coefficients.Count - 2; index >= 0; index--)
        {
            result = TSemiring.Add(TSemiring.Multiply(result, point), coefficients[index]);
        }

        return result;
    }

    /// <summary>A finite tropical metric graph: nonnegative weighted edges and shortest-path distances.</summary>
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
                if (edge.Length < 0.0)
                {
                    throw new ArgumentOutOfRangeException(nameof(edges), "Metric graph edges have nonnegative length.");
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

        /// <summary>Checks symmetry, nonnegativity, identity and the triangle inequality for the distance.</summary>
        /// <returns>True when the shortest-path distance is a metric on every triple.</returns>
        public bool SatisfiesMetricAxioms()
        {
            for (var first = 0; first < _vertexCount; first++)
            {
                if (Math.Abs(ShortestDistance(first, first)) > 1e-12)
                {
                    return false;
                }

                for (var second = 0; second < _vertexCount; second++)
                {
                    var forward = ShortestDistance(first, second);
                    var backward = ShortestDistance(second, first);

                    if (forward < 0.0 || Math.Abs(forward - backward) > 1e-12)
                    {
                        return false;
                    }

                    for (var third = 0; third < _vertexCount; third++)
                    {
                        if (forward > ShortestDistance(first, third) + ShortestDistance(third, second) + 1e-12)
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }
    }

    /// <summary>A weighted edge of a tropical metric graph.</summary>
    /// <param name="First">The first endpoint.</param>
    /// <param name="Second">The second endpoint.</param>
    /// <param name="Length">The nonnegative edge length.</param>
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
