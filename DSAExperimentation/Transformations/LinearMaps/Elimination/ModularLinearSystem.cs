using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Linear systems over the residues modulo a prime, a field, so ExactLinearSystem answers for them: the pivots of the reduced
// echelon form count the rank, a column with no pivot is a free variable, the free variables set to 0 give one solution,
// and the null space, one vector per free variable, gives every other by addition. ResidueArithmetic reduces a product and
// a sum together. A composite modulus has residues without inverses, so elimination over it needs another method (Hermite
// or Smith normal form), and this takes a prime only.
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
/// <summary>Rank, solutions and null space of linear systems modulo a prime.</summary>
/// <typeparam name="TModulus">The prime modulus.</typeparam>
public static class ModularLinearSystem<TModulus>
    where TModulus : struct, IPrimeModulus
{
    /// <summary>Finds a matrix's rank modulo the prime.</summary>
    /// <param name="matrix">A row per equation, at least one, every row as long as the first.</param>
    /// <returns>How many of its rows are independent modulo the prime.</returns>
    public static int Rank(long[][] matrix)
    {
        ArgumentOutOfRangeException.ThrowIfZero(matrix.Length);

        return ExactLinearSystem<long, ResidueArithmetic<TModulus>>.Rank(Residues(matrix));
    }

    /// <summary>Finds one solution of M x = t modulo the prime, when there is one.</summary>
    /// <param name="matrix">M: a row per equation, at least one, every row as long as the first.</param>
    /// <param name="target">t: the right side, one residue per row.</param>
    /// <param name="solution">A solution, with every free variable 0; empty when there is none.</param>
    /// <returns>Whether the system is solvable.</returns>
    public static bool TrySolve(long[][] matrix, long[] target, out long[] solution)
    {
        var columns = Columns(matrix);
        var found = ExactLinearSystem<long, ResidueArithmetic<TModulus>>.Solve(Residues(matrix), Residues(target), columns);
        solution = found ?? [];

        return found is not null;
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

        return ExactLinearSystem<long, ResidueArithmetic<TModulus>>.NullSpace(Residues(matrix), columns);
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

    private static int Columns(long[][] matrix)
    {
        ArgumentOutOfRangeException.ThrowIfZero(matrix.Length);
        return matrix[0].Length;
    }

    private static long[][] Residues(long[][] matrix) => [.. matrix.Select(Residues)];

    private static long[] Residues(long[] values) => [.. values.Select(value => LeastResidue.Of(value, TModulus.Value))];
}
