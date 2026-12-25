using DSAExperimentation.Relations.Spaces.Forms;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>The best linear unbiased estimates in a linear model, and the residuals of least squares.</summary>
public static class GaussMarkov
{
    // The responses are y = Xβ + e, where the errors e have mean 0 and covariances V. The estimate wᵀy of cᵀβ is right on average
    // for every β when Xᵀw = c, and its variance is wᵀVw. At the least of these the gradient Vw is a combination of the columns
    // of X. Both conditions together are one linear system, which also holds when V or XᵀX has no inverse.
    /// <summary>The weights of the responses in the best linear unbiased estimate of a combination of the coefficients.</summary>
    /// <param name="design">For each response, the factor of each coefficient.</param>
    /// <param name="covariance">The covariances of the errors.</param>
    /// <param name="combination">The factor of each coefficient in what is to be estimated.</param>
    /// <returns>
    /// The weight of each response, or null when no linear estimate is right on average, since the responses do not depend on
    /// that combination.
    /// </returns>
    public static Rational[]? BestWeights(
        IReadOnlyList<Rational[]> design, IReadOnlyList<Rational[]> covariance, IReadOnlyList<Rational> combination)
    {
        ArgumentNullException.ThrowIfNull(design);
        ArgumentNullException.ThrowIfNull(covariance);
        ArgumentNullException.ThrowIfNull(combination);
        var (responses, coefficients) = (design.Count, combination.Count);

        if (design.Any(row => row.Length != coefficients))
        {
            throw new ArgumentException("Each response needs a factor for each coefficient.", nameof(design));
        }

        if (covariance.Count != responses
            || covariance.Any(row => row.Length != responses)
            || covariance.Index().Any(row => row.Item.Index().Any(entry => entry.Item != covariance[entry.Index][row.Index])))
        {
            throw new ArgumentException("The covariances must form a symmetric matrix with a row for each response.", nameof(covariance));
        }

        Rational[][] system =
        [
            .. covariance.Zip(design, (row, factors) => (Rational[])[.. row, .. factors]),
            .. Enumerable.Range(0, coefficients).Select(coefficient =>
                (Rational[])[.. design.Select(row => row[coefficient]), .. new Rational[coefficients]]),
        ];

        return FieldElimination<Rational, Rational>.Solve(system, [.. new Rational[responses], .. combination], responses + coefficients)?[..responses];
    }

    /// <summary>The variance of a weighted sum of responses.</summary>
    /// <param name="weights">The weight of each response.</param>
    /// <param name="covariance">The covariances of the responses.</param>
    /// <returns>The variance.</returns>
    public static Rational Variance(IReadOnlyList<Rational> weights, IReadOnlyList<Rational[]> covariance)
    {
        ArgumentNullException.ThrowIfNull(weights);
        ArgumentNullException.ThrowIfNull(covariance);

        return FiniteLaw.Sum(weights.Zip(covariance, (weight, row) => weight * FiniteLaw.Sum(weights.Zip(row, Rational.Multiply))));
    }

    /// <summary>Computes residuals of linear least squares with an intercept.</summary>
    /// <param name="features">Feature rows.</param>
    /// <param name="response">Response values.</param>
    /// <returns>The residuals r = y − Xβ.</returns>
    public static double[] Residuals(IReadOnlyList<double[]> features, IReadOnlyList<double> response)
    {
        ArgumentNullException.ThrowIfNull(features);
        ArgumentNullException.ThrowIfNull(response);
        var coefficients = SecondMomentEstimators.OlsWithIntercept(features, response);
        var residuals = new double[response.Count];
        for (var sample = 0; sample < response.Count; sample++)
        {
            var prediction = coefficients[0];
            for (var column = 0; column < features[sample].Length; column++)
            {
                prediction += coefficients[column + 1] * features[sample][column];
            }

            residuals[sample] = response[sample] - prediction;
        }

        return residuals;
    }

    /// <summary>Checks that residuals are orthogonal to intercept and every design column.</summary>
    /// <param name="features">Feature rows.</param>
    /// <param name="response">Response values.</param>
    /// <param name="tolerance">The numerical tolerance, as a fraction of the length of a column times that of the response.</param>
    /// <returns>True when Xᵀr = 0 including the intercept column.</returns>
    public static bool ResidualsOrthogonalToDesign(
        IReadOnlyList<double[]> features, IReadOnlyList<double> response, double tolerance = 1e-9)
    {
        var residuals = Residuals(features, response);
        var length = EuclideanInnerProduct.L2Norm(response);
        double[] intercept = [.. response.Select(_ => 1.0)];

        return Enumerable.Range(0, features[0].Length)
            .Select(column => features.Select(row => row[column]).ToArray())
            .Append(intercept)
            .All(column => Math.Abs(EuclideanInnerProduct.InnerProduct(column, residuals))
                <= tolerance * EuclideanInnerProduct.L2Norm(column) * length);
    }
}
