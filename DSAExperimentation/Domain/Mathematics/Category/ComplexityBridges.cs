using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The quantifier kind of a polynomial-hierarchy class.</summary>
public enum PolynomialKind
{
    /// <summary>Existential Σ.</summary>
    Sigma,

    /// <summary>Universal Π.</summary>
    Pi,

    /// <summary>Deterministic Δ.</summary>
    Delta,
}

/// <summary>A polynomial-hierarchy class with its inclusion order.</summary>
/// <param name="Kind">The quantifier kind.</param>
/// <param name="Level">The alternation level; Δ₀ is P.</param>
public readonly record struct PolynomialHierarchyClass(PolynomialKind Kind, int Level)
    : IPartialOrder<PolynomialHierarchyClass>
{
    /// <summary>P, the deterministic class Δ₀.</summary>
    public static PolynomialHierarchyClass Deterministic => new(PolynomialKind.Delta, 0);

    /// <summary>NP, the existential class Σ₁.</summary>
    public static PolynomialHierarchyClass Nondeterministic => new(PolynomialKind.Sigma, 1);

    /// <summary>coNP, the universal class Π₁.</summary>
    public static PolynomialHierarchyClass CoNondeterministic => new(PolynomialKind.Pi, 1);

    /// <summary>Says whether one class is contained in another by known inclusions.</summary>
    /// <param name="left">The candidate subclass.</param>
    /// <param name="right">The candidate superclass.</param>
    /// <returns>True when left ⊆ right.</returns>
    public static bool LessThanOrEqual(PolynomialHierarchyClass left, PolynomialHierarchyClass right)
    {
        if (left.Level < right.Level)
        {
            return true;
        }

        if (left.Level > right.Level)
        {
            return false;
        }

        if (right.Kind == PolynomialKind.Delta)
        {
            return left.Kind == PolynomialKind.Delta;
        }

        return left.Kind == PolynomialKind.Delta || left.Kind == right.Kind;
    }
}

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
    /// <param name="adjacency">The graph adjacency matrix.</param>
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

        for (var color = 0; color < 3; color++)
        {
            var valid = true;
            for (var other = 0; other < vertex; other++)
            {
                if (adjacency[vertex][other] && colors[other] == color)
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

/// <summary>Documented complexity-theory bridges.</summary>
public static class ComplexityBridges
{
    /// <summary>Fagin's theorem: NP is existential second-order logic.</summary>
    public const string Fagin = "NP = existential second-order logic (Fagin's theorem).";

    /// <summary>The polynomial hierarchy is the feasible analog of the arithmetical hierarchy.</summary>
    public const string PolynomialHierarchy = "The polynomial hierarchy extends NP by alternating quantifiers.";

    /// <summary>IP = PSPACE, and randomized classes BPP and RP are probabilistic-time classes.</summary>
    public const string InteractiveAndRandomized = "IP = PSPACE; BPP and RP are bounded-error probabilistic classes.";

    /// <summary>Parameterized complexity: FPT admits f(k) n^O(1) algorithms; W[1] is its hierarchy.</summary>
    public const string Parameterized = "FPT algorithms run in f(k) n^O(1); W[1] is the parameterized hierarchy.";
}
