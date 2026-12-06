using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Makes a form node's slot view, so the binary tier and SlotTreeSuccessors walk a BinaryTreeForm by
// index. Test-only: P3.2 changes nothing under DataStructures, and the form's own slots witness is
// P3.1-W2's BinaryTreeFormSlots, which this only constructs. Public because the suite's public
// configuration names it as a type argument.
/// <summary>Makes the <see cref="BinaryTreeFormSlots{TValue}"/> view of a form node.</summary>
/// <param name="form">The form whose nodes' slots to view.</param>
public readonly struct FormSlotsSource(BinaryTreeForm<int> form) : IChildSlotsSource<int, BinaryTreeFormSlots<int>>
{
    /// <inheritdoc/>
    public BinaryTreeFormSlots<int> SlotsOf(int vertex) => new(form, vertex);
}
