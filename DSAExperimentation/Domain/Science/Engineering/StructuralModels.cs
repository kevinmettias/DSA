namespace DSAExperimentation.Domain.Science.Engineering;

/// <summary>Finite structural mechanics witnesses.</summary>
public static class StructuralModels
{
    /// <summary>The axial stiffness matrix (EA/L)[[1,−1],[−1,1]] of a bar element.</summary>
    /// <param name="axialRigidity">The product EA.</param>
    /// <param name="length">The element length, positive.</param>
    /// <returns>The two-by-two stiffness matrix.</returns>
    public static double[][] BarStiffness(double axialRigidity, double length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        var factor = axialRigidity / length;
        return
        [
            [factor, -factor],
            [-factor, factor],
        ];
    }

    /// <summary>The tip deflection P L³/(3 E I) of a cantilever with an end point load.</summary>
    /// <param name="load">The tip point load.</param>
    /// <param name="length">The cantilever length, positive.</param>
    /// <param name="youngsModulus">The positive Young's modulus.</param>
    /// <param name="secondMoment">The positive area moment of inertia.</param>
    /// <returns>The tip deflection.</returns>
    public static double CantileverTipDeflection(
        double load, double length, double youngsModulus, double secondMoment)
    {
        if (length <= 0 || youngsModulus <= 0 || secondMoment <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        return load * Math.Pow(length, 3) / (3 * youngsModulus * secondMoment);
    }
}
