using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;

namespace DSAExperimentation.Transitions.LinearSystems;

/// <summary>A rational transfer function with real numerator and denominator coefficients.</summary>
public sealed class TransferFunction
{
    private readonly double[] _numerator;
    private readonly double[] _denominator;

    private TransferFunction(double[] numerator, double[] denominator)
    {
        _numerator = numerator;
        _denominator = denominator;
    }

    /// <summary>Creates a transfer function from numerator and denominator polynomials.</summary>
    /// <param name="numerator">Numerator coefficients in ascending order.</param>
    /// <param name="denominator">Denominator coefficients in ascending order.</param>
    /// <returns>The transfer function.</returns>
    public static TransferFunction Of(IReadOnlyList<double> numerator, IReadOnlyList<double> denominator)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        if (numerator.Count == 0 || denominator.Count == 0)
        {
            throw new ArgumentException("Numerator and denominator must be nonempty.");
        }

        if (denominator.All(coefficient => Math.Abs(coefficient) < 1e-12))
        {
            throw new ArgumentException("The denominator must not be the zero polynomial.", nameof(denominator));
        }

        return new TransferFunction(numerator.ToArray(), denominator.ToArray());
    }

    /// <summary>The numerator coefficients in ascending order.</summary>
    public IReadOnlyList<double> Numerator => _numerator;

    /// <summary>The denominator coefficients in ascending order.</summary>
    public IReadOnlyList<double> Denominator => _denominator;

    /// <summary>Evaluates the transfer function at a real value.</summary>
    /// <param name="s">The evaluation point.</param>
    /// <returns>The ratio of numerator and denominator.</returns>
    public double Evaluate(double s)
    {
        var denominator = Polynomial(_denominator, s);
        if (Math.Abs(denominator) < 1e-15)
        {
            throw new DivideByZeroException("The transfer function has a pole at this point.");
        }

        return Polynomial(_numerator, s) / denominator;
    }

    /// <summary>Evaluates the transfer function at a complex value.</summary>
    /// <param name="s">The evaluation point.</param>
    /// <returns>The complex ratio.</returns>
    public Complex Evaluate(Complex s)
    {
        var denominator = Polynomial(_denominator, s);
        if (denominator.Magnitude < 1e-15)
        {
            throw new DivideByZeroException("The transfer function has a pole at this point.");
        }

        return Polynomial(_numerator, s) / denominator;
    }

    /// <summary>The steady-state gain at zero frequency.</summary>
    public double DcGain => Evaluate(0.0);

    /// <summary>The poles of the transfer function.</summary>
    public Complex[] Poles => PolynomialRoots.Of(_denominator);

    /// <summary>
    /// True when every pole lies strictly in the open left half-plane, decided from the denominator's
    /// coefficients rather than from the rounded <see cref="Poles"/>.
    /// </summary>
    public bool IsStable => RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots(_denominator);

    /// <summary>Connects two systems in series.</summary>
    /// <param name="first">The first system.</param>
    /// <param name="second">The second system.</param>
    /// <returns>The series product.</returns>
    public static TransferFunction Series(TransferFunction first, TransferFunction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return new TransferFunction(
            Multiply(first._numerator, second._numerator),
            Multiply(first._denominator, second._denominator));
    }

    /// <summary>Closes a negative-feedback loop around a plant with a feedback transfer function.</summary>
    /// <param name="plant">The forward transfer function.</param>
    /// <param name="feedback">The feedback transfer function.</param>
    /// <returns>The closed-loop transfer function.</returns>
    public static TransferFunction NegativeFeedback(TransferFunction plant, TransferFunction feedback)
    {
        ArgumentNullException.ThrowIfNull(plant);
        ArgumentNullException.ThrowIfNull(feedback);
        var loop = Multiply(plant._numerator, feedback._numerator);
        var denominator = Add(
            Multiply(plant._denominator, feedback._denominator),
            loop);
        return new TransferFunction(
            Multiply(plant._numerator, feedback._denominator),
            denominator);
    }

    private static double Polynomial(double[] coefficients, double value)
    {
        var result = 0.0;
        for (var index = coefficients.Length - 1; index >= 0; index--)
        {
            result = (result * value) + coefficients[index];
        }

        return result;
    }

    private static Complex Polynomial(double[] coefficients, Complex value)
    {
        var result = Complex.Zero;
        for (var index = coefficients.Length - 1; index >= 0; index--)
        {
            result = (result * value) + coefficients[index];
        }

        return result;
    }

    private static double[] Multiply(double[] first, double[] second)
    {
        var result = new double[first.Length + second.Length - 1];
        for (var i = 0; i < first.Length; i++)
        {
            for (var j = 0; j < second.Length; j++)
            {
                result[i + j] += first[i] * second[j];
            }
        }

        return result;
    }

    private static double[] Add(double[] first, double[] second)
    {
        var length = Math.Max(first.Length, second.Length);
        var result = new double[length];
        for (var index = 0; index < first.Length; index++)
        {
            result[index] += first[index];
        }

        for (var index = 0; index < second.Length; index++)
        {
            result[index] += second[index];
        }

        return result;
    }
}
