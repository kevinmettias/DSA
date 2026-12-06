using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.Tests.Algorithms.Sequences.SlidingWindow.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Sequences.SlidingWindow;

// The sweeps against every window, over random small sequences: the count equals the number of
// windows satisfying the condition, and the longest and shortest lengths equal the brute-force
// best, so a wrong left bound is caught rather than sampled. Its own class, because it verifies the
// sweeps by an independent computation rather than pinning named answers.
public sealed partial class SlidingWindowSearchDifferentialTests
{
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

            Assert.Equal(atMostTwo.Count, SlidingWindowSearch.Count(items, SlidingWindowStates.AtMostDistinctSteps(2)));
            Assert.Equal(
                atMostTwo.Count == 0 ? 0 : atMostTwo.Max(window => window.Right - window.Left + 1),
                SlidingWindowSearch.Longest(items, SlidingWindowStates.AtMostDistinctSteps(2)).Length);
            Assert.Equal(
                atLeast.Count == 0 ? 0 : atLeast.Min(window => window.Right - window.Left + 1),
                SlidingWindowSearch.Shortest(items, SlidingWindowStates.SumAtLeast(target)).Length);
        }
    }
}
