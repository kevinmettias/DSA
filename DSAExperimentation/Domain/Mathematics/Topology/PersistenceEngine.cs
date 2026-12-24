using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Persistent homology by the standard boundary-matrix reduction over a prime field: cells sorted
// by filtration (then dimension, then index), boundary columns reduced against earlier pivot
// columns using PrimeField inverses; each pivot pair yields [birth(pivot), death(column)) and each
// unpaired column an essential [birth, ∞) interval. The finite filtered complex is the witness;
// zigzag and multiparameter persistence remain modeled/documented.
/// <summary>Boundary-matrix persistence barcode computation over a prime field.</summary>
public static class PersistenceEngine
{
    /// <summary>Computes the barcode intervals of a finite filtered chain complex.</summary>
    /// <typeparam name="TModulus">The prime field modulus.</typeparam>
    /// <param name="complex">The filtered chain complex.</param>
    /// <returns>The barcode intervals, sorted by dimension then birth.</returns>
    public static IReadOnlyList<PersistenceInterval> Compute<TModulus>(IFilteredChainComplex complex)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(complex);
        var count = complex.CellCount;
        var order = Enumerable.Range(0, count)
            .OrderBy(complex.Filtration)
            .ThenBy(complex.Dimension)
            .ThenBy(cell => cell)
            .ToArray();
        var position = new int[count];

        for (var index = 0; index < order.Length; index++)
        {
            position[order[index]] = index;
        }

        var modulus = TModulus.Value;
        var isBoundaryColumn = new bool[count];
        var pivotToColumn = new Dictionary<int, long[]>();
        var pairedRows = new HashSet<int>();
        var intervals = new List<PersistenceInterval>();

        for (var columnIndex = 0; columnIndex < count; columnIndex++)
        {
            var cell = order[columnIndex];
            var reduced = new Dictionary<int, long>();

            foreach (var (boundaryCell, coefficient) in complex.BoundaryOf(cell))
            {
                Add(reduced, position[boundaryCell], coefficient, modulus);
            }

            while (reduced.Count > 0)
            {
                var pivot = reduced.Keys.Max();

                if (!pivotToColumn.TryGetValue(pivot, out var pivotColumn))
                {
                    break;
                }

                var factor = PrimeField<TModulus>.Multiply(
                    reduced[pivot],
                    PrimeField<TModulus>.MultiplicativeInverse(pivotColumn[pivot]));
                Subtract<TModulus>(reduced, pivotColumn, factor, modulus);
            }

            if (reduced.Count == 0)
            {
                continue;
            }

            isBoundaryColumn[columnIndex] = true;
            var pivotRow = reduced.Keys.Max();
            var pivotCell = order[pivotRow];
            pivotToColumn[pivotRow] = ToArray(reduced);
            pairedRows.Add(pivotRow);
            intervals.Add(new PersistenceInterval(
                complex.Dimension(pivotCell),
                complex.Filtration(pivotCell),
                complex.Filtration(cell)));
        }

        for (var columnIndex = 0; columnIndex < count; columnIndex++)
        {
            if (!isBoundaryColumn[columnIndex] && !pairedRows.Contains(columnIndex))
            {
                var cell = order[columnIndex];
                intervals.Add(new PersistenceInterval(
                    complex.Dimension(cell),
                    complex.Filtration(cell),
                    null));
            }
        }

        return [.. intervals.OrderBy(interval => interval.Dimension).ThenBy(interval => interval.Birth)];
    }

    private static void Subtract<TModulus>(
        Dictionary<int, long> reduced,
        long[] pivotColumn,
        long factor,
        long modulus)
        where TModulus : struct, IPrimeModulus
    {
        foreach (var (row, value) in Enumerate(pivotColumn))
        {
            Add(reduced, row, -PrimeField<TModulus>.Multiply(factor, value), modulus);
        }
    }

    // A column holds only the rows that are not 0, so that its last row is a pivot and a column of zeros is empty.
    private static void Add(Dictionary<int, long> column, int row, long value, long modulus)
    {
        var sum = PrimeFieldMod(column.GetValueOrDefault(row) + PrimeFieldMod(value, modulus), modulus);

        if (sum == 0)
        {
            column.Remove(row);
        }
        else
        {
            column[row] = sum;
        }
    }

    private static IEnumerable<(int Row, long Value)> Enumerate(long[] column)
    {
        for (var row = 0; row < column.Length; row++)
        {
            if (column[row] != 0)
            {
                yield return (row, column[row]);
            }
        }
    }

    private static long[] ToArray(Dictionary<int, long> reduced)
    {
        var size = reduced.Count == 0 ? 0 : reduced.Keys.Max() + 1;
        var column = new long[size];

        foreach (var pair in reduced)
        {
            column[pair.Key] = pair.Value;
        }

        return column;
    }

    private static long PrimeFieldMod(long value, long modulus) => ((value % modulus) + modulus) % modulus;
}
