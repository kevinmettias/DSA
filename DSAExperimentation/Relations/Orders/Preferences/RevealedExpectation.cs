using DSAExperimentation.Operations.Measures;
using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Relations.Orders.Preferences;

// Someone who maximizes an expectation takes the side whose entries, added up with fixed weights, come to more. For lotteries
// the entries are chances and the weights are the utilities of the outcomes. For bets the entries are what is won in each state
// and the weights are the chances of the states. So one question answers both: are there weights that are not negative, not all
// 0, and that make every side taken worth more than the side left? Utilities may be moved up together, because the chances of
// both lotteries add up to 1, so asking for none below 0 loses nothing there.
/// <summary>Finds what an expected value would have to look like to explain a list of choices.</summary>
public static class RevealedExpectation
{
    // The program looks for the weights, from 0 to 1, with the largest margin that all choices keep. Without an explanation the
    // best margin is 0, up to rounding.
    private const double Tolerance = 1e-9;

    /// <summary>Finds utilities of the outcomes under which each lottery taken is better than the one left.</summary>
    /// <param name="choices">For each choice, the chances of the outcomes in the lottery taken and in the one left.</param>
    /// <returns>A utility from 0 to 1 for each outcome, or null when no expected utility makes these choices.</returns>
    public static double[]? Utilities(IReadOnlyList<(double[] Taken, double[] Left)> choices)
    {
        ArgumentNullException.ThrowIfNull(choices);

        foreach (var (taken, left) in choices)
        {
            FiniteLaw.Require(taken, nameof(choices));
            FiniteLaw.Require(left, nameof(choices));
        }

        return Weights(choices);
    }

    /// <summary>Finds chances of the states under which each bet taken wins more on average than the one left.</summary>
    /// <param name="choices">For each choice, what the bet taken and the bet left win in each state.</param>
    /// <returns>The chance of each state, or null when no chances make these choices the better ones.</returns>
    public static double[]? Beliefs(IReadOnlyList<(double[] Taken, double[] Left)> choices)
    {
        ArgumentNullException.ThrowIfNull(choices);
        var weights = Weights(choices);
        var total = weights?.Sum();

        return weights is null ? null : [.. weights.Select(weight => weight / total!.Value)];
    }

    private static double[]? Weights(IReadOnlyList<(double[] Taken, double[] Left)> choices)
    {
        ArgumentOutOfRangeException.ThrowIfZero(choices.Count, nameof(choices));
        var size = choices[0].Taken.Length;

        if (size == 0 || choices.Any(choice => choice.Taken.Length != size || choice.Left.Length != size))
        {
            throw new ArgumentException("Both sides of every choice must be about the same outcomes or states.", nameof(choices));
        }

        var scale = choices.Max(choice => choice.Taken.Zip(choice.Left, (own, other) => Math.Abs(own - other)).Max());

        if (scale == 0)
        {
            return null;
        }

        // The last variable is the margin.
        double[][] constraints =
        [
            .. choices.Select(choice => (double[])[.. choice.Left.Zip(choice.Taken, (other, own) => (other - own) / scale), 1]),
            .. Enumerable.Range(0, size).Select(entry => Enumerable.Range(0, size + 1).Select(other => entry == other ? 1.0 : 0.0).ToArray()),
        ];
        double[] bounds = [.. choices.Select(_ => 0.0), .. Enumerable.Repeat(1.0, size)];
        var best = SimplexSolver.Maximize(constraints, bounds, [.. new double[size], 1]);

        return best.Objective > Tolerance ? best.Primal[..size] : null;
    }
}
