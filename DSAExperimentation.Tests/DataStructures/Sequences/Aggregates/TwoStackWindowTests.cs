using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// TwoStackWindow, two stacks under addition, a window sum: each member once; the sliding-window contract suite holds the laws under maximum.
public sealed partial class TwoStackWindowTests
{
    [Fact]
    public void Push_ThenTryPeek_CombinesEveryKey()
    {
        var window = new TwoStackWindow<int, Addition<int>>();
        window.Push(0, 2);
        window.Push(1, 5);

        Assert.True(window.TryPeek(out var sum) && sum == 7);
    }

    [Fact]
    public void EvictBefore_DropsOnlyEarlierPositions()
    {
        var window = new TwoStackWindow<int, Addition<int>>();
        window.Push(0, 2);
        window.Push(1, 5);
        window.Push(1, 1);
        window.EvictBefore(1);

        Assert.True(window.TryPeek(out var sum) && sum == 6);
    }

    [Fact]
    public void TryPeek_AnEmptyWindow_IsFalse() => Assert.False(new TwoStackWindow<int, Addition<int>>().TryPeek(out _));
}
