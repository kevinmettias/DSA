namespace DSAExperimentation.Algorithms.Graphs.Matching;

/// <summary>The Jonker-Volgenant shortest-augmenting-path linear assignment strategy.</summary>
public static class JonkerVolgenantAssignment
{
    /// <summary>Finds a minimum-cost assignment of rows to columns.</summary>
    /// <param name="cost">The square nonnegative cost matrix.</param>
    /// <returns>The assigned column per row.</returns>
    public static int[] Solve(int[][] cost)
    {
        ArgumentNullException.ThrowIfNull(cost);
        var size = cost.Length;
        if (size == 0 || cost.Any(row => row.Length != size))
        {
            throw new ArgumentException("The assignment cost matrix must be square and nonempty.", nameof(cost));
        }

        var rowPotential = new int[size];
        var columnPotential = new int[size];
        var columnRow = new int[size];
        var rowColumn = new int[size];
        Array.Fill(columnRow, -1);
        Array.Fill(rowColumn, -1);

        for (var row = 0; row < size; row++)
        {
            rowPotential[row] = cost[row].Min();
        }

        for (var column = 0; column < size; column++)
        {
            columnPotential[column] = cost.Min(row => row[column]) - columnPotential.Min();
        }

        for (var row = 0; row < size; row++)
        {
            Augment(row, size, cost, rowPotential, columnPotential, columnRow, rowColumn);
        }

        return rowColumn;
    }

    private static void Augment(
        int startRow,
        int size,
        int[][] cost,
        int[] rowPotential,
        int[] columnPotential,
        int[] columnRow,
        int[] rowColumn)
    {
        var distance = new int[size];
        var previous = new int[size];
        var used = new bool[size];
        Array.Fill(distance, int.MaxValue);
        Array.Fill(previous, -1);
        var currentColumn = -1;

        for (var column = 0; column < size; column++)
        {
            if (columnRow[column] < 0)
            {
                var reduced = cost[startRow][column] - rowPotential[startRow] - columnPotential[column];
                if (reduced < distance[column])
                {
                    distance[column] = reduced;
                }
            }
        }

        while (true)
        {
            var bestColumn = -1;
            var bestDistance = int.MaxValue;

            for (var column = 0; column < size; column++)
            {
                if (!used[column] && distance[column] < bestDistance)
                {
                    bestDistance = distance[column];
                    bestColumn = column;
                }
            }

            if (bestColumn < 0)
            {
                break;
            }

            used[bestColumn] = true;
            currentColumn = bestColumn;

            if (columnRow[bestColumn] < 0)
            {
                break;
            }

            var matchedRow = columnRow[bestColumn];
            for (var column = 0; column < size; column++)
            {
                if (used[column])
                {
                    continue;
                }

                var reduced = cost[matchedRow][column] - rowPotential[matchedRow] - columnPotential[column];
                var candidate = bestDistance + reduced;

                if (candidate < distance[column])
                {
                    distance[column] = candidate;
                    previous[column] = bestColumn;
                }
            }
        }

        if (currentColumn < 0)
        {
            return;
        }

        var reached = currentColumn;
        while (reached >= 0)
        {
            var row = previous[reached] >= 0 ? columnRow[previous[reached]] : startRow;
            var prior = rowColumn[row];
            columnRow[reached] = row;
            rowColumn[row] = reached;
            reached = previous[reached] < 0 ? -1 : prior;
        }
    }
}
