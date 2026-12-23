using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>The one-sided z-transform and its unit-circle frequency response.</summary>
public static class ZTransform
{
    /// <summary>Evaluates the finite sequence polynomial sum x[n] z^-n.</summary>
    /// <param name="sequence">The nonnegative-time sequence coefficients.</param>
    /// <param name="z">The evaluation point, nonzero.</param>
    /// <returns>The transform value.</returns>
    public static Complex Evaluate(IReadOnlyList<double> sequence, Complex z)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        if (z.Magnitude < 1e-15)
        {
            throw new ArgumentException("The z-transform point must be nonzero.", nameof(z));
        }

        var inverse = Complex.One / z;
        var power = Complex.One;
        var sum = Complex.Zero;
        foreach (var coefficient in sequence)
        {
            sum += coefficient * power;
            power *= inverse;
        }

        return sum;
    }

    /// <summary>Evaluates a rational transfer function in z^-1 on the unit circle.</summary>
    /// <param name="numerator">Numerator coefficients in z^-1.</param>
    /// <param name="denominator">Denominator coefficients in z^-1.</param>
    /// <param name="omega">The normalized angular frequency.</param>
    /// <returns>The complex frequency response.</returns>
    public static Complex FrequencyResponse(
        IReadOnlyList<double> numerator, IReadOnlyList<double> denominator, double omega)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        var z = Complex.FromPolarCoordinates(1, omega);
        var denominatorValue = Evaluate(denominator, z);
        if (denominatorValue.Magnitude < 1e-15)
        {
            throw new DivideByZeroException("The rational transform has a pole on the unit circle.");
        }

        return Evaluate(numerator, z) / denominatorValue;
    }
}
