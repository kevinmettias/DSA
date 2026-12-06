namespace DSAExperimentation.DataStructures.Sequences;

// Sorting is a distinct domain from Searching, so per ARCHITECTURE.md §5's domain-reuse rule it
// names its own Representation contract rather than reusing Searching.IRandomAccessSequence<Element>
// - domain ownership is the reason. The capability itself is the review's shared refinement: this
// contract is an IMutableRandomAccessSequence with the sorting domain's name, so searching and
// sorting consume one read half and only sorting needs the write half.
//
// Get and Set are both assumed O(1) - MergeSort's O(n log n) claim depends on both, doubled
// relative to the read-only contract's single-Get obligation.
//
// Any implementation must back Get/Set with a reference type, not a value type: a TSequence
// witness is a struct passed by value into every recursive call MergeSort makes, so Set's
// mutation is only visible across those copies if the copied struct still aliases the same
// backing store. A witness wrapping a value-type field directly would compile fine and silently
// drop every Set made through a copy - the law IMutableRandomAccessSequence now states for every
// mutating witness.
/// <summary>
/// A sequence an algorithm can read and overwrite in place by position, each access in constant time.
/// </summary>
public interface IIndexedSequence<Element> : IMutableRandomAccessSequence<Element>
{
}
