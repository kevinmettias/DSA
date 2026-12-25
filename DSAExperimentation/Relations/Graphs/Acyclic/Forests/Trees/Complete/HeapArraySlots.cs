using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// One heap-array slot as a node's child slots, in D35's settled shape: presence is HasChildIn beside
// the read, because a dense int vertex has no null to return. Children are 2i+1 then 2i+2 below
// Count, the same steps HeapArrayIndex names and HeapArraySuccessors' tree follows - read from the
// storage each call rather than stored, since the array is arithmetic and mutates under push and
// pop. Read contract only: an implicit array tree's slots are arithmetic and cannot be emptied, so
// SetChildIn and the mutable contract wait for a structure whose slots can be cleared (D35).
//
// Internal, like HeapArray: the witness carries the storage, so it is no more public than the
// storage is. The reference it holds is the storage itself, which is the point - a copy must see
// the same live array, so the sharing is the design, not a defensive copy of a value.
/// <summary>A heap array slot's two children, by position, read live from the array.</summary>
/// <typeparam name="Element">The heap array's element type.</typeparam>
internal readonly struct HeapArraySlots<Element>(HeapArray<Element> storage, int index) : IBinaryChildSlots<int>
{
    private const string SlotsOfABinaryNode = "A binary node has two child slots, 0 and 1.";

    /// <inheritdoc/>
    public bool HasChildIn(int slot) => ChildIn(slot) < storage.Count;

    /// <inheritdoc/>
    public int ChildIn(int slot) => slot switch
    {
        BinaryChildSlot.Left => HeapArrayIndex.LeftChild(index),
        BinaryChildSlot.Right => HeapArrayIndex.LeftChild(index) + 1,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, SlotsOfABinaryNode),
    };
}
