using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Tests.Operations.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// ScanWindow, the scan under addition, a window sum: each member once; the sliding-window contract suite holds the laws under maximum.
public sealed partial class ScanWindowTests
{
    [Fact]
    public void Push_ThenTryPeek_CombinesEveryKey()
    {
        var window = new ScanWindow<int, Addition<int>>();
        window.Push(0, 2);
        window.Push(1, 5);

        Assert.True(window.TryPeek(out var sum) && sum == 7);
    }

    [Fact]
    public void EvictBefore_DropsOnlyEarlierPositions()
    {
        var window = new ScanWindow<int, Addition<int>>();
        window.Push(0, 2);
        window.Push(1, 5);
        window.Push(1, 1);
        window.EvictBefore(1);

        Assert.True(window.TryPeek(out var sum) && sum == 6);
    }

    // An operation with no law: a sum that stops at 100. From the left 90, 90, -90 is 10, and grouped the other way 90.
    [Fact]
    public void TryPeek_WithOperationsAlone_CombinesFromTheOldestKey()
    {
        var window = new ScanWindow<long, StoppingSum>();
        window.Push(0, 90);
        window.Push(1, 90);
        window.Push(2, -90);

        Assert.True(window.TryPeek(out var sum) && sum == 10);
    }

    [Fact]
    public void TryPeek_AnEmptyWindow_IsFalse() => Assert.False(new ScanWindow<int, Addition<int>>().TryPeek(out _));
}
