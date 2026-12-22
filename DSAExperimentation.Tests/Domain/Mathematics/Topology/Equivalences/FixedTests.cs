using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Mathematics.Topology.Equivalences;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology.Equivalences;

// The fixed equivalence allows the identity alone, on any lattice.
public sealed partial class FixedTests
{
    [Fact]
    public void Sides_IsOne() => Assert.Equal(1, Fixed.Sides);

    [Fact]
    public void TurnsOf_AnyLattice_IsTheIdentityAlone() =>
        Assert.Equal((1, 1), (Fixed.TurnsOf<GridStep>(), Fixed.TurnsOf<HexStep>()));
}
