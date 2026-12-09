using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The insert-remove script: the same from build to build, each insertion the step's own index.
public sealed partial class InsertRemoveScriptTests
{
    private const int Length = 50;

    [Fact]
    public void Build_IsTheSameFromBuildToBuild() => Assert.Equal(InsertRemoveScript.Build(Length), InsertRemoveScript.Build(Length));

    [Fact]
    public void Build_EachInsertion_IsItsStepsIndex()
    {
        var script = InsertRemoveScript.Build(Length);

        Assert.All(Enumerable.Range(0, Length).Where(step => script[step] != InsertRemoveScript.Removal), step => Assert.Equal(step, script[step]));
    }
}
