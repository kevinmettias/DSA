using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees;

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
