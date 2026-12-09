using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The deque loop takes what each pop reaches: a push at the back and one at the front, then a pop at each end.
public sealed partial class DequeRunTests
{
    private static readonly DequeOperation[] PushPushPopPop = [DequeOperation.PushBack, DequeOperation.PushFront, DequeOperation.PopBack, DequeOperation.PopFront];
    private static readonly int[] Taken = [0, 1];

    [Fact]
    public void Of_TakesWhatEachPopReaches() => Assert.Equal(Taken, DequeRun.Of(new Deque<int>(), PushPushPopPop));
}
