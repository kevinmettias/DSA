using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Mathematics.Topology.Equivalences;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology.Equivalences;

// The one-sided equivalence allows every turn of the lattice, one side up.
public sealed partial class OneSidedTests
{
    [Fact]
    public void Sides_IsOne() => Assert.Equal(1, OneSided.Sides);

    [Fact]
    public void TurnsOf_EachLattice_IsItsRotationOrder() =>
        Assert.Equal((4, 6), (OneSided.TurnsOf<GridStep>(), OneSided.TurnsOf<HexStep>()));
}
