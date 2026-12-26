using DSAExperimentation.Relations.Maps.Probabilistic;

namespace DSAExperimentation.Tests.Relations.Maps.Probabilistic;

// What each summary promises after n uses with m counters, on random streams and after every single use: counting down is
// never above the truth and at most n / (m + 1) below it, taking over the least is never below the truth for an item it
// counts and at most n / m above it, and either way an item with more than n / (m + 1) or n / m uses has a counter.
public sealed class HeavyHittersTests
{
    private const int Streams = 40;
    private const int Uses = 120;

    [Fact]
    public void Estimate_WhenCountingAllDown_IsAtMostAShareBelowTheCount() =>
        AssertAfterEveryUse<CountAllDown>((summary, counts, uses, counters) =>
        {
            foreach (var (item, count) in counts)
            {
                Assert.InRange(summary.Estimate(item) * (counters + 1), (count * (counters + 1)) - uses, count * (counters + 1));
                Assert.True(count * (counters + 1) <= uses || summary.Candidates.Contains(item));
            }
        });

    [Fact]
    public void Estimate_WhenTakingOverTheLeast_IsAtMostAShareAboveTheCount() =>
        AssertAfterEveryUse<TakeOverTheLeast>((summary, counts, uses, counters) =>
        {
            foreach (var (item, count) in counts)
            {
                Assert.True(count * counters <= uses || summary.Candidates.Contains(item));
                Assert.True(!summary.Candidates.Contains(item) || summary.Estimate(item) >= count);
                Assert.True((summary.Estimate(item) - count) * counters <= uses);
            }

            Assert.Equal(uses, summary.Candidates.Sum(summary.Estimate));
        });

    // With one counter, counting down is the majority vote.
    [Fact]
    public void Candidates_WithOneCounterCountingDown_IsTheMajority()
    {
        var summary = new HeavyHitters<char, CountAllDown>(counters: 1);

        foreach (var letter in "abacaba")
        {
            summary.Add(letter);
        }

        Assert.Equal(['a'], summary.Candidates);
    }

    [Fact]
    public void Estimate_OfAnItemNeverSeen_IsZero()
    {
        var summary = new HeavyHitters<int, TakeOverTheLeast>(counters: 2);
        summary.Add(1);

        Assert.Equal(0, summary.Estimate(2));
    }

    [Fact]
    public void Constructor_WithoutCounters_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new HeavyHitters<int, CountAllDown>(counters: 0));

    private static void AssertAfterEveryUse<TWhenFull>(Action<HeavyHitters<int, TWhenFull>, Dictionary<int, long>, long, long> check)
        where TWhenFull : struct, IFullCounters
    {
        for (var seed = 0; seed < Streams; seed++)
        {
            var random = new Random(seed);
            var counters = 1 + (seed % 5);
            var summary = new HeavyHitters<int, TWhenFull>(counters);
            var counts = new Dictionary<int, long>();

            for (var use = 1; use <= Uses; use++)
            {
                // The least of two draws makes the small items frequent.
                var item = Math.Min(random.Next(10), random.Next(10));
                summary.Add(item);
                counts[item] = counts.GetValueOrDefault(item) + 1;

                Assert.InRange(summary.Candidates.Count, 0, counters);
                check(summary, counts, use, counters);
            }
        }
    }
}
