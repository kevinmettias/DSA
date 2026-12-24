namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>Christoffel symbols, curvature tensors and geodesic checks for a metric.</summary>
public static class RiemannianCurvature
{
    private const double Tolerance = 1e-5;
    private const double FiniteDifferenceStep = 1e-5;
    private const double RoundingPerSquaredSpeed = 1e-9;

    /// <summary>Computes the Levi-Civita Christoffel symbols Γ^k_ij at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>A [dimension, dimension, dimension] array indexed [k, i, j].</returns>
    public static double[,,] Christoffel(IRiemannianMetric metric, double[] point)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);
        var dimension = metric.Dimension;
        var metricValues = Components(metric, point);

        var inverse = Invert(metricValues);
        var gamma = new double[dimension, dimension, dimension];

        for (var upper = 0; upper < dimension; upper++)
        {
            for (var first = 0; first < dimension; first++)
            {
                for (var second = 0; second < dimension; second++)
                {
                    var sum = 0.0;

                    for (var lower = 0; lower < dimension; lower++)
                    {
                        var term = metric.Derivative(second, lower, first, point)
                            + metric.Derivative(first, lower, second, point)
                            - metric.Derivative(first, second, lower, point);
                        sum += inverse[upper, lower] * term;
                    }

                    gamma[upper, first, second] = 0.5 * sum;
                }
            }
        }

        return gamma;
    }

    /// <summary>Checks that the Levi-Civita connection is torsion-free: Γ^k_ij = Γ^k_ji.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>True when the symmetry holds at the point.</returns>
    public static bool IsTorsionFree(IRiemannianMetric metric, double[] point)
    {
        var gamma = Christoffel(metric, point);
        var dimension = metric.Dimension;

        for (var upper = 0; upper < dimension; upper++)
        {
            for (var first = 0; first < dimension; first++)
            {
                for (var second = 0; second < dimension; second++)
                {
                    if (Math.Abs(gamma[upper, first, second] - gamma[upper, second, first]) > Tolerance)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    // The connection is built from the derivatives that the metric states. Those cancel here whatever they are, so the
    // components are differentiated numerically instead, which finds a stated derivative that is wrong.
    /// <summary>Checks metric compatibility ∇_k g_ij = 0 at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>True when ∂_k g_ij - Γ^m_ki g_mj - Γ^m_kj g_im vanishes.</returns>
    public static bool IsMetricCompatible(IRiemannianMetric metric, double[] point)
    {
        ArgumentNullException.ThrowIfNull(metric);
        var gamma = Christoffel(metric, point);
        var dimension = metric.Dimension;

        var values = Components(metric, point);
        var largest = values.Cast<double>().Max(Math.Abs);

        for (var coordinate = 0; coordinate < dimension; coordinate++)
        {
            var plus = (double[])point.Clone();
            var minus = (double[])point.Clone();
            plus[coordinate] += FiniteDifferenceStep;
            minus[coordinate] -= FiniteDifferenceStep;

            for (var first = 0; first < dimension; first++)
            {
                for (var second = 0; second < dimension; second++)
                {
                    var covariant = (metric.Component(first, second, plus) - metric.Component(first, second, minus))
                        / (2.0 * FiniteDifferenceStep);

                    for (var middle = 0; middle < dimension; middle++)
                    {
                        covariant -= gamma[middle, coordinate, first] * values[middle, second];
                        covariant -= gamma[middle, coordinate, second] * values[first, middle];
                    }

                    if (!(Math.Abs(covariant) <= Tolerance * largest))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Computes the lower Riemann curvature tensor R_ρσμν at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>A rank-four array indexed [rho, sigma, mu, nu].</returns>
    public static double[,,,] RiemannTensor(IRiemannianMetric metric, double[] point)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);
        var dimension = metric.Dimension;
        var gamma = Christoffel(metric, point);
        var derivatives = new double[dimension, dimension, dimension, dimension];

        for (var coordinate = 0; coordinate < dimension; coordinate++)
        {
            var plus = (double[])point.Clone();
            var minus = (double[])point.Clone();
            plus[coordinate] += FiniteDifferenceStep;
            minus[coordinate] -= FiniteDifferenceStep;
            var gammaPlus = Christoffel(metric, plus);
            var gammaMinus = Christoffel(metric, minus);

            for (var upper = 0; upper < dimension; upper++)
            {
                for (var first = 0; first < dimension; first++)
                {
                    for (var second = 0; second < dimension; second++)
                    {
                        derivatives[upper, first, second, coordinate] =
                            (gammaPlus[upper, first, second] - gammaMinus[upper, first, second])
                            / (2.0 * FiniteDifferenceStep);
                    }
                }
            }
        }

        var upperRiemann = new double[dimension, dimension, dimension, dimension];

        for (var upper = 0; upper < dimension; upper++)
        {
            for (var sigma = 0; sigma < dimension; sigma++)
            {
                for (var mu = 0; mu < dimension; mu++)
                {
                    for (var nu = 0; nu < dimension; nu++)
                    {
                        var value = derivatives[upper, sigma, nu, mu]
                            - derivatives[upper, sigma, mu, nu];

                        for (var middle = 0; middle < dimension; middle++)
                        {
                            value += gamma[middle, sigma, nu] * gamma[upper, mu, middle];
                            value -= gamma[middle, sigma, mu] * gamma[upper, nu, middle];
                        }

                        upperRiemann[upper, sigma, mu, nu] = value;
                    }
                }
            }
        }

        var lower = new double[dimension, dimension, dimension, dimension];

        for (var rho = 0; rho < dimension; rho++)
        {
            for (var sigma = 0; sigma < dimension; sigma++)
            {
                for (var mu = 0; mu < dimension; mu++)
                {
                    for (var nu = 0; nu < dimension; nu++)
                    {
                        var sum = 0.0;

                        for (var middle = 0; middle < dimension; middle++)
                        {
                            sum += metric.Component(rho, middle, point) * upperRiemann[middle, sigma, mu, nu];
                        }

                        lower[rho, sigma, mu, nu] = sum;
                    }
                }
            }
        }

        return lower;
    }

    /// <summary>The Ricci tensor Ric_ij = g^{kl} R_li k j.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The Ricci tensor matrix.</returns>
    public static double[,] RicciTensor(IRiemannianMetric metric, double[] point)
    {
        var riemann = RiemannTensor(metric, point);
        var dimension = metric.Dimension;
        var metricValues = Components(metric, point);

        var inverse = Invert(metricValues);
        var ricci = new double[dimension, dimension];

        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                var sum = 0.0;

                for (var upper = 0; upper < dimension; upper++)
                {
                    for (var lower = 0; lower < dimension; lower++)
                    {
                        sum += inverse[upper, lower] * riemann[lower, first, upper, second];
                    }
                }

                ricci[first, second] = sum;
            }
        }

        return ricci;
    }

    /// <summary>The scalar curvature g^{ij} Ric_ij.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The scalar curvature.</returns>
    public static double ScalarCurvature(IRiemannianMetric metric, double[] point)
    {
        var ricci = RicciTensor(metric, point);
        var dimension = metric.Dimension;
        var metricValues = Components(metric, point);

        var inverse = Invert(metricValues);
        var sum = 0.0;

        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                sum += inverse[first, second] * ricci[first, second];
            }
        }

        return sum;
    }

    /// <summary>The Einstein tensor G_ij = Ric_ij - 1/2 S g_ij.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The Einstein tensor matrix.</returns>
    public static double[,] EinsteinTensor(IRiemannianMetric metric, double[] point)
    {
        var ricci = RicciTensor(metric, point);
        var scalar = ScalarCurvature(metric, point);
        var dimension = metric.Dimension;
        var result = new double[dimension, dimension];

        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                result[first, second] = ricci[first, second]
                    - (0.5 * scalar * metric.Component(first, second, point));
            }
        }

        return result;
    }

    /// <summary>The Weyl conformal tensor W_ijkl.</summary>
    /// <param name="metric">The Riemannian metric of dimension at least two.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The rank-four tensor; identically zero in dimensions one and two.</returns>
    public static double[,,,] WeylTensor(IRiemannianMetric metric, double[] point)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);
        var dimension = metric.Dimension;
        if (dimension < 3)
        {
            return new double[dimension, dimension, dimension, dimension];
        }

        var riemann = RiemannTensor(metric, point);
        var ricci = RicciTensor(metric, point);
        var scalar = ScalarCurvature(metric, point);
        var metricValues = Components(metric, point);

        var result = new double[dimension, dimension, dimension, dimension];
        var firstFactor = 1.0 / (dimension - 2);
        var secondFactor = scalar / ((dimension - 1) * (dimension - 2));
        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                for (var third = 0; third < dimension; third++)
                {
                    for (var fourth = 0; fourth < dimension; fourth++)
                    {
                        result[first, second, third, fourth] = riemann[first, second, third, fourth]
                            - (firstFactor * (
                                (metricValues[first, third] * ricci[second, fourth])
                                - (metricValues[first, fourth] * ricci[second, third])
                                - (metricValues[second, third] * ricci[first, fourth])
                                + (metricValues[second, fourth] * ricci[first, third])))
                            + (secondFactor * (
                                (metricValues[first, third] * metricValues[second, fourth])
                                - (metricValues[first, fourth] * metricValues[second, third])));
                    }
                }
            }
        }

        return result;
    }

    /// <summary>The covariant divergence ∇_i G^{i j} of the Einstein tensor at a point.</summary>
    /// <param name="metric">The Riemannian (or pseudo-Riemannian) metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <returns>The divergence vector, one component per coordinate.</returns>
    public static double[] EinsteinDivergence(IRiemannianMetric metric, double[] point)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(point);
        var dimension = metric.Dimension;
        var gamma = Christoffel(metric, point);
        var divergence = new double[dimension];
        const double step = 1e-4;
        var derivatives = new double[dimension, dimension, dimension];

        for (var direction = 0; direction < dimension; direction++)
        {
            var plus = (double[])point.Clone();
            var minus = (double[])point.Clone();
            plus[direction] += step;
            minus[direction] -= step;
            var plusRaised = RaisedEinstein(metric, plus);
            var minusRaised = RaisedEinstein(metric, minus);

            for (var first = 0; first < dimension; first++)
            {
                for (var second = 0; second < dimension; second++)
                {
                    derivatives[first, second, direction] =
                        (plusRaised[first, second] - minusRaised[first, second]) / (2.0 * step);
                }
            }
        }

        var raised = RaisedEinstein(metric, point);

        for (var component = 0; component < dimension; component++)
        {
            var sum = 0.0;

            for (var first = 0; first < dimension; first++)
            {
                sum += derivatives[first, component, first];

                for (var middle = 0; middle < dimension; middle++)
                {
                    sum += gamma[first, first, middle] * raised[middle, component];
                    sum += gamma[component, first, middle] * raised[first, middle];
                }
            }

            divergence[component] = sum;
        }

        return divergence;
    }

    /// <summary>Checks the Bianchi law ∇_i G^{i j} = 0 numerically at a point.</summary>
    /// <param name="metric">The metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <param name="tolerance">
    /// The tolerance per divergence component, absolute while the curvature is at most 1 and in proportion above that.
    /// </param>
    /// <returns>True when every component vanishes within tolerance.</returns>
    public static bool IsEinsteinDivergenceFree(IRiemannianMetric metric, double[] point, double tolerance = 1e-3)
    {
        var divergence = EinsteinDivergence(metric, point);
        var values = Components(metric, point);
        var inverse = Invert(values);
        var raised = RaisedEinstein(metric, point);
        var all = Enumerable.Range(0, metric.Dimension).ToArray();

        // With one index up and one down the tensor is a curvature, one over the square of a length. A divergence is that
        // over one more length, and a component along a coordinate has the unit of that coordinate on top.
        var curvature = all.Max(row => all.Max(column =>
            Math.Abs(all.Sum(middle => raised[row, middle] * values[middle, column]))));

        return Array.TrueForAll(all, component => Math.Abs(divergence[component])
            <= tolerance * (1.0 + (Math.Pow(curvature, 1.5) * Math.Sqrt(Math.Abs(inverse[component, component])))));
    }

    // Every term grows with the square of the speed, and so does the accepted error: how fast the parameter runs along the
    // curve does not matter.
    /// <summary>Checks the geodesic equation γ'' + Γ(γ', γ') = 0 at a point.</summary>
    /// <param name="metric">The Riemannian metric.</param>
    /// <param name="point">The coordinate point.</param>
    /// <param name="velocity">The coordinate velocity.</param>
    /// <param name="acceleration">The coordinate acceleration.</param>
    /// <param name="accelerationError">How far the stated acceleration may be from the true one.</param>
    /// <returns>True when the residual vanishes.</returns>
    public static bool IsGeodesic(
        IRiemannianMetric metric,
        double[] point,
        double[] velocity,
        double[] acceleration,
        double accelerationError = 0.0)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(velocity);
        ArgumentNullException.ThrowIfNull(acceleration);
        var gamma = Christoffel(metric, point);
        var dimension = metric.Dimension;
        var squaredSpeed = velocity.Sum(component => component * component);

        for (var upper = 0; upper < dimension; upper++)
        {
            var residual = acceleration[upper];
            var size = Math.Abs(acceleration[upper]);

            for (var first = 0; first < dimension; first++)
            {
                for (var second = 0; second < dimension; second++)
                {
                    var term = gamma[upper, first, second] * velocity[first] * velocity[second];
                    residual += term;
                    size += Math.Abs(term);
                }
            }

            if (!(Math.Abs(residual) <= (Tolerance * size) + (RoundingPerSquaredSpeed * squaredSpeed) + accelerationError))
            {
                return false;
            }
        }

        return true;
    }

    private static double[,] Components(IRiemannianMetric metric, double[] point)
    {
        var values = new double[metric.Dimension, metric.Dimension];

        for (var first = 0; first < metric.Dimension; first++)
        {
            for (var second = 0; second < metric.Dimension; second++)
            {
                values[first, second] = metric.Component(first, second, point);
            }
        }

        return values;
    }

    private static double[,] RaisedEinstein(IRiemannianMetric metric, double[] point)
    {
        var einstein = EinsteinTensor(metric, point);
        var dimension = metric.Dimension;
        var metricValues = Components(metric, point);

        var inverse = Invert(metricValues);
        var raised = new double[dimension, dimension];

        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                var sum = 0.0;

                for (var left = 0; left < dimension; left++)
                {
                    for (var right = 0; right < dimension; right++)
                    {
                        sum += inverse[first, left] * inverse[second, right] * einstein[left, right];
                    }
                }

                raised[first, second] = sum;
            }
        }

        return raised;
    }

    private static double[,] Invert(double[,] matrix)
    {
        var size = matrix.GetLength(0);
        var augmented = new double[size, size * 2];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                augmented[row, column] = matrix[row, column];
            }

            augmented[row, size + row] = 1.0;
        }

        for (var pivot = 0; pivot < size; pivot++)
        {
            var best = pivot;

            for (var row = pivot + 1; row < size; row++)
            {
                if (Math.Abs(augmented[row, pivot]) > Math.Abs(augmented[best, pivot]))
                {
                    best = row;
                }
            }

            var pivotValue = augmented[best, pivot];

            if (Math.Abs(pivotValue) < 1e-12)
            {
                throw new InvalidOperationException("The metric is singular.");
            }

            if (best != pivot)
            {
                for (var column = 0; column < size * 2; column++)
                {
                    (augmented[pivot, column], augmented[best, column]) =
                        (augmented[best, column], augmented[pivot, column]);
                }
            }

            for (var column = 0; column < size * 2; column++)
            {
                augmented[pivot, column] /= pivotValue;
            }

            for (var row = 0; row < size; row++)
            {
                if (row == pivot)
                {
                    continue;
                }

                var factor = augmented[row, pivot];

                for (var column = 0; column < size * 2; column++)
                {
                    augmented[row, column] -= factor * augmented[pivot, column];
                }
            }
        }

        var inverse = new double[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                inverse[row, column] = augmented[row, size + column];
            }
        }

        return inverse;
    }
}
