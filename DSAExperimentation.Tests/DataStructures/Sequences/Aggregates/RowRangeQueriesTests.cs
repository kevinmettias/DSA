using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// RowRangeQueries beyond the sum contract: rows of sparse tables under Minimum answer a rectangle's minimum, which
// asks only a monoid of the rows' combination; a ragged matrix is refused. The contract suite holds the sums.
public sealed partial class RowRangeQueriesTests
{
    private static readonly int[][] Matrix = [[5, 2, 8], [7, 9, 1], [4, 6, 3]];
    private static readonly (int Top, int Left, int Bottom, int Right)[] Rectangles = [(0, 0, 2, 2), (0, 0, 1, 1), (1, 0, 2, 1), (2, 2, 2, 2)];
    private static readonly int[] Minimums = [1, 2, 4, 3];

    [Fact]
    public void Query_RowsOfSparseTablesUnderMinimum_IsTheRectanglesMinimum() =>
        Assert.Equal(Minimums, Rectangles.Select(rectangle => RowMinimums().Query(rectangle.Top, rectangle.Left, rectangle.Bottom, rectangle.Right)).ToArray());

    [Fact]
    public void RowCount_IsTheMatrixs() => Assert.Equal(3, RowMinimums().RowCount);

    [Fact]
    public void ColumnCount_IsTheMatrixs() => Assert.Equal(3, RowMinimums().ColumnCount);

    [Fact]
    public void Constructor_ARaggedMatrix_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new RowRangeQueries<int, Minimum<int>, SparseTable<int, Minimum<int>>>([[1, 2], [3]], row => new(row)));

    private static RowRangeQueries<int, Minimum<int>, SparseTable<int, Minimum<int>>> RowMinimums() => new(Matrix, row => new(row));
}
