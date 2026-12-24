using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>The minimax value of a zero-sum game.</summary>
public static class ZeroSumGame
{
    /// <summary>Computes what the row player can be sure of and the column player can hold it to.</summary>
    /// <param name="payoff">The row player's payoffs, which the column player pays.</param>
    /// <returns>The game value.</returns>
    public static double MinimaxValue(double[,] payoff)
    {
        ArgumentNullException.ThrowIfNull(payoff);

        if (payoff.Length == 0)
        {
            throw new ArgumentException("Both players need a strategy.", nameof(payoff));
        }

        double[][] rows =
        [
            .. Enumerable.Range(0, payoff.GetLength(0)).Select(row =>
                Enumerable.Range(0, payoff.GetLength(1)).Select(column => payoff[row, column]).ToArray()),
        ];
        return NormalFormGames.Maximin(new MatrixGame(rows, [.. rows.Select(row => row.Select(value => -value).ToArray())]));
    }
}
