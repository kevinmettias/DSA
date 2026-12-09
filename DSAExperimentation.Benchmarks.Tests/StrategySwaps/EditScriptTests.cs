using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The editing session's script: one step per count, every kind of step in it.
public sealed partial class EditScriptTests
{
    private const int Steps = 200;
    private const int Kinds = 4;

    [Fact]
    public void Build_OneStepPerCount() => Assert.Equal(Steps, EditScript.Build(Steps).Length);

    [Fact]
    public void Build_UsesEveryKindOfStep() => Assert.Equal(Kinds, EditScript.Build(Steps).Select(step => step.Operation).Distinct().Count());
}
