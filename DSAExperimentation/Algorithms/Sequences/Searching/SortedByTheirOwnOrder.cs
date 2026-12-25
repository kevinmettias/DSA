using DSAExperimentation.DataStructures.Values;

namespace DSAExperimentation.Algorithms.Sequences.Searching;

// Sortedness as a value property, which it can be only for the elements' own order (program Y, proof F): a
// comparer arrives at run time and Holds reads the value alone, so this is as far as the general type reaches.
// The check itself is not written again - it is SortedOrder's, the one place the question is answered.
/// <summary>The property of an array being in its elements' own ascending order.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public readonly struct SortedByTheirOwnOrder<Element> : IValueProperty<Element[]>
    where Element : IComparable<Element>
{
    /// <inheritdoc/>
    public static string Statement => "its elements are in their own ascending order";

    /// <inheritdoc/>
    public static bool Holds(Element[] value) => value is not null && SortedOrder.IsSorted(value, Comparer<Element>.Default);
}
