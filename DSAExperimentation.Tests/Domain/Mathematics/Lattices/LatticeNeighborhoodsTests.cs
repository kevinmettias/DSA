using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Mathematics.Lattices;

// The box of range r in Z^n holds (2r + 1)^n - 1 neighbors, and the diamond D(n, r) - 1, which in three
// dimensions is the centred octahedral numbers less one, OEIS A001845 (1, 7, 25, 63, 129). In the
// plane the two at range 1 are the king's eight steps and the rook's four, as GridDirections lists them,
// and the steps come in lexicographic order.
public sealed partial class LatticeNeighborhoodsTests
{
    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(2, 1, 8)]
    [InlineData(3, 1, 26)]
    [InlineData(4, 1, 80)]
    [InlineData(2, 2, 24)]
    [InlineData(3, 2, 124)]
    public void Moore_HoldsTheBoxLessItsCenter(int dimensions, int range, int neighbors) =>
        Assert.Equal(neighbors, LatticeNeighborhoods.Moore(dimensions, range).Length);

    [Theory]
    [InlineData(3, 1, 6)]
    [InlineData(3, 2, 24)]
    [InlineData(3, 3, 62)]
    [InlineData(3, 4, 128)]
    [InlineData(2, 3, 24)]
    [InlineData(4, 1, 8)]
    [InlineData(1, 5, 10)]
    public void VonNeumann_HoldsTheDiamondLessItsCenter(int dimensions, int range, int neighbors) =>
        Assert.Equal(neighbors, LatticeNeighborhoods.VonNeumann(dimensions, range).Length);

    [Fact]
    public void Moore_InThePlaneAtRangeOne_IsTheKingsSteps() =>
        Assert.Equal(AsVectors(GridDirections.Octilinear), LatticeNeighborhoods.Moore(2, 1).ToHashSet());

    [Fact]
    public void VonNeumann_InThePlaneAtRangeOne_IsTheRooksSteps() =>
        Assert.Equal(AsVectors(GridDirections.Orthogonal), LatticeNeighborhoods.VonNeumann(2, 1).ToHashSet());

    [Fact]
    public void Moore_ListsItsStepsInLexicographicOrder() =>
        Assert.Equal(
            [new LatticeVector(-1, -1), new LatticeVector(-1, 0), new LatticeVector(-1, 1), new LatticeVector(0, -1), new LatticeVector(0, 1), new LatticeVector(1, -1), new LatticeVector(1, 0), new LatticeVector(1, 1)],
            LatticeNeighborhoods.Moore(2, 1).ToArray());

    [Fact]
    public void Moore_ARangeOfZero_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LatticeNeighborhoods.Moore(3, 0));

    private static HashSet<LatticeVector> AsVectors(IEnumerable<GridStep> steps) =>
        [.. steps.Select(step => new LatticeVector(step.DeltaRow, step.DeltaCol))];
}
