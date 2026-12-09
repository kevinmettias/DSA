using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// ShiftingDeque, one list whose front operations shift every item: each member once; the deque contract suite holds the laws over seeded scripts.
public sealed partial class ShiftingDequeTests
{
    [Fact]
    public void Count_IsTheItemsHeld()
    {
        var deque = new ShiftingDeque<int>();
        deque.PushFront(1);
        deque.PushBack(2);

        Assert.Equal(2, deque.Count);
    }

    [Fact]
    public void PushFront_ThenTryPeekFront_IsTheNewItem()
    {
        var deque = new ShiftingDeque<int>();
        deque.PushBack(1);
        deque.PushFront(2);

        Assert.True(deque.TryPeekFront(out var front) && front == 2);
    }

    [Fact]
    public void PushBack_ThenTryPeekBack_IsTheNewItem()
    {
        var deque = new ShiftingDeque<int>();
        deque.PushFront(1);
        deque.PushBack(2);

        Assert.True(deque.TryPeekBack(out var back) && back == 2);
    }

    [Fact]
    public void TryPopFront_TakesTheBackPushedItemsInOrder()
    {
        var deque = new ShiftingDeque<int>();
        deque.PushBack(1);
        deque.PushBack(2);

        Assert.Equal((true, 1, 1), (deque.TryPopFront(out var front), front, deque.Count));
    }

    [Fact]
    public void TryPopBack_TakesTheFrontPushedItemsInOrder()
    {
        var deque = new ShiftingDeque<int>();
        deque.PushFront(1);
        deque.PushFront(2);

        Assert.Equal((true, 1, 1), (deque.TryPopBack(out var back), back, deque.Count));
    }

    [Fact]
    public void TryPeekFront_AnEmptyDeque_IsFalse() => Assert.False(new ShiftingDeque<int>().TryPeekFront(out _));

    [Fact]
    public void TryPeekBack_AnEmptyDeque_IsFalse() => Assert.False(new ShiftingDeque<int>().TryPeekBack(out _));
}
