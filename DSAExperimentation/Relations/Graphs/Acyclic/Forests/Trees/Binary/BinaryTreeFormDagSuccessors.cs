namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The form derived as a DAG (§21.6 phase 3): the same relation as BinaryTreeFormSuccessors, declared
// at the DAG tier. Realization (ARCHITECTURE.md §21.7): validated through the form's validation,
// which lasts while the form's immutable copies stand - not construction-preserved by this witness.
// Acyclicity holds by that validation; unique ancestry holds too, but this witness does not declare
// it, so a fold constrained on it may skip the recursion-stack check yet keeps the memo a shared
// descendant would need.
/// <summary>A <see cref="BinaryTreeForm{TValue}"/> as a successor topology over node indices, at the DAG tier.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
/// <param name="form">The form whose slots are the edges.</param>
public readonly struct BinaryTreeFormDagSuccessors<TValue>(BinaryTreeForm<TValue> form)
    : IDagSuccessors<int, ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>>>
{
    /// <inheritdoc/>
    public ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>> Successors(int vertex) =>
        BinaryTreeFormSlots<TValue>.ChildrenOf(form, vertex);
}
