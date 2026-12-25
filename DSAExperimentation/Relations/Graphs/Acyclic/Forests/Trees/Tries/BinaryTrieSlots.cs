using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The trie family's slots witness, and the read-only surface of the split: BinarySlots keeps a slot
// for each binary digit inline in the node, so a slot is read without a hop to an array and without
// a rank over the present children. A child is made through the store's GetOrAddChildFor, never
// assigned into a slot, so this view implements only IBinaryChildSlots - the trie's writer is its store,
// not a slot setter.
/// <summary>A bit-trie node seen by its two child slots, read-only.</summary>
/// <typeparam name="TNode">The node class whose slots these are.</typeparam>
/// <param name="node">The node whose slots to read.</param>
public readonly struct BinaryTrieSlots<TNode>(TNode node) : IBinaryChildSlots<TNode>
    where TNode : class, ITrieNode<TNode, BinarySlots<TNode>>
{
    private const string SlotsOfABitTrieNode = "A bit-trie node has two child slots, 0 and 1.";

    /// <inheritdoc/>
    public bool HasChildIn(int slot) => ChildIn(slot) is not null;

    /// <inheritdoc/>
    public TNode? ChildIn(int slot) => slot switch
    {
        BinaryChildSlot.Left => node.Children.ChildFor(0),
        BinaryChildSlot.Right => node.Children.ChildFor(1),
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, SlotsOfABitTrieNode),
    };
}
