using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class TemporalLogicTests
{
    [Fact]
    public void TemporalLogic_NextEventuallyAlwaysAndUntil()
    {

        Assert.True(TemporalLogic.Next([false, true], 0));
        Assert.True(TemporalLogic.Eventually([false, true, false], 0));
        Assert.False(TemporalLogic.Always([true, false, true], 0));
        Assert.True(TemporalLogic.Until([true, true, false], [false, false, true], 0));
        Assert.False(TemporalLogic.Until([true, false, false], [false, false, true], 0));
    }
}
