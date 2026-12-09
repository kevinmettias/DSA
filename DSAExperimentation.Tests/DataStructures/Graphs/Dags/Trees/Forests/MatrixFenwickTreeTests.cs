using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// MatrixFenwickTree over a small matrix: a rectangle's total, and a delta added to one cell; a ragged matrix is refused. The contract
// suite holds the rest.
public sealed partial class MatrixFenwickTreeTests
{
    private static readonly int[][] Matrix = [[1, 2], [3, 4]];

    [Fact]
    public void Query_TheWholeMatrix_IsItsTotal() => Assert.Equal(10, new MatrixFenwickTree<int, Addition<int>>(Matrix).Query(0, 0, 1, 1));

    [Fact]
    public void RowCount_IsTheMatrixs() => Assert.Equal(2, new MatrixFenwickTree<int, Addition<int>>(Matrix).RowCount);

    [Fact]
    public void ColumnCount_IsTheMatrixs() => Assert.Equal(2, new MatrixFenwickTree<int, Addition<int>>(Matrix).ColumnCount);

    [Fact]
    public void MatrixFenwickTree_ARaggedMatrix_IsRefused() => Assert.Throws<ArgumentException>(() => new MatrixFenwickTree<int, Addition<int>>([[1, 2], [3]]));

    [Fact]
    public void Add_ThenQuery_CountsTheDelta()
    {
        var totals = new MatrixFenwickTree<int, Addition<int>>(Matrix);
        totals.Add(1, 1, 10);

        Assert.Equal(20, totals.Query(0, 0, 1, 1));
    }
}
