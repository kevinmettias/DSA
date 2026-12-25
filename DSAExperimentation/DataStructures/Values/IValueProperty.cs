namespace DSAExperimentation.DataStructures.Values;

// A property a value either has or does not, as a static witness (program Y, proof F). It is the general form of
// what SortedRun states about one kind of value: something checked once, after which the check need not be
// repeated.
//
// What it can carry is bounded by its shape. Holds reads the value and nothing else, so a property that depends
// on anything supplied at run time - an order, a tolerance, a budget - is not one of these unless that thing
// travels inside the value. Sortedness under a caller's comparer is exactly such a property, which is why
// SortedRun keeps the comparer beside the elements rather than being a Verified<Element[], Sorted>.
/// <summary>A property that a value of a type either has or does not, decidable from the value alone.</summary>
/// <typeparam name="TValue">The value type the property is about.</typeparam>
public interface IValueProperty<TValue>
{
    /// <summary>What the property claims, in words, for the refusal that reports it.</summary>
    static abstract string Statement { get; }

    /// <summary>Whether the value has the property.</summary>
    /// <param name="value">The value to read.</param>
    /// <returns>Whether it holds.</returns>
    static abstract bool Holds(TValue value);
}
