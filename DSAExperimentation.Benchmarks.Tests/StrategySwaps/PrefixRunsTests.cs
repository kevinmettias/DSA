using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Associative.Prefixes;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The prefix loop codes each probe two for a key plus one for a prefix, so a stored word codes three.
public sealed partial class PrefixRunsTests
{
    private const int KeyAndPrefix = 3;

    [Fact]
    public void Of_AStoredWordAsAProbe_CodesKeyAndPrefix()
    {
        var workload = PrefixWorkload.Build(1);

        var answers = PrefixRuns.Of(new SortedPrefixMap<int>(), new PrefixWorkload(workload.Words, workload.Words));

        Assert.Equal(KeyAndPrefix, answers[0]);
    }
}
