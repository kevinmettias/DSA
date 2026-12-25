namespace DSAExperimentation.DataStructures.Sequences.Arrays;

// The growable buffer over List<Element>, beside DynamicArrayStorage, which owns its array: both meet the
// neutral growable-buffer vocabulary (IIndexedBuffer, P2.30). Nothing here knows of a tree. That its positions
// are a complete binary tree is what HeapArraySuccessors, HeapArraySlots and HeapArrayVertices say of it, under
// the complete trees in Relations/, and a heap adds an order to that.
//
// Get/Set/Swap are O(1) by construction (List<Element>'s indexer) - Heap<Element,TOrder>'s O(log n) push/pop
// claim depends on this. See ARCHITECTURE.md §8: swapping this backing store for anything with
// O(n) indexed access would silently degrade that claim to O(n log n) with no compiler error and
// no failing test to catch it.
internal sealed class HeapArray<Element> : IIndexedBuffer<Element>
{
    private readonly List<Element> _items = [];

    public int Count => _items.Count;

    public Element Get(int index) => _items[index];

    public void Set(int index, Element value) => _items[index] = value;

    public void Add(Element value) => _items.Add(value);

    public void RemoveLast() => _items.RemoveAt(_items.Count - 1);

    public void Swap(int first, int second)
        => (_items[first], _items[second]) = (_items[second], _items[first]);
}
