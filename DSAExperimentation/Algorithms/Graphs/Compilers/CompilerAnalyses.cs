namespace DSAExperimentation.Algorithms.Graphs.Compilers;

// A node dominates another when every way from the entry to that one passes it. The sets here come straight from that: a
// node is dominated by itself and by what dominates every node before it, so they are the largest sets for which this
// holds, found by taking away until nothing changes. LengauerTarjan finds the nearest dominators much faster by another way.
/// <summary>Dominator sets, immediate dominators and dominance frontiers for finite CFGs.</summary>
public static class Dominators
{
    /// <summary>Computes the dominator set of each node from entry 0.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges (from, to).</param>
    /// <returns>The dominators per node, itself included; none for a node the entry does not reach.</returns>
    public static IReadOnlySet<int>[] Compute(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var predecessors = Predecessors(nodeCount, edges);
        var dominators = new HashSet<int>?[nodeCount];
        var changed = nodeCount > 0;

        if (changed)
        {
            dominators[0] = [0];
        }

        while (changed)
        {
            changed = false;

            for (var node = 1; node < nodeCount; node++)
            {
                // A node before this one without a set yet takes nothing away.
                var known = predecessors[node].Select(before => dominators[before]).OfType<HashSet<int>>().ToArray();

                if (known.Length == 0)
                {
                    continue;
                }

                var shared = known[0].ToHashSet();

                foreach (var other in known.Skip(1))
                {
                    shared.IntersectWith(other);
                }

                shared.Add(node);

                if (dominators[node]?.Count != shared.Count)
                {
                    dominators[node] = shared;
                    changed = true;
                }
            }
        }

        return [.. dominators.Select(set => set ?? [])];
    }

    /// <summary>Computes immediate dominators for each node.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <returns>The immediate dominator per node, with -1 for the entry and unreachable nodes.</returns>
    public static int[] ImmediateDominators(int nodeCount, IReadOnlyList<(int From, int To)> edges) =>
        ImmediateDominators(Compute(nodeCount, edges));

    // The dominators of a node dominate each other in a row, so the nearest is the one with the most dominators itself.
    private static int[] ImmediateDominators(IReadOnlySet<int>[] dominators) =>
        [.. dominators.Select((set, node) => set.Where(other => other != node).DefaultIfEmpty(-1).MaxBy(other => other < 0 ? 0 : dominators[other].Count))];

    /// <summary>Computes dominance frontiers for all nodes: the first nodes on every way that a node no longer dominates.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <returns>The frontier per node.</returns>
    public static IReadOnlySet<int>[] DominanceFrontiers(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var dominators = Compute(nodeCount, edges);
        var immediate = ImmediateDominators(dominators);
        var frontiers = Enumerable.Range(0, nodeCount).Select(_ => new HashSet<int>()).ToArray();

        foreach (var (from, to) in edges.Where(edge => dominators[edge.From].Count > 0))
        {
            for (var runner = from; runner >= 0 && runner != immediate[to]; runner = immediate[runner])
            {
                frontiers[runner].Add(to);
            }
        }

        return frontiers;
    }

    internal static List<int>[] Predecessors(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(nodeCount);
        ArgumentNullException.ThrowIfNull(edges);
        var predecessors = Enumerable.Range(0, nodeCount).Select(_ => new List<int>()).ToArray();

        foreach (var (from, to) in edges)
        {
            if (from < 0 || from >= nodeCount || to < 0 || to >= nodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            predecessors[to].Add(from);
        }

        return predecessors;
    }
}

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

/// <summary>Reaching-definitions dataflow analysis as a least fixed point.</summary>
public static class ReachingDefinitions
{
    /// <summary>Finds the definitions that hold when each node is left: made there, or reaching it and not killed.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <param name="generated">The definitions made at each node, by any numbers.</param>
    /// <param name="killed">The definitions each node ends.</param>
    /// <returns>The smallest sets for which this holds, one per node.</returns>
    public static IReadOnlySet<int>[] Analyze(
        int nodeCount,
        IReadOnlyList<(int From, int To)> edges,
        IReadOnlyList<IReadOnlyCollection<int>> generated,
        IReadOnlyList<IReadOnlyCollection<int>> killed)
    {
        ArgumentNullException.ThrowIfNull(generated);
        ArgumentNullException.ThrowIfNull(killed);
        var predecessors = Dominators.Predecessors(nodeCount, edges);
        var leaving = generated.Take(nodeCount).Select(made => made.ToHashSet()).ToArray();

        // Definitions only spread, so a node has news exactly when its set grows.
        for (var changed = true; changed;)
        {
            changed = false;

            for (var node = 0; node < nodeCount; node++)
            {
                var before = leaving[node].Count;
                leaving[node].UnionWith(predecessors[node].SelectMany(other => leaving[other]).Except(killed[node]).ToArray());
                changed |= leaving[node].Count > before;
            }
        }

        return leaving;
    }
}

/// <summary>Deadlock detection as directed-cycle reachability over a resource allocation graph.</summary>
public static class DeadlockDetection
{
    // Whatever waits for nothing finishes, and what waited for it then waits for one thing less. What never finishes waits
    // in a circle, or for something that does.
    /// <summary>Says whether a cycle exists in the wait-for graph, indicating deadlock.</summary>
    /// <param name="nodeCount">The number of processes/resources.</param>
    /// <param name="edges">Directed wait-for edges (from, to).</param>
    /// <returns>True when a cycle exists.</returns>
    public static bool HasDeadlock(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var waiting = Dominators.Predecessors(nodeCount, edges);
        var waitsFor = new int[nodeCount];

        foreach (var (from, _) in edges)
        {
            waitsFor[from]++;
        }

        var free = new Stack<int>(Enumerable.Range(0, nodeCount).Where(node => waitsFor[node] == 0));
        var finished = 0;

        while (free.TryPop(out var node))
        {
            finished++;

            foreach (var other in waiting[node].Where(other => --waitsFor[other] == 0))
            {
                free.Push(other);
            }
        }

        return finished < nodeCount;
    }
}
