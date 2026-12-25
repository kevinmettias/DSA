using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Transformations.LinearMaps;

// Matrix arithmetic for matrix Lie algebras: products and commutators of square matrices held row after row, and the
// exponential series of a nilpotent matrix, which ends because some power is zero. All arithmetic goes through the field.
/// <summary>Products, commutators and nilpotent exponentials of square matrices held row after row.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public static class MatrixLieAlgebra<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <summary>The identity matrix.</summary>
    /// <param name="size">The number of rows.</param>
    /// <returns>1 on the diagonal and 0 elsewhere.</returns>
    public static TElement[] Identity(int size) =>
        [.. Enumerable.Range(0, size * size).Select(index => index % (size + 1) == 0 ? TField.One : TField.Identity)];

    /// <summary>Multiplies two square matrices.</summary>
    /// <param name="left">The first matrix.</param>
    /// <param name="right">The second matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The matrix product.</returns>
    public static TElement[] Multiply(TElement[] left, TElement[] right, int size)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var result = Enumerable.Repeat(TField.Identity, size * size).ToArray();

        for (var row = 0; row < size; row++)
        {
            for (var inner = 0; inner < size; inner++)
            {
                var factor = left[(row * size) + inner];

                for (var column = 0; column < size && !IsZero(factor); column++)
                {
                    ref var entry = ref result[(row * size) + column];
                    entry = TField.Combine(entry, TField.Multiply(factor, right[(inner * size) + column]));
                }
            }
        }

        return result;
    }

    /// <summary>Exchanges rows and columns.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The transpose.</returns>
    public static TElement[] Transpose(TElement[] matrix, int size) =>
        [.. Enumerable.Range(0, size * size).Select(index => matrix[(index % size * size) + (index / size)])];

    // These combinations form a Lie algebra of their own: if A and B take v to 0, so does AB − BA. It says which symmetries are
    // left once v has been singled out.
    /// <summary>The combinations of some matrices that take a vector to 0.</summary>
    /// <param name="matrices">The matrices.</param>
    /// <param name="vector">The vector, whose length is the matrix size.</param>
    /// <returns>A basis, each member as one coefficient for each matrix.</returns>
    public static List<TElement[]> StabilizerOf(IReadOnlyList<TElement[]> matrices, IReadOnlyList<TElement> vector)
    {
        ArgumentNullException.ThrowIfNull(matrices);
        ArgumentNullException.ThrowIfNull(vector);
        return FieldElimination<TElement, TField>.NullSpace(
            [.. Enumerable.Range(0, vector.Count).Select(row => matrices.Select(matrix => vector
                .Select((entry, column) => TField.Multiply(matrix[(row * vector.Count) + column], entry))
                .Aggregate(TField.Identity, TField.Combine)).ToArray())],
            matrices.Count);
    }

    /// <summary>Computes the commutator left·right − right·left.</summary>
    /// <param name="left">The first matrix.</param>
    /// <param name="right">The second matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The bracket.</returns>
    public static TElement[] Bracket(TElement[] left, TElement[] right, int size) =>
        [.. Multiply(left, right, size).Zip(Multiply(right, left, size), (there, back) => TField.Combine(there, TField.Invert(back)))];

    // The term of order k divides by k!, which is 0 from the field's characteristic on. A nilpotent matrix has no more
    // than size - 1 nonzero powers, so a nonzero power of that order shows that the matrix is not one.
    /// <summary>Computes the exponential series of a nilpotent matrix, summing until the power is zero.</summary>
    /// <param name="matrix">The nilpotent matrix.</param>
    /// <param name="size">The matrix size.</param>
    /// <returns>The exponential in the field.</returns>
    /// <exception cref="ArgumentException">
    /// The matrix is not nilpotent, or its power of the field's characteristic is not zero, so that a term divides by zero.
    /// </exception>
    public static TElement[] ExponentialOfNilpotent(TElement[] matrix, int size)
    {
        var result = Identity(size);
        var power = Identity(size);
        var (coefficient, factor) = (TField.One, TField.Identity);

        for (var term = 1; ; term++)
        {
            power = Multiply(power, matrix, size);

            if (power.All(IsZero))
            {
                return result;
            }

            if (term >= size)
            {
                throw new ArgumentException("The matrix is not nilpotent, so its series does not end.", nameof(matrix));
            }

            factor = TField.Combine(factor, TField.One);

            if (IsZero(factor))
            {
                throw new ArgumentException("A nonzero term of the series divides by the field's characteristic.", nameof(matrix));
            }

            coefficient = TField.Multiply(coefficient, TField.MultiplicativeInverse(factor));
            result = [.. result.Zip(power, (sum, entry) => TField.Combine(sum, TField.Multiply(coefficient, entry)))];
        }
    }

    private static bool IsZero(TElement value) => EqualityComparer<TElement>.Default.Equals(value, TField.Identity);
}
