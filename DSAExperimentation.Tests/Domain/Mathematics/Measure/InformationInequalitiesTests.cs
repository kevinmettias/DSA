using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// The Shannon and Ingleton linear inequalities accept known valid tuples and reject violations.
public sealed class InformationInequalitiesTests
{
    [Fact]
    public void InformationInequalities_AcceptKnownValuesAndRejectViolations()
    {
        Assert.True(InformationInequalities.Shannon(1.0, 1.0, 2.0));
        Assert.True(InformationInequalities.Shannon(1.0, 1.0, 1.0));
        Assert.False(InformationInequalities.Shannon(1.0, 1.0, 3.0));

        Assert.True(InformationInequalities.Ingleton(0.0, 0.0, 0.0));
        Assert.True(InformationInequalities.Ingleton(1.0, 1.0, 1.0));
        Assert.False(InformationInequalities.Ingleton(2.0, 0.5, 0.5));
    }
}
