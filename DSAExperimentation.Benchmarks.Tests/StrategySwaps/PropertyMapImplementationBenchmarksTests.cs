using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for PropertyMapImplementationBenchmarks: the chained hash map's counts sum to the pairs of
// repeated keys seen, and every other map counts exactly what it does.
public sealed partial class PropertyMapImplementationBenchmarksTests
{
    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    [InlineData(4_096)]
    public void ChainedHashMap_CountsSomeRepeats(int steps) => Assert.Contains(BuildHarness(steps).ChainedHashMap(), count => count > 0);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameKeys()
    {
        var harness = BuildHarness(256);
        var first = harness.ChainedHashMap();
        harness.Setup();

        Assert.Equal(first, harness.ChainedHashMap());
    }

    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    [InlineData(4_096)]
    public void Dictionary_CountsAsTheChainedHashMap(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.ChainedHashMap(), harness.Dictionary());
    }

    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    [InlineData(4_096)]
    public void OpenAddressing_CountsAsTheChainedHashMap(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.ChainedHashMap(), harness.OpenAddressing());
    }

    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    [InlineData(4_096)]
    public void DirectAddressing_CountsAsTheChainedHashMap(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.ChainedHashMap(), harness.DirectAddressing());
    }

    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    [InlineData(4_096)]
    public void SortedArray_CountsAsTheChainedHashMap(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.ChainedHashMap(), harness.SortedArray());
    }

    [Theory]
    [InlineData(16)]
    [InlineData(256)]
    [InlineData(4_096)]
    public void Association_CountsAsTheChainedHashMap(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.ChainedHashMap(), harness.Association());
    }

    private static PropertyMapImplementationBenchmarks BuildHarness(int steps)
    {
        var harness = new PropertyMapImplementationBenchmarks { Steps = steps };
        harness.Setup();

        return harness;
    }
}
