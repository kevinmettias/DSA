namespace DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

/// <summary>Finite Lindenbaum-Tarski truth-table quotient of propositional formulas.</summary>
public static class LindenbaumTarski
{
    /// <summary>The number of equivalence classes of formulas over a fixed finite valuation set.</summary>
    /// <param name="assignments">The number of valuations.</param>
    /// <returns>2^assignments truth-table classes.</returns>
    public static int QuotientSize(int assignments) => assignments < 0 ? 0 : 1 << assignments;

    /// <summary>Encodes a formula's truth table as its equivalence-class mask.</summary>
    /// <param name="evaluations">The formula's truth values on the assignments.</param>
    /// <returns>The bit-mask class.</returns>
    public static int TruthTableMask(ReadOnlySpan<bool> evaluations)
    {
        var mask = 0;

        for (var index = 0; index < evaluations.Length; index++)
        {
            if (evaluations[index])
            {
                mask |= 1 << index;
            }
        }

        return mask;
    }

    /// <summary>Says whether two truth-table masks lie in the same quotient class.</summary>
    /// <param name="left">One class mask.</param>
    /// <param name="right">The other class mask.</param>
    /// <returns>True when equal.</returns>
    public static bool Equivalent(int left, int right) => left == right;
}
