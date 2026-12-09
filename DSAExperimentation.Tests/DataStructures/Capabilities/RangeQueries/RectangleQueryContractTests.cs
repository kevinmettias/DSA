using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The rectangle-query laws (IRectangleQuery; program S), held by every implementation - the matrix prefix sums, the
// row-composed sums and Fenwick trees, the two-dimensional Fenwick tree and the scan - over seeded matrices, every
// rectangle's total against a direct sum; a rectangle leaving the matrix, or inverted, is refused.
public abstract class RectangleQueryContractTests<TQuery>
    where TQuery : IRectangleQuery<int>
{
    private const int Seed = 2026;
    private const int Matrices = 12;
    private const int LargestSide = 7;
    private const int LargestValue = 20;

    [Fact]
    public void Query_EveryRectangle_IsTheDirectSum()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Matrices; trial++)
        {
            var rows = RandomMatrix(random);
            var totals = Create(rows);

            foreach (var rectangle in Rectangles(rows.Length, rows[0].Length))
            {
                Assert.Equal(DirectSum(rows, rectangle), totals.Query(rectangle.Top, rectangle.Left, rectangle.Bottom, rectangle.Right));
            }
        }
    }

    [Fact]
    public void RowCountAndColumnCount_AreTheMatrixs() => Assert.Equal((2, 3), (Create([[1, 2, 3], [4, 5, 6]]).RowCount, Create([[1, 2, 3], [4, 5, 6]]).ColumnCount));

    [Fact]
    public void Query_ARectangleLeavingTheMatrix_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create([[1, 2], [3, 4]]).Query(0, 0, 2, 1));

    [Fact]
    public void Query_AnInvertedRectangle_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create([[1, 2], [3, 4]]).Query(1, 0, 0, 1));

    // The implementation under test over a matrix.
    protected abstract TQuery Create(int[][] rows);

    protected static int[][] RandomMatrix(Random random)
    {
        var (height, width) = (random.Next(1, LargestSide), random.Next(1, LargestSide));

        return [.. Enumerable.Range(0, height).Select(_ => Enumerable.Range(0, width).Select(_ => random.Next(-LargestValue, LargestValue)).ToArray())];
    }

    protected static IEnumerable<(int Top, int Left, int Bottom, int Right)> Rectangles(int height, int width) =>
        Spans(height).SelectMany(rowSpan => Spans(width).Select(columnSpan => (rowSpan.First, columnSpan.First, rowSpan.Last, columnSpan.Last)));

    protected static int DirectSum(int[][] rows, (int Top, int Left, int Bottom, int Right) rectangle) =>
        Enumerable.Range(rectangle.Top, rectangle.Bottom - rectangle.Top + 1)
            .Sum(row => Enumerable.Range(rectangle.Left, rectangle.Right - rectangle.Left + 1).Sum(column => rows[row][column]));

    // Every ordered pair of indices below a length, first at or before last.
    private static IEnumerable<(int First, int Last)> Spans(int length) =>
        Enumerable.Range(0, length).SelectMany(first => Enumerable.Range(first, length - first).Select(last => (first, last)));
}
