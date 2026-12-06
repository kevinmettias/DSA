namespace DSAExperimentation.DataStructures.Sequences.Arrays;

// The review's storage mechanics (the architecture review of 2026-12-04, its storage discussion) asks
// for the neutral primitives to be extracted selectively, where families genuinely repeat them, not
// as a wholesale decomposition. This is the first such repeat: `DynamicArrayStorage` and `HeapArray`
// both own an indexable buffer with the same raw operations and the same division of labour - the
// buffer does no bounds checking, and the type in front of it validates.
//
// It is public so a structure can take its buffer as a type argument: DaryHeap does, which is what
// lets a heap run over a fixed buffer the caller provides (FixedIndexedBuffer) - storage it can reuse
// across runs as an algorithm's workspace, with no allocation - as readily as over one that grows
// (GrowableIndexedBuffer). Growth is the witness's property, not the contract's: Add appends, and a
// bounded witness refuses to append past its capacity by throwing, so a caller who sized the buffer
// has stated the bound as a precondition.
/// <summary>An indexable buffer that grows and shrinks at its end: read or replace by index, append, remove the last.</summary>
/// <typeparam name="Element">The element type stored.</typeparam>
public interface IIndexedBuffer<Element>
{
    /// <summary>How many elements the buffer holds.</summary>
    int Count { get; }

    /// <summary>Reads the element at an index the caller has validated.</summary>
    /// <param name="index">A valid position, from 0 below <see cref="Count"/>.</param>
    /// <returns>The element stored there.</returns>
    Element Get(int index);

    /// <summary>Replaces the element at an index the caller has validated.</summary>
    /// <param name="index">A valid position, from 0 below <see cref="Count"/>.</param>
    /// <param name="value">The element to store.</param>
    void Set(int index, Element value);

    /// <summary>Appends an element at the end.</summary>
    /// <param name="value">The element to append.</param>
    /// <exception cref="InvalidOperationException">A bounded buffer is already at its capacity.</exception>
    void Add(Element value);

    /// <summary>Removes the last element; the buffer must hold at least one.</summary>
    void RemoveLast();
}
