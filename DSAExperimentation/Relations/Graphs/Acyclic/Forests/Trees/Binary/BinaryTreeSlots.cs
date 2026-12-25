namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The tree family's slots witness: BinaryTreeNode's two positions read and written by slot, so a
// right-only node keeps its identity at slot 1 while the compacting ChildSlotsChildren view puts it
// at position 0. It is a view, not a second node: every read and write lands on the one
// BinaryTreeNode, the way BinaryTreeChildren's reads do.
/// <summary>A <see cref="BinaryTreeNode{TValue}"/> seen by its two child slots.</summary>
/// <param name="node">The node whose slots to read and write.</param>
public readonly struct BinaryTreeSlots<TValue>(BinaryTreeNode<TValue> node)
    : IMutableBinaryChildSlots<BinaryTreeNode<TValue>>
{
    private const string SlotsOfABinaryNode = "A binary node has two child slots, 0 and 1.";

    /// <inheritdoc/>
    public bool HasChildIn(int slot) => ChildIn(slot) is not null;

    /// <inheritdoc/>
    public BinaryTreeNode<TValue>? ChildIn(int slot) => slot switch
    {
        BinaryChildSlot.Left => node.Left,
        BinaryChildSlot.Right => node.Right,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, SlotsOfABinaryNode),
    };

    /// <inheritdoc/>
    public void SetChildIn(int slot, BinaryTreeNode<TValue>? child)
    {
        switch (slot)
        {
            case BinaryChildSlot.Left:
                node.Left = child;
                break;
            case BinaryChildSlot.Right:
                node.Right = child;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(slot), slot, SlotsOfABinaryNode);
        }
    }
}
