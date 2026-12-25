namespace DSAExperimentation.Relations.Graphs.Dominance;

/// <summary>Lengauer-Tarjan nearly-linear dominator tree construction.</summary>
public static class LengauerTarjan
{
    /// <summary>Computes immediate dominators using DFS numbering, semidominators and union-find.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges (from, to).</param>
    /// <returns>The immediate dominator per node, with -1 for the entry and unreachable nodes.</returns>
    public static int[] ImmediateDominators(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        if (nodeCount <= 0)
        {
            return [];
        }

        var successors = new List<int>[nodeCount];
        for (var node = 0; node < nodeCount; node++)
        {
            successors[node] = [];
        }

        foreach (var (from, to) in edges)
        {
            if (from < 0 || from >= nodeCount || to < 0 || to >= nodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            successors[from].Add(to);
        }

        var dfsNumber = new int[nodeCount];
        var vertex = new int[nodeCount + 1];
        var parent = new int[nodeCount + 1];
        var semi = new int[nodeCount + 1];
        var label = new int[nodeCount + 1];
        var ancestor = new int[nodeCount + 1];
        var idom = new int[nodeCount + 1];
        var bucket = new List<int>[nodeCount + 1];
        for (var index = 0; index <= nodeCount; index++)
        {
            bucket[index] = [];
        }

        var count = 0;

        var open = new Stack<int>();
        var next = new int[nodeCount];
        Number(0, 0);

        while (open.TryPeek(out var node))
        {
            if (next[node] == successors[node].Count)
            {
                open.Pop();
                continue;
            }

            var successor = successors[node][next[node]++];
            if (dfsNumber[successor] == 0)
            {
                Number(successor, dfsNumber[node]);
            }
        }

        void Number(int node, int parentNumber)
        {
            count++;
            dfsNumber[node] = count;
            vertex[count] = node;
            semi[count] = count;
            label[count] = count;
            parent[count] = parentNumber;
            open.Push(node);
        }

        var predecessors = new List<int>[count + 1];
        for (var index = 0; index <= count; index++)
        {
            predecessors[index] = [];
        }

        foreach (var (from, to) in edges)
        {
            if (dfsNumber[from] != 0 && dfsNumber[to] != 0)
            {
                predecessors[dfsNumber[to]].Add(dfsNumber[from]);
            }
        }

        // Hangs every vertex between v and the root of its tree under that root, from the top down.
        void Compress(int v)
        {
            for (; ancestor[ancestor[v]] != 0; v = ancestor[v])
            {
                open.Push(v);
            }

            while (open.TryPop(out var below))
            {
                if (semi[label[ancestor[below]]] < semi[label[below]])
                {
                    label[below] = label[ancestor[below]];
                }

                ancestor[below] = ancestor[ancestor[below]];
            }
        }

        int Eval(int v)
        {
            if (ancestor[v] == 0)
            {
                return label[v];
            }

            Compress(v);
            return label[v];
        }

        for (var w = count; w >= 2; w--)
        {
            foreach (var v in predecessors[w])
            {
                var u = Eval(v);
                if (semi[u] < semi[w])
                {
                    semi[w] = semi[u];
                }
            }

            bucket[semi[w]].Add(w);
            ancestor[w] = parent[w];

            foreach (var v in bucket[parent[w]])
            {
                var u = Eval(v);
                idom[v] = semi[u] < semi[v] ? u : parent[w];
            }

            bucket[parent[w]].Clear();
        }

        for (var w = 2; w <= count; w++)
        {
            if (idom[w] != semi[w])
            {
                idom[w] = idom[idom[w]];
            }
        }

        var result = Enumerable.Repeat(-1, nodeCount).ToArray();
        for (var w = 2; w <= count; w++)
        {
            result[vertex[w]] = vertex[idom[w]];
        }

        return result;
    }
}
