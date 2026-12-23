namespace DSAExperimentation.Algorithms.Graphs.Coloring;

/// <summary>Greedy graph colouring and a Chaitin-style simplify/select register allocator.</summary>
public static class GraphColoring
{
    /// <summary>Colours a graph greedily in vertex order.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <returns>The colour per vertex.</returns>
    public static int[] Greedy(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        var adjacency = Adjacency(vertexCount, edges);
        var colors = Enumerable.Repeat(-1, vertexCount).ToArray();

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            var used = new HashSet<int>();
            foreach (var neighbor in adjacency[vertex])
            {
                if (colors[neighbor] >= 0)
                {
                    used.Add(colors[neighbor]);
                }
            }

            var color = 0;
            while (used.Contains(color))
            {
                color++;
            }

            colors[vertex] = color;
        }

        return colors;
    }

    /// <summary>Assigns colours to an interference graph with a fixed register budget.</summary>
    /// <param name="variableCount">The number of variables.</param>
    /// <param name="interference">Interference edges (variables that cannot share a register).</param>
    /// <param name="registerCount">The number of available registers.</param>
    /// <returns>A register per variable, or null when a spill is required.</returns>
    public static int[]? AllocateRegisters(
        int variableCount, IReadOnlyList<(int First, int Second)> interference, int registerCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(variableCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(registerCount);
        ArgumentNullException.ThrowIfNull(interference);
        var adjacency = Adjacency(variableCount, interference);
        var remaining = adjacency.Select(neighbors => new HashSet<int>(neighbors)).ToArray();
        var active = new bool[variableCount];
        Array.Fill(active, true);
        var stack = new Stack<int>();

        for (var step = 0; step < variableCount; step++)
        {
            var chosen = -1;
            for (var vertex = 0; vertex < variableCount; vertex++)
            {
                if (active[vertex] && remaining[vertex].Count < registerCount)
                {
                    chosen = vertex;
                    break;
                }
            }

            if (chosen < 0)
            {
                return null;
            }

            active[chosen] = false;
            stack.Push(chosen);
            foreach (var neighbor in adjacency[chosen])
            {
                remaining[neighbor].Remove(chosen);
            }
        }

        var colors = Enumerable.Repeat(-1, variableCount).ToArray();
        while (stack.Count > 0)
        {
            var vertex = stack.Pop();
            var used = new HashSet<int>();
            foreach (var neighbor in adjacency[vertex])
            {
                if (colors[neighbor] >= 0)
                {
                    used.Add(colors[neighbor]);
                }
            }

            var color = 0;
            while (used.Contains(color))
            {
                color++;
            }

            if (color >= registerCount)
            {
                return null;
            }

            colors[vertex] = color;
        }

        return colors;
    }

    private static List<int>[] Adjacency(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<int>()).ToArray();
        foreach (var (first, second) in edges)
        {
            adjacency[first].Add(second);
            adjacency[second].Add(first);
        }

        return adjacency;
    }
}
