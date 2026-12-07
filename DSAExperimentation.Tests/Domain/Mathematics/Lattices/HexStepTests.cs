using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Mathematics.Lattices;

// A step's distance counts the cells it crosses, the hexagonal metric; six sixth turns are a whole
// turn; and the grid-step reading puts r on the rows and q on the columns. LatticeSymmetryTests holds
// the step to the lattice contract's laws.
public sealed partial class HexStepTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, -1, 1)]
    [InlineData(2, -1, 2)]
    [InlineData(3, 0, 3)]
    [InlineData(2, 1, 3)]
    [InlineData(-2, -2, 4)]
    public void Distance_CountsTheCellsCrossed(int deltaQ, int deltaR, int expected) =>
        Assert.Equal(expected, new HexStep(deltaQ, deltaR).Distance);

    [Fact]
    public void Rotate_SixTimes_IsAWholeTurn()
    {
        var step = new HexStep(2, 1);

        Assert.Equal(step, LatticeSymmetry.Turn(step, HexStep.RotationOrder));
        Assert.NotEqual(step, LatticeSymmetry.Turn(step, HexStep.RotationOrder / 2));
        Assert.Equal(-step, LatticeSymmetry.Turn(step, HexStep.RotationOrder / 2));
    }

    [Fact]
    public void ToGridStep_PutsROnTheRowsAndQOnTheColumns() =>
        Assert.Equal(new GridStep(-3, 2), new HexStep(2, -3).ToGridStep());

    [Fact]
    public void East_IsOneAcross() => Assert.Equal(new HexStep(1, 0), HexStep.East);
}
