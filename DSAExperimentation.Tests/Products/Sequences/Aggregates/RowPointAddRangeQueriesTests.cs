using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

namespace DSAExperimentation.Tests.Products.Sequences.Aggregates;

// RowPointAddRangeQueries over a small matrix: its shape, a rectangle's total, an update reaching the queried
// rectangle, and the refusals of a cell outside the matrix and of a ragged matrix. The contract suite holds the rest.
public sealed partial class RowPointAddRangeQueriesTests
{
    private static readonly int[][] Matrix = [[1, 2, 3], [4, 5, 6]];

    [Fact]
    public void RowCount_IsTheMatrixs() => Assert.Equal(2, Build(Matrix).RowCount);

    [Fact]
    public void ColumnCount_IsTheMatrixs() => Assert.Equal(3, Build(Matrix).ColumnCount);

    [Fact]
    public void Query_TheWholeMatrix_IsItsTotal() => Assert.Equal(21, Build(Matrix).Query(0, 0, 1, 2));

    [Fact]
    public void Add_ThenQuery_SeesTheDelta()
    {
        var totals = Build(Matrix);
        totals.Add(1, 0, 10);

        Assert.Equal(14, totals.Query(1, 0, 1, 0));
    }

    [Fact]
    public void Add_ACellOutsideTheMatrix_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => Build(Matrix).Add(0, 3, 1));

    [Fact]
    public void Constructor_ARaggedMatrix_IsRefused() => Assert.Throws<ArgumentException>(() => Build([[1, 2], [3]]));

    private static RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>> Build(int[][] rows) => new(rows, row => new(row));
}
