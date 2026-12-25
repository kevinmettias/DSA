namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Elimination is written once, and two things about it vary. The arithmetic says how a multiple is taken away, exactly in a
// field or rounded; the pivot rule says which row clears a column, and when a column counts as cleared already. Both are
// struct type arguments, so each pair of them is compiled into a loop of its own.
//
// An entry that is cleared would be 0 from then on, and nothing reads it again. The multiplier that cleared it is kept in its
// place, so the rows hold two factors of the matrix: L, with 1 on its diagonal and the multipliers beneath the pivots, and U,
// from the pivots on. Their product is the matrix with its rows in the order returned.
//
// Complexity law: O(rows · columns · rank) operations.
/// <summary>Gaussian elimination on the rows of a matrix, in place.</summary>
/// <typeparam name="Element">The numbers.</typeparam>
/// <typeparam name="TArithmetic">Their arithmetic.</typeparam>
public static class GaussianElimination<Element, TArithmetic>
    where TArithmetic : struct, IEliminationArithmetic<Element>
{
    /// <summary>Clears every column beneath its pivot, and keeps the multipliers there.</summary>
    /// <typeparam name="TPivot">The pivot rule's type.</typeparam>
    /// <param name="rows">The rows, which change; entries past the given columns are carried along.</param>
    /// <param name="columns">How many columns to look for pivots in.</param>
    /// <param name="rule">Which row clears a column.</param>
    /// <returns>The pivots and the order of the rows.</returns>
    public static RowEchelon Factor<TPivot>(Element[][] rows, int columns, TPivot rule)
        where TPivot : struct, IPivotRule<Element>
    {
        ArgumentNullException.ThrowIfNull(rows);
        var order = new int[rows.Length];
        var pivots = new List<int>();
        var isOdd = false;

        for (var row = 0; row < order.Length; row++)
        {
            order[row] = row;
        }

        for (var column = 0; column < columns && pivots.Count < rows.Length; column++)
        {
            var next = pivots.Count;

            if (rule.RowIn(rows, next, column) is not { } chosen)
            {
                continue;
            }

            if (chosen != next)
            {
                (rows[next], rows[chosen]) = (rows[chosen], rows[next]);
                (order[next], order[chosen]) = (order[chosen], order[next]);
                isOdd = !isOdd;
            }

            ClearBeneath(rows, next, column);
            pivots.Add(column);
        }

        return new(pivots, order, isOdd);
    }

    // Working from the last pivot up, a row is already 0 in every later pivot's column when it is taken away from others.
    /// <summary>Goes on from Factor until every pivot is 1 and alone in its column, which leaves only one possible result.</summary>
    /// <param name="rows">The rows as Factor left them, which change; the multipliers in them become 0.</param>
    /// <param name="pivots">The pivots Factor found.</param>
    public static void Reduce(Element[][] rows, IReadOnlyList<int> pivots)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(pivots);

        for (var index = pivots.Count - 1; index >= 0; index--)
        {
            var (row, column) = (rows[index], pivots[index]);
            var divisor = TArithmetic.DivisorFrom(row[column]);

            for (var later = column + 1; later < row.Length; later++)
            {
                row[later] = TArithmetic.Divide(row[later], divisor);
            }

            for (var other = 0; other < rows.Length; other++)
            {
                if (other < index)
                {
                    TakeAway(rows[other], rows[other][column], row, column + 1);
                }

                rows[other][column] = TArithmetic.Zero;
            }

            row[column] = TArithmetic.One;
        }
    }

    private static void ClearBeneath(Element[][] rows, int pivot, int column)
    {
        var divisor = TArithmetic.DivisorFrom(rows[pivot][column]);

        for (var row = pivot + 1; row < rows.Length; row++)
        {
            var multiplier = TArithmetic.Divide(rows[row][column], divisor);
            TakeAway(rows[row], multiplier, rows[pivot], column + 1);
            rows[row][column] = multiplier;
        }
    }

    private static void TakeAway(Element[] row, Element times, Element[] other, int from)
    {
        if (TArithmetic.IsZero(times))
        {
            return;
        }

        for (var column = from; column < row.Length; column++)
        {
            row[column] = TArithmetic.TakeAway(row[column], times, other[column]);
        }
    }
}
