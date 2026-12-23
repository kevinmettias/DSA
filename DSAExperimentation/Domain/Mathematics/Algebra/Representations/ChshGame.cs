namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The CHSH nonlocal game: classical value 3/4, quantum value cos²(π/8).</summary>
public static class ChshGame
{
    /// <summary>The best classical success probability, 3/4.</summary>
    public const double ClassicalValue = 0.75;

    /// <summary>The optimal quantum success probability, cos²(π/8) = (2 + √2)/4.</summary>
    public static double QuantumValue => (2.0 + Math.Sqrt(2.0)) / 4.0;
}
