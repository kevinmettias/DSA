namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Shannon and Ingleton linear information inequalities over entropy values.</summary>
public static class InformationInequalities
{
    private const double Tolerance = 1e-9;

    /// <summary>Checks nonnegativity, monotonicity and submodularity for H(X), H(Y), H(X,Y).</summary>
    /// <param name="entropyX">H(X).</param>
    /// <param name="entropyY">H(Y).</param>
    /// <param name="entropyXY">H(X,Y).</param>
    /// <returns>True when all basic Shannon inequalities hold.</returns>
    public static bool Shannon(double entropyX, double entropyY, double entropyXY) =>
        entropyX >= -Tolerance
        && entropyY >= -Tolerance
        && entropyXY >= entropyX - Tolerance
        && entropyXY >= entropyY - Tolerance
        && entropyX + entropyY >= entropyXY - Tolerance;

    /// <summary>Checks the Ingleton inequality I(A;B) ≤ I(A;B|C) + I(A;B|D) + I(C;D).</summary>
    /// <remarks>Entropies of linear random variables satisfy it; entropies in general need not.</remarks>
    /// <param name="mutualInformationAB">I(A;B).</param>
    /// <param name="mutualInformationABGivenC">I(A;B|C).</param>
    /// <param name="mutualInformationABGivenD">I(A;B|D).</param>
    /// <param name="mutualInformationCD">I(C;D).</param>
    /// <returns>True when the Ingleton inequality holds.</returns>
    public static bool Ingleton(
        double mutualInformationAB,
        double mutualInformationABGivenC,
        double mutualInformationABGivenD,
        double mutualInformationCD) =>
        mutualInformationAB
            <= mutualInformationABGivenC + mutualInformationABGivenD + mutualInformationCD + Tolerance;
}
