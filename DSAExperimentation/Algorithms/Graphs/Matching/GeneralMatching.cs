namespace DSAExperimentation.Algorithms.Graphs.Matching;

// Edmonds's blossom algorithm (1965). In a graph with odd cycles a search along alternating paths can reach a vertex with
// either parity, and a search that settles for the first one misses paths. When the search closes an odd cycle, a blossom,
// every vertex on it can be reached both ways, so the whole cycle is taken for its base, the vertex where the search
// entered it, and all its vertices are searched from. The path found passes the cycle on whichever side is free. Each
// search takes O(V²) steps, one for every vertex.
/// <summary>Maximum matching in any undirected graph, odd cycles included.</summary>
public static class GeneralMatching
{
    /// <summary>Finds a maximum matching.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <returns>The mate per vertex, or -1 for unmatched.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An edge ends outside the graph or joins a vertex with itself.</exception>
    public static int[] MaximumMatching(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<int>()).ToArray();

        foreach (var (first, second) in edges)
        {
            if (first < 0 || first >= vertexCount || second < 0 || second >= vertexCount || first == second)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            adjacency[first].Add(second);
            adjacency[second].Add(first);
        }

        var search = new BlossomSearch(adjacency);

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            if (search.Mates[vertex] < 0)
            {
                search.Augment(vertex);
            }
        }

        return search.Mates;
    }

    private sealed class BlossomSearch(List<int>[] adjacency)
    {
        private readonly int[] _cameFrom = new int[adjacency.Length];
        private readonly int[] _bases = new int[adjacency.Length];
        private readonly bool[] _isSearchedFrom = new bool[adjacency.Length];
        private readonly Queue<int> _open = new();

        public int[] Mates { get; } = [.. adjacency.Select(_ => -1)];

        // Looks for an alternating path from a free vertex to another one, and turns it round when there is one.
        public void Augment(int root)
        {
            for (var at = FarEnd(root); at >= 0;)
            {
                var before = _cameFrom[at];
                var next = Mates[before];
                (Mates[at], Mates[before]) = (before, at);
                at = next;
            }
        }

        private int FarEnd(int root)
        {
            Array.Fill(_cameFrom, -1);
            Array.Fill(_isSearchedFrom, false);
            _open.Clear();

            for (var vertex = 0; vertex < adjacency.Length; vertex++)
            {
                _bases[vertex] = vertex;
            }

            SearchFrom(root);

            while (_open.TryDequeue(out var vertex))
            {
                foreach (var next in adjacency[vertex])
                {
                    if (_bases[vertex] == _bases[next] || Mates[vertex] == next)
                    {
                        continue;
                    }

                    var closesOddCycle = next == root || (Mates[next] >= 0 && _cameFrom[Mates[next]] >= 0);

                    if (closesOddCycle)
                    {
                        Contract(vertex, next);
                    }
                    else if (_cameFrom[next] < 0)
                    {
                        _cameFrom[next] = vertex;

                        if (Mates[next] < 0)
                        {
                            return next;
                        }

                        SearchFrom(Mates[next]);
                    }
                }
            }

            return -1;
        }

        private void SearchFrom(int vertex)
        {
            if (!_isSearchedFrom[vertex])
            {
                _isSearchedFrom[vertex] = true;
                _open.Enqueue(vertex);
            }
        }

        private void Contract(int first, int second)
        {
            var shared = SharedBase(first, second);
            var inBlossom = new bool[adjacency.Length];
            Mark(first, second);
            Mark(second, first);

            for (var vertex = 0; vertex < adjacency.Length; vertex++)
            {
                if (inBlossom[_bases[vertex]])
                {
                    _bases[vertex] = shared;
                    SearchFrom(vertex);
                }
            }

            // Each vertex on the way down gets a way back over the edge that closed the cycle.
            void Mark(int vertex, int over)
            {
                while (_bases[vertex] != shared)
                {
                    inBlossom[_bases[vertex]] = inBlossom[_bases[Mates[vertex]]] = true;
                    _cameFrom[vertex] = over;
                    over = Mates[vertex];
                    vertex = _cameFrom[over];
                }
            }
        }

        // The nearest base on both ways back to the root.
        private int SharedBase(int first, int second)
        {
            var onTheWay = new bool[adjacency.Length];

            for (var at = _bases[first]; ; at = _bases[_cameFrom[Mates[at]]])
            {
                onTheWay[at] = true;

                if (Mates[at] < 0)
                {
                    break;
                }
            }

            var shared = _bases[second];

            while (!onTheWay[shared])
            {
                shared = _bases[_cameFrom[Mates[shared]]];
            }

            return shared;
        }
    }
}
