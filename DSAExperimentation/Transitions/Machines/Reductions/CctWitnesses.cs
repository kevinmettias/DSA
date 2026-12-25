namespace DSAExperimentation.Transitions.Machines.Reductions;

/// <summary>Standard computational-complexity classes used by the inclusion witness.</summary>
public enum StandardComplexityClass
{
    /// <summary>Deterministic logarithmic space L.</summary>
    LogSpace = 0,

    /// <summary>Nondeterministic logarithmic space NL.</summary>
    Nl = 1,

    /// <summary>Deterministic polynomial time P.</summary>
    PolynomialTime = 2,

    /// <summary>Nondeterministic polynomial time NP.</summary>
    NondeterministicPolynomialTime = 3,

    /// <summary>Complement of NP.</summary>
    CoNondeterministicPolynomialTime = 4,

    /// <summary>Bounded-error probabilistic polynomial time BPP.</summary>
    Bpp = 5,

    /// <summary>Randomized polynomial time with one-sided error RP.</summary>
    Rp = 6,

    /// <summary>Bounded-error quantum polynomial time BQP.</summary>
    Bqp = 7,

    /// <summary>The polynomial hierarchy PH.</summary>
    PolynomialHierarchy = 8,

    /// <summary>Probabilistic polynomial time PP.</summary>
    Pp = 9,

    /// <summary>Polynomial space PSPACE.</summary>
    PolynomialSpace = 10,

    /// <summary>Deterministic exponential time EXP.</summary>
    ExponentialTime = 11,
}

/// <summary>Known inclusion relations among standard complexity classes.</summary>
public static class KnownComplexityInclusions
{
    private static readonly (StandardComplexityClass Small, StandardComplexityClass Large)[] BaseInclusions =
    [
        (StandardComplexityClass.LogSpace, StandardComplexityClass.Nl),
        (StandardComplexityClass.Nl, StandardComplexityClass.PolynomialTime),
        (StandardComplexityClass.PolynomialTime, StandardComplexityClass.NondeterministicPolynomialTime),
        (StandardComplexityClass.PolynomialTime, StandardComplexityClass.CoNondeterministicPolynomialTime),
        (StandardComplexityClass.PolynomialTime, StandardComplexityClass.Bpp),
        (StandardComplexityClass.PolynomialTime, StandardComplexityClass.Rp),
        (StandardComplexityClass.PolynomialTime, StandardComplexityClass.Bqp),
        (StandardComplexityClass.Rp, StandardComplexityClass.Bpp),
        (StandardComplexityClass.Rp, StandardComplexityClass.NondeterministicPolynomialTime),
        (StandardComplexityClass.Bpp, StandardComplexityClass.Pp),
        (StandardComplexityClass.Bpp, StandardComplexityClass.PolynomialHierarchy),
        (StandardComplexityClass.Bqp, StandardComplexityClass.Pp),
        (StandardComplexityClass.NondeterministicPolynomialTime, StandardComplexityClass.Pp),
        (StandardComplexityClass.CoNondeterministicPolynomialTime, StandardComplexityClass.Pp),
        (StandardComplexityClass.NondeterministicPolynomialTime, StandardComplexityClass.PolynomialHierarchy),
        (StandardComplexityClass.CoNondeterministicPolynomialTime, StandardComplexityClass.PolynomialHierarchy),
        (StandardComplexityClass.PolynomialHierarchy, StandardComplexityClass.PolynomialSpace),
        (StandardComplexityClass.Pp, StandardComplexityClass.PolynomialSpace),
        (StandardComplexityClass.PolynomialSpace, StandardComplexityClass.ExponentialTime),
    ];

    /// <summary>Tests a known inclusion, taking the transitive closure of the textbook facts.</summary>
    /// <param name="smaller">The candidate subclass.</param>
    /// <param name="larger">The candidate superclass.</param>
    /// <returns>True when the inclusion is known.</returns>
    public static bool IsContainedIn(StandardComplexityClass smaller, StandardComplexityClass larger)
    {
        if (smaller == larger)
        {
            return true;
        }

        var reachable = new bool[Enum.GetValues<StandardComplexityClass>().Length, Enum.GetValues<StandardComplexityClass>().Length];
        foreach (var (small, large) in BaseInclusions)
        {
            reachable[(int)small, (int)large] = true;
        }

        var count = reachable.GetLength(0);
        for (var pivot = 0; pivot < count; pivot++)
        {
            for (var from = 0; from < count; from++)
            {
                for (var to = 0; to < count; to++)
                {
                    if (reachable[from, pivot] && reachable[pivot, to])
                    {
                        reachable[from, to] = true;
                    }
                }
            }
        }

        return reachable[(int)smaller, (int)larger];
    }
}

