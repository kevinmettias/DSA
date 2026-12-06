using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

// The form derived as a general graph (§21.6 phase 3): a node's successors are its slots through the
// compacting ChildSlotsChildren, left before right, declared at the graph tier only. The form is a
// validated tree, but this witness promises nothing beyond adjacency, so an algorithm constrained on
// it keeps every check an untrusted topology needs - which is what the comparison measures.
/// <summary>A <see cref="BinaryTreeForm{TValue}"/> as a successor topology over node indices, at the graph tier.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
/// <param name="form">The form whose slots are the edges.</param>
public readonly struct BinaryTreeFormSuccessors<TValue>(BinaryTreeForm<TValue> form)
    : ISuccessors<int, ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>>>
{
    /// <inheritdoc/>
    public ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>> Successors(int vertex) =>
        new(new BinaryTreeFormSlots<TValue>(form, vertex));
}
