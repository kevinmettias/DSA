using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps.Factorizations;

namespace DSAExperimentation.Transformations.ComplexFunctions;

// A polynomial has no poles, so a power series stops being of use at the nearest pole of its function, however many
// terms it has. A quotient of two polynomials that starts with the same series has poles of its own, puts them near the
// function's, and often goes on being right far beyond (Padé, 1892).
/// <summary>The quotient of two polynomials with the same first powers as a given series.</summary>
public sealed class PadeApproximant
{
    /// <summary>The polynomial above, the constant first.</summary>
    public IReadOnlyList<double> Numerator { get; }

    /// <summary>The polynomial below, the constant, which is 1, first.</summary>
    public IReadOnlyList<double> Denominator { get; }

    private PadeApproximant(double[] numerator, double[] denominator) => (Numerator, Denominator) = (numerator, denominator);

    /// <summary>Finds the quotient of a series.</summary>
    /// <param name="series">The coefficients, the constant first, as many as the degrees together and one more at least.</param>
    /// <param name="above">The degree of the polynomial above.</param>
    /// <param name="below">The degree of the polynomial below.</param>
    /// <returns>The quotient.</returns>
    /// <exception cref="InvalidOperationException">No quotient of these degrees starts with the series, or more than one does.</exception>
    public static PadeApproximant Of(IReadOnlyList<double> series, int above, int below)
    {
        ArgumentNullException.ThrowIfNull(series);
        ArgumentOutOfRangeException.ThrowIfNegative(above);
        ArgumentOutOfRangeException.ThrowIfNegative(below);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(series.Count, above + below, nameof(series));

        // The powers past the numerator's degree have to vanish in the product of the series and the denominator.
        var equations = new double[below, below];
        var right = new double[below];

        for (var row = 0; row < below; row++)
        {
            right[row] = -series[above + 1 + row];

            for (var column = 0; column < below; column++)
            {
                var power = above + row - column;
                equations[row, column] = power >= 0 ? series[power] : 0;
            }
        }

        var factors = LuFactorization.Of(equations);

        if (factors.IsSingular)
        {
            throw new InvalidOperationException("No one quotient of these degrees starts with the series.");
        }

        factors.Solve(right, right);
        double[] denominator = [1, .. right];
        double[] numerator = [.. Enumerable.Range(0, above + 1).Select(power => Enumerable.Range(0, Math.Min(power, below) + 1).Sum(index => denominator[index] * series[power - index]))];

        return new(numerator, denominator);
    }

    /// <summary>Reads the quotient.</summary>
    /// <param name="at">Where.</param>
    /// <returns>Its value.</returns>
    public Complex Evaluate(Complex at) => ValueOf(Numerator, at) / ValueOf(Denominator, at);

    private static Complex ValueOf(IReadOnlyList<double> polynomial, Complex at) =>
        polynomial.Reverse().Aggregate(Complex.Zero, (value, coefficient) => (value * at) + coefficient);
}
