using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Mathematics.Lattices;

// The six neighbors in axial coordinates, clockwise from east, each one cell away and together one
// orbit of the lattice; and the same six as a parallelogram board's grid steps, r as rows.
public sealed partial class HexDirectionsTests
{
    [Fact]
    public void Neighbors_AreTheSixClockwiseFromEast() =>
        Assert.Equal(
            [new HexStep(1, 0), new HexStep(0, 1), new HexStep(-1, 1), new HexStep(-1, 0), new HexStep(0, -1), new HexStep(1, -1)],
            HexDirections.Neighbors.ToArray());

    [Fact]
    public void Neighbors_AreOneCellAwayAndOneOrbit()
    {
        Assert.All(HexDirections.Neighbors, step => Assert.Equal(1, step.Distance));
        Assert.Equal(HexDirections.Neighbors.ToHashSet(), LatticeSymmetry.Orbit(HexStep.East).ToHashSet());
    }

    [Fact]
    public void AxialNeighbors_AreTheNeighborsWithRAsRows() =>
        Assert.Equal(
            [new GridStep(0, 1), new GridStep(1, 0), new GridStep(1, -1), new GridStep(0, -1), new GridStep(-1, 0), new GridStep(-1, 1)],
            HexDirections.AxialNeighbors.ToArray());
}
