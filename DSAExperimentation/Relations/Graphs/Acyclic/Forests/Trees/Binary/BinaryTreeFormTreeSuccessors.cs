namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The form derived as an n-ary tree (§21.6 phase 3): the same relation as BinaryTreeFormSuccessors,
// declared at the tree tier. Realization (ARCHITECTURE.md §21.7): validated through the form's
// validation, which lasts while the form's immutable copies stand - not construction-preserved by
// this witness. Acyclicity and unique ancestry hold by that validation, so a walk constrained on
// this tier may skip the visited set and a fold the memo.
/// <summary>A <see cref="BinaryTreeForm{TValue}"/> as a successor topology over node indices, at the tree tier.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
/// <param name="form">The form whose slots are the edges.</param>
public readonly struct BinaryTreeFormTreeSuccessors<TValue>(BinaryTreeForm<TValue> form)
    : ITreeSuccessors<int, ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>>>
{
    /// <inheritdoc/>
    public ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>> Successors(int vertex) =>
        BinaryTreeFormSlots<TValue>.ChildrenOf(form, vertex);
}
