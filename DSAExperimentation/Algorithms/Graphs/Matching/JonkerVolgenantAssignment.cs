namespace DSAExperimentation.Algorithms.Graphs.Matching;

// R. Jonker and A. Volgenant, "A shortest augmenting path algorithm for dense and sparse linear assignment problems",
// Computing 38 (1987). Every column carries a price, and the matching always pairs a row with a column of least reduced
// cost (cost minus price) for that row. Pricing each column at its cheapest row matches many rows at once; each row left
// over then takes the cheapest alternating path to a free column, and repricing the columns on that path restores the
// invariant.
/// <summary>The Jonker-Volgenant shortest-augmenting-path linear assignment strategy.</summary>
public static class JonkerVolgenantAssignment
{
    private const int Unassigned = -1;

    /// <summary>Finds a minimum-cost assignment of rows to columns.</summary>
    /// <param name="cost">The square cost matrix.</param>
    /// <returns>The assigned column per row.</returns>
    public static int[] Solve(int[][] cost)
    {
        ArgumentNullException.ThrowIfNull(cost);
        var size = cost.Length;
        if (size == 0 || cost.Any(row => row.Length != size))
        {
            throw new ArgumentException("The assignment cost matrix must be square and nonempty.", nameof(cost));
        }

        var matching = new PricedMatching(cost);
        matching.ReduceColumns();
        for (var row = 0; row < size; row++)
        {
            if (matching.RowColumn[row] == Unassigned)
            {
                matching.Augment(row);
            }
        }

        return matching.RowColumn;
    }

    private sealed class PricedMatching(int[][] cost)
    {
        private readonly long[] _price = new long[cost.Length];
        private readonly int[] _columnRow = [.. Enumerable.Repeat(Unassigned, cost.Length)];

        public int[] RowColumn { get; } = [.. Enumerable.Repeat(Unassigned, cost.Length)];

        public void ReduceColumns()
        {
            for (var column = 0; column < _price.Length; column++)
            {
                var cheapest = 0;
                for (var row = 1; row < _price.Length; row++)
                {
                    if (cost[row][column] < cost[cheapest][column])
                    {
                        cheapest = row;
                    }
                }

                _price[column] = cost[cheapest][column];
                if (RowColumn[cheapest] == Unassigned)
                {
                    Assign(cheapest, column);
                }
            }
        }

        public void Augment(int startRow)
        {
            var size = _price.Length;
            var distance = new long[size];
            var enteredFrom = new int[size];
            var settled = new bool[size];
            for (var column = 0; column < size; column++)
            {
                distance[column] = cost[startRow][column] - _price[column];
                enteredFrom[column] = startRow;
            }

            var reached = Nearest(distance, settled);
            while (_columnRow[reached] != Unassigned)
            {
                settled[reached] = true;
                var row = _columnRow[reached];
                var offset = distance[reached] - (cost[row][reached] - _price[reached]);
                for (var column = 0; column < size; column++)
                {
                    var candidate = offset + cost[row][column] - _price[column];
                    if (!settled[column] && candidate < distance[column])
                    {
                        distance[column] = candidate;
                        enteredFrom[column] = row;
                    }
                }

                reached = Nearest(distance, settled);
            }

            for (var column = 0; column < size; column++)
            {
                if (settled[column])
                {
                    _price[column] += distance[column] - distance[reached];
                }
            }

            FlipPath(startRow, reached, enteredFrom);
        }

        private static int Nearest(long[] distance, bool[] settled)
        {
            var nearest = Unassigned;
            var least = long.MaxValue;
            for (var column = 0; column < distance.Length; column++)
            {
                if (!settled[column] && distance[column] < least)
                {
                    nearest = column;
                    least = distance[column];
                }
            }

            return nearest;
        }

        // Each row on the path takes the column it entered the next one by, back to the row the path started from.
        private void FlipPath(int startRow, int freeColumn, int[] enteredFrom)
        {
            var column = freeColumn;
            var row = enteredFrom[column];
            while (row != startRow)
            {
                var released = RowColumn[row];
                Assign(row, column);
                column = released;
                row = enteredFrom[column];
            }

            Assign(startRow, column);
        }

        private void Assign(int row, int column)
        {
            RowColumn[row] = column;
            _columnRow[column] = row;
        }
    }
}
