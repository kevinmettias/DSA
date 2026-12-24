using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A Bode magnitude/phase sample.</summary>
/// <param name="Magnitude">The linear magnitude.</param>
/// <param name="MagnitudeDb">The magnitude in decibels.</param>
/// <param name="PhaseDegrees">The phase in degrees.</param>
public readonly record struct FrequencyResponse(double Magnitude, double MagnitudeDb, double PhaseDegrees);

/// <summary>The open-loop frequency response: Bode samples, Nyquist points and encirclements.</summary>
public static class OpenLoopResponse
{
    /// <summary>Samples the frequency response of a transfer function at a real frequency.</summary>
    /// <param name="function">The transfer function.</param>
    /// <param name="omega">The angular frequency, nonnegative.</param>
    /// <returns>The Bode response.</returns>
    public static FrequencyResponse Bode(TransferFunction function, double omega)
    {
        ArgumentNullException.ThrowIfNull(function);
        if (double.IsNaN(omega) || omega < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(omega));
        }

        var value = function.Evaluate(new Complex(0, omega));
        var magnitude = value.Magnitude;
        return new FrequencyResponse(
            magnitude,
            magnitude > 0 ? 20 * Math.Log10(magnitude) : double.NegativeInfinity,
            value.Phase * 180 / Math.PI);
    }

    /// <summary>Evaluates the open-loop transfer function on the imaginary axis.</summary>
    /// <param name="function">The open-loop transfer function.</param>
    /// <param name="omega">The angular frequency, nonnegative.</param>
    /// <returns>The Nyquist point at that frequency.</returns>
    public static Complex NyquistPoint(TransferFunction function, double omega)
    {
        ArgumentNullException.ThrowIfNull(function);
        if (double.IsNaN(omega) || omega < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(omega));
        }

        return function.Evaluate(new Complex(0, omega));
    }

    /// <summary>
    /// Counts the counterclockwise turns the Nyquist curve makes around −1. The contour passes a pole at the
    /// origin on its right, so that pole counts as stable.
    /// </summary>
    /// <param name="openLoop">A proper open-loop transfer function.</param>
    /// <returns>The winding number: open-loop less closed-loop poles in the right half-plane.</returns>
    /// <exception cref="ArgumentException">The numerator has the higher degree, so the curve is unbounded.</exception>
    /// <exception cref="InvalidOperationException">
    /// The curve runs through −1 or a pole lies on the imaginary axis away from the origin, so there is no
    /// winding number.
    /// </exception>
    public static int NyquistEncirclements(TransferFunction openLoop)
    {
        ArgumentNullException.ThrowIfNull(openLoop);
        var exact = CommonIntegerMultiple.Of([.. openLoop.Numerator, .. openLoop.Denominator]);
        var numerator = WithoutLeadingZeros(exact[..openLoop.Numerator.Count]);
        var denominator = WithoutLeadingZeros(exact[openLoop.Numerator.Count..]);

        if (numerator.Length == 0)
        {
            return 0;
        }

        if (numerator.Length > denominator.Length)
        {
            throw new ArgumentException("The transfer function must be proper.", nameof(openLoop));
        }

        var zeros = Array.FindIndex(numerator, coefficient => !coefficient.IsZero);
        var poles = Array.FindIndex(denominator, coefficient => !coefficient.IsZero);
        var shared = Math.Min(zeros, poles);
        var closed = denominator[shared..];

        for (var power = shared; power < numerator.Length; power++)
        {
            closed[power - shared] += numerator[power];
        }

        return WindingOfQuotient(closed, AwayFromTheOrigin(denominator[poles..], poles - shared));
    }

    private static BigInteger[] WithoutLeadingZeros(BigInteger[] coefficients) =>
        coefficients[..(Array.FindLastIndex(coefficients, coefficient => !coefficient.IsZero) + 1)];

    // Along the indented contour s turns by half a circle, exactly as s + 1 does along the axis itself, so
    // each pole at the origin can be moved to -1 without changing the count.
    private static BigInteger[] AwayFromTheOrigin(BigInteger[] denominator, int poles)
    {
        var moved = denominator;

        for (var pole = 0; pole < poles; pole++)
        {
            BigInteger[] next = [.. moved, BigInteger.Zero];
            for (var power = 0; power < moved.Length; power++)
            {
                next[power + 1] += moved[power];
            }

            moved = next;
        }

        return moved;
    }

    // 1 + G = p/q turns as p(jw) times the conjugate of q(jw) does, and that is X(w) + jY(w) for two
    // integer polynomials. Y/X is the tangent of the angle: a counterclockwise half-turn takes it once from
    // +infinity to -infinity, so the turns are half the negated Cauchy index. Nothing is sampled, so a slow
    // or lightly damped mode cannot fall between samples.
    private static int WindingOfQuotient(BigInteger[] numerator, BigInteger[] denominator)
    {
        var parts = (Real: new BigInteger[2 * numerator.Length], Imaginary: new BigInteger[2 * numerator.Length]);

        for (var first = 0; first < numerator.Length; first++)
        {
            for (var second = 0; second < denominator.Length; second++)
            {
                // The factor is j^first times (-j)^second.
                var quarterTurns = (first - second) & 3;
                var part = int.IsEvenInteger(quarterTurns) ? parts.Real : parts.Imaginary;
                var product = numerator[first] * denominator[second];
                part[first + second] += quarterTurns < 2 ? product : -product;
            }
        }

        if (numerator[^1].IsZero)
        {
            throw new InvalidOperationException("The curve runs through -1 at infinite frequency.");
        }

        var chain = SturmChain.Of(parts.Real, parts.Imaginary);

        if (SturmChain.DistinctRealRoots(chain.CommonDivisor) > 0)
        {
            throw new InvalidOperationException("The curve runs through -1 or a pole lies on the imaginary axis.");
        }

        return -chain.CauchyIndex / 2;
    }
}
