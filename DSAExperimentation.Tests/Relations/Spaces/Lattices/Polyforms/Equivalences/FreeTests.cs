using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms.Equivalences;

namespace DSAExperimentation.Tests.Relations.Spaces.Lattices.Polyforms.Equivalences;

// The free equivalence allows every turn of the lattice, either side up.
public sealed partial class FreeTests
{
    [Fact]
    public void Sides_IsTwo() => Assert.Equal(2, Free.Sides);

    [Fact]
    public void TurnsOf_EachLattice_IsItsRotationOrder() =>
        Assert.Equal((4, 6), (Free.TurnsOf<GridStep>(), Free.TurnsOf<HexStep>()));
}
