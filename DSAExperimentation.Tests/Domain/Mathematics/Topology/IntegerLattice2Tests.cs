using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// Z^2 satisfies the abelian group laws.
public sealed class IntegerLattice2Tests
{
    [Fact]
    public void IntegerLattice2_SatisfiesAbelianGroupLaws()
    {
        (int X, int Y) value = (2, -3);
        (int X, int Y) other = (-1, 5);

        Assert.Equal(value, IntegerLattice2.Combine(value, IntegerLattice2.Identity));
        Assert.Equal(IntegerLattice2.Identity, IntegerLattice2.Combine(value, IntegerLattice2.Invert(value)));
        Assert.Equal(
            IntegerLattice2.Combine(value, other),
            IntegerLattice2.Combine(other, value));
    }
}
