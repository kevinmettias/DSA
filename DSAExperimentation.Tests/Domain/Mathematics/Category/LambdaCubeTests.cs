using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class LambdaCubeTests
{
    [Fact]
    public void LambdaCube_HasEightVerticesAndKnownPresets()
    {
        Assert.Equal(8, LambdaCube.All.Count);
        Assert.Contains(LambdaCube.SystemF, LambdaCube.All);
        Assert.Contains(LambdaCube.CalculusOfConstructions, LambdaCube.All);
        Assert.NotEqual(LambdaCube.SimplyTyped, LambdaCube.SystemF);
    }
}
