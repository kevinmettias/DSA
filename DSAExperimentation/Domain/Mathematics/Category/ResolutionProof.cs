namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A resolution proof step deriving a resolvent of two existing clauses.</summary>
/// <param name="FirstClause">The first clause index.</param>
/// <param name="SecondClause">The second clause index.</param>
/// <param name="Resolvent">The derived resolvent clause.</param>
public sealed record ResolutionStep(int FirstClause, int SecondClause, int[] Resolvent);

/// <summary>Finite resolution refutation checker.</summary>
public static class ResolutionProof
{
    /// <summary>Checks that every step is a valid resolution and the final clause set derives empty.</summary>
    /// <param name="clauses">The initial clauses as signed literals.</param>
    /// <param name="steps">The resolution steps.</param>
    /// <returns>True when the proof derives the empty clause.</returns>
    public static bool Verify(IReadOnlyList<int[]> clauses, IReadOnlyList<ResolutionStep> steps)
    {
        ArgumentNullException.ThrowIfNull(clauses);
        ArgumentNullException.ThrowIfNull(steps);
        if (clauses.Count == 0)
        {
            throw new ArgumentException("At least one initial clause is required.", nameof(clauses));
        }

        var proof = clauses.Select(clause => clause.ToArray()).ToList();
        foreach (var step in steps)
        {
            if (step.FirstClause < 0 || step.FirstClause >= proof.Count
                || step.SecondClause < 0 || step.SecondClause >= proof.Count)
            {
                return false;
            }

            var expected = Resolvents(proof[step.FirstClause], proof[step.SecondClause]);
            var normalized = Normalize(step.Resolvent);
            if (!expected.Any(candidate => candidate.SequenceEqual(normalized)))
            {
                return false;
            }

            proof.Add(normalized);
        }

        return proof.Any(clause => clause.Length == 0);
    }

    private static List<int[]> Resolvents(int[] first, int[] second)
    {
        var results = new List<int[]>();
        var firstSet = first.ToHashSet();
        var secondSet = second.ToHashSet();
        foreach (var pivot in firstSet)
        {
            if (!secondSet.Contains(-pivot))
            {
                continue;
            }

            var merged = firstSet.Where(literal => literal != pivot)
                .Concat(secondSet.Where(literal => literal != -pivot))
                .Distinct()
                .ToArray();
            if (merged.Any(literal => merged.Contains(-literal)))
            {
                continue;
            }

            results.Add(Normalize(merged));
        }

        return results;
    }

    private static int[] Normalize(int[] clause) =>
        clause.Distinct().Order().ToArray();
}
