namespace DSAExperimentation.Domain.Mathematics.Algebra.Modules;

// A free module over the whole numbers with a symmetric form on it, which is what a lattice is, is known
// by the products of its basis vectors with one another. Vectors are then their coordinates, and lengths
// and angles are read from the matrix without knowing where the basis points. Taking other vectors for the
// basis is multiplying them the same way: the products of those are the matrix of what they span.
/// <summary>The products of a lattice's basis vectors with one another, which fix its lengths and angles.</summary>
public static class GramMatrix
{
    /// <summary>Multiplies two vectors.</summary>
    /// <param name="gram">The products of the basis vectors.</param>
    /// <param name="left">One vector's coordinates.</param>
    /// <param name="right">The other's.</param>
    /// <returns>Their product.</returns>
    public static long Product(long[,] gram, ReadOnlySpan<int> left, ReadOnlySpan<int> right)
    {
        var product = 0L;

        for (var row = 0; row < left.Length; row++)
        {
            for (var column = 0; column < right.Length && left[row] != 0; column++)
            {
                product += left[row] * gram[row, column] * right[column];
            }
        }

        return product;
    }

    /// <summary>Multiplies some vectors with one another.</summary>
    /// <param name="gram">The products of the basis vectors.</param>
    /// <param name="vectors">The vectors, each by its coordinates in the basis.</param>
    /// <returns>Their Gram matrix: that of the lattice they span, when they are independent.</returns>
    public static long[,] Of(long[,] gram, ReadOnlySpan<int[]> vectors)
    {
        var products = new long[vectors.Length, vectors.Length];

        for (var row = 0; row < vectors.Length; row++)
        {
            for (var column = 0; column < vectors.Length; column++)
            {
                products[row, column] = Product(gram, vectors[row], vectors[column]);
            }
        }

        return products;
    }
}
