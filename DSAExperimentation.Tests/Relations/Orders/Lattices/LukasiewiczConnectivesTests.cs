using DSAExperimentation.Relations.Orders.Lattices;

namespace DSAExperimentation.Tests.Relations.Orders.Lattices;

public sealed class LukasiewiczConnectivesTests
{
    [Fact]
    public void LukasiewiczConnectives_SatisfyDeMorganOnTheUnitInterval()
    {

        Assert.Equal(0.25, LukasiewiczConnectives.TNorm(new(0.5), new(0.75)), 12);
        Assert.Equal(1.0, LukasiewiczConnectives.TCoNorm(new(0.5), new(0.75)), 12);
        Assert.Equal(0.25, LukasiewiczConnectives.Negation(new(0.75)), 12);
    }
}
