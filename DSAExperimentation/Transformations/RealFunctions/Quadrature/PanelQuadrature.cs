namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

/// <summary>Integrals by one rule on panels of equal width.</summary>
public static class PanelQuadrature
{
    /// <summary>Integrates a function.</summary>
    /// <typeparam name="TRule">The rule.</typeparam>
    /// <param name="function">The function.</param>
    /// <param name="low">Where to begin.</param>
    /// <param name="high">Where to end; before the beginning, the integral changes its sign.</param>
    /// <param name="rule">The rule for each panel.</param>
    /// <param name="panels">How many panels.</param>
    /// <returns>The integral as the rule has it.</returns>
    public static double Integrate<TRule>(Func<double, double> function, double low, double high, TRule rule, int panels = 1)
        where TRule : struct, IQuadratureRule
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(panels);
        // The whole range may be wider than the largest number while each panel of it is not. Where that happens the width
        // of a panel comes from the halves of the ends and each middle is stepped off from the edge before it; everywhere
        // else the middle is multiplied out from the first end, which rounds the least.
        var stepped = !double.IsFinite(high - low);
        var half = stepped ? ((high / 2) - (low / 2)) / panels : (high - low) / panels / 2;
        var sum = 0.0;
        var edge = low;

        for (var panel = 0; panel < panels; panel++)
        {
            var middle = stepped ? edge + half : low + (((2 * panel) + 1) * half);
            edge = middle + half;

            for (var index = 0; index < rule.Nodes.Length; index++)
            {
                sum += rule.Weights[index] * function(middle + (half * rule.Nodes[index]));
            }
        }

        return half * sum;
    }
}
