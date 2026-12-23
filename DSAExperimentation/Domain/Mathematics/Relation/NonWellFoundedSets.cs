namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A finite rooted-accessibility graph presenting a non-well-founded set.</summary>
/// <param name="nodeCount">The number of graph nodes.</param>
/// <param name="children">For each node, the indices of its member nodes.</param>
public sealed class SetGraph(int nodeCount, IReadOnlyList<int[]> children)
{
    /// <summary>The number of nodes in the graph.</summary>
    public int NodeCount => nodeCount;

    /// <summary>The member nodes of a node.</summary>
    /// <param name="node">The node index.</param>
    /// <returns>The child indices.</returns>
    public int[] Children(int node) => children[node];
}

// AFA (non-well-founded set theory): a set is a pointed graph and equality of sets is bisimilarity,
// the greatest fixed point of the bisimulation relation — the coinductive dual of well-founded
// induction. The greatest fixed point is computed by pruning the universal relation until stable.
/// <summary>Bisimilarity of pointed set graphs as the greatest fixed point.</summary>
public static class Bisimulation
{
    /// <summary>Whether two pointed set graphs present the same non-well-founded set.</summary>
    /// <param name="left">The first graph.</param>
    /// <param name="leftStart">The first root node.</param>
    /// <param name="right">The second graph.</param>
    /// <param name="rightStart">The second root node.</param>
    /// <returns>True when the roots are bisimilar.</returns>
    public static bool AreBisimilar(SetGraph left, int leftStart, SetGraph right, int rightStart)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var leftCount = left.NodeCount;
        var total = leftCount + right.NodeCount;
        var related = new bool[total, total];

        for (var first = 0; first < total; first++)
        {
            for (var second = 0; second < total; second++)
            {
                related[first, second] = true;
            }
        }

        var changed = true;
        while (changed)
        {
            changed = false;

            for (var first = 0; first < total; first++)
            {
                for (var second = 0; second < total; second++)
                {
                    if (!related[first, second] || Matches(first, second, related, left, right))
                    {
                        continue;
                    }

                    related[first, second] = false;
                    changed = true;
                }
            }
        }

        return related[leftStart, leftCount + rightStart];
    }

    private static bool Matches(
        int first, int second, bool[,] related, SetGraph left, SetGraph right)
    {
        var firstChildren = ChildrenOf(first, left, right);
        var secondChildren = ChildrenOf(second, left, right);

        foreach (var child in firstChildren)
        {
            var matched = false;
            foreach (var other in secondChildren)
            {
                if (related[child, other])
                {
                    matched = true;
                    break;
                }
            }

            if (!matched)
            {
                return false;
            }
        }

        foreach (var child in secondChildren)
        {
            var matched = false;
            foreach (var other in firstChildren)
            {
                if (related[other, child])
                {
                    matched = true;
                    break;
                }
            }

            if (!matched)
            {
                return false;
            }
        }

        return true;
    }

    private static int[] ChildrenOf(int node, SetGraph left, SetGraph right)
    {
        if (node < left.NodeCount)
        {
            return left.Children(node);
        }

        return [.. right.Children(node - left.NodeCount).Select(child => child + left.NodeCount)];
    }
}

/// <summary>Finite-depth tree property: whether a prefix-closed tree has a branch of the requested depth.</summary>
public static class TreeProperty
{
    /// <summary>Checks for a branch of the given depth under a branching bound.</summary>
    /// <param name="branching">The maximum children per node.</param>
    /// <param name="depth">The requested branch length.</param>
    /// <param name="isNode">Whether a prefix path is a valid tree node.</param>
    /// <returns>True when a branch of the given depth exists.</returns>
    public static bool HasBranch(int branching, int depth, Func<int[], bool> isNode)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(branching);
        ArgumentOutOfRangeException.ThrowIfNegative(depth);
        ArgumentNullException.ThrowIfNull(isNode);
        return Search([], branching, depth, isNode);
    }

    private static bool Search(int[] prefix, int branching, int depth, Func<int[], bool> isNode)
    {
        if (prefix.Length == depth)
        {
            return true;
        }

        for (var child = 0; child < branching; child++)
        {
            var next = new int[prefix.Length + 1];
            Array.Copy(prefix, next, prefix.Length);
            next[^1] = child;

            if (isNode(next) && Search(next, branching, depth, isNode))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>Finite Ramsey checks: whether every colouring of a complete graph has a monochromatic clique.</summary>
public static class RamseyFacts
{
    /// <summary>Checks by exhaustive colouring that R(cliqueSize, cliqueSize)^colors ≤ vertices.</summary>
    /// <param name="vertices">The complete-graph vertex count.</param>
    /// <param name="cliqueSize">The target clique size.</param>
    /// <param name="colorCount">The number of edge colours.</param>
    /// <returns>True when every colouring contains a monochromatic target clique.</returns>
    public static bool EveryColoringHasMonochromaticClique(int vertices, int cliqueSize, int colorCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(vertices, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(cliqueSize, 2);
        ArgumentOutOfRangeException.ThrowIfLessThan(colorCount, 2);
        var edges = (vertices * (vertices - 1)) / 2;
        var totalColorings = (long)Math.Pow(colorCount, edges);

        if (totalColorings > 10_000_000)
        {
            throw new ArgumentOutOfRangeException(nameof(vertices), "The colouring enumeration is too large.");
        }

        var colors = new int[edges];
        for (var coloring = 0L; coloring < totalColorings; coloring++)
        {
            var value = coloring;
            for (var edge = 0; edge < edges; edge++)
            {
                colors[edge] = (int)(value % colorCount);
                value /= colorCount;
            }

            if (!HasMonochromaticClique(vertices, colors, cliqueSize))
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasMonochromaticClique(int vertices, int[] colors, int cliqueSize)
    {
        var edgeIndex = new int[vertices, vertices];
        var index = 0;

        for (var first = 0; first < vertices; first++)
        {
            for (var second = first + 1; second < vertices; second++)
            {
                edgeIndex[first, second] = index;
                edgeIndex[second, first] = index;
                index++;
            }
        }

        return SearchClique([], 0, vertices, colors, cliqueSize, edgeIndex);
    }

    private static bool SearchClique(
        List<int> chosen, int next, int vertices, int[] colors, int cliqueSize, int[,] edgeIndex)
    {
        if (chosen.Count == cliqueSize)
        {
            return true;
        }

        var remainingNeeded = cliqueSize - chosen.Count;
        for (var vertex = next; vertex <= vertices - remainingNeeded; vertex++)
        {
            if (chosen.Count > 0)
            {
                var candidate = new List<int>(chosen) { vertex };
                var color = -1;
                var consistent = true;

                for (var first = 0; first < candidate.Count && consistent; first++)
                {
                    for (var second = first + 1; second < candidate.Count; second++)
                    {
                        var edgeColor = colors[edgeIndex[candidate[first], candidate[second]]];
                        if (color < 0)
                        {
                            color = edgeColor;
                        }
                        else if (edgeColor != color)
                        {
                            consistent = false;
                            break;
                        }
                    }
                }

                if (!consistent)
                {
                    continue;
                }
            }

            chosen.Add(vertex);
            if (SearchClique(chosen, vertex + 1, vertices, colors, cliqueSize, edgeIndex))
            {
                return true;
            }

            chosen.RemoveAt(chosen.Count - 1);
        }

        return false;
    }
}
