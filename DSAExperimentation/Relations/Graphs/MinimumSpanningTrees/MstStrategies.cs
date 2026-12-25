using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Relations.Graphs.MinimumSpanningTrees;

/// <summary>Prim, Boruvka and Kruskal minimum spanning forest strategies over dense edge lists.</summary>
public static class MstStrategies
{
    /// <summary>Kruskal forest weight baseline.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected weighted edges.</param>
    /// <returns>The forest weight.</returns>
    public static int Kruskal(int vertexCount, IReadOnlyList<(int A, int B, int Weight)> edges)
    {
        var sets = new DisjointSet(vertexCount);
        var total = 0;

        foreach (var edge in edges.OrderBy(edge => edge.Weight))
        {
            if (sets.Find(edge.A) != sets.Find(edge.B))
            {
                sets.Union(edge.A, edge.B);
                total += edge.Weight;
            }
        }

        return total;
    }

    /// <summary>Prim forest weight.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected weighted edges.</param>
    /// <returns>The forest weight.</returns>
    public static int Prim(int vertexCount, IReadOnlyList<(int A, int B, int Weight)> edges)
    {
        var adjacency = BuildAdjacency(vertexCount, edges);
        var visited = new bool[vertexCount];
        var total = 0;

        for (var start = 0; start < vertexCount; start++)
        {
            if (visited[start])
            {
                continue;
            }

            visited[start] = true;
            var queue = new PriorityQueue<int, int>();
            Enqueue(start);

            while (queue.Count > 0)
            {
                queue.TryDequeue(out var vertex, out var weight);

                if (visited[vertex])
                {
                    continue;
                }

                visited[vertex] = true;
                total += weight;

                foreach (var (next, nextWeight) in adjacency[vertex])
                {
                    if (!visited[next])
                    {
                        queue.Enqueue(next, nextWeight);
                    }
                }
            }

            void Enqueue(int vertex)
            {
                foreach (var (next, weight) in adjacency[vertex])
                {
                    if (!visited[next])
                    {
                        queue.Enqueue(next, weight);
                    }
                }
            }
        }

        return total;
    }

    /// <summary>Boruvka forest weight.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Undirected weighted edges.</param>
    /// <returns>The forest weight.</returns>
    public static int Boruvka(int vertexCount, IReadOnlyList<(int A, int B, int Weight)> edges)
    {
        var sets = new DisjointSet(vertexCount);
        var total = 0;

        while (true)
        {
            var cheapest = new Dictionary<int, (int A, int B, int Weight)>();

            foreach (var edge in edges)
            {
                var firstRoot = sets.Find(edge.A);
                var secondRoot = sets.Find(edge.B);

                if (firstRoot == secondRoot)
                {
                    continue;
                }

                if (!cheapest.TryGetValue(firstRoot, out var current) || edge.Weight < current.Weight)
                {
                    cheapest[firstRoot] = edge;
                }

                if (!cheapest.TryGetValue(secondRoot, out current) || edge.Weight < current.Weight)
                {
                    cheapest[secondRoot] = edge;
                }
            }

            if (cheapest.Count == 0)
            {
                break;
            }

            foreach (var edge in cheapest.Values)
            {
                if (sets.Find(edge.A) != sets.Find(edge.B))
                {
                    sets.Union(edge.A, edge.B);
                    total += edge.Weight;
                }
            }
        }

        return total;
    }

    private static List<(int Next, int Weight)>[] BuildAdjacency(
        int vertexCount,
        IReadOnlyList<(int A, int B, int Weight)> edges)
    {
        var adjacency = new List<(int Next, int Weight)>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            adjacency[vertex] = [];
        }

        foreach (var edge in edges)
        {
            adjacency[edge.A].Add((edge.B, edge.Weight));
            adjacency[edge.B].Add((edge.A, edge.Weight));
        }

        return adjacency;
    }
}
