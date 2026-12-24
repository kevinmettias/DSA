namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Reads demand and supply off the derivatives of an optimal value function.</summary>
public static class EnvelopeCorollaries
{
    private const double RelativeStep = 1e-5;

    /// <summary>Shephard's lemma: the cost-minimizing inputs are the price derivatives of the least cost.</summary>
    /// <param name="cost">The least cost of the target output as a function of the input prices.</param>
    /// <param name="prices">The positive input prices.</param>
    /// <returns>The demand for each input.</returns>
    public static double[] ShephardDemand(Func<double[], double> cost, IReadOnlyList<double> prices) =>
        Gradient(cost, prices);

    /// <summary>Hotelling's lemma: the profit-maximizing net outputs are the price derivatives of profit.</summary>
    /// <param name="profit">The greatest profit as a function of the prices.</param>
    /// <param name="prices">The positive prices.</param>
    /// <returns>The supply of each good, negative for an input.</returns>
    public static double[] HotellingSupply(Func<double[], double> profit, IReadOnlyList<double> prices) =>
        Gradient(profit, prices);

    /// <summary>Roy's identity: demand is −(∂v/∂p) / (∂v/∂m) for the indirect utility v(p, m).</summary>
    /// <param name="indirectUtility">The greatest utility affordable at some prices and an income.</param>
    /// <param name="prices">The positive prices.</param>
    /// <param name="income">The positive income.</param>
    /// <returns>The demand for each good.</returns>
    public static double[] RoyDemand(
        Func<double[], double, double> indirectUtility, IReadOnlyList<double> prices, double income)
    {
        ArgumentNullException.ThrowIfNull(indirectUtility);
        var byPrice = Gradient(changed => indirectUtility(changed, income), prices);
        var byIncome = Gradient(changed => indirectUtility([.. prices], changed[0]), [income])[0];
        return [.. byPrice.Select(derivative => -derivative / byIncome)];
    }

    private static double[] Gradient(Func<double[], double> function, IReadOnlyList<double> point)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(point);

        if (point.Any(coordinate => !(coordinate > 0)))
        {
            throw new ArgumentException("Prices and income must be positive.", nameof(point));
        }

        var gradient = new double[point.Count];

        for (var index = 0; index < point.Count; index++)
        {
            var step = RelativeStep * point[index];
            double[] raised = [.. point];
            double[] lowered = [.. point];
            raised[index] += step;
            lowered[index] -= step;
            gradient[index] = (function(raised) - function(lowered)) / (2 * step);
        }

        return gradient;
    }
}
