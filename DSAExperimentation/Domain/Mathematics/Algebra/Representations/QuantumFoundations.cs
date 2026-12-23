using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The classical and Tsirelson bounds for the CHSH Bell inequality.</summary>
public static class TsirelsonBound
{
    /// <summary>The classical CHSH local-realistic bound, 2.</summary>
    public static double ClassicalValue => 2.0;

    /// <summary>The quantum Tsirelson bound, 2√2.</summary>
    public static double QuantumValue => 2.0 * Math.Sqrt(2.0);

    /// <summary>The maximum CHSH correlation expected for the optimal quantum strategy.</summary>
    /// <returns>The Tsirelson value.</returns>
    public static double Correlator() => QuantumValue;
}

/// <summary>Finite linearity contradiction behind the no-cloning theorem.</summary>
public static class NoCloning
{
    /// <summary>Computes the gap between the linear extension of a basis-cloning map and a cloned superposition.</summary>
    /// <returns>The Euclidean distance between the linearly extended image and the cloned product state.</returns>
    public static double LinearityGap()
    {
        var root = 1.0 / Math.Sqrt(2.0);
        // Linearly extending U|00>=|00>, U|10>=|11> gives (|00>+|11>)/sqrt(2) on (|0>+|1>)/sqrt(2) |0>.
        Complex[] linearImage =
        [
            new(root, 0), Complex.Zero, Complex.Zero, new(root, 0),
        ];
        // A cloning map would instead produce |+>|+> = (|00>+|01>+|10>+|11>)/2.
        Complex[] cloneImage =
        [
            new(0.5, 0), new(0.5, 0), new(0.5, 0), new(0.5, 0),
        ];
        var squared = 0.0;
        for (var index = 0; index < 4; index++)
        {
            squared += (linearImage[index] - cloneImage[index]).SquaredMagnitude;
        }

        return Math.Sqrt(squared);
    }

    /// <summary>Checks whether the linear extension differs from the cloned superposition.</summary>
    /// <returns>True when the cloning map violates linearity.</returns>
    public static bool LinearityForbidsClone() => LinearityGap() > 1e-9;
}
