using DSAExperimentation.LeetCode.Solutions.BinarySearchTreeIterator;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.LeetCode.Solutions.Tests.BinarySearchTreeIterator;

// Harness only: the algorithm lives in BinarySearchTreeIteratorSolution. LeetCode's
// own shape here is a stateful object across a sequence of hasNext()/next() calls,
// so each example is its own [Fact] replaying the LeetCode call script directly -
// BinaryTreeNode<int> is internal, so it cannot appear in a public
// TheoryData<...> member (CS0053), the same reason BalancedBinaryTreeTests uses
// one [Fact] per tree rather than [Theory]. The two strategies keep the same
// walk on different stacks, so each method family replays the same scripts.
public sealed partial class BinarySearchTreeIteratorSolutionTests
{
    [Fact]
    public void CreateByBclStack_LeetCodeExample_ReturnsInOrderSequence()
    {
        var iterator = BinarySearchTreeIteratorSolution.CreateByBclStack(ExampleTree());

        AssertInOrderSequence(iterator, 3, 7, 9, 15, 20);
    }

    [Fact]
    public void CreateByBclStack_SingleNode_ReturnsThatValueThenExhausts()
    {
        var iterator = BinarySearchTreeIteratorSolution.CreateByBclStack(new BinaryTreeNode<int>(1));

        AssertInOrderSequence(iterator, 1);
    }

    [Fact]
    public void CreateByBclStack_EmptyTree_HasNoNext() =>
        Assert.False(BinarySearchTreeIteratorSolution.CreateByBclStack(null).HasNext());

    [Fact]
    public void CreateByLeftSpineStack_LeetCodeExample_ReturnsInOrderSequence()
    {
        var iterator = BinarySearchTreeIteratorSolution.CreateByLeftSpineStack(ExampleTree());

        AssertInOrderSequence(iterator, 3, 7, 9, 15, 20);
    }

    [Fact]
    public void CreateByLeftSpineStack_SingleNode_ReturnsThatValueThenExhausts()
    {
        var iterator = BinarySearchTreeIteratorSolution.CreateByLeftSpineStack(new BinaryTreeNode<int>(1));

        AssertInOrderSequence(iterator, 1);
    }

    [Fact]
    public void CreateByLeftSpineStack_EmptyTree_HasNoNext() =>
        Assert.False(BinarySearchTreeIteratorSolution.CreateByLeftSpineStack(null).HasNext());

    // LeetCode's own example tree for LC 173, whose in-order walk is 3, 7, 9, 15, 20.
    private static BinaryTreeNode<int> ExampleTree() =>
        new(7)
        {
            Left = new BinaryTreeNode<int>(3),
            Right = new BinaryTreeNode<int>(15)
            {
                Left = new BinaryTreeNode<int>(9),
                Right = new BinaryTreeNode<int>(20),
            },
        };

    // Drains the iterator, checking that each value arrives in turn and that the
    // spine is spent once the last one has.
    private static void AssertInOrderSequence(
        BinarySearchTreeIteratorSolution.IBstIterator iterator, params int[] expected)
    {
        foreach (var value in expected)
        {
            Assert.True(iterator.HasNext());
            Assert.Equal(value, iterator.Next());
        }

        Assert.False(iterator.HasNext());
    }
}
