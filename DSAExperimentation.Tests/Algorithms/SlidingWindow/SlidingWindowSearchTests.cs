using DSAExperimentation.Algorithms.SlidingWindow;

namespace DSAExperimentation.Tests.Algorithms.SlidingWindow;

// The three sweeps over the classic window conditions, each with the monotonicity law it needs: distinct
// and at-most-k windows shrink-feasible for Longest and Count, a positive-item at-least sum grows-
// feasible for Shortest. The cases pin the bounds, the counts and the no-window answers.
// responsibility: allow one record's tests: the classic window conditions and the brute-force differential that checks the sweeps against every window belong to the same landing.
public sealed partial class SlidingWindowSearchTests
{
    [Fact]
    public void Longest_AllDistinct_FindsTheLongestRun()
    {
        var result = SlidingWindowSearch.Longest([1, 2, 3, 1, 2, 3, 2, 2], DistinctSteps());

        Assert.True(result.Found);
        Assert.Equal(3, result.Length);
        Assert.Equal((0, 2), (result.Left, result.Right));
    }

    [Fact]
    public void Longest_NoFeasibleWindow_ReportsNone()
    {
        int[] items = [1, 2];

        var result = SlidingWindowSearch.Longest(items, SumAtMost(0));

        Assert.False(result.Found);
        Assert.Equal(0, result.Length);
    }

    [Fact]
    public void Shortest_ASumAtLeastTheTarget_FindsTheShortestRun()
    {
        var result = SlidingWindowSearch.Shortest([2, 3, 1, 2, 4, 3], SumAtLeast(7));

        Assert.True(result.Found);
        Assert.Equal(2, result.Length);
        Assert.Equal((4, 5), (result.Left, result.Right));
    }

    [Fact]
    public void Shortest_NoWindowReachesTheTarget_ReportsNone()
    {
        int[] items = [1, 1];

        var result = SlidingWindowSearch.Shortest(items, SumAtLeast(10));

        Assert.False(result.Found);
    }

    [Fact]
    public void Count_AtMostTwoDistinct_CountsEveryFeasibleWindow()
    {
        int[] items = [1, 2, 1, 2, 3];

        var count = SlidingWindowSearch.Count(items, AtMostDistinctSteps(2));

        Assert.Equal(12, count);
    }

    [Fact]
    public void Count_ASumAtMostTheLimit_CountsEveryFeasibleWindow()
    {
        int[] items = [1, 1, 1];

        var count = SlidingWindowSearch.Count(items, SumAtMost(2));

        Assert.Equal(5, count);
    }

    [Fact]
    public void Count_NoFeasibleWindow_CountsNone()
    {
        int[] items = [3, 4];

        Assert.Equal(0, SlidingWindowSearch.Count(items, SumAtMost(2)));
    }

    // The sweeps against every window, over random small sequences: the count equals the number of
    // windows satisfying the condition, and the longest and shortest lengths equal the brute-force
    // best, so a wrong left bound is caught rather than sampled.
    [Fact]
    public void RandomSequences_AgreeWithEveryWindow()
    {
        var random = new Random(20261205);

        for (var sample = 0; sample < 100; sample++)
        {
            var items = Enumerable.Range(0, random.Next(0, 9)).Select(_ => random.Next(0, 5)).ToArray();
            var target = random.Next(1, 8);

            var feasible = new List<(int Left, int Right, bool DistinctAtMostTwo, bool SumAtLeastTarget)>();

            for (var left = 0; left < items.Length; left++)
            {
                var values = new HashSet<int>();
                var sum = 0;

                for (var right = left; right < items.Length; right++)
                {
                    values.Add(items[right]);
                    sum += items[right];
                    feasible.Add((left, right, values.Count <= 2, sum >= target));
                }
            }

            var atMostTwo = feasible.Where(window => window.DistinctAtMostTwo).ToList();
            var atLeast = feasible.Where(window => window.SumAtLeastTarget).ToList();

            Assert.Equal(atMostTwo.Count, SlidingWindowSearch.Count(items, AtMostDistinctSteps(2)));
            Assert.Equal(
                atMostTwo.Count == 0 ? 0 : atMostTwo.Max(window => window.Right - window.Left + 1),
                SlidingWindowSearch.Longest(items, AtMostDistinctSteps(2)).Length);
            Assert.Equal(
                atLeast.Count == 0 ? 0 : atLeast.Min(window => window.Right - window.Left + 1),
                SlidingWindowSearch.Shortest(items, SumAtLeast(target)).Length);
        }
    }

    [Fact]
    public void Sweeps_OnAnEmptySequence_ReportNoneAndCountNought()
    {
        Assert.False(SlidingWindowSearch.Longest(ReadOnlySpan<int>.Empty, SumAtMost(2)).Found);
        Assert.False(SlidingWindowSearch.Shortest(ReadOnlySpan<int>.Empty, SumAtLeast(2)).Found);
        Assert.Equal(0, SlidingWindowSearch.Count(ReadOnlySpan<int>.Empty, SumAtMost(2)));
    }

    private static SlidingWindowSteps<int, DistinctWindow> DistinctSteps() =>
        new(
            new DistinctWindow(),
            (window, item) => window.Add(item),
            (window, item) => window.Remove(item),
            window => window.IsDistinct);

    private static SlidingWindowSteps<int, DistinctWindow> AtMostDistinctSteps(int limit) =>
        new(
            new DistinctWindow(),
            (window, item) => window.Add(item),
            (window, item) => window.Remove(item),
            window => window.DistinctCount <= limit);

    private static SlidingWindowSteps<int, SumWindow> SumAtMost(int limit) =>
        new(
            new SumWindow(),
            (window, item) => window.Sum += item,
            (window, item) => window.Sum -= item,
            window => window.Sum <= limit);

    private static SlidingWindowSteps<int, SumWindow> SumAtLeast(int target) =>
        new(
            new SumWindow(),
            (window, item) => window.Sum += item,
            (window, item) => window.Sum -= item,
            window => window.Sum >= target);

    private sealed class DistinctWindow
    {
        private readonly Dictionary<int, int> _counts = [];

        public int DistinctCount => _counts.Count;

        public bool IsDistinct => _counts.Values.All(count => count == 1);

        public void Add(int item) => _counts[item] = _counts.GetValueOrDefault(item) + 1;

        public void Remove(int item)
        {
            if (_counts[item] == 1)
            {
                _counts.Remove(item);
            }
            else
            {
                _counts[item]--;
            }
        }
    }

    private sealed class SumWindow
    {
        public int Sum { get; set; }
    }
}
