using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// Matrix arithmetic for the finite Lie summaries: flattened matrix multiplication and commutator over
// a field witness, and the exponential series for a nilpotent matrix (the series terminates because
// some power is zero, so no truncation approximation is involved). All arithmetic routes through the
// field witness rather than repeating finite-field operations.
/// <summary>Flattened matrix commutator, exponential series and structure-constant helpers.</summary>
public static class MatrixLieAlgebra<TField>
    where TField : struct, IField<long>
{
    /// <summary>Multiplies two flattened square matrices.</summary>
    /// <param name="left">The first matrix.</param>
    /// <param name="right">The second matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The matrix product.</returns>
    public static long[] Multiply(long[] left, long[] right, int size)
    {
        var result = new long[size * size];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                var sum = TField.Identity;

                for (var inner = 0; inner < size; inner++)
                {
                    sum = TField.Combine(sum, TField.Multiply(left[row * size + inner], right[inner * size + column]));
                }

                result[row * size + column] = sum;
            }
        }

        return result;
    }

    /// <summary>Computes the commutator left*right - right*left.</summary>
    /// <param name="left">The first matrix.</param>
    /// <param name="right">The second matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The bracket.</returns>
    public static long[] Bracket(long[] left, long[] right, int size)
    {
        var product = Multiply(left, right, size);
        var reverse = Multiply(right, left, size);

        for (var index = 0; index < product.Length; index++)
        {
            product[index] = TField.Combine(product[index], TField.Invert(reverse[index]));
        }

        return product;
    }

    /// <summary>Computes the exponential series of a nilpotent matrix, summing until the power is zero.</summary>
    /// <param name="matrix">The nilpotent matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The exponential in the field.</returns>
    public static long[] ExponentialOfNilpotent(long[] matrix, int size)
    {
        var result = new long[size * size];
        var power = Identity(size);
        var coefficient = TField.One;

        for (var term = 0; term < size; term++)
        {
            if (term > 0)
            {
                var factor = Scalar(term);
                coefficient = TField.Multiply(coefficient, TField.MultiplicativeInverse(factor));
                power = Multiply(power, matrix, size);
            }

            for (var index = 0; index < result.Length; index++)
            {
                result[index] = TField.Combine(result[index], TField.Multiply(coefficient, power[index]));
            }

            if (power.All(entry => EqualityComparer<long>.Default.Equals(entry, TField.Identity)))
            {
                break;
            }
        }

        return result;
    }

    /// <summary>Allocates a zero structure-constant table of a given Lie algebra dimension.</summary>
    /// <param name="dimension">The basis size.</param>
    /// <returns>Zero constants indexed [left][right][result].</returns>
    public static long[][][] ZeroStructureConstants(int dimension)
    {
        var constants = new long[dimension][][];

        for (var left = 0; left < dimension; left++)
        {
            constants[left] = new long[dimension][];

            for (var right = 0; right < dimension; right++)
            {
                constants[left][right] = new long[dimension];
            }
        }

        return constants;
    }

    private static long[] Identity(int size)
    {
        var identity = new long[size * size];

        for (var index = 0; index < size; index++)
        {
            identity[index * size + index] = TField.One;
        }

        return identity;
    }

    private static long Scalar(int value)
    {
        var result = TField.Identity;

        for (var step = 0; step < value; step++)
        {
            result = TField.Combine(result, TField.One);
        }

        return result;
    }
}
