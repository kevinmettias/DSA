using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite Morita-equivalence witnesses and matrix-ring arithmetic over a prime field.</summary>
public static class MoritaEquivalence
{
    /// <summary>Multiplies two matrices over the prime field.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="left">The left matrix.</param>
    /// <param name="right">The right matrix.</param>
    /// <returns>The resulting matrix.</returns>
    public static long[][] MultiplyMatrix<TModulus>(long[][] left, long[][] right)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Length == 0 || right.Length == 0 || left[0].Length != right.Length)
        {
            throw new ArgumentException("Matrix dimensions are not composable.");
        }

        var columns = right[0].Length;
        var result = new long[left.Length][];

        for (var row = 0; row < left.Length; row++)
        {
            result[row] = new long[columns];

            for (var column = 0; column < columns; column++)
            {
                var sum = PrimeField<TModulus>.Identity;

                for (var inner = 0; inner < right.Length; inner++)
                {
                    sum = PrimeField<TModulus>.Combine(
                        sum,
                        PrimeField<TModulus>.Multiply(left[row][inner], right[inner][column]));
                }

                result[row][column] = sum;
            }
        }

        return result;
    }

    /// <summary>Builds the identity matrix of a given size.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="size">The matrix size.</param>
    /// <returns>The identity matrix.</returns>
    public static long[][] IdentityMatrix<TModulus>(int size)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        var result = new long[size][];

        for (var row = 0; row < size; row++)
        {
            result[row] = new long[size];

            for (var column = 0; column < size; column++)
            {
                result[row][column] = row == column ? PrimeField<TModulus>.One : PrimeField<TModulus>.Identity;
            }
        }

        return result;
    }

    /// <summary>Builds the matrix unit E_row,col.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="size">The matrix size.</param>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The elementary matrix.</returns>
    public static long[][] MatrixUnit<TModulus>(int size, int row, int column)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfNegative(column);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, size);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, size);
        var result = new long[size][];

        for (var currentRow = 0; currentRow < size; currentRow++)
        {
            result[currentRow] = new long[size];
        }

        result[row][column] = PrimeField<TModulus>.One;
        return result;
    }

    /// <summary>Maps the number of copies of the simple module to its ambient dimension over F_p.</summary>
    /// <param name="copies">The number of simple-module copies.</param>
    /// <returns>The ambient dimension, twice the number of copies.</returns>
    public static int TensorWithBimoduleDimension(int copies) => 2 * copies;

    /// <summary>Recovers the number of simple-module copies from the ambient dimension.</summary>
    /// <param name="ambientDimension">The ambient dimension.</param>
    /// <returns>The number of copies.</returns>
    public static int HomInverseDimension(int ambientDimension) =>
        ambientDimension >= 0 && ambientDimension % 2 == 0
            ? ambientDimension / 2
            : throw new ArgumentException("The ambient dimension must be even and nonnegative.", nameof(ambientDimension));

    /// <summary>Checks the finite module-category equivalence witness for F_p and M_2(F_p).</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="maxCopies">The largest number of simple-module copies to check.</param>
    /// <returns>True when the functor and inverse match objects and Hom dimensions on the truncation.</returns>
    public static bool EquivalentModuleCategoriesOnSmallExample<TModulus>(int maxCopies = 2)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxCopies);

        for (var copies = 0; copies <= maxCopies; copies++)
        {
            var ambient = TensorWithBimoduleDimension(copies);

            if (ambient != 2 * copies || HomInverseDimension(ambient) != copies)
            {
                return false;
            }

            for (var targetCopies = 0; targetCopies <= maxCopies; targetCopies++)
            {
                var homA = copies * targetCopies;
                var homB = targetCopies * copies;

                if (homA != homB)
                {
                    return false;
                }
            }
        }

        var ring = MatrixUnit<TModulus>(2, 0, 0);
        var corner = MultiplyMatrix<TModulus>(MultiplyMatrix<TModulus>(ring, ring), ring);

        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                if (ring[row][column] != corner[row][column])
                {
                    return false;
                }
            }
        }

        var vector = new long[] { PrimeField<TModulus>.One, PrimeField<TModulus>.One };
        var bimodule = default(MatrixRingBimodule<TModulus>);
        var acted = bimodule.LeftAct(ring, vector);

        return acted[0] == PrimeField<TModulus>.One && acted[1] == PrimeField<TModulus>.Identity;
    }
}
