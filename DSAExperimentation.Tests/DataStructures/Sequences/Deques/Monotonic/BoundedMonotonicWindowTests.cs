using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Monotonic;

// BoundedMonotonicWindow's composition contract, beyond the window laws its configurations run in
// WindowAggregateContracts: the injected deque starts empty; a push into a full deque throws and leaves the window as
// it was; and a deque of the window's width plus one serves the push-then-evict reading at every width, where one of
// the width alone is refused by a falling sequence, whose every key survives until it slides out.
public sealed partial class BoundedMonotonicWindowTests
{
    private const int Seed = 239;
    private const int Length = 500;
    private const int FallingStart = 100;
    private const int SmallCapacity = 2;
    private const int FallingWidth = 4;
    // The refusal fixture: a larger older key, a smaller newer one, and an arrival that dominates the newer.
    private static readonly (int Position, int Key) Older = (0, 9);
    private static readonly (int Position, int Key) Newer = (1, 5);
    private static readonly (int Position, int Key) Refused = (2, 7);

    public static TheoryData<int> Widths { get; } = [1, 2, 7, 64];

    [Fact]
    public void Constructor_ADequeHoldingAnEntry_IsRefused()
    {
        var entries = new BoundedDeque<(int Position, int Key)>(SmallCapacity);
        entries.TryPushBack((0, 1));

        Assert.Throws<ArgumentException>(() => new BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>>(entries));
    }

    [Fact]
    public void Push_AFullDeque_Throws()
    {
        var window = FullWindow();

        Assert.Throws<InvalidOperationException>(() => window.Push(Refused.Position, Refused.Key));
    }

    // The refused arrival dominates the newer key; had the push evicted it before refusing, the window would have lost a
    // key it still holds.
    [Fact]
    public void TryPeek_AfterARefusedPush_IsTheLargestKeyHeld()
    {
        var window = RefusedWindow();

        Assert.True(window.TryPeek(out var largest));
        Assert.Equal(Older.Key, largest);
    }

    [Fact]
    public void EvictBefore_AfterARefusedPush_LeavesTheNewerKey()
    {
        var window = RefusedWindow();
        window.EvictBefore(Newer.Position);

        Assert.True(window.TryPeek(out var next));
        Assert.Equal(Newer.Key, next);
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void AggregatesOf_ADequeOfTheWidthPlusOne_AnswersTheMonotonicDeque(int width)
    {
        var random = new Random(Seed);
        int[] keys = [.. Enumerable.Range(0, Length).Select(_ => random.Next())];
        var window = WindowOver(new BoundedDeque<(int Position, int Key)>(width + 1));

        Assert.Equal(WindowReadings.AggregatesOf<MonotonicDeque<int, MaxWindowOrder<int>>, int>(new(), keys, width), WindowReadings.AggregatesOf<BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>>, int>(window, keys, width));
    }

    [Fact]
    public void AggregatesOf_ADequeOfTheWidthAloneOverAFallingSequence_IsRefused()
    {
        int[] falling = [.. Enumerable.Range(0, FallingStart).Select(step => FallingStart - step)];
        var window = WindowOver(new BoundedDeque<(int Position, int Key)>(FallingWidth));

        Assert.Throws<InvalidOperationException>(() => WindowReadings.AggregatesOf<BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>>, int>(window, falling, FallingWidth));
    }

    private static BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>> WindowOver(BoundedDeque<(int Position, int Key)> entries) => new(entries);

    // A window over a deque of two entries holding a larger older key and a smaller newer one, so it is full.
    private static BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>> FullWindow()
    {
        var window = WindowOver(new BoundedDeque<(int Position, int Key)>(SmallCapacity));
        window.Push(Older.Position, Older.Key);
        window.Push(Newer.Position, Newer.Key);

        return window;
    }

    // The full window after the push it refuses.
    private static BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>> RefusedWindow()
    {
        var window = FullWindow();
        Assert.Throws<InvalidOperationException>(() => window.Push(Refused.Position, Refused.Key));

        return window;
    }
}
