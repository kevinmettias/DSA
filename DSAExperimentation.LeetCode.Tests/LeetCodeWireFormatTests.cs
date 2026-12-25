using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.LeetCode.Tests;

// Every tree- and list-shaped problem's cases are stated in LeetCode's array
// notation and pass through here, so a bug in this translation would show up as a
// wrong answer in an unrelated problem's test. The omitted-children rule
// is the part worth pinning down: LeetCode does NOT pad a missing node's slots,
// so the array is not a 2i+1/2i+2 heap layout and indexing it as one silently
// builds a different tree.
public sealed partial class LeetCodeWireFormatTests
{
    [Fact]
    public void ToBinaryTree_OnAnEmptyArray_ReturnsNull() => Assert.Null(LeetCodeWireFormat.ToBinaryTree([]));

    [Fact]
    public void ToBinaryTree_OnANullRoot_ReturnsNull() => Assert.Null(LeetCodeWireFormat.ToBinaryTree([null]));

    [Fact]
    public void ToBinaryTree_OnLeetCodesOwnExample_PlacesEveryNode()
    {
        var root = Assert.IsType<BinaryTreeNode<int>>(
            LeetCodeWireFormat.ToBinaryTree([3, 9, 20, null, null, 15, 7]));
        var left = Assert.IsType<BinaryTreeNode<int>>(root.Left);
        var right = Assert.IsType<BinaryTreeNode<int>>(root.Right);

        Assert.Equal(3, root.Value);
        Assert.Equal(9, left.Value);
        Assert.Equal(20, right.Value);
        Assert.Null(left.Left);
        Assert.Null(left.Right);
        Assert.Equal(15, Assert.IsType<BinaryTreeNode<int>>(right.Left).Value);
        Assert.Equal(7, Assert.IsType<BinaryTreeNode<int>>(right.Right).Value);
    }

    // The case that separates a queue-driven read from a heap-index read: 9's
    // children are absent and OMITTED, so 15 belongs to 20, not to 9. A 2i+1
    // reading would hang 15 under 9 instead.
    [Fact]
    public void ToBinaryTree_WhenAnAbsentNodesChildrenAreOmitted_DoesNotShiftLaterNodes()
    {
        var root = Assert.IsType<BinaryTreeNode<int>>(LeetCodeWireFormat.ToBinaryTree([1, null, 2, 3]));
        var right = Assert.IsType<BinaryTreeNode<int>>(root.Right);

        Assert.Null(root.Left);
        Assert.Equal(2, right.Value);
        Assert.Equal(3, Assert.IsType<BinaryTreeNode<int>>(right.Left).Value);
    }

    [Fact]
    public void FromBinaryTree_OnANullRoot_ReturnsAnEmptyArray() => Assert.Empty(LeetCodeWireFormat.FromBinaryTree(null));

    // Both directions on the two shapes that distinguish LeetCode's notation: an absent
    // node's children omitted rather than padded, and the last level's trailing nulls
    // trimmed rather than printed.
    public static TheoryData<int?[]> PrintedTrees =>
        new()
        {
            { [3, 9, 20, null, null, 15, 7] },
            { [1, null, 2, 3] },
            { [5, 3, 6, 2, 4, null, null, 1] },
        };

    [Theory]
    [MemberData(nameof(PrintedTrees))]
    public void FromBinaryTree_AfterToBinaryTree_ReturnsLeetCodesOwnArray(int?[] levelOrder) =>
        Assert.Equal(levelOrder, LeetCodeWireFormat.FromBinaryTree(LeetCodeWireFormat.ToBinaryTree(levelOrder)));

    [Fact]
    public void FromLinkedList_HandBuiltList_ReadsTheValuesHeadFirst()
    {
        var head = new SinglyLinkedListNode<int>(5) { Next = new SinglyLinkedListNode<int>(7) };

        Assert.Equal([5, 7], LeetCodeWireFormat.FromLinkedList(head));
    }

    [Fact]
    public void ToLinkedList_ThenBack_RoundTripsTheValuesInOrder() => Assert.Equal([1, 2, 4], LeetCodeWireFormat.FromLinkedList(LeetCodeWireFormat.ToLinkedList([1, 2, 4])));

    [Fact]
    public void ToLinkedList_OnAnEmptyArray_ReturnsNull()
    {
        Assert.Null(LeetCodeWireFormat.ToLinkedList([]));
        Assert.Empty(LeetCodeWireFormat.FromLinkedList(null));
    }

    [Fact]
    public void WithCycleAt_PositionInTheList_LinksTheTailBackToThatNode()
    {
        var list = LeetCodeWireFormat.ToLinkedList([3, 2, 0, -4]);
        var second = LeetCodeWireFormat.NodeWithValue(list, 2);
        var tail = LeetCodeWireFormat.NodeWithValue(list, -4);

        LeetCodeWireFormat.WithCycleAt(list, 1);

        Assert.Same(second, tail.Next);
    }

    // -1 is LeetCode's own "no cycle"; a position past the list links nothing either.
    public static TheoryData<int> PositionsWithNoCycle => [-1, 4];

    [Theory]
    [MemberData(nameof(PositionsWithNoCycle))]
    public void WithCycleAt_PositionOutsideTheList_LeavesTheListAsItIs(int pos)
    {
        var head = LeetCodeWireFormat.WithCycleAt(LeetCodeWireFormat.ToLinkedList([3, 2, 0, -4]), pos);

        Assert.Equal([3, 2, 0, -4], LeetCodeWireFormat.FromLinkedList(head));
    }

    [Fact]
    public void NodeWithValue_ValueInTheTree_FindsItsNode()
    {
        var root = LeetCodeWireFormat.ToBinaryTree([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4]);
        var node = LeetCodeWireFormat.NodeWithValue(root, 4);

        Assert.Equal(4, node.Value);
        Assert.Null(node.Left);
    }

    [Fact]
    public void NodeWithValue_ValueNotInTheTree_ThrowsArgumentException()
    {
        var root = LeetCodeWireFormat.ToBinaryTree([3, 5, 1]);

        Assert.Throws<ArgumentException>(() => LeetCodeWireFormat.NodeWithValue(root, 9));
    }

    [Fact]
    public void NodeWithValue_ValueInTheList_FindsItsNode()
    {
        var head = LeetCodeWireFormat.ToLinkedList([4, 5, 1, 9]);
        var node = LeetCodeWireFormat.NodeWithValue(head, 5);

        Assert.Equal([5, 1, 9], LeetCodeWireFormat.FromLinkedList(node));
    }
}
