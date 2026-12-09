using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// RowPrefixSums over a small matrix: a rectangle's total; a ragged matrix is refused. The contract
// suite holds the rest.
public sealed partial class RowPrefixSumsTests
{
    private static readonly int[][] Matrix = [[1, 2], [3, 4]];

    [Fact]
    public void Query_TheWholeMatrix_IsItsTotal() => Assert.Equal(10, new RowPrefixSums<int, Addition<int>>(Matrix).Query(0, 0, 1, 1));

    [Fact]
    public void RowCount_IsTheMatrixs() => Assert.Equal(2, new RowPrefixSums<int, Addition<int>>(Matrix).RowCount);

    [Fact]
    public void ColumnCount_IsTheMatrixs() => Assert.Equal(2, new RowPrefixSums<int, Addition<int>>(Matrix).ColumnCount);

    [Fact]
    public void Constructor_ARaggedMatrix_IsRefused() => Assert.Throws<ArgumentException>(() => new RowPrefixSums<int, Addition<int>>([[1, 2], [3]]));
}