/// <summary>Deterministic polynomial-time certificate verifiers for NP-style problems.</summary>
public static class ComplexityCertificates
{
    /// <summary>Verifies a truth assignment against a CNF formula of signed literals.</summary>
    /// <param name="clauses">Each clause is a list of nonzero signed variable indices.</param>
    /// <param name="assignment">One Boolean value per variable, indexed from one.</param>
    /// <returns>True when every clause is satisfied.</returns>
    public static bool VerifyCnf(IReadOnlyList<int[]> clauses, IReadOnlyList<bool> assignment)
    {
        ArgumentNullException.ThrowIfNull(clauses);
        ArgumentNullException.ThrowIfNull(assignment);
        foreach (var clause in clauses)
        {
            if (clause.Length == 0)
            {
                return false;
            }

            var satisfied = false;
            foreach (var literal in clause)
            {
                if (literal == 0)
                {
                    throw new ArgumentException("CNF literals must be nonzero.", nameof(clauses));
                }

                var variable = Math.Abs(literal) - 1;
                if (variable < 0 || variable >= assignment.Count)
                {
                    return false;
                }

                var value = assignment[variable];
                if (literal < 0)
                {
                    value = !value;
                }

                if (value)
                {
                    satisfied = true;
                    break;
                }
            }

            if (!satisfied)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Verifies a proper colouring of a graph.</summary>
    /// <param name="edges">The graph edges.</param>
    /// <param name="colours">One colour per endpoint index.</param>
    /// <param name="colourCount">The number of permitted colours.</param>
    /// <returns>True when every edge joins different colours.</returns>
    public static bool VerifyGraphColouring(
        IReadOnlyList<(int First, int Second)> edges, IReadOnlyList<int> colours, int colourCount = 3)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(colours);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(colourCount);
        if (colours.Any(colour => colour < 0 || colour >= colourCount))
        {
            return false;
        }

        foreach (var (first, second) in edges)
        {
            if (first < 0 || second < 0 || first >= colours.Count || second >= colours.Count)
            {
                return false;
            }

            if (colours[first] == colours[second])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Verifies a vertex-cover certificate of size at most the budget.</summary>
    /// <param name="edges">The graph edges.</param>
    /// <param name="cover">The candidate vertex set.</param>
    /// <param name="budget">The allowed cover size.</param>
    /// <returns>True when the cover touches every edge and fits the budget.</returns>
    public static bool VerifyVertexCover(
        IReadOnlyList<(int First, int Second)> edges, IReadOnlySet<int> cover, int budget)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(cover);
        ArgumentOutOfRangeException.ThrowIfNegative(budget);
        return cover.Count <= budget && edges.All(edge => cover.Contains(edge.First) || cover.Contains(edge.Second));
    }

    /// <summary>Verifies an independent-set certificate of size at least the requirement.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The graph edges.</param>
    /// <param name="selected">The candidate independent set.</param>
    /// <param name="requiredSize">The demanded minimum size.</param>
    /// <returns>True when the set is independent and large enough.</returns>
    public static bool VerifyIndependentSet(
        int vertexCount,
        IReadOnlyList<(int First, int Second)> edges,
        IReadOnlySet<int> selected,
        int requiredSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vertexCount);
        ArgumentOutOfRangeException.ThrowIfNegative(requiredSize);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(selected);
        if (selected.Count < requiredSize || selected.Any(vertex => vertex < 0 || vertex >= vertexCount))
        {
            return false;
        }

        return edges.All(edge => !(selected.Contains(edge.First) && selected.Contains(edge.Second)));
    }
}

/// <summary>The vertex-cover to independent-set reduction as a finite witness.</summary>
public static class ReductionWitnesses
{
    /// <summary>Maps vertex cover (G, k) to independent set (G, |V| − k).</summary>
    /// <param name="vertexCount">The number of vertices in G.</param>
    /// <param name="vertexCoverBudget">The cover budget k.</param>
    /// <returns>The vertex count and independent-set requirement n − k.</returns>
    public static (int VertexCount, int IndependentSetSize) VertexCoverToIndependentSet(
        int vertexCount, int vertexCoverBudget)
    {
        if (vertexCount < 0 || vertexCoverBudget < 0 || vertexCoverBudget > vertexCount)
        {
            throw new ArgumentOutOfRangeException(nameof(vertexCoverBudget));
        }

        return (vertexCount, vertexCount - vertexCoverBudget);
    }
}

/// <summary>Savitch-style recursive reachability with sublinear-space decomposition.</summary>
public static class SavitchReachability
{
    /// <summary>Decides whether a directed path exists from source to target.</summary>
    /// <param name="adjacency">The square adjacency matrix.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="target">The target vertex.</param>
    /// <returns>True when target is reachable from source.</returns>
    public static bool Reachable(bool[][] adjacency, int source, int target)
    {
        ArgumentNullException.ThrowIfNull(adjacency);
        var count = adjacency.Length;
        if (count == 0 || adjacency.Any(row => row.Length != count))
        {
            throw new ArgumentException("Adjacency must be a nonempty square matrix.", nameof(adjacency));
        }

        if (source < 0 || source >= count)
        {
            throw new ArgumentOutOfRangeException(nameof(source));
        }

        if (target < 0 || target >= count)
        {
            throw new ArgumentOutOfRangeException(nameof(target));
        }

        var doublings = 0;
        while ((1 << doublings) < count)
        {
            doublings++;
        }

        return Reach(adjacency, source, target, doublings);
    }

    private static bool Reach(bool[][] adjacency, int source, int target, int depth)
    {
        if (source == target)
        {
            return true;
        }

        if (depth == 0)
        {
            return adjacency[source][target];
        }

        for (var middle = 0; middle < adjacency.Length; middle++)
        {
            if (Reach(adjacency, source, middle, depth - 1) && Reach(adjacency, middle, target, depth - 1))
            {
                return true;
            }
        }

        return false;
    }
}
