using DSAExperimentation.Products.Sequences.Text;
using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Tests.Relations.Constraints.Linear;

// Knuth-Plass optimal line breaking against exhaustive partitions, and constraint layout through
// the simplex solver.
public sealed class LayoutTests
{
    [Fact]
    public void KnuthPlass_MatchesTheExhaustiveOptimum()
    {
        double[] widths = [3.0, 2.0, 4.0, 1.0, 3.0, 2.0];
        const double lineWidth = 8.0;
        const double spaceWidth = 1.0;
        var breaks = KnuthPlass.Break(widths, lineWidth, spaceWidth);
        var exhaustive = ExhaustiveCost(widths, lineWidth, spaceWidth);

        Assert.Equal(exhaustive, CostOf(widths, breaks, lineWidth, spaceWidth), 10);
        Assert.Equal(widths.Length, breaks[^1]);
        Assert.Empty(KnuthPlass.Break([], lineWidth, spaceWidth));
    }

    [Fact]
    public void ConstraintLayout_SolvesTheLinearProgramThroughTheSimplex()
    {
        double[][] constraints = [[1.0, 1.0], [1.0, 0.0], [0.0, 1.0]];
        double[] bounds = [10.0, 4.0, 8.0];
        double[] weights = [2.0, 3.0];
        var result = ConstraintLayout.Solve(constraints, bounds, weights);

        Assert.Equal(28.0, result.Objective, 9);
        Assert.Equal(2.0, result.Values[0], 9);
        Assert.Equal(8.0, result.Values[1], 9);
        Assert.Equal(3, result.DualPrices.Length);
    }

    private static double ExhaustiveCost(double[] widths, double lineWidth, double spaceWidth)
    {
        var count = widths.Length;
        var best = double.PositiveInfinity;

        for (var mask = 0; mask < (1 << (count - 1)); mask++)
        {
            var breaks = new List<int>();

            for (var index = 0; index < count - 1; index++)
            {
                if ((mask & (1 << index)) != 0)
                {
                    breaks.Add(index + 1);
                }
            }

            breaks.Add(count);
            var cost = CostOf(widths, breaks, lineWidth, spaceWidth);

            if (cost < best)
            {
                best = cost;
            }
        }

        return best;
    }

    private static double CostOf(double[] widths, IReadOnlyList<int> breaks, double lineWidth, double spaceWidth)
    {
        var total = 0.0;
        var start = 0;

        for (var line = 0; line < breaks.Count; line++)
        {
            var end = breaks[line];
            var width = 0.0;

            for (var word = start; word < end; word++)
            {
                width += widths[word];
                if (word > start)
                {
                    width += spaceWidth;
                }
            }

            if (width > lineWidth + 1e-9)
            {
                return double.PositiveInfinity;
            }

            if (end != widths.Length)
            {
                var slack = lineWidth - width;
                total += slack * slack;
            }

            start = end;
        }

        return total;
    }
}
