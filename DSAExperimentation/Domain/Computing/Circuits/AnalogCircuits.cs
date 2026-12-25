using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Domain.Computing.Circuits;

/// <summary>The Möbius transformation action of PSL(2, C) on the complex plane.</summary>
public static class MobiusTransform
{
    /// <summary>Applies z ↦ (a z + b) / (c z + d).</summary>
    /// <param name="z">The point.</param>
    /// <param name="a">The top-left coefficient.</param>
    /// <param name="b">The top-right coefficient.</param>
    /// <param name="c">The bottom-left coefficient.</param>
    /// <param name="d">The bottom-right coefficient.</param>
    /// <returns>The transformed point.</returns>
    public static Complex Apply(Complex z, Complex a, Complex b, Complex c, Complex d) =>
        ((a * z) + b) / ((c * z) + d);
}

/// <summary>Two-port transfer/scattering matrix cascading as complex matrix multiplication.</summary>
public static class TransferMatrixCascade
{
    /// <summary>Multiplies two two-by-two complex matrices, the cascade order left after right.</summary>
    /// <param name="first">The second network matrix.</param>
    /// <param name="second">The first network matrix.</param>
    /// <returns>The cascaded matrix.</returns>
    public static Complex[][] Multiply(Complex[][] first, Complex[][] second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var result = new Complex[2][];
        for (var row = 0; row < 2; row++)
        {
            result[row] = new Complex[2];
            for (var column = 0; column < 2; column++)
            {
                result[row][column] = (first[row][0] * second[0][column])
                    + (first[row][1] * second[1][column]);
            }
        }

        return result;
    }
}

/// <summary>Fortescue symmetrical components as a three-point transform over C.</summary>
public static class SymmetricalComponents
{
    /// <summary>
    /// Transforms three phase values into zero-, positive- and negative-sequence components.
    /// </summary>
    /// <param name="phase">The three phase values a, b and c.</param>
    /// <returns>The components [zero, positive, negative].</returns>
    public static Complex[] Transform(IReadOnlyList<Complex> phase)
    {
        ArgumentNullException.ThrowIfNull(phase);
        if (phase.Count != 3)
        {
            throw new ArgumentException("Symmetrical components need exactly three phases.", nameof(phase));
        }

        var a = new Complex(-0.5, Math.Sqrt(3.0) / 2.0);
        var aSquared = a * a;
        var zero = (phase[0] + phase[1] + phase[2]) / 3.0;
        var positive = (phase[0] + (a * phase[1]) + (aSquared * phase[2])) / 3.0;
        var negative = (phase[0] + (aSquared * phase[1]) + (a * phase[2])) / 3.0;
        return [zero, positive, negative];
    }
}
