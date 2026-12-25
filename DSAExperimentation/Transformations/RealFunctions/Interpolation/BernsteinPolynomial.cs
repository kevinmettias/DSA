using DSAExperimentation.Values.Numbers.Integers.Binomials;

namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

// The Bernstein polynomials of degree n at t are the chances of 0 to n successes in n trials that succeed with chance t. So the
// polynomial with coefficients c at t is the mean of c over the number of successes, and de Casteljau's recurrence finds it by
// taking the trials back one at a time. Each step is a mean of two numbers, so nothing cancels and no value leaves the
// range of the coefficients.
/// <summary>Polynomials given by their coefficients in Bernstein's basis, on the places from 0 to 1.</summary>
public static class BernsteinPolynomial
{
    /// <summary>Evaluates a polynomial by de Casteljau's recurrence.</summary>
    /// <param name="coefficients">The coefficients, one more than the degree.</param>
    /// <param name="place">The place, from 0 to 1.</param>
    /// <returns>The value.</returns>
    public static double Evaluate(IReadOnlyList<double> coefficients, double place)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        ArgumentOutOfRangeException.ThrowIfZero(coefficients.Count, nameof(coefficients));
        RequirePlace(place);
        double[] means = [.. coefficients];

        for (var trials = means.Length - 1; trials > 0; trials--)
        {
            for (var successes = 0; successes < trials; successes++)
            {
                means[successes] = ((1.0 - place) * means[successes]) + (place * means[successes + 1]);
            }
        }

        return means[0];
    }

    /// <summary>The values of the basis polynomials at a place.</summary>
    /// <param name="degree">The degree, at least 0.</param>
    /// <param name="place">The place, from 0 to 1.</param>
    /// <returns>The value of each of the degree + 1 basis polynomials.</returns>
    public static IReadOnlyList<double> Basis(int degree, double place)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degree);
        RequirePlace(place);
        var binomials = BinomialRow.Exact(degree);

        return
        [
            .. Enumerable.Range(0, degree + 1).Select(index =>
                (double)binomials[index] * Math.Pow(place, index) * Math.Pow(1.0 - place, degree - index)),
        ];
    }

    private static void RequirePlace(double place)
    {
        if (place is not (>= 0 and <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(place), place, "The place must be from 0 to 1.");
        }
    }
}
