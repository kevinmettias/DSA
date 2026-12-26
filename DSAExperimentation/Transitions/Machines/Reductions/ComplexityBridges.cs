using DSAExperimentation.Relations.Orders;
using DSAExperimentation.Relations.Orders.FixedPoints;

namespace DSAExperimentation.Transitions.Machines.Reductions;

/// <summary>FPT bounded-search-tree vertex cover: a parameterized fixed-parameter tractable witness.</summary>
public static class FptVertexCover
{
    /// <summary>Says whether a vertex cover of size at most budget exists.</summary>
    /// <param name="edges">The graph edges as vertex pairs.</param>
    /// <param name="budget">The parameter k.</param>
    /// <returns>True when a cover of size at most k exists.</returns>
    public static bool HasCover(IReadOnlyList<(int First, int Second)> edges, int budget)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegative(budget);
        return Search(edges, budget);
    }

    private static bool Search(IReadOnlyList<(int First, int Second)> edges, int budget)
    {
        if (edges.Count == 0)
        {
            return true;
        }

        if (budget == 0)
        {
            return false;
        }

        var (first, second) = edges[0];
        return Search(Without(edges, first), budget - 1) || Search(Without(edges, second), budget - 1);
    }

    private static IReadOnlyList<(int First, int Second)> Without(
        IReadOnlyList<(int First, int Second)> edges, int vertex) =>
        [.. edges.Where(edge => edge.First != vertex && edge.Second != vertex)];
}

/// <summary>A finite Fagin-style existential second-order witness: graph 3-colouring by unary relations.</summary>
public static class DescriptiveColouring
{
    /// <summary>Searches for three unary colour relations partitioning the vertices.</summary>
    /// <param name="adjacency">The graph adjacency matrix; an edge may be marked in either direction, and a loop leaves no colour for its vertex.</param>
    /// <returns>True when a proper three-colouring exists.</returns>
    public static bool IsThreeColorable(bool[][] adjacency)
    {
        ArgumentNullException.ThrowIfNull(adjacency);
        var count = adjacency.Length;
        var colors = new int[count];
        return Assign(0, count, adjacency, colors);
    }

    private static bool Assign(int vertex, int count, bool[][] adjacency, int[] colors)
    {
        if (vertex == count)
        {
            return true;
        }

        if (adjacency[vertex][vertex])
        {
            return false;
        }

        for (var color = 0; color < 3; color++)
        {
            var valid = true;
            for (var other = 0; other < vertex; other++)
            {
                if ((adjacency[vertex][other] || adjacency[other][vertex]) && colors[other] == color)
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
            {
                continue;
            }

            colors[vertex] = color;
            if (Assign(vertex + 1, count, adjacency, colors))
            {
                return true;
            }
        }

        return false;
    }
}
