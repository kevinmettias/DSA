using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The both-ends script: one operation per step, every operation among the four.
public sealed partial class DequeEndsScriptTests
{
    private const int Steps = 200;
    private const int Operations = 4;

    [Fact]
    public void Build_OneOperationPerStep() => Assert.Equal(Steps, DequeEndsScript.Build(Steps).Length);

    [Fact]
    public void Build_UsesEveryOperation() => Assert.Equal(Operations, DequeEndsScript.Build(Steps).Distinct().Count());
}
