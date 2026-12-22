using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Mathematics.Topology.Equivalences;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology.Equivalences;

// The free equivalence allows every turn of the lattice, either side up.
public sealed partial class FreeTests
{
    [Fact]
    public void Sides_IsTwo() => Assert.Equal(2, Free.Sides);

    [Fact]
    public void TurnsOf_EachLattice_IsItsRotationOrder() =>
        Assert.Equal((4, 6), (Free.TurnsOf<GridStep>(), Free.TurnsOf<HexStep>()));
}
