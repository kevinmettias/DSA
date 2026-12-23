using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class NoetherModelsTests
{
    [Fact]
    public void NoetherModels_ConserveAngularMomentum()
    {
        Assert.True(NoetherModels.AngularMomentumIsRotationInvariant(1.0, 2.0, 0.5, -0.25, 0.8));
        Assert.Equal(-1.25, NoetherModels.AngularMomentum(1.0, 2.0, 0.5, -0.25), 12);
    }
}
