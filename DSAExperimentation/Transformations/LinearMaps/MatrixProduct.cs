using System.Runtime.InteropServices;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps;

// A matrix is a weighted relation from its rows to its columns, and the product of two is the one after the other
// (WeightedComposition). What is left to say here is how the entries are held: in two dimensions, as rows, or row after
// row in one array. Each way has its own method, which gives the answer in the way it was asked, and none of them has a
// loop over the entries of its own. A product with a relation that is no table, such as a sparse one, is the composition
// itself (SparseMatrix.Times).
//
// The left factor acts second, as in (AB)x = A(Bx), and the sum of an entry is taken in the order of the middle index.
/// <summary>The product of two matrices over any semiring, for each way of holding their entries.</summary>
public static class MatrixProduct
{
    private const string DifferentInnerSizes = "The left matrix must have as many columns as the right one has rows.";

    /// <summary>Multiplies two matrices held in two dimensions.</summary>
    /// <typeparam name="TSemiring">Adds and multiplies the entries.</typeparam>
    /// <typeparam name="TValue">The entries.</typeparam>
    /// <param name="left">The left factor, which acts second.</param>
    /// <param name="right">The right factor, which acts first.</param>
    /// <returns>The product, a new array.</returns>
    /// <exception cref="ArgumentException">The inner sizes differ.</exception>
    public static TValue[,] Of<TSemiring, TValue>(TValue[,] left, TValue[,] right)
        where TSemiring : struct, IRoundedSemiring<TValue>
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var product = new TValue[left.GetLength(0), right.GetLength(1)];

        // The entries of a two-dimensional array lie row after row.
        Write<TSemiring, TValue, ArrayWeights<TValue>, ArrayWeights<TValue>>(
            new(left), new(right), product.Length == 0 ? [] : MemoryMarshal.CreateSpan(ref product[0, 0], product.Length));

        return product;
    }

    /// <summary>Multiplies two matrices held as rows.</summary>
    /// <typeparam name="TSemiring">Adds and multiplies the entries.</typeparam>
    /// <typeparam name="TValue">The entries.</typeparam>
    /// <param name="left">The left factor, which acts second, with rows of one length.</param>
    /// <param name="right">The right factor, which acts first, with rows of one length.</param>
    /// <returns>The product, in new rows.</returns>
    /// <exception cref="ArgumentException">The inner sizes differ, or a matrix has rows of different lengths.</exception>
    public static TValue[][] Of<TSemiring, TValue>(TValue[][] left, TValue[][] right)
        where TSemiring : struct, IRoundedSemiring<TValue>
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        // A matrix without rows cannot say how wide it is. On the left it fits any matrix, and on the right it gives rows
        // without entries.
        var first = new JaggedWeights<TValue>(left, right.Length);
        var second = new JaggedWeights<TValue>(right, right.Length == 0 ? 0 : right[0].Length);
        var product = new TValue[left.Length][];

        for (var row = 0; row < product.Length; row++)
        {
            product[row] = new TValue[second.TargetCount];
            Row<TSemiring, TValue, JaggedWeights<TValue>, JaggedWeights<TValue>>(first, second, row, product[row]);
        }

        return product;
    }

    /// <summary>Multiplies two matrices held row after row.</summary>
    /// <typeparam name="TSemiring">Adds and multiplies the entries.</typeparam>
    /// <typeparam name="TValue">The entries.</typeparam>
    /// <param name="left">The left factor, which acts second.</param>
    /// <param name="right">The right factor, which acts first.</param>
    /// <returns>The product, row after row in a new array.</returns>
    /// <exception cref="ArgumentException">The inner sizes differ.</exception>
    public static TValue[] Of<TSemiring, TValue>(StridedWeights<TValue> left, StridedWeights<TValue> right)
        where TSemiring : struct, IRoundedSemiring<TValue>
    {
        var product = new TValue[left.SourceCount * right.TargetCount];
        Write<TSemiring, TValue, StridedWeights<TValue>, StridedWeights<TValue>>(left, right, product);

        return product;
    }

    private static void Write<TSemiring, TValue, TLeft, TRight>(TLeft left, TRight right, Span<TValue> product)
        where TSemiring : struct, IRoundedSemiring<TValue>
        where TLeft : struct, IWeightMatrix<TValue>
        where TRight : struct, IWeightMatrix<TValue>
    {
        if (left.TargetCount != right.SourceCount)
        {
            throw new ArgumentException(DifferentInnerSizes, nameof(right));
        }

        for (var row = 0; row < left.SourceCount; row++)
        {
            Row<TSemiring, TValue, TLeft, TRight>(left, right, row, product.Slice(row * right.TargetCount, right.TargetCount));
        }
    }

    private static void Row<TSemiring, TValue, TLeft, TRight>(TLeft left, TRight right, int row, Span<TValue> product)
        where TSemiring : struct, IRoundedSemiring<TValue>
        where TLeft : struct, IWeightMatrix<TValue>
        where TRight : struct, IWeightMatrix<TValue> =>
        WeightedComposition.From<TSemiring, TValue, MatrixRow<TLeft, TValue>, MatrixRow<TRight, TValue>, DenseWeights<TRight, TValue>>(
            new(left, row), new(right), product);
}
