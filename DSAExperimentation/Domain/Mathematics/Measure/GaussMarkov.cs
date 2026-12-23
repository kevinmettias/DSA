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
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when Xᵀr = 0 including the intercept column.</returns>
    public static bool ResidualsOrthogonalToDesign(
        IReadOnlyList<double[]> features, IReadOnlyList<double> response, double tolerance = 1e-9)
    {
        var residuals = Residuals(features, response);
        if (Math.Abs(residuals.Sum()) > tolerance)
        {
            return false;
        }

        var width = features[0].Length;
        for (var column = 0; column < width; column++)
        {
            var dot = 0.0;
            for (var sample = 0; sample < residuals.Length; sample++)
            {
                dot += features[sample][column] * residuals[sample];
            }

            if (Math.Abs(dot) > tolerance)
            {
                return false;
            }
        }

        return true;
    }
}
