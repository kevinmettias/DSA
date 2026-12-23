using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class NoCloningTests
{
[Fact]
    public void NoCloning_LinearityForbidsCloningASuperposition()
    {
        Assert.True(NoCloning.LinearityForbidsClone());
        Assert.True(NoCloning.LinearityGap() > 0.5);
    }
}
