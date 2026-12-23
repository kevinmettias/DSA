using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class GhzNonlocalityTests
{
    [Fact]
    public void GhzNonlocality_BreaksTheClassicalMerminBound()
    {
        Assert.Equal(4, GhzNonlocality.MerminExpectation(), 9);
        Assert.True(GhzNonlocality.QuantumValue > GhzNonlocality.ClassicalBound);
        Assert.Equal(1.0 / Math.Sqrt(2), Math.Abs(GhzNonlocality.GhzState()[0].Real), 12);
    }
}
