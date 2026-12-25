namespace DSAExperimentation.Transitions.Games.NormalForm;

/// <summary>Whether a finite game has a pair of single strategies from which neither player gains by leaving alone.</summary>
public static class PureEquilibrium
{
    /// <summary>Checks whether some pair of strategies is a best answer of each player to the other.</summary>
    /// <param name="game">The game.</param>
    /// <returns>True when there is one.</returns>
    public static bool Exists(INormalFormGame game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var rows = Enumerable.Range(0, game.RowCount).ToArray();
        var columns = Enumerable.Range(0, game.ColumnCount).ToArray();

        return rows.Any(row => columns.Any(column =>
            rows.All(other => game.RowPayoff(other, column) <= game.RowPayoff(row, column))
            && columns.All(other => game.ColumnPayoff(row, other) <= game.ColumnPayoff(row, column))));
    }
}
