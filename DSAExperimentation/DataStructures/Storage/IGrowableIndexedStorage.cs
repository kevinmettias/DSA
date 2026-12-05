namespace DSAExperimentation.DataStructures.Storage;

// The review's storage mechanics (the architecture review of 2026-12-04, its storage discussion) asks
// for the neutral primitives to be extracted selectively, where families genuinely repeat them, not
// as a wholesale decomposition. This is the first such repeat: `DynamicArrayStorage` and `HeapArray`
// both own a growable, indexable buffer with the same four raw operations and the same division of
// labour - the storage does no bounds checking, and the type in front of it validates.
//
// It is internal because both witnesses are: a storage is the array behind a structure, not a library
// surface, and this contract exists to let a structure take its storage as a type argument later
// without inventing the vocabulary then.
/// <summary>A growable buffer's raw operations: append, and read or replace by index, with no checking.</summary>
/// <typeparam name="Element">The element type stored.</typeparam>
internal interface IGrowableIndexedStorage<Element>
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

    /// <summary>Appends an element, growing the buffer when it is full.</summary>
    /// <param name="value">The element to append.</param>
    void Add(Element value);
}
