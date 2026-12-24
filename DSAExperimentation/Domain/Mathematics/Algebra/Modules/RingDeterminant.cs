using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Modules;

// Elimination divides, which not every ring allows. Bird's method only adds and multiplies: from X = A, repeat
// X ← μ(X)·A one time less than there are rows, where μ keeps what is above the diagonal, clears what is below, and puts
// minus the sum of the later diagonal entries of X on the diagonal. The first entry is then the determinant, up to sign.
/// <summary>The determinant of a matrix over any commutative ring, without dividing.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TRing">Their ring.</typeparam>
public static class RingDeterminant<TElement, TRing>
    where TRing : struct, ICommutativeRing<TElement>
{
    /// <summary>Computes a determinant.</summary>
    /// <param name="matrix">The entries of a square matrix, row after row.</param>
    /// <param name="size">The number of rows.</param>
    /// <returns>The determinant, which is 1 without rows.</returns>
    public static TElement Of(IReadOnlyList<TElement> matrix, int size)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (matrix.Count != size * size)
        {
            throw new ArgumentException("The matrix does not have that many rows and columns.", nameof(matrix));
        }

        if (size == 0)
        {
            return TRing.One;
        }

        TElement[] current = [.. matrix];

        for (var step = 1; step < size; step++)
        {
            current = Next(current, matrix, size);
        }

        return size % 2 == 1 ? current[0] : TRing.Invert(current[0]);
    }

    private static TElement[] Next(TElement[] current, IReadOnlyList<TElement> matrix, int size)
    {
        var next = new TElement[size * size];
        var later = TRing.Identity;

        for (var row = size - 1; row >= 0; row--)
        {
            for (var column = 0; column < size; column++)
            {
                var sum = TRing.Multiply(TRing.Invert(later), matrix[(row * size) + column]);

                for (var inner = row + 1; inner < size; inner++)
                {
                    sum = TRing.Combine(sum, TRing.Multiply(current[(row * size) + inner], matrix[(inner * size) + column]));
                }

                next[(row * size) + column] = sum;
            }

            later = TRing.Combine(later, current[(row * size) + row]);
        }

        return next;
    }
}
