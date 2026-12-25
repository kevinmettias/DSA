using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

public sealed partial class BinaryTrieSlotsTests
{
    [Fact]
    public void ChildIn_AChildInTheZeroSlot_IsReadAtSlotZero()
    {
        var node = new BitTrieNode();
        var zero = node.Children.GetOrAddChildFor(0);

        Assert.Same(zero, new BinaryTrieSlots<BitTrieNode>(node).ChildIn(0));
        Assert.Null(new BinaryTrieSlots<BitTrieNode>(node).ChildIn(1));
    }

    [Fact]
    public void ChildIn_AReaderConstrainedOnTheReadContract_TakesTheTrieView()
    {
        var node = new BitTrieNode();
        var one = node.Children.GetOrAddChildFor(1);

        Assert.Same(one, ReadSlot(new BinaryTrieSlots<BitTrieNode>(node), 1));
    }

    [Fact]
    public void HasChildIn_AnEmptySlot_IsFalse()
    {
        var node = new BitTrieNode();
        node.Children.GetOrAddChildFor(1);

        var slots = new BinaryTrieSlots<BitTrieNode>(node);

        Assert.False(slots.HasChildIn(0));
        Assert.True(slots.HasChildIn(1));
    }

    [Fact]
    public void ChildIn_ASlotOutsideTheTwo_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BinaryTrieSlots<BitTrieNode>(new BitTrieNode()).ChildIn(2));

    private static BitTrieNode? ReadSlot<TSlots>(TSlots slots, int slot)
        where TSlots : struct, IBinaryChildSlots<BitTrieNode>
        => slots.ChildIn(slot);
}
