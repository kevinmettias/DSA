using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms.Equivalences;

namespace DSAExperimentation.Tests.Relations.Spaces.Lattices.Polyforms.Equivalences;

// The fixed equivalence allows the identity alone, on any lattice.
public sealed partial class FixedTests
{
    [Fact]
    public void Sides_IsOne() => Assert.Equal(1, Fixed.Sides);

    [Fact]
    public void TurnsOf_AnyLattice_IsTheIdentityAlone() =>
        Assert.Equal((1, 1), (Fixed.TurnsOf<GridStep>(), Fixed.TurnsOf<HexStep>()));
}
