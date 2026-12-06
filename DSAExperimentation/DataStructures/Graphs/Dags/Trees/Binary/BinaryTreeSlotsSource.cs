using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

// BinaryTreeSlots' source: a node's slot view is the node seen through BinaryTreeSlots, so the source
// holds nothing and SlotTreeSuccessors over it is the dedicated tree's successor value.
/// <summary>Makes the <see cref="BinaryTreeSlots{TValue}"/> view of a node.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
public readonly struct BinaryTreeSlotsSource<TValue>
    : IChildSlotsSource<BinaryTreeNode<TValue>, BinaryTreeSlots<TValue>>
{
    /// <inheritdoc/>
    public BinaryTreeSlots<TValue> SlotsOf(BinaryTreeNode<TValue> vertex) => new(vertex);
}
