using DSAExperimentation.Algorithms.Search.DynamicProgramming;
using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.Tests.Algorithms.Search.DynamicProgramming;

// The memoizer's operation counts on its cache (the review's complexity contracts): a recurrence over a
// dependency graph looks up each subproblem once when it is computed and once for every later request, so
// state evaluations equal distinct states while cache hits equal every repeated request. A mutant that
// bypasses the cache or looks up twice per request fails these counts while the answer stays right.
public sealed partial class MemoizerTests
{
    [Fact]
    public void Memoize_Fibonacci_LooksUpOncePerEvaluationAndHit()
    {
        var counters = new MemoCounters();
        var memo = new CountingMemo(counters);

        var result = Memoizer.Memoize(10, new Fibonacci(), memo);

        Assert.Equal(55, result);
        Assert.Equal((19, 8, 11), (counters.Lookups, counters.Hits, counters.Sets));
    }

    [Fact]
    public void Memoize_BaseCase_LooksUpOnceAndSetsOnce()
    {
        var counters = new MemoCounters();
        var memo = new CountingMemo(counters);

        Assert.Equal(1, Memoizer.Memoize(1, new Fibonacci(), memo));
        Assert.Equal((1, 0, 1), (counters.Lookups, counters.Hits, counters.Sets));
    }

    private sealed class Fibonacci : IRecurrence<int, long>
    {
        public long Replay(int state, IRecurrence<int, long> rest) =>
            state < 2 ? state : rest.Replay(state - 1, rest) + rest.Replay(state - 2, rest);
    }

    private sealed class MemoCounters
    {
        public int Lookups { get; set; }

        public int Hits { get; set; }

        public int Sets { get; set; }
    }

    private readonly struct CountingMemo(MemoCounters counters) : IPropertyMap<int, long>
    {
        private readonly Dictionary<int, long> _values = [];

        public bool TryGetValue(int key, out long value)
        {
            counters.Lookups++;

            if (_values.TryGetValue(key, out value))
            {
                counters.Hits++;
                return true;
            }

            return false;
        }

        public void Set(int key, long value)
        {
            counters.Sets++;
            _values[key] = value;
        }

        public void Clear() => _values.Clear();
    }
}
