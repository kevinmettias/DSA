using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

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
