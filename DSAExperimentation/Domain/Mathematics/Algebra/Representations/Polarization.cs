using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Polarization states as Jones vectors in U52's C².</summary>
public static class Polarization
{
    /// <summary>The linear polarization Jones vector (cos θ, sin θ).</summary>
    /// <param name="angle">The polarization angle in radians.</param>
    /// <returns>A normalized two-component complex vector.</returns>
    public static ComplexVector Linear(double angle) =>
        new(new Complex(Math.Cos(angle), 0.0), new Complex(Math.Sin(angle), 0.0));
}
