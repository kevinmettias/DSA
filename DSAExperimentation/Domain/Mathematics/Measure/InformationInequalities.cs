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

    /// <summary>Checks the Ingleton inequality I(A;B|C) ≤ I(A;B|D) + I(A;B|C,D).</summary>
    /// <param name="conditionalMutualInformationABC">I(A;B|C).</param>
    /// <param name="conditionalMutualInformationABD">I(A;B|D).</param>
    /// <param name="conditionalMutualInformationABCD">I(A;B|C,D).</param>
    /// <returns>True when the Ingleton inequality holds.</returns>
    public static bool Ingleton(
        double conditionalMutualInformationABC,
        double conditionalMutualInformationABD,
        double conditionalMutualInformationABCD) =>
        conditionalMutualInformationABC <= conditionalMutualInformationABD + conditionalMutualInformationABCD + Tolerance;
}
