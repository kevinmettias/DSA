using System.Numerics;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Searching;

// The number type's own "less than". A NaN is less than nothing, so one never replaces a number that is known;
// MinHeapOrder asks CompareTo, which puts a NaN before every number.
/// <summary>The order in which the lesser number is better.</summary>
/// <typeparam name="TNumber">The number type.</typeparam>
public readonly struct LesserNumber<TNumber> : IHeapOrder<TNumber>
    where TNumber : IComparisonOperators<TNumber, TNumber, bool>
{
    /// <inheritdoc/>
    public static bool HasPriority(TNumber candidate, TNumber incumbent) => candidate < incumbent;
}
