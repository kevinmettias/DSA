using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

// Two formulas are equivalent when they agree under every valuation, so a class is a truth table, held as a number with a
// bit for each valuation. n variables have 2^n valuations, past a machine word from seven variables on.
/// <summary>Finite Lindenbaum-Tarski truth-table quotient of propositional formulas.</summary>
public static class LindenbaumTarski
{
    /// <summary>The number of equivalence classes of formulas over a fixed finite valuation set.</summary>
    /// <param name="assignments">The number of valuations, at least 0.</param>
    /// <returns>2^assignments truth-table classes.</returns>
    public static BigInteger QuotientSize(int assignments)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(assignments);

        return BigInteger.One << assignments;
    }

    /// <summary>Encodes a formula's truth table as its equivalence-class mask.</summary>
    /// <param name="evaluations">The formula's truth values on the assignments.</param>
    /// <returns>The bit-mask class.</returns>
    public static BigInteger TruthTableMask(ReadOnlySpan<bool> evaluations)
    {
        var mask = BigInteger.Zero;

        for (var index = evaluations.Length - 1; index >= 0; index--)
        {
            mask = (mask << 1) + (evaluations[index] ? 1 : 0);
        }

        return mask;
    }

    /// <summary>Says whether two truth-table masks lie in the same quotient class.</summary>
    /// <param name="left">One class mask.</param>
    /// <param name="right">The other class mask.</param>
    /// <returns>True when equal.</returns>
    public static bool Equivalent(BigInteger left, BigInteger right) => left == right;
}
