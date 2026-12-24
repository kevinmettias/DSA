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

    // The term of order k divides by k!, which is 0 from the field's characteristic on. A nilpotent matrix has no more
    // than size - 1 nonzero powers, so a nonzero power of that order shows that the matrix is not one.
    /// <summary>Computes the exponential series of a nilpotent matrix, summing until the power is zero.</summary>
    /// <param name="matrix">The nilpotent matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The exponential in the field.</returns>
    /// <exception cref="ArgumentException">
    /// The matrix is not nilpotent, or its power of the field's characteristic is not zero, so that a term divides by zero.
    /// </exception>
    public static long[] ExponentialOfNilpotent(long[] matrix, int size)
    {
        var result = Identity(size);
        var power = Identity(size);
        var (coefficient, factor) = (TField.One, TField.Identity);

        for (var term = 1; ; term++)
        {
            power = Multiply(power, matrix, size);

            if (power.All(entry => entry == TField.Identity))
            {
                return result;
            }

            if (term >= size)
            {
                throw new ArgumentException("The matrix is not nilpotent, so its series does not end.", nameof(matrix));
            }

            factor = TField.Combine(factor, TField.One);

            if (factor == TField.Identity)
            {
                throw new ArgumentException("A nonzero term of the series divides by the field's characteristic.", nameof(matrix));
            }

            coefficient = TField.Multiply(coefficient, TField.MultiplicativeInverse(factor));

            for (var index = 0; index < result.Length; index++)
            {
                result[index] = TField.Combine(result[index], TField.Multiply(coefficient, power[index]));
            }
        }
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
}
