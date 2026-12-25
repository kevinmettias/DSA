using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Positional;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// AR2.3: IBinaryChildSlots' guarantee checked, not only stated. Every implementer the library ships
// accepts exactly BinaryChildSlot.Left and BinaryChildSlot.Right and refuses any other slot - reading,
// asking presence and, for the writable view, writing - with ArgumentOutOfRangeException.
public sealed class BinaryChildSlotsContractTests
{
    private static readonly int[] OutsideTheTwoSlots = [-1, BinaryChildSlot.Count, int.MaxValue, int.MinValue];

    [Fact]
    public void TheTwoPositions_AreLeftThenRight() =>
        Assert.Equal([0, 1], new[] { BinaryChildSlot.Left, BinaryChildSlot.Right });

    [Fact]
    public void BinaryTreeSlots_AcceptExactlyTheTwoSlots()
    {
        var slots = new BinaryTreeSlots<int>(new BinaryTreeNode<int>(1) { Right = new BinaryTreeNode<int>(2) });

        AssertExactlyTheTwoSlots(slots);
        Assert.All(OutsideTheTwoSlots, slot => Assert.Throws<ArgumentOutOfRangeException>(() => slots.SetChildIn(slot, null)));
    }

    [Fact]
    public void BinaryTreeFormSlots_AcceptExactlyTheTwoSlots()
    {
        var absent = BinaryTreeForm<int>.Absent;
        var form = new BinaryTreeForm<int>([10, 20], [1, absent], [absent, absent]);

        AssertExactlyTheTwoSlots(new BinaryTreeFormSlots<int>(form, form.Root));
    }

    [Fact]
    public void HeapArraySlots_AcceptExactlyTheTwoSlots()
    {
        var storage = new HeapArray<int>();
        storage.Add(1);
        storage.Add(2);

        AssertExactlyTheTwoSlots(new HeapArraySlots<int>(storage, 0));
    }

    [Fact]
    public void BinaryTrieSlots_AcceptExactlyTheTwoSlots() =>
        AssertExactlyTheTwoSlots(new BinaryTrieSlots<BitTrieNode>(new BitTrieNode()));

    [Fact]
    public void RightToLeftBinarySlots_AcceptExactlyTheTwoSlots() =>
        AssertExactlyTheTwoSlots(new RightToLeftBinarySlots(1, 2));

    [Fact]
    public void MirroredSlots_AcceptExactlyTheTwoSlots() =>
        AssertExactlyTheTwoSlots(new MirroredSlots<int, RightToLeftBinarySlots>(new(1, 2)));

    [Fact]
    public void BoundedTreeSlots_AcceptExactlyTheTwoSlots() =>
        AssertExactlyTheTwoSlots(new BoundedTreeSlots(new BoundedTree<BinaryArity>([1, -1, -1, -1]), 0));

    [Fact]
    public void PositionalSlots_AcceptExactlyTheTwoSlots() =>
        AssertExactlyTheTwoSlots(new PositionalSlots(new PositionalGraph(2, [(0, 1, 0)]), 0));

    private static void AssertExactlyTheTwoSlots<TVertex>(IBinaryChildSlots<TVertex> slots)
        where TVertex : notnull
    {
        foreach (var slot in new[] { BinaryChildSlot.Left, BinaryChildSlot.Right })
        {
            _ = slots.HasChildIn(slot);
            _ = slots.ChildIn(slot);
        }

        Assert.All(OutsideTheTwoSlots, slot =>
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => slots.HasChildIn(slot));
            Assert.Throws<ArgumentOutOfRangeException>(() => slots.ChildIn(slot));
        });
    }
}
