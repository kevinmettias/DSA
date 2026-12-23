using DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Fuzzy;

public sealed class LukasiewiczConnectivesTests
{
    [Fact]
    public void LukasiewiczConnectives_SatisfyDeMorganOnTheUnitInterval()
    {

        Assert.Equal(0.25, LukasiewiczConnectives.TNorm(0.5, 0.75), 12);
        Assert.Equal(1.0, LukasiewiczConnectives.TCoNorm(0.5, 0.75), 12);
        Assert.Equal(0.25, LukasiewiczConnectives.Negation(0.75), 12);
    }
}
