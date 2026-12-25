using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps;

// The square matrices of one size over a ring are a ring themselves. So whatever is written for a ring takes them, and
// nothing about matrices has to be written again: the powers of a matrix are RepeatedCombination over its multiplicative
// monoid, which counts the walks of n steps, and its commutator is that of any ring (CommutatorAlgebra). Matrices of
// matrices are this ring over itself.
//
// The size is a type, because a ring has one 0 and one 1, and those of 2 rows are not those of 3. A caller that only
// learns the size while it runs multiplies with MatrixProduct.
//
// The order of two factors matters, so this is no commutative ring, also where the entries' ring is one.
/// <summary>The square matrices of one size, held row after row, as a ring.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TRing">Their ring.</typeparam>
/// <typeparam name="TSize">The number of rows.</typeparam>
public readonly struct MatrixRing<TElement, TRing, TSize> : IRing<TElement[]>
    where TRing : struct, IRing<TElement>
    where TSize : struct, IMatrixSize
{
    /// <summary>The matrix of zeros.</summary>
    public static TElement[] Identity => Diagonal(TRing.Identity);

    /// <summary>The matrix with ones on its diagonal.</summary>
    public static TElement[] One => Diagonal(TRing.One);

    /// <inheritdoc/>
    public static TElement[] Combine(TElement[] left, TElement[] right)
    {
        RequireSize(left);
        RequireSize(right);

        return [.. left.Zip(right, TRing.Combine)];
    }

    /// <inheritdoc/>
    public static TElement[] Invert(TElement[] value)
    {
        RequireSize(value);

        return [.. value.Select(TRing.Invert)];
    }

    /// <inheritdoc/>
    public static TElement[] Multiply(TElement[] left, TElement[] right)
    {
        RequireSize(left);
        RequireSize(right);

        return MatrixProduct.Of<RingSemiring<TRing, TElement>, TElement>(
            new StridedWeights<TElement>(left, TSize.Size, TSize.Size), new StridedWeights<TElement>(right, TSize.Size, TSize.Size));
    }

    // A new array each time, because a caller may write into what it is given.
    private static TElement[] Diagonal(TElement entry) =>
        [.. Enumerable.Range(0, TSize.Size * TSize.Size).Select(index => index % (TSize.Size + 1) == 0 ? entry : TRing.Identity)];

    private static void RequireSize(TElement[] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (matrix.Length != TSize.Size * TSize.Size)
        {
            throw new ArgumentException("The matrix is of another size than this ring's.", nameof(matrix));
        }
    }
}
