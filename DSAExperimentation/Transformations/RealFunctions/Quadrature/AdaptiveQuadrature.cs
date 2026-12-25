using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

// The looks go where the function needs them: the panel with the largest error is halved until the errors
// together are small enough. A range without end is first folded into the one from -1 to 1, whose ends no rule used
// here may look at; a rule that does look at the ends cannot be used where the function is infinite there.
/// <summary>Integrals to a wanted accuracy, by halving the panel that is worst.</summary>
public static class AdaptiveQuadrature
{
    private const double UsualTolerance = 1e-10;
    private const int UsualMostEvaluations = 100_000;

    // An error below this part of the sum is rounding, and halving a panel does not lower it.
    private const double SmallestRelativeError = 50 * Binary64.MachineEpsilon;

    /// <summary>Integrates by Gauss's and Kronrod's rule.</summary>
    /// <param name="function">The function.</param>
    /// <param name="low">Where to begin, which may be minus infinity.</param>
    /// <param name="high">Where to end, which may be infinity.</param>
    /// <param name="tolerance">How small to make the error, as a part of the integral or, for a small one, as it is.</param>
    /// <returns>The integral.</returns>
    public static IntegralEstimate Integrate(Func<double, double> function, double low, double high, double tolerance = UsualTolerance) =>
        Integrate(function, low, high, default(GaussKronrodRule), tolerance, tolerance);

    /// <summary>Integrates by a given rule.</summary>
    /// <typeparam name="TRule">The rule.</typeparam>
    /// <param name="function">The function.</param>
    /// <param name="low">Where to begin, which may be minus infinity.</param>
    /// <param name="high">Where to end, which may be infinity.</param>
    /// <param name="rule">The rule for each panel.</param>
    /// <param name="absolute">An error small enough as it is.</param>
    /// <param name="relative">An error small enough as a part of the integral.</param>
    /// <param name="mostEvaluations">The most looks at the function.</param>
    /// <returns>The integral.</returns>
    /// <exception cref="InvalidOperationException">The function is infinite or not a number where it was looked at.</exception>
    public static IntegralEstimate Integrate<TRule>(
        Func<double, double> function, double low, double high, TRule rule,
        double absolute, double relative, int mostEvaluations = UsualMostEvaluations)
        where TRule : struct, INestedQuadratureRule
    {
        ArgumentNullException.ThrowIfNull(function);

        if (double.IsNaN(low) || double.IsNaN(high))
        {
            throw new ArgumentException("The range must have a beginning and an end.", nameof(low));
        }

        if (low > high)
        {
            var turned = Integrate(function, high, low, rule, absolute, relative, mostEvaluations);
            return turned with { Value = -turned.Value };
        }

        if (low == high)
        {
            return new(0, 0, 0, HasConverged: true);
        }

        var (folded, first, last) = Folded(function, low, high);
        var panels = new Heap<Panel, LargestErrorFirst>();
        var whole = PanelOf(folded, first, last, rule);
        panels.Push(whole);
        var (value, error, size) = (whole.Value, whole.Error, Math.Abs(whole.Value));
        var evaluations = rule.Nodes.Length;

        while (!IsEnough() && evaluations + (2 * rule.Nodes.Length) <= mostEvaluations
            && panels.TryPop(out var worst))
        {
            var middle = Binary64.Midpoint(worst.Low, worst.High);
            var (left, right) = (PanelOf(folded, worst.Low, middle, rule), PanelOf(folded, middle, worst.High, rule));
            panels.Push(left);
            panels.Push(right);
            evaluations += 2 * rule.Nodes.Length;

            // Added up afresh, since what is taken away again and again leaves its rounding behind.
            (value, error, size) = Total(panels);
        }

        return new(value, error, evaluations, IsEnough());

        bool IsEnough() => error <= Math.Max(absolute, Math.Max(relative * Math.Abs(value), SmallestRelativeError * size));
    }

    private static (double Value, double Error, double Size) Total(Heap<Panel, LargestErrorFirst> panels)
    {
        var (value, error, size) = (0.0, 0.0, 0.0);

        for (var index = 0; index < panels.Count; index++)
        {
            var panel = panels.ElementAt(index);
            value += panel.Value;
            error += panel.Error;
            size += Math.Abs(panel.Value);
        }

        return (value, error, size);
    }

    private static Panel PanelOf<TRule>(Func<double, double> function, double low, double high, TRule rule)
        where TRule : struct, INestedQuadratureRule
    {
        // Half the width is the weights' scale. The width of the widest range is beyond the largest number and its half is
        // not; half of the smallest width is rounded and the width is not. So the width is halved with the sum if there is one.
        var width = high - low;
        var (length, share) = double.IsFinite(width) ? (width, 0.5) : ((high / 2) - (low / 2), 1.0);
        var (middle, half) = (Binary64.Midpoint(low, high), length * share);
        var (fine, coarse) = (0.0, 0.0);

        for (var index = 0; index < rule.Nodes.Length; index++)
        {
            var value = function(middle + (half * rule.Nodes[index]));
            fine += rule.Weights[index] * value;
            coarse += rule.CoarseWeights[index] * value;
        }

        return double.IsFinite(fine)
            ? new(low, high, length * (share * fine), length * (share * Math.Abs(fine - coarse)))
            : throw new InvalidOperationException("The function is infinite or not a number inside the range.");
    }

    private static (Func<double, double> Function, double Low, double High) Folded(Func<double, double> function, double low, double high) =>
        (double.IsInfinity(low), double.IsInfinity(high)) switch
        {
            (false, false) => (function, low, high),
            (false, true) => (at => function(low + ((1 + at) / (1 - at))) * 2 / ((1 - at) * (1 - at)), -1, 1),
            (true, false) => (at => function(high - ((1 - at) / (1 + at))) * 2 / ((1 + at) * (1 + at)), -1, 1),
            _ => (at => function(at / (1 - (at * at))) * (1 + (at * at)) / ((1 - (at * at)) * (1 - (at * at))), -1, 1),
        };

    private readonly record struct Panel(double Low, double High, double Value, double Error);

    private readonly struct LargestErrorFirst : IHeapOrder<Panel>
    {
        public static bool HasPriority(Panel candidate, Panel incumbent) => candidate.Error > incumbent.Error;
    }
}
