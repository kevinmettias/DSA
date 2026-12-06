using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

// The form derived as an n-ary tree (§21.6 phase 3): the same relation as BinaryTreeFormSuccessors,
// declared at the tree tier. The form's validation makes acyclicity and unique ancestry hold by
// construction, so a walk constrained on this tier may skip the visited set and a fold the memo.
/// <summary>A <see cref="BinaryTreeForm{TValue}"/> as a successor topology over node indices, at the tree tier.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
/// <param name="form">The form whose slots are the edges.</param>
public readonly struct BinaryTreeFormTreeSuccessors<TValue>(BinaryTreeForm<TValue> form)
    : ITreeSuccessors<int, ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>>>
{
    /// <inheritdoc/>
    public ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>> Successors(int vertex) =>
        new(new BinaryTreeFormSlots<TValue>(form, vertex));
}
