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
        var rows = Enumerable.Range(0, rowPayoffs.GetLength(0)).ToArray();
        var columns = Enumerable.Range(0, rowPayoffs.GetLength(1)).ToArray();
        if (rowPayoffs.Length == 0
            || columnPayoffs.GetLength(0) != rows.Length || columnPayoffs.GetLength(1) != columns.Length)
        {
            throw new ArgumentException("Payoff matrices must be nonempty and dimensionally equal.");
        }

        return rows.Any(row => columns.Any(column =>
            rows.All(other => rowPayoffs[other, column] <= rowPayoffs[row, column])
            && columns.All(other => columnPayoffs[row, other] <= columnPayoffs[row, column])));
    }
}
