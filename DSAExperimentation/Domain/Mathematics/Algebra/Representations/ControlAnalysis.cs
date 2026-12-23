using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A Bode magnitude/phase sample.</summary>
/// <param name="Magnitude">The linear magnitude.</param>
/// <param name="MagnitudeDb">The magnitude in decibels.</param>
/// <param name="PhaseDegrees">The phase in degrees.</param>
public readonly record struct FrequencyResponse(double Magnitude, double MagnitudeDb, double PhaseDegrees);

/// <summary>Frequency-domain analysis: Bode samples, Nyquist points and root-locus poles.</summary>
public static class ControlAnalysis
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

    /// <summary>Counts Nyquist encirclements of −1 by sampling the open-loop imaginary-axis response.</summary>
    /// <param name="openLoop">The open-loop transfer function.</param>
    /// <param name="maximumOmega">The positive frequency half-range.</param>
    /// <param name="samples">The number of interval samples, at least four.</param>
    /// <returns>The signed winding number of 1 + G(jω) around the origin.</returns>
    public static int NyquistEncirclements(
        TransferFunction openLoop, double maximumOmega = 1000.0, int samples = 20_000)
    {
        ArgumentNullException.ThrowIfNull(openLoop);
        if (maximumOmega <= 0 || samples < 4)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumOmega));
        }

        var totalTurn = 0.0;
        double? previousAngle = null;
        for (var index = 0; index <= samples; index++)
        {
            var omega = -maximumOmega + (2 * maximumOmega * index / samples);
            var value = openLoop.Evaluate(new Complex(0, omega)) + 1;
            if (value.Magnitude < 1e-10)
            {
                continue;
            }

            var angle = Math.Atan2(value.Imaginary, value.Real);
            if (previousAngle.HasValue)
            {
                var delta = angle - previousAngle.Value;
                while (delta > Math.PI)
                {
                    delta -= 2 * Math.PI;
                }

                while (delta < -Math.PI)
                {
                    delta += 2 * Math.PI;
                }

                totalTurn += delta;
            }

            previousAngle = angle;
        }

        return (int)Math.Round(totalTurn / (2 * Math.PI));
    }

    /// <summary>Computes the closed-loop poles for negative feedback with gain K.</summary>
    /// <param name="openLoop">The open-loop transfer function.</param>
    /// <param name="gain">The proportional gain.</param>
    /// <returns>The roots of D(s) + K N(s).</returns>
    public static Complex[] RootLocusPoles(TransferFunction openLoop, double gain)
    {
        ArgumentNullException.ThrowIfNull(openLoop);
        var degree = Math.Max(openLoop.Numerator.Count, openLoop.Denominator.Count) - 1;
        var characteristic = new double[degree + 1];
        for (var index = 0; index < openLoop.Denominator.Count; index++)
        {
            characteristic[index] += openLoop.Denominator[index];
        }

        for (var index = 0; index < openLoop.Numerator.Count; index++)
        {
            characteristic[index] += gain * openLoop.Numerator[index];
        }

        return PolynomialRoots.Of(characteristic);
    }
}
