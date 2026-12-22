using System.Numerics;
using DSAExperimentation.Algorithms.NumberTheory;
using DSAExperimentation.Domain.Mathematics.Modular;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Algorithms.LinearAlgebra;

// Linear systems over the residues modulo any m, a ring with zero divisors when m is composite, where
// Gauss-Jordan elimination fails: a pivot need not have an inverse. The matrix is diagonalized instead
// by unimodular row and column changes, the Smith normal form's moves: a pivot and an entry in its
// column, a and b, are combined by Bézout's coefficients (ExtendedEuclid), s a + t b = g, into the rows
// s r1 + t r2 and -(b / g) r1 + (a / g) r2, a change of determinant 1 that leaves g where a was and 0
// where b was, and columns the same way. A pivot that divides the entry is not changed; one that does
// not becomes g, strictly smaller, so the clearing ends. The entries stay residues below m, never
// growing. Row changes act on the target too and column changes are kept in a matrix V, so M x = t
// becomes D y = c with x = V y, and V is invertible modulo m, so each x is one y. Each diagonal
// equation d y = c is solvable exactly when g = gcd(d, m) divides c, then by g values of y, m / g
// apart; a column past the pivots takes any of m values, and a row past them needs c = 0. So a
// system's solutions number the product of the pivots' g times m to the power of the free columns,
// and every one is reached by an odometer over the y's, each step adding a column of V. The
// divisibility chain of the full Smith normal form is not needed to solve, and is not kept.
//
// The matrix is a row per equation and a column per unknown, entries any integers, read modulo m; the
// methods work on a copy. A product of two residues fits a long because IModulus bounds the modulus.
// Diagonalizing costs O(rows x columns x (rows + columns)) changes, each O(log m) for its Bézout
// coefficients, and the least sum tries every solution, exponential in the free columns.
/// <summary>Solutions of linear systems modulo any number, prime or composite, by unimodular diagonalization.</summary>
/// <typeparam name="TModulus">The modulus.</typeparam>
public static class ResidueRingLinearSystem<TModulus>
    where TModulus : struct, IModulus
{
    /// <summary>Finds one solution of M x = t modulo the modulus, when there is one.</summary>
    /// <param name="matrix">M: a row per equation, at least one, every row as long as the first.</param>
    /// <param name="target">t: the right side, one value per row.</param>
    /// <param name="solution">A solution; empty when there is none.</param>
    /// <returns>Whether the system is solvable.</returns>
    public static bool TrySolve(long[][] matrix, long[] target, out long[] solution)
    {
        var diagonal = Diagonalization.Of(matrix, target);
        var solvable = diagonal.TryFirstY(out var y);
        solution = solvable ? diagonal.ToX(y) : [];
        return solvable;
    }

    /// <summary>Counts the solutions of M x = t modulo the modulus.</summary>
    /// <param name="matrix">M: a row per equation, at least one, every row as long as the first.</param>
    /// <param name="target">t: the right side, one value per row.</param>
    /// <returns>How many vectors of residues solve the system; zero when none does.</returns>
    public static BigInteger CountSolutions(long[][] matrix, long[] target) => Diagonalization.Of(matrix, target).SolutionCount;

    /// <summary>Finds the solution of M x = t whose residues, read as 0 below the modulus, add up to the least, when there is one.</summary>
    /// <param name="matrix">M: a row per equation, at least one, every row as long as the first.</param>
    /// <param name="target">t: the right side, one value per row.</param>
    /// <param name="solution">A solution with the least sum, the first found of any tied; empty when there is none.</param>
    /// <returns>Whether the system is solvable.</returns>
    public static bool TrySolveLeastSum(long[][] matrix, long[] target, out long[] solution)
    {
        var diagonal = Diagonalization.Of(matrix, target);

        if (!diagonal.TryFirstY(out var y))
        {
            solution = [];
            return false;
        }

        var current = diagonal.ToX(y);
        var digits = new long[y.Length];
        var least = current.Sum();
        solution = [.. current];

        while (diagonal.Advance(digits, current))
        {
            var sum = current.Sum();

            if (sum < least)
            {
                least = sum;
                solution = [.. current];
            }
        }

        return true;
    }

    // M diagonalized: D's pivots, the target changed by the row moves (c), and the column moves (V).
    private sealed class Diagonalization
    {
        private readonly long[] _pivots;
        private readonly long[] _changedTarget;
        private readonly long[][] _columnMoves;

        private Diagonalization(long[] pivots, long[] changedTarget, long[][] columnMoves)
        {
            _pivots = pivots;
            _changedTarget = changedTarget;
            _columnMoves = columnMoves;
        }

        public bool IsSolvable => TryFirstY(out _);

        public BigInteger SolutionCount
        {
            get
            {
                if (!IsSolvable)
                {
                    return BigInteger.Zero;
                }

                var count = BigInteger.Pow(TModulus.Value, _columnMoves.Length - _pivots.Length);

                foreach (var pivot in _pivots)
                {
                    count *= Gcd(pivot);
                }

                return count;
            }
        }

        public static Diagonalization Of(long[][] matrix, long[] target)
        {
            ArgumentOutOfRangeException.ThrowIfZero(matrix.Length, nameof(matrix));

            var columns = matrix[0].Length;
            var rows = matrix.Select(row => row.Select(Residue).ToArray()).ToArray();
            var changedTarget = target.Select(Residue).ToArray();
            var columnMoves = Enumerable.Range(0, columns).Select(row => Enumerable.Range(0, columns).Select(column => row == column ? 1L : 0L).ToArray()).ToArray();
            var pivots = new List<long>();

            for (var corner = 0; corner < Math.Min(rows.Length, columns) && TryFindEntry(rows, corner, out var row, out var column); corner++)
            {
                (rows[corner], rows[row]) = (rows[row], rows[corner]);
                (changedTarget[corner], changedTarget[row]) = (changedTarget[row], changedTarget[corner]);
                SwapColumns(rows, corner, column);
                SwapColumns(columnMoves, corner, column);
                ClearCross(rows, changedTarget, columnMoves, corner);
                pivots.Add(rows[corner][corner]);
            }

            return new Diagonalization([.. pivots], changedTarget, columnMoves);
        }

        // The y with each pivot's equation solved by its least value and every free column 0, when
        // every pivot's equation and every row past the pivots can hold.
        public bool TryFirstY(out long[] y)
        {
            y = new long[_columnMoves.Length];

            for (var row = 0; row < _changedTarget.Length; row++)
            {
                var pivot = row < _pivots.Length ? _pivots[row] : 0;
                var divisor = Gcd(pivot);

                if (_changedTarget[row] % divisor != 0)
                {
                    y = [];
                    return false;
                }

                if (row < _pivots.Length)
                {
                    var period = TModulus.Value / divisor;
                    y[row] = period == 1 ? 0 : _changedTarget[row] / divisor % period * ModularInverse.ByExtendedEuclid(pivot / divisor, period) % period;
                }
            }

            return true;
        }

        public long[] ToX(long[] y)
        {
            var x = new long[_columnMoves.Length];

            for (var column = 0; column < y.Length; column++)
            {
                AddColumn(x, column, y[column]);
            }

            return x;
        }

        // One step of an odometer over the solutions: a pivot's digit counts its gcd values, each m /
        // gcd apart, and a free column's counts all m, so a digit going up adds its column of V times
        // its step, and one wrapping back to 0 has added it m times in all, no change modulo m.
        // Returns false once every digit has wrapped, x back where it started.
        public bool Advance(long[] digits, long[] x)
        {
            for (var digit = 0; digit < digits.Length; digit++)
            {
                var values = digit < _pivots.Length ? Gcd(_pivots[digit]) : TModulus.Value;
                AddColumn(x, digit, TModulus.Value / values);
                digits[digit] = (digits[digit] + 1) % values;

                if (digits[digit] != 0)
                {
                    return true;
                }
            }

            return false;
        }

        // gcd(d, m): how many values of y solve d y = c when any does; m itself for d = 0.
        private static long Gcd(long pivot) => ExtendedEuclid.Of(pivot, TModulus.Value).Divisor;

        private static long Residue(long value) => ((value % TModulus.Value) + TModulus.Value) % TModulus.Value;

        private static bool TryFindEntry(long[][] rows, int corner, out int row, out int column)
        {
            for (row = corner; row < rows.Length; row++)
            {
                for (column = corner; column < rows[row].Length; column++)
                {
                    if (rows[row][column] != 0)
                    {
                        return true;
                    }
                }
            }

            (row, column) = (-1, -1);
            return false;
        }

        private static void SwapColumns(long[][] rows, int one, int other)
        {
            foreach (var row in rows)
            {
                (row[one], row[other]) = (row[other], row[one]);
            }
        }

        // Clears the corner's row and column but for the corner itself: rows first, then columns, and
        // again while a column change has made the corner smaller and so refilled its column.
        private static void ClearCross(long[][] rows, long[] changedTarget, long[][] columnMoves, int corner)
        {
            var refilled = true;

            while (refilled)
            {
                for (var row = corner + 1; row < rows.Length; row++)
                {
                    if (rows[row][corner] != 0)
                    {
                        var move = Move.Clearing(rows[corner][corner], rows[row][corner]);
                        move.Apply(rows[corner], rows[row]);
                        (changedTarget[corner], changedTarget[row]) = move.Combine(changedTarget[corner], changedTarget[row]);
                    }
                }

                refilled = false;

                for (var column = corner + 1; column < rows[corner].Length; column++)
                {
                    if (rows[corner][column] != 0)
                    {
                        var move = Move.Clearing(rows[corner][corner], rows[corner][column]);
                        move.ApplyToColumns(rows, corner, column);
                        move.ApplyToColumns(columnMoves, corner, column);
                        refilled |= !move.KeepsTheFirst;
                    }
                }
            }
        }

        private void AddColumn(long[] x, int column, long times)
        {
            for (var row = 0; row < x.Length; row++)
            {
                x[row] = (x[row] + (_columnMoves[row][column] * times % TModulus.Value)) % TModulus.Value;
            }
        }
    }

    // A unimodular change of two rows or columns, [[s, t], [-b / g, a / g]], determinant 1: the first
    // becomes s first + t second and the second -(b / g) first + (a / g) second, so a pivot a and an
    // entry b become g and 0. When a divides b it is [[1, 0], [-b / a, 1]], which keeps the first.
    private readonly record struct Move(long First, long Second, long Down, long Across)
    {
        public bool KeepsTheFirst => First == 1 && Second == 0;

        public static Move Clearing(long pivot, long entry)
        {
            if (entry % pivot == 0)
            {
                return new Move(1, 0, Negate(entry / pivot), 1);
            }

            var (divisor, first, second) = ExtendedEuclid.Of(pivot, entry);
            return new Move(Reduce(first), Reduce(second), Negate(entry / divisor), pivot / divisor);
        }

        public (long First, long Second) Combine(long first, long second) =>
            (Add(Multiply(First, first), Multiply(Second, second)), Add(Multiply(Down, first), Multiply(Across, second)));

        public void Apply(long[] first, long[] second)
        {
            for (var column = 0; column < first.Length; column++)
            {
                (first[column], second[column]) = Combine(first[column], second[column]);
            }
        }

        public void ApplyToColumns(long[][] rows, int first, int second)
        {
            foreach (var row in rows)
            {
                (row[first], row[second]) = Combine(row[first], row[second]);
            }
        }

        private static long Reduce(long value) => ((value % TModulus.Value) + TModulus.Value) % TModulus.Value;

        private static long Negate(long residue) => (TModulus.Value - (residue % TModulus.Value)) % TModulus.Value;

        private static long Multiply(long one, long other) => one * other % TModulus.Value;

        private static long Add(long one, long other) => (one + other) % TModulus.Value;
    }
}
