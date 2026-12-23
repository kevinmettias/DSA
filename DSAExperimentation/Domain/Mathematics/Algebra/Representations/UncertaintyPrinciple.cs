namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Robertson commutator uncertainty bound witnesses.</summary>
public static class UncertaintyPrinciple
{
    /// <summary>Checks Δx Δp ≥ |⟨[x,p]⟩|/2.</summary>
    /// <param name="deltaX">The x uncertainty Δx.</param>
    /// <param name="deltaP">The p uncertainty Δp.</param>
    /// <param name="commutatorExpectation">The expectation of the commutator.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the Robertson inequality holds.</returns>
    public static bool SatisfiesRobertson(
        double deltaX, double deltaP, double commutatorExpectation, double tolerance = 1e-12) =>
        (deltaX * deltaP) + tolerance >= Math.Abs(commutatorExpectation) / 2.0;

    /// <summary>The right-hand commutator bound |commutator|/2.</summary>
    /// <param name="commutatorExpectation">The commutator expectation magnitude.</param>
    /// <returns>The bound.</returns>
    public static double Bound(double commutatorExpectation) => Math.Abs(commutatorExpectation) / 2.0;
}
