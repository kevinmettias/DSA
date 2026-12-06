using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.DataStructures.Sequences.Arrays;

// The buffer that grows: the heap family's own array behind a struct, so a structure taking its buffer
// as a type argument gets a direct, inlinable call. Copies share the one array. The default value holds
// no array and throws on first use; build one with new().
/// <summary>An indexed buffer that grows as elements are appended.</summary>
/// <typeparam name="Element">The element type stored.</typeparam>
public readonly struct GrowableIndexedBuffer<Element> : IIndexedBuffer<Element>
{
    private readonly HeapArray<Element> _items;

    /// <summary>Creates an empty buffer.</summary>
    public GrowableIndexedBuffer() => _items = new HeapArray<Element>();

    /// <summary>How many elements the buffer holds.</summary>
    public int Count => _items.Count;

    /// <summary>Reads the element at an index the caller has validated.</summary>
    /// <param name="index">A valid position, from 0 below <see cref="Count"/>.</param>
    /// <returns>The element stored there.</returns>
    public Element Get(int index) => _items.Get(index);

    /// <summary>Replaces the element at an index the caller has validated.</summary>
    /// <param name="index">A valid position, from 0 below <see cref="Count"/>.</param>
    /// <param name="value">The element to store.</param>
    public void Set(int index, Element value) => _items.Set(index, value);

    /// <summary>Appends an element at the end, growing the buffer when it is full.</summary>
    /// <param name="value">The element to append.</param>
    public void Add(Element value) => _items.Add(value);

    /// <summary>Removes the last element; the buffer must hold at least one.</summary>
    public void RemoveLast() => _items.RemoveLast();
}
