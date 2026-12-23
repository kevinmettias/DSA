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
