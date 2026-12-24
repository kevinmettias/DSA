namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Finite Gauss-Markov OLS residual orthogonality and projection witness.</summary>
public static class GaussMarkov
{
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
