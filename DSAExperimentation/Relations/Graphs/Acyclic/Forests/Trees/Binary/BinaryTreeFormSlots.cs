namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// One node of a BinaryTreeForm by its two slots, in D35's settled shape: slot 0 the left child and
// slot 1 the right, presence asked by HasChildIn beside the read, because the form's int vertex has
// no null to return. An absent slot reads as BinaryTreeForm.Absent, the placeholder the contract
// says a caller must not follow. Positional identity is kept - a right-only child stays at slot 1 -
// which ChildSlotsChildren's compaction then drops for the n-ary engines.
//
// Read contract only: the form is immutable, so its slots are never written (P3.1-W1's must-not).
/// <summary>A <see cref="BinaryTreeForm{TValue}"/> node seen by its two child slots.</summary>
/// <typeparam name="TValue">The value each node holds.</typeparam>
/// <param name="form">The form the node belongs to.</param>
/// <param name="node">The node's index within the form.</param>
public readonly struct BinaryTreeFormSlots<TValue>(BinaryTreeForm<TValue> form, int node) : IBinaryChildSlots<int>
{
    private const string SlotsOfAFormNode = "A form node has two child slots: 0 for its left child, 1 for its right.";

    // The compacted children of a form node, the one construction the graph-, DAG- and tree-tier
    // witnesses share so the three tier faces cannot drift on the relation they present.
    internal static ChildSlotsChildren<int, BinaryTreeFormSlots<TValue>> ChildrenOf(BinaryTreeForm<TValue> form, int vertex) =>
        new(new BinaryTreeFormSlots<TValue>(form, vertex));

    /// <inheritdoc/>
    public bool HasChildIn(int slot) => ChildIn(slot) != BinaryTreeForm<TValue>.Absent;

    /// <inheritdoc/>
    public int ChildIn(int slot) => slot switch
    {
        BinaryChildSlot.Left => form.LeftSlotOf(node),
        BinaryChildSlot.Right => form.RightSlotOf(node),
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, SlotsOfAFormNode),
    };
}
