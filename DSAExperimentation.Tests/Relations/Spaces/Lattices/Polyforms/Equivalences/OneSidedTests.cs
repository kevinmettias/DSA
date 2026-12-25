using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms.Equivalences;

namespace DSAExperimentation.Tests.Relations.Spaces.Lattices.Polyforms.Equivalences;

// The one-sided equivalence allows every turn of the lattice, one side up.
public sealed partial class OneSidedTests
{
    [Fact]
    public void Sides_IsOne() => Assert.Equal(1, OneSided.Sides);

    [Fact]
    public void TurnsOf_EachLattice_IsItsRotationOrder() =>
        Assert.Equal((4, 6), (OneSided.TurnsOf<GridStep>(), OneSided.TurnsOf<HexStep>()));
}
