using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for LabeledTransitionTreeBenchmarks: the dense-slot trie answers the general labeled
// transition tree's walk over the same paths and probes.
public sealed partial class LabeledTransitionTreeBenchmarksTests
{
    [Theory]
    [InlineData(100)]
    [InlineData(1_000)]
    public void PrefixTrie_AnswersTheGeneralTransitionTree(int words)
    {
        var harness = BuildHarness(words);

        Assert.Equal(harness.GeneralTransitionTree(), harness.PrefixTrie());
    }

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(100);
        var first = harness.GeneralTransitionTree();
        harness.Setup();

        Assert.Equal(first, harness.GeneralTransitionTree());
    }

    private static LabeledTransitionTreeBenchmarks BuildHarness(int words)
    {
        var harness = new LabeledTransitionTreeBenchmarks { Words = words };
        harness.Setup();

        return harness;
    }
}
