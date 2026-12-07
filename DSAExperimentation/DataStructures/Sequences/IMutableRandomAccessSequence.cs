namespace DSAExperimentation.DataStructures.Sequences;

// The architecture review's sequence refinement (2026-12-04; its sequences discussion): a mutable random-access
// sequence is a read-only random-access sequence plus overwrite in place. Stating the read half on
// one contract is what lets searching and sorting consume the same domain-neutral abstraction, and
// sorting names this contract itself: the sorting-domain refinement it once had added no member
// and no law, so it was folded in (owner, 2026-12-06; ARCHITECTURE.md §11.1, §21.9).
//
// Set's aliasing law: a witness must back Get/Set with a reference type.
// A struct witness is copied into every call, so Set's mutation is visible across the copies only
// while they still alias one store; a witness wrapping a value-type field directly would compile
// and silently drop every write made through a copy.
/// <summary>
/// A random-access sequence whose elements can also be overwritten in place, each write in constant time.
/// </summary>
public interface IMutableRandomAccessSequence<Element> : IRandomAccessSequence<Element>
{
    /// <summary>
    /// Overwrites the element at a position in constant time, visibly to every copy of this sequence.
    /// </summary>
    /// <param name="index">The position to overwrite, from 0 through <c>Length - 1</c>.</param>
    /// <param name="value">The element to store there.</param>
    void Set(int index, Element value);
}
