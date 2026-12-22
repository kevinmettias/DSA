namespace DSAExperimentation.Algorithms.Graphs.Closure;

/// <summary>Transitive closure and reduction of finite directed graphs.</summary>
public static class TransitiveClosure
{
    /// <summary>Reachability closure over directed edges (including reflexive self-reachability).</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The directed edges.</param>
    /// <returns>The adjacency matrix of reachability.</returns>
    public static bool[,] Closure(int vertexCount, IReadOnlyList<(int From, int To)> edges)
    {
        var closure = new bool[vertexCount, vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            closure[vertex, vertex] = true;
        }

        foreach (var (from, to) in edges)
        {
            closure[from, to] = true;
        }

        for (var middle = 0; middle < vertexCount; middle++)
        {
            for (var from = 0; from < vertexCount; from++)
            {
                if (!closure[from, middle])
                {
                    continue;
                }

                for (var to = 0; to < vertexCount; to++)
                {
                    closure[from, to] |= closure[middle, to];
                }
            }
        }

        return closure;
    }

    /// <summary>Reduces a DAG to a transitive reduction preserving reachability.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The DAG edges.</param>
    /// <returns>The minimal edge list.</returns>
    public static IReadOnlyList<(int From, int To)> Reduction(
        int vertexCount,
        IReadOnlyList<(int From, int To)> edges)
    {
        var kept = new List<(int From, int To)>();

        foreach (var edge in edges)
        {
            var without = edges.Where(candidate => candidate != edge).ToList();
            var reachable = Reachable(vertexCount, without, edge.From, edge.To, edge.From, edge.To);

            if (!reachable)
            {
                kept.Add(edge);
            }
        }

        return kept;
    }

    private static bool Reachable(
        int vertexCount,
        IReadOnlyList<(int From, int To)> edges,
        int source,
        int target,
        int skipFrom,
        int skipTo)
    {
        var adjacency = new List<int>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            adjacency[vertex] = [];
        }

        foreach (var (from, to) in edges)
        {
            if (from == skipFrom && to == skipTo)
            {
                continue;
            }

            adjacency[from].Add(to);
        }

        var visited = new bool[vertexCount];
        var stack = new Stack<int>();
        stack.Push(source);
        visited[source] = true;

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (current == target)
            {
                return true;
            }

            foreach (var next in adjacency[current])
            {
                if (!visited[next])
                {
                    visited[next] = true;
                    stack.Push(next);
                }
            }
        }

        return false;
    }
}
