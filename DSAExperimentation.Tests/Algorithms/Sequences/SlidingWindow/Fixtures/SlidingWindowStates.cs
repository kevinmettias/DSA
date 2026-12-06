using DSAExperimentation.Algorithms.Sequences.SlidingWindow;

namespace DSAExperimentation.Tests.Algorithms.Sequences.SlidingWindow.Fixtures;

// The window states the sliding-window tests share: the two classic conditions (distinct values, and
// a sum) with their steps, so the hand cases and the brute-force differential exercise the same
// fixtures rather than each carrying a copy.
internal static class SlidingWindowStates
{
    internal static SlidingWindowSteps<int, DistinctWindow> DistinctSteps() =>
        new(
            new DistinctWindow(),
            (window, item) => window.Add(item),
            (window, item) => window.Remove(item),
            window => window.IsDistinct);

    internal static SlidingWindowSteps<int, DistinctWindow> AtMostDistinctSteps(int limit) =>
        new(
            new DistinctWindow(),
            (window, item) => window.Add(item),
            (window, item) => window.Remove(item),
            window => window.DistinctCount <= limit);

    internal static SlidingWindowSteps<int, SumWindow> SumAtMost(int limit) =>
        new(
            new SumWindow(),
            (window, item) => window.Sum += item,
            (window, item) => window.Sum -= item,
            window => window.Sum <= limit);

    internal static SlidingWindowSteps<int, SumWindow> SumAtLeast(int target) =>
        new(
            new SumWindow(),
            (window, item) => window.Sum += item,
            (window, item) => window.Sum -= item,
            window => window.Sum >= target);

    internal sealed class DistinctWindow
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

    internal sealed class SumWindow
    {
        public int Sum { get; set; }
    }
}
