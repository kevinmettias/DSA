namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A weighted directed signal-flow graph with Mason's gain formula.</summary>
public sealed class SignalFlowGraph
{
    private readonly List<Edge>[] _outgoing;
    private readonly int _nodeCount;

    /// <summary>Creates a graph with the given number of nodes.</summary>
    /// <param name="nodeCount">The node count, between 1 and 64.</param>
    public SignalFlowGraph(int nodeCount)
    {
        if (nodeCount <= 0 || nodeCount > 64)
        {
            throw new ArgumentOutOfRangeException(nameof(nodeCount));
        }

        _nodeCount = nodeCount;
        _outgoing = Enumerable.Range(0, nodeCount).Select(_ => new List<Edge>()).ToArray();
    }

    /// <summary>Adds a directed branch with a gain.</summary>
    /// <param name="from">The source node.</param>
    /// <param name="to">The destination node.</param>
    /// <param name="gain">The branch gain.</param>
    public void AddEdge(int from, int to, double gain)
    {
        if (from < 0 || from >= _nodeCount)
        {
            throw new ArgumentOutOfRangeException(nameof(from));
        }

        if (to < 0 || to >= _nodeCount)
        {
            throw new ArgumentOutOfRangeException(nameof(to));
        }

        if (_outgoing[from].Any(edge => edge.To == to))
        {
            throw new ArgumentException("The graph already has a branch between these nodes.");
        }

        _outgoing[from].Add(new Edge(to, gain));
    }

    /// <summary>Computes the source-to-sink transfer gain by Mason's gain formula.</summary>
    /// <param name="source">The source node.</param>
    /// <param name="sink">The sink node.</param>
    /// <returns>
    /// The transfer gain; when the source is the sink, the gain of the empty path as fed back by the loops.
    /// </returns>
    public double MasonGain(int source, int sink)
    {
        if (source < 0 || source >= _nodeCount)
        {
            throw new ArgumentOutOfRangeException(nameof(source));
        }

        if (sink < 0 || sink >= _nodeCount)
        {
            throw new ArgumentOutOfRangeException(nameof(sink));
        }

        var cycles = FindCycles();
        var paths = FindPaths(source, sink);
        var determinant = Determinant(cycles, 0, 0, 0);
        if (Math.Abs(determinant) < 1e-12)
        {
            throw new InvalidOperationException("The signal-flow determinant vanishes.");
        }

        var numerator = 0.0;
        foreach (var path in paths)
        {
            numerator += path.Gain * Determinant(cycles, 0, 0, path.NodeMask);
        }

        return numerator / determinant;
    }

    private List<PathInfo> FindPaths(int source, int sink)
    {
        var paths = new List<PathInfo>();

        void Visit(int node, ulong mask, double gain)
        {
            if (node == sink)
            {
                paths.Add(new PathInfo(gain, mask));
                return;
            }

            foreach (var edge in _outgoing[node])
            {
                var bit = 1UL << edge.To;
                if ((mask & bit) != 0)
                {
                    continue;
                }

                Visit(edge.To, mask | bit, gain * edge.Gain);
            }
        }

        Visit(source, 1UL << source, 1.0);
        return paths;
    }

    private List<CycleInfo> FindCycles()
    {
        var cycles = new List<CycleInfo>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        for (var start = 0; start < _nodeCount; start++)
        {
            var nodes = new List<int> { start };

            void Visit(int node, ulong mask, double gain)
            {
                foreach (var edge in _outgoing[node])
                {
                    if (edge.To == start)
                    {
                        var key = CanonicalCycleKey(nodes);
                        if (seen.Add(key))
                        {
                            cycles.Add(new CycleInfo(gain * edge.Gain, mask));
                        }

                        continue;
                    }

                    var bit = 1UL << edge.To;
                    if ((mask & bit) != 0)
                    {
                        continue;
                    }

                    nodes.Add(edge.To);
                    Visit(edge.To, mask | bit, gain * edge.Gain);
                    nodes.RemoveAt(nodes.Count - 1);
                }
            }

            Visit(start, 1UL << start, 1.0);
        }

        return cycles;
    }

    private static string CanonicalCycleKey(List<int> nodes)
    {
        var minimumIndex = 0;
        for (var index = 1; index < nodes.Count; index++)
        {
            if (nodes[index] < nodes[minimumIndex])
            {
                minimumIndex = index;
            }
        }

        var rotated = new int[nodes.Count];
        for (var index = 0; index < nodes.Count; index++)
        {
            rotated[index] = nodes[(minimumIndex + index) % nodes.Count];
        }

        return string.Join(",", rotated);
    }

    private static double Determinant(
        List<CycleInfo> cycles, int index, ulong usedMask, ulong excludedMask)
    {
        if (index == cycles.Count)
        {
            return 1.0;
        }

        var total = Determinant(cycles, index + 1, usedMask, excludedMask);
        var cycle = cycles[index];
        if ((cycle.NodeMask & (usedMask | excludedMask)) == 0)
        {
            total += -cycle.Gain * Determinant(
                cycles, index + 1, usedMask | cycle.NodeMask, excludedMask);
        }

        return total;
    }

    private readonly record struct Edge(int To, double Gain);

    private readonly record struct PathInfo(double Gain, ulong NodeMask);

    private readonly record struct CycleInfo(double Gain, ulong NodeMask);
}
