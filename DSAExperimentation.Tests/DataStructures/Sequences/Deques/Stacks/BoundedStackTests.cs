using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// The bounded stack (C2): TryPush refuses at the stated capacity and Push throws there, whatever the
// buffer could hold; elements read bottom first without popping; the top can be replaced; Clear empties
// it for reuse; copies share the buffer.
public sealed class BoundedStackTests
{
    [Fact]
    public void TryPush_RefusesAtTheCapacity_EvenOverAGrowableBuffer()
    {
        var stack = new BoundedStack<int, GrowableIndexedBuffer<int>>(new(), 2);

        Assert.True(stack.TryPush(1));
        Assert.True(stack.TryPush(2));
        Assert.False(stack.TryPush(3));
        Assert.Equal(2, stack.Count);
        Assert.Throws<InvalidOperationException>(() => stack.Push(3));
    }

    [Fact]
    public void ElementAt_ReadsBottomFirst_AndReplaceTopChangesOnlyTheTop()
    {
        var stack = new BoundedStack<int, FixedIndexedBuffer<int>>(new(new int[3]), 3);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        stack.ReplaceTop(30);

        Assert.Equal([1, 2, 30], Enumerable.Range(0, stack.Count).Select(stack.ElementAt));
        Assert.True(stack.TryPop(out var top));
        Assert.Equal(30, top);
    }

    [Fact]
    public void Clear_EmptiesForReuse_AndCopiesShareTheBuffer()
    {
        var stack = new BoundedStack<int, GrowableIndexedBuffer<int>>(new(), 4);
        var copy = stack;
        stack.Push(1);

        Assert.True(copy.TryPeek(out var seen));
        Assert.Equal(1, seen);

        stack.Clear();

        Assert.Equal(0, copy.Count);
        Assert.False(copy.TryPop(out _));
        Assert.Throws<InvalidOperationException>(() => copy.ReplaceTop(1));
    }

    [Fact]
    public void ANegativeCapacity_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedStack<int, GrowableIndexedBuffer<int>>(new(), -1));
}
