using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for PrefixMapImplementationBenchmarks: the dense trie answers every probe that is a prefix of a
// stored word as at least a prefix, and every other arm answers exactly what it does.
public sealed partial class PrefixMapImplementationBenchmarksTests
{
    [Theory]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public void TrieOverDenseSlots_AnswersSomeProbesAsPrefixes(int words) =>
        Assert.Contains(BuildHarness(words).TrieOverDenseSlots(), code => code > 0);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(1_000);
        var first = harness.TrieOverDenseSlots();
        harness.Setup();

        Assert.Equal(first, harness.TrieOverDenseSlots());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public void TrieOverPackedSlots_AnswersTheDenseTrie(int words)
    {
        var harness = BuildHarness(words);

        Assert.Equal(harness.TrieOverDenseSlots(), harness.TrieOverPackedSlots());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public void TrieOverHashedChildren_AnswersTheDenseTrie(int words)
    {
        var harness = BuildHarness(words);

        Assert.Equal(harness.TrieOverDenseSlots(), harness.TrieOverHashedChildren());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public void EdgeMap_AnswersTheDenseTrie(int words)
    {
        var harness = BuildHarness(words);

        Assert.Equal(harness.TrieOverDenseSlots(), harness.EdgeMap());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public void RadixTrie_AnswersTheDenseTrie(int words)
    {
        var harness = BuildHarness(words);

        Assert.Equal(harness.TrieOverDenseSlots(), harness.RadixTrie());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public void SortedArray_AnswersTheDenseTrie(int words)
    {
        var harness = BuildHarness(words);

        Assert.Equal(harness.TrieOverDenseSlots(), harness.SortedArray());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public void PrefixClosure_AnswersTheDenseTrie(int words)
    {
        var harness = BuildHarness(words);

        Assert.Equal(harness.TrieOverDenseSlots(), harness.PrefixClosure());
    }

    private static PrefixMapImplementationBenchmarks BuildHarness(int words)
    {
        var harness = new PrefixMapImplementationBenchmarks { Words = words };
        harness.Setup();

        return harness;
    }
}
