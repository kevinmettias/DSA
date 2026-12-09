using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// The shape the rectangle queries share: read from a matrix, refusing a ragged one, and refusing a rectangle or a
// cell past its counts. The rectangle-query contract suites hold its acceptance of every rectangle inside.
public sealed partial class MatrixShapeTests
{
    private static readonly MatrixShape TwoByThree = new(2, 3);

    [Fact]
    public void Of_AMatrix_IsItsRowAndColumnCounts() => Assert.Equal(TwoByThree, MatrixShape.Of<int>([[1, 2, 3], [4, 5, 6]]));

    [Fact]
    public void Of_ARaggedMatrix_IsRefused() => Assert.Throws<ArgumentException>(() => MatrixShape.Of<int>([[1, 2], [3]]));

    [Fact]
    public void ValidateRectangle_PastTheLastColumn_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => TwoByThree.ValidateRectangle(0, 0, 1, 3));

    [Fact]
    public void ValidateCell_PastTheLastRow_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => TwoByThree.ValidateCell(2, 0));
}
