namespace DSAExperimentation.Relations.Orders.Preferences;

/// <summary>Multi-attribute weighted-sum, dominance and Pareto-front decisions.</summary>
public static class MultiAttributeDecision
{
    /// <summary>The normalized weighted sum of attribute values.</summary>
    /// <param name="values">The alternative's attribute values.</param>
    /// <param name="weights">The nonnegative weights.</param>
    /// <returns>The weighted score.</returns>
    public static double WeightedSum(IReadOnlyList<double> values, IReadOnlyList<double> weights)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(weights);
        if (values.Count == 0 || values.Count != weights.Count || weights.Any(weight => weight < 0))
        {
            throw new ArgumentException("Values and nonnegative weights must be nonempty and equally sized.");
        }

        var totalWeight = weights.Sum();
        if (totalWeight <= 0)
        {
            throw new ArgumentException("Weights must have positive total weight.", nameof(weights));
        }

        var sum = 0.0;
        for (var index = 0; index < values.Count; index++)
        {
            sum += values[index] * weights[index];
        }

        return sum / totalWeight;
    }

    /// <summary>Checks Pareto dominance (all attributes at least as good, one strictly better).</summary>
    /// <param name="first">The candidate dominating alternative.</param>
    /// <param name="second">The dominated alternative.</param>
    /// <returns>True when first Pareto-dominates second.</returns>
    public static bool Dominates(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (first.Count == 0 || first.Count != second.Count)
        {
            throw new ArgumentException("Alternatives must be nonempty and equally sized.");
        }

        var strictlyBetter = false;
        for (var index = 0; index < first.Count; index++)
        {
            if (first[index] < second[index])
            {
                return false;
            }

            strictlyBetter |= first[index] > second[index];
        }

        return strictlyBetter;
    }

    /// <summary>Returns indices of alternatives not dominated by any other alternative.</summary>
    /// <param name="alternatives">The attribute vectors.</param>
    /// <returns>The Pareto-front indices.</returns>
    public static int[] ParetoFront(IReadOnlyList<double[]> alternatives)
    {
        ArgumentNullException.ThrowIfNull(alternatives);
        if (alternatives.Count == 0)
        {
            throw new ArgumentException("At least one alternative is required.", nameof(alternatives));
        }

        var front = new List<int>();
        for (var candidate = 0; candidate < alternatives.Count; candidate++)
        {
            var dominated = false;
            for (var other = 0; other < alternatives.Count; other++)
            {
                if (other != candidate && Dominates(alternatives[other], alternatives[candidate]))
                {
                    dominated = true;
                    break;
                }
            }

            if (!dominated)
            {
                front.Add(candidate);
            }
        }

        return [.. front];
    }
}
