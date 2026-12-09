namespace DSAExperimentation.DataStructures.Sequences;

// The BCL list as a mutable random-access sequence (program S; IMutableRandomAccessSequence): what a caller holding a
// List<T> passes without copying it out, every read and write going through the list's own bounds-checked indexer.
// Backed by a reference type, so Set's mutation is visible across every copy of this struct, as the contract's
// aliasing law asks.
/// <summary>A list read and written in place as a mutable random-access sequence.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <param name="items">The list, which every copy shares.</param>
public readonly struct ListIndexedSequence<Element>(List<Element> items) : IMutableRandomAccessSequence<Element>
{
    /// <inheritdoc/>
    public int Length => items.Count;

    /// <inheritdoc/>
    public Element Get(int index) => items[index];

    /// <inheritdoc/>
    public void Set(int index, Element value) => items[index] = value;
}
