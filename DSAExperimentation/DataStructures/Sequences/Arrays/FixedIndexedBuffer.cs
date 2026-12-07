namespace DSAExperimentation.DataStructures.Sequences.Arrays;

// The buffer that does not grow: it fills an array the caller provides and allocates nothing after its
// construction - which allocates its one small fill cell, below - so its
// capacity is the array's length and appending past it throws - the bound the caller chose when sizing
// the array. Because the caller owns the array, the same buffer can be emptied and reused across runs:
// a search's frontier or any other algorithm workspace that should cost nothing after the first run.
//
// The fill count lives in a small shared cell, not in the struct, so copies of the buffer share both
// the array and its count. The caller owns the elements' storage; the buffer owns that bookkeeping.
// The default value holds neither and throws on first use.
/// <summary>An indexed buffer over a caller-provided array, holding at most the array's length.</summary>
/// <typeparam name="Element">The element type stored.</typeparam>
public readonly struct FixedIndexedBuffer<Element> : IIndexedBuffer<Element>
{
    private const string FullMessage = "The fixed buffer is at its capacity.";

    private readonly Element[] _items;
    private readonly Fill _fill;

    /// <summary>Creates an empty buffer over an array whose length is its capacity.</summary>
    /// <param name="items">The array to fill; its current contents are ignored and overwritten.</param>
    public FixedIndexedBuffer(Element[] items)
    {
        _items = items;
        _fill = new Fill();
    }

    /// <summary>How many elements the buffer holds.</summary>
    public int Count => _fill.Count;

    /// <summary>The most elements the buffer can hold: the array's length.</summary>
    public int Capacity => _items.Length;

    /// <summary>Reads the element at an index the caller has validated.</summary>
    /// <param name="index">A valid position, from 0 below <see cref="Count"/>.</param>
    /// <returns>The element stored there.</returns>
    public Element Get(int index) => _items[index];

    /// <summary>Replaces the element at an index the caller has validated.</summary>
    /// <param name="index">A valid position, from 0 below <see cref="Count"/>.</param>
    /// <param name="value">The element to store.</param>
    public void Set(int index, Element value) => _items[index] = value;

    /// <summary>Appends an element at the end.</summary>
    /// <param name="value">The element to append.</param>
    /// <exception cref="InvalidOperationException">The buffer is already at its capacity.</exception>
    public void Add(Element value)
    {
        if (_fill.Count == _items.Length)
        {
            throw new InvalidOperationException(FullMessage);
        }

        _items[_fill.Count++] = value;
    }

    /// <summary>Removes the last element; the buffer must hold at least one.</summary>
    public void RemoveLast()
    {
        _fill.Count--;

        // presumption: allow -- the vacated slot is unreachable once Count shrinks past it; clearing it
        // only drops a reference for the GC, not a correctness need.
        _items[_fill.Count] = default!;
    }

    private sealed class Fill
    {
        public int Count { get; set; }
    }
}
