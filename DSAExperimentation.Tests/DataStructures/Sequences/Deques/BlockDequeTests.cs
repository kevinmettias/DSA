using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// BlockDeque, fixed-size blocks reached through a map: each member once, and the map re-centred with items in it;
// the deque contract suite holds the laws over seeded scripts.
public sealed partial class BlockDequeTests
{
    private const int ManyItems = 300;

    // Six hundred items outgrow the initial map of two 64-item blocks many times over at both ends, so the map is
    // re-centred with items in it; every item must still come out where it went in.
    [Fact]
    public void TryPopFront_AfterTheMapGrowsAtBothEnds_KeepsTheOrder()
    {
        var deque = new BlockDeque<int>();

        for (var item = 0; item < ManyItems; item++)
        {
            deque.PushFront(item);
            deque.PushBack(item);
        }

        Assert.Equal(Enumerable.Range(0, ManyItems).Reverse().Concat(Enumerable.Range(0, ManyItems)), PoppedFromFront(deque));
    }

    [Fact]
    public void Count_IsTheItemsHeld()
    {
        var deque = new BlockDeque<int>();
        deque.PushFront(1);
        deque.PushBack(2);

        Assert.Equal(2, deque.Count);
    }

    [Fact]
    public void PushFront_ThenTryPeekFront_IsTheNewItem()
    {
        var deque = new BlockDeque<int>();
        deque.PushBack(1);
        deque.PushFront(2);

        Assert.True(deque.TryPeekFront(out var front) && front == 2);
    }

    [Fact]
    public void PushBack_ThenTryPeekBack_IsTheNewItem()
    {
        var deque = new BlockDeque<int>();
        deque.PushFront(1);
        deque.PushBack(2);

        Assert.True(deque.TryPeekBack(out var back) && back == 2);
    }

    [Fact]
    public void TryPopFront_TakesTheBackPushedItemsInOrder()
    {
        var deque = new BlockDeque<int>();
        deque.PushBack(1);
        deque.PushBack(2);

        Assert.Equal((true, 1, 1), (deque.TryPopFront(out var front), front, deque.Count));
    }

    [Fact]
    public void TryPopBack_TakesTheFrontPushedItemsInOrder()
    {
        var deque = new BlockDeque<int>();
        deque.PushFront(1);
        deque.PushFront(2);

        Assert.Equal((true, 1, 1), (deque.TryPopBack(out var back), back, deque.Count));
    }

    [Fact]
    public void TryPeekFront_AnEmptyDeque_IsFalse() => Assert.False(new BlockDeque<int>().TryPeekFront(out _));

    [Fact]
    public void TryPeekBack_AnEmptyDeque_IsFalse() => Assert.False(new BlockDeque<int>().TryPeekBack(out _));

    private static List<int> PoppedFromFront(BlockDeque<int> deque)
    {
        var taken = new List<int>();

        while (deque.TryPopFront(out var item))
        {
            taken.Add(item);
        }

        return taken;
    }
}
