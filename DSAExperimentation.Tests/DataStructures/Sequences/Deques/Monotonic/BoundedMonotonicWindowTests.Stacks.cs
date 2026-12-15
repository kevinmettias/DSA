using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<(int Position, int Key)>;
using Entry = (int Position, int Key);

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Monotonic;

// The window over the deque composed from stacks (program S): compare-and-evict peeks both ends at every step, and the
// stack triple deque's peeks rebalance its stacks - a pattern its own move bound, a script of pushes and pops, never
// runs. Over a rising sequence (one entry held, moved at every peek), a falling one (every entry held, halves moved as a
// side runs out) and a random one, the window answers the monotonic deque and the three stacks take a bounded number of
// pushes per key: the split stays amortized O(1) under the window's pattern.
public sealed partial class BoundedMonotonicWindowTests
{
    private const int StackRunLength = 20_000;
    private const int NarrowWidth = 7;
    private const int WideWidth = 64;
    // The falling sequence is the worst of the three, and meets this bound exactly in its steady state: it holds the whole
    // window, and when the front runs out a split of n entries pushes n plus the kept half, after which the moved half -
    // n/2 keys - drains, each key pushing once: 2n pushes per n/2 keys. The rising sequence pushes three per key, its one
    // entry crossing to the back and then to the front at every key.
    private const int PushesPerKey = 4;

    public enum KeyShape
    {
        Rising,
        Falling,
        Random,
    }

    public static TheoryData<KeyShape, int> StackRuns { get; } = new()
    {
        { KeyShape.Rising, NarrowWidth },
        { KeyShape.Rising, WideWidth },
        { KeyShape.Falling, NarrowWidth },
        { KeyShape.Falling, WideWidth },
        { KeyShape.Random, NarrowWidth },
        { KeyShape.Random, WideWidth },
    };

    [Theory]
    [MemberData(nameof(StackRuns))]
    public void AggregatesOf_ADequeOverStacks_AnswersTheMonotonicDeque(KeyShape shape, int width)
    {
        var keys = KeysShaped(shape);
        var window = WindowOverStacks(width, new CountingStack(), new CountingStack(), new CountingStack());

        Assert.Equal(
            WindowReadings.AggregatesOf<MonotonicDeque<int, MaxWindowOrder<int>>, int>(new(), keys, width),
            WindowReadings.AggregatesOf<BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<Entry, StackTripleDeque<Entry, CountingStack>>>, int>(window, keys, width));
    }

    [Theory]
    [MemberData(nameof(StackRuns))]
    public void AggregatesOf_ADequeOverStacks_MovesEachEntryABoundedNumberOfTimes(KeyShape shape, int width)
    {
        var keys = KeysShaped(shape);
        var stacks = (Front: new CountingStack(), Back: new CountingStack(), Spare: new CountingStack());
        var window = WindowOverStacks(width, stacks.Front, stacks.Back, stacks.Spare);

        _ = WindowReadings.AggregatesOf<BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<Entry, StackTripleDeque<Entry, CountingStack>>>, int>(window, keys, width);

        var pushes = stacks.Front.Pushes + stacks.Back.Pushes + stacks.Spare.Pushes;
        Assert.True(pushes <= PushesPerKey * StackRunLength, $"{pushes} pushes for {StackRunLength} keys, {shape} at width {width}");
    }

    private static int[] KeysShaped(KeyShape shape)
    {
        var random = new Random(Seed);

        return shape switch
        {
            KeyShape.Rising => [.. Enumerable.Range(0, StackRunLength)],
            KeyShape.Falling => [.. Enumerable.Range(0, StackRunLength).Select(step => StackRunLength - step)],
            _ => [.. Enumerable.Range(0, StackRunLength).Select(_ => random.Next())],
        };
    }

    // A window holding the width plus one entries behind a cap, over a deque composed from the three given stacks.
    private static BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<Entry, StackTripleDeque<Entry, CountingStack>>> WindowOverStacks(
        int width, CountingStack front, CountingStack back, CountingStack spare) =>
        new(new(width + 1, new(front, back, spare)));

    // An array stack that counts the pushes it receives - the deque's own and every refill's.
    private sealed class CountingStack : IStack<Entry>
    {
        private readonly ArrayStack _stack = new();

        public int Pushes { get; private set; }

        public int Count => _stack.Count;

        public void Push(Entry item)
        {
            Pushes++;
            _stack.Push(item);
        }

        public bool TryPeek(out Entry item) => _stack.TryPeek(out item);

        public bool TryPop(out Entry item) => _stack.TryPop(out item);
    }
}
