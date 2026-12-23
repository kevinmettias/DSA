namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite pure best-response Nash fixed-point witness.</summary>
public static class NashEquilibrium
{
    /// <summary>Checks whether a finite normal-form game has a pure Nash equilibrium.</summary>
    /// <param name="rowPayoffs">The row player's payoff matrix.</param>
    /// <param name="columnPayoffs">The column player's payoff matrix.</param>
    /// <returns>True when some action profile is a mutual best response.</returns>
    public static bool HasPureNash(double[,] rowPayoffs, double[,] columnPayoffs)
    {
        ArgumentNullException.ThrowIfNull(rowPayoffs);
        ArgumentNullException.ThrowIfNull(columnPayoffs);
        var rows = rowPayoffs.GetLength(0);
        var columns = rowPayoffs.GetLength(1);
        if (rows == 0 || columns == 0
            || columnPayoffs.GetLength(0) != rows || columnPayoffs.GetLength(1) != columns)
        {
            throw new ArgumentException("Payoff matrices must be nonempty and dimensionally equal.");
        }

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var rowBest = true;
                for (var alternative = 0; alternative < rows; alternative++)
                {
                    if (rowPayoffs[alternative, column] > rowPayoffs[row, column] + 1e-12)
                    {
                        rowBest = false;
                        break;
                    }
                }

                if (!rowBest)
                {
                    continue;
                }

                var columnBest = true;
                for (var alternative = 0; alternative < columns; alternative++)
                {
                    if (columnPayoffs[row, alternative] > columnPayoffs[row, column] + 1e-12)
                    {
                        columnBest = false;
                        break;
                    }
                }

                if (columnBest)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
