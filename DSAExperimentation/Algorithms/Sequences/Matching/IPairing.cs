namespace DSAExperimentation.Algorithms.Sequences.Matching;

// Which two elements of a sequence may be matched, the earlier one given first. It need not be symmetric:
// brackets pair an opener with a later closer and not the reverse, where bases that bond do so either way.
/// <summary>The rule for which two elements of a sequence may be paired, as a static strategy.</summary>
/// <typeparam name="TElement">The sequence's element type.</typeparam>
public interface IPairing<TElement>
{
    /// <summary>Decides whether two elements may be paired.</summary>
    /// <param name="earlier">The element that comes first in the sequence.</param>
    /// <param name="later">The element that comes after it.</param>
    /// <returns>True when the two may be matched.</returns>
    static abstract bool CanPair(TElement earlier, TElement later);
}
