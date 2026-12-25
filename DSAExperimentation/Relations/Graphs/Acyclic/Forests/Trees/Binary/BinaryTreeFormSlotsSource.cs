namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Makes a form node's slot view (program S), so anything that reads a binary slots source - the binary tier's
// reduce and fold, SlotTreeSuccessors, the representation-general right-to-left binary tree - walks a
// BinaryTreeForm by index, as BinaryTreeSlotsSource lets it walk linked nodes. The form's slot view is
// BinaryTreeFormSlots; this only constructs it per vertex. It replaces the copies the test and benchmark tiers
// each kept while nothing under DataStructures consumed one.
/// <summary>The slot views of a binary tree form's nodes, one per node index.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
/// <param name="form">The form whose slots are read.</param>
public readonly struct BinaryTreeFormSlotsSource<TValue>(BinaryTreeForm<TValue> form)
    : IBinaryChildSlotsSource<int, BinaryTreeFormSlots<TValue>>
{
    /// <inheritdoc/>
    public BinaryTreeFormSlots<TValue> SlotsOf(int vertex) => new(form, vertex);
}
