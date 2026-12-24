using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

// A finite two-player normal-form game: two finite strategy sets and a payoff for each player at
// each strategy pair. The strategic layer sits beside the existing combinatorial alternating-game
// contracts; mixed strategies are probability vectors over rows and columns.
/// <summary>A finite two-player normal-form payoff matrix.</summary>
public interface INormalFormGame
{
    /// <summary>The number of row-player strategies.</summary>
    int RowCount { get; }

    /// <summary>The number of column-player strategies.</summary>
    int ColumnCount { get; }

    /// <summary>The row player's payoff at a strategy pair.</summary>
    /// <param name="row">The row strategy index.</param>
    /// <param name="column">The column strategy index.</param>
    /// <returns>The payoff to the row player.</returns>
    double RowPayoff(int row, int column);

    /// <summary>The column player's payoff at a strategy pair.</summary>
    /// <param name="row">The row strategy index.</param>
    /// <param name="column">The column strategy index.</param>
    /// <returns>The payoff to the column player.</returns>
    double ColumnPayoff(int row, int column);
}

/// <summary>A normal-form game built from two payoff matrices.</summary>
/// <param name="rowMatrix">The row player's payoffs.</param>
/// <param name="columnMatrix">The column player's payoffs.</param>
public sealed class MatrixGame(double[][] rowMatrix, double[][] columnMatrix) : INormalFormGame
{
    /// <inheritdoc/>
    public int RowCount => rowMatrix.Length;

    /// <inheritdoc/>
    public int ColumnCount => rowMatrix.Length == 0 ? 0 : rowMatrix[0].Length;

    /// <inheritdoc/>
    public double RowPayoff(int row, int column) => rowMatrix[row][column];

    /// <inheritdoc/>
    public double ColumnPayoff(int row, int column) => columnMatrix[row][column];
}

/// <summary>A mixed-strategy equilibrium: exact probability vectors over rows and columns.</summary>
/// <param name="RowStrategy">The row player's mixed strategy.</param>
/// <param name="ColumnStrategy">The column player's mixed strategy.</param>
public sealed record NashEquilibrium(Rational[] RowStrategy, Rational[] ColumnStrategy);
