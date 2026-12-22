using DSAExperimentation.Algorithms.NumberTheory;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Homotopy;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Algorithms.LinearAlgebra;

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
                var row = position[boundaryCell];
                var value = ((coefficient % modulus) + modulus) % modulus;

                if (value == 0)
                {
                    continue;
                }

                reduced[row] = reduced.TryGetValue(row, out var current)
                    ? (current + value) % modulus
                    : value;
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
                Subtract(reduced, pivotColumn, factor, modulus);
            }

            if (reduced.Count == 0)
            {
                continue;
            }

            isBoundaryColumn[columnIndex] = true;
            var pivotRow = reduced.Keys.Max();
            var pivotCell = order[pivotRow];

            if (pairedRows.Contains(pivotRow))
            {
                continue;
            }

            pivotToColumn[pivotRow] = ToArray(reduced, modulus);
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

    private static void Subtract(
        Dictionary<int, long> reduced,
        long[] pivotColumn,
        long factor,
        long modulus)
    {
        foreach (var (row, value) in Enumerate(pivotColumn))
        {
            var subtraction = PrimeFieldMod(factor * value, modulus);

            reduced.TryGetValue(row, out var current);
            var next = PrimeFieldMod(current - subtraction, modulus);

            if (next == 0)
            {
                reduced.Remove(row);
            }
            else
            {
                reduced[row] = next;
            }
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

    private static long[] ToArray(Dictionary<int, long> reduced, long modulus)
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
