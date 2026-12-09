using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// A deque restricted to a stack uses only the deque's back. The contract suite holds the rest over both deques.
public sealed partial class DequeAsStackTests
{
    [Fact]
    public void Push_PushesAtTheDequesBack()
    {
        var deque = new Deque<int>();

        new DequeAsStack<int, Deque<int>>(deque).Push(4);

        Assert.True(deque.TryPeekBack(out var back));
        Assert.Equal(4, back);
    }

    [Fact]
    public void TryPop_PopsTheDequesBack()
    {
        var deque = new Deque<int>();
        deque.PushFront(1);
        deque.PushBack(2);

        Assert.True(new DequeAsStack<int, Deque<int>>(deque).TryPop(out var top));
        Assert.Equal(2, top);
    }

    [Fact]
    public void TryPeek_ReadsTheDequesBack()
    {
        var deque = new Deque<int>();
        deque.PushBack(7);

        Assert.True(new DequeAsStack<int, Deque<int>>(deque).TryPeek(out var top));
        Assert.Equal(7, top);
    }

    [Fact]
    public void Count_IsTheDequesCount()
    {
        var deque = new Deque<int>();
        deque.PushBack(7);

        Assert.Equal(1, new DequeAsStack<int, Deque<int>>(deque).Count);
    }
}
