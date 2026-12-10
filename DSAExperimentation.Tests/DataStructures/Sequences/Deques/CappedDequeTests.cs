using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The cap is the only thing the general arm adds: it refuses at the capacity, reads the injected deque's ends and count,
// and refuses a capacity below one. The contract suite holds the rest.
public sealed partial class CappedDequeTests
{
    [Fact]
    public void TryPushBack_AtTheCapacity_IsRefused()
    {
        var deque = new CappedDeque<int, TwoStackDeque<int>>(2, new());
        deque.TryPushBack(1);
        deque.TryPushBack(2);

        Assert.False(deque.TryPushBack(3));
    }

    [Fact]
    public void IsFull_AtTheCapacity_IsTrue()
    {
        var deque = new CappedDeque<int, TwoStackDeque<int>>(1, new());

        deque.TryPushFront(5);

        Assert.True(deque.IsFull);
    }

    [Fact]
    public void Count_IsTheInjectedDequesCount()
    {
        var items = new TwoStackDeque<int>();
        var deque = new CappedDeque<int, TwoStackDeque<int>>(3, items);

        deque.TryPushBack(4);

        Assert.Equal(items.Count, deque.Count);
    }

    [Fact]
    public void TryPushFront_AtTheCapacity_IsRefused()
    {
        var deque = new CappedDeque<int, TwoStackDeque<int>>(1, new());
        deque.TryPushBack(1);

        Assert.False(deque.TryPushFront(2));
    }

    [Fact]
    public void TryPopFront_TwoItems_TakesTheFirst() => Assert.Equal((true, 1), (TwoItems().TryPopFront(out var front), front));

    [Fact]
    public void TryPopBack_TwoItems_TakesTheLast() => Assert.Equal((true, 2), (TwoItems().TryPopBack(out var back), back));

    [Fact]
    public void TryPeekFront_TwoItems_ReadsTheFirst() => Assert.Equal((true, 1), (TwoItems().TryPeekFront(out var front), front));

    [Fact]
    public void TryPeekBack_AnEmptyDeque_IsFalse() => Assert.False(new CappedDeque<int, TwoStackDeque<int>>(1, new()).TryPeekBack(out _));

    // The items 1 and 2, pushed at the back of a deque that can hold three.
    private static CappedDeque<int, TwoStackDeque<int>> TwoItems()
    {
        var deque = new CappedDeque<int, TwoStackDeque<int>>(3, new());
        deque.TryPushBack(1);
        deque.TryPushBack(2);

        return deque;
    }

    [Fact]
    public void CappedDeque_ACapacityBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new CappedDeque<int, TwoStackDeque<int>>(0, new()));

    [Fact]
    public void CappedDeque_ADequeHoldingAnItem_IsRefused()
    {
        var items = new TwoStackDeque<int>();
        items.PushBack(1);

        Assert.Throws<ArgumentException>(() => new CappedDeque<int, TwoStackDeque<int>>(2, items));
    }
}
