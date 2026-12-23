using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ExpectedUtilityTests
{
    [Fact]
    public void ExpectedUtility_AveragesALottery()
    {
        Assert.Equal(4.0, ExpectedUtility.Value([2.0, 6.0], [0.5, 0.5]), 12);
        Assert.NotEmpty(ExpectedUtility.Theorem);
    }
}
