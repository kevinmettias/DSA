using DSAExperimentation.Transformations.LinearMaps.Unitary;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Unitary;

public sealed class NoCloningTests
{
[Fact]
    public void NoCloning_LinearityForbidsCloningASuperposition()
    {
        Assert.True(NoCloning.LinearityForbidsClone());
        Assert.True(NoCloning.LinearityGap() > 0.5);
    }
}
