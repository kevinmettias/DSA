using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

// The form derived as a DAG (§21.6 phase 3): the same relation as BinaryTreeFormSuccessors, declared
// at the DAG tier. The form's validation makes acyclicity hold by construction; unique ancestry holds
// too, but this witness does not declare it, so a fold constrained on it may skip the recursion-stack
// check yet keeps the memo a shared descendant would need.
/// <summary>A <see cref="BinaryTreeForm{TValue}"/> as a successor topology over node indices, at the DAG tier.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
/// <param name="form">The form whose slots are the edges.</param>
public readonly struct BinaryTreeFormDagSuccessors<TValue>(BinaryTreeForm<TValue> form)
    : IDagSuccessors<int, ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>>>
{
    /// <inheritdoc/>
    public ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>> Successors(int vertex) =>
        new(new BinaryTreeFormSlots<TValue>(form, vertex));
}
