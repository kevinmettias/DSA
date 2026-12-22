using DSAExperimentation.Algorithms.NumberTheory;
using DSAExperimentation.Domain.Mathematics.Modular;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Algorithms.LinearAlgebra;

// Linear systems over the residues modulo a prime, a field, by Gauss-Jordan elimination: each column
// in turn takes a row with a nonzero entry there as its pivot, scales it to 1 by the entry's inverse
// (Fermat's, ModularInverse) and subtracts it from every other row, so the rows end in reduced row
// echelon form. The pivot columns count the rank; a column with no pivot is a free variable. A system
// is solvable exactly when no row reduces to all-zero coefficients with a nonzero right side, and then
// the free variables set to 0 give one solution and the null space, one vector per free variable,
// gives every other by addition. A composite modulus has residues without inverses, so elimination
// over it needs another method (Hermite or Smith normal form), and this takes a prime only.
//
// Of a solvable system's solutions, the one whose residues, read as 0 to p - 1, add up to the least is
// Lights Out's fewest presses, each residue a button's press count. It is found by trying every
// combination of the null space's vectors with one solution, p^nullity of them, each reached from the
// last by adding a vector or a few. That is exact and exponential in the nullity; with two residues it
// is the least weight in a coset of a linear code, which is NP-hard (Berlekamp, McEliece and van
// Tilborg, 1978), so no shortcut is exact in general.
//
// The matrix is a row per equation and a column per unknown, entries any integers, read modulo the
// prime; the methods work on a copy, so the caller's matrix stays as it was. A product of two
// residues fits a long because IModulus bounds the modulus. Elimination costs O(rows x columns x rank).
/// <summary>Rank, solutions and null space of linear systems modulo a prime, by Gauss-Jordan elimination.</summary>
/// <typeparam name="TModulus">The prime modulus.</typeparam>
public static class ModularLinearSystem<TModulus>
    where TModulus : struct, IPrimeModulus
{
    /// <summary>Finds a matrix's rank modulo the prime.</summary>
    /// <param name="matrix">A row per equation, at least one, every row as long as the first.</param>
    /// <returns>How many of its rows are independent modulo the prime.</returns>
    public static int Rank(long[][] matrix) => Reduce(Normalized(matrix), Columns(matrix)).Length;

    /// <summary>Finds one solution of M x = t modulo the prime, when there is one.</summary>
    /// <param name="matrix">M: a row per equation, at least one, every row as long as the first.</param>
    /// <param name="target">t: the right side, one residue per row.</param>
    /// <param name="solution">A solution, with every free variable 0; empty when there is none.</param>
    /// <returns>Whether the system is solvable.</returns>
    public static bool TrySolve(long[][] matrix, long[] target, out long[] solution)
    {
        var columns = Columns(matrix);
        var rows = Normalized(matrix, target);
        var pivots = Reduce(rows, columns);
        solution = [];

        for (var row = pivots.Length; row < rows.Length; row++)
        {
            if (rows[row][columns] != 0)
            {
                return false;
            }
        }

        solution = new long[columns];

        for (var row = 0; row < pivots.Length; row++)
        {
            solution[pivots[row]] = rows[row][columns];
        }

        return true;
    }

    /// <summary>Finds the solution of M x = t modulo the prime whose residues, read as 0 to p - 1, add up to the least, when there is one.</summary>
    /// <param name="matrix">M: a row per equation, at least one, every row as long as the first.</param>
    /// <param name="target">t: the right side, one residue per row.</param>
    /// <param name="solution">A solution with the least sum, the first found of any tied; empty when there is none.</param>
    /// <returns>Whether the system is solvable.</returns>
    public static bool TrySolveLeastSum(long[][] matrix, long[] target, out long[] solution)
    {
        if (!TrySolve(matrix, target, out var current))
        {
            solution = current;
            return false;
        }

        var basis = NullSpace(matrix);
        var digits = new long[basis.Count];
        var least = current.Sum();
        solution = [.. current];

        while (Advance(digits, current, basis))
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

    /// <summary>Finds a basis of the null space: the x with M x = 0 modulo the prime.</summary>
    /// <param name="matrix">M: a row per equation, at least one, every row as long as the first.</param>
    /// <returns>One vector per free variable, that variable 1 and the others free variables 0; their combinations are every solution of M x = 0.</returns>
    public static List<long[]> NullSpace(long[][] matrix)
    {
        var columns = Columns(matrix);
        var rows = Normalized(matrix);
        var pivots = Reduce(rows, columns);
        var isPivot = new bool[columns];
        var basis = new List<long[]>();

        foreach (var pivot in pivots)
        {
            isPivot[pivot] = true;
        }

        for (var free = 0; free < columns; free++)
        {
            if (isPivot[free])
            {
                continue;
            }

            var vector = new long[columns];
            vector[free] = 1;

            for (var row = 0; row < pivots.Length; row++)
            {
                vector[pivots[row]] = Negate(rows[row][free]);
            }

            basis.Add(vector);
        }

        return basis;
    }

    // Reduces the rows in place to reduced row echelon form over their first columns, carrying any
    // further column along, and returns each pivot row's pivot column, in row order.
    private static int[] Reduce(long[][] rows, int columns)
    {
        var pivots = new List<int>();

        for (var column = 0; column < columns && pivots.Count < rows.Length; column++)
        {
            var rank = pivots.Count;
            var pivot = Array.FindIndex(rows, rank, row => row[column] != 0);

            if (pivot < 0)
            {
                continue;
            }

            (rows[rank], rows[pivot]) = (rows[pivot], rows[rank]);
            Scale(rows[rank], ModularInverse.ByFermat<TModulus>(rows[rank][column]));

            for (var other = 0; other < rows.Length; other++)
            {
                if (other != rank && rows[other][column] != 0)
                {
                    SubtractMultiple(rows[other], rows[rank], rows[other][column]);
                }
            }

            pivots.Add(column);
        }

        return [.. pivots];
    }

    // One step of an odometer over the null space's coefficients, the solution moved with it: a digit
    // going up by one adds its basis vector once, and a digit wrapping from p - 1 to 0 adds it a p-th
    // time, which modulo p is no change from where the digit began. Returns false once every digit has
    // wrapped, the solution back where it started.
    private static bool Advance(long[] digits, long[] solution, List<long[]> basis)
    {
        for (var digit = 0; digit < digits.Length; digit++)
        {
            for (var column = 0; column < solution.Length; column++)
            {
                solution[column] = (solution[column] + basis[digit][column]) % TModulus.Value;
            }

            digits[digit] = (digits[digit] + 1) % TModulus.Value;

            if (digits[digit] != 0)
            {
                return true;
            }
        }

        return false;
    }

    private static void Scale(long[] row, long factor)
    {
        for (var column = 0; column < row.Length; column++)
        {
            row[column] = row[column] * factor % TModulus.Value;
        }
    }

    // row -= factor * pivotRow, entry by entry, every residue in 0 to p - 1.
    private static void SubtractMultiple(long[] row, long[] pivotRow, long factor)
    {
        var negated = Negate(factor);

        for (var column = 0; column < row.Length; column++)
        {
            row[column] = (row[column] + (negated * pivotRow[column] % TModulus.Value)) % TModulus.Value;
        }
    }

    private static long Negate(long residue) => (TModulus.Value - residue) % TModulus.Value;

    private static long Residue(long value) => ((value % TModulus.Value) + TModulus.Value) % TModulus.Value;

    private static int Columns(long[][] matrix)
    {
        ArgumentOutOfRangeException.ThrowIfZero(matrix.Length);
        return matrix[0].Length;
    }

    // A copy of the matrix with every entry a residue, each row extended by the target's entry when
    // one is given.
    private static long[][] Normalized(long[][] matrix, long[]? target = null)
    {
        var rows = new long[matrix.Length][];

        for (var row = 0; row < matrix.Length; row++)
        {
            var extra = target is null ? 0 : 1;
            rows[row] = new long[matrix[row].Length + extra];

            for (var column = 0; column < matrix[row].Length; column++)
            {
                rows[row][column] = Residue(matrix[row][column]);
            }

            if (target is not null)
            {
                rows[row][^1] = Residue(target[row]);
            }
        }

        return rows;
    }
}
