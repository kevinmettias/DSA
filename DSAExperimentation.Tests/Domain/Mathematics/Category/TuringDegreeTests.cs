using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class TuringDegreeTests
{
    [Fact]
    public void TuringDegrees_TheJumpIsMonotone()
    {
        var zero = TuringDegree.Zero;
        Assert.True(TuringDegree.LessThanOrEqual(zero, zero.Jump));
        Assert.True(TuringDegree.LessThanOrEqual(zero.Jump, zero.Jump.Jump));
        Assert.False(TuringDegree.LessThanOrEqual(zero.Jump, zero));
        Assert.Contains("undecidable", UndecidabilityTheorems.Rice, StringComparison.OrdinalIgnoreCase);
    }
}
