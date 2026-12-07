using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Mathematics.Lattices;

// A box of Z^n is GridRegion in any dimension: in the plane every step of range 2 from every cell lands
// where GridRegion's does, bounded and wrapped. A 3x4x5 box numbers its cells with the last axis
// fastest, so stepping from the first cell by a cell's point reaches that cell; a torus takes long
// steps modulo each side; a bounded box ends at its faces; and a box needs an axis and positive sides.
public sealed partial class LatticeBoxTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TryStep_InThePlane_LandsWhereGridRegionDoes(bool wraps)
    {
        var region = new GridRegion(4, 6, wraps);
        var box = new LatticeBox([4, 6], wraps);

        for (var cell = 0; cell < region.CellCount; cell++)
        {
            foreach (var step in LatticeNeighborhoods.Moore(2, 2))
            {
                var grid = region.TryStep(cell, new GridStep(step.Coordinate(0), step.Coordinate(1)), out var gridReached);
                var lattice = box.TryStep(cell, step, out var latticeReached);

                Assert.Equal((grid, gridReached), (lattice, latticeReached));
            }
        }
    }

    [Fact]
    public void PointOf_EveryCell_IsTheStepFromTheFirstCellThatReachesIt()
    {
        var box = new LatticeBox([3, 4, 5], wraps: false);

        for (var cell = 0; cell < box.CellCount; cell++)
        {
            Assert.True(box.TryStep(0, box.PointOf(cell), out var reached));
            Assert.Equal(cell, reached);
        }
    }

    [Fact]
    public void PointOf_NumbersTheLastAxisFastest() =>
        Assert.Equal(new LatticeVector(1, 2, 3), new LatticeBox([3, 4, 5], wraps: false).PointOf((((1 * 4) + 2) * 5) + 3));

    [Fact]
    public void TryStep_OnATorus_TakesLongStepsModuloEachSide()
    {
        // On sides 2, 3 and 4, the step (5, -7, 9) from the origin lands on (1, 2, 1), cell (1 x 3 + 2) x 4 + 1.
        Assert.True(new LatticeBox([2, 3, 4], wraps: true).TryStep(0, new LatticeVector(5, -7, 9), out var reached));
        Assert.Equal(21, reached);
    }

    [Fact]
    public void TryStep_OffABoundedBox_ReachesNothing()
    {
        Assert.False(new LatticeBox([2, 3, 4], wraps: false).TryStep(0, new LatticeVector(0, 0, -1), out var reached));
        Assert.Equal(-1, reached);
    }

    [Fact]
    public void CellCount_IsTheProductOfTheSides() =>
        Assert.Equal(60, new LatticeBox([3, 4, 5], wraps: true).CellCount);

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 3, 0, 2 })]
    public void Constructor_NoAxisOrAnEmptySide_Throws(int[] sides) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LatticeBox([.. sides], wraps: false));

    [Fact]
    public void TryStep_AStepOfAnotherDimension_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LatticeBox(ImmutableArray.Create(3, 3), wraps: false).TryStep(0, new LatticeVector(1, 0, 0), out _));
}
