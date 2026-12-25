using System.Numerics;

namespace DSAExperimentation.Products.Sequences.Searching;

// The step that every halving search repeats, apart from the question it asks. The question's answers go from no to yes
// once along the range, and the first yes is wanted. The caller asks the question itself, about the middle, so nothing
// here has to know what is searched: a sorted array, a sorted list of suffixes, a count that only rises, or no collection
// at all. For the same reason nothing is looked up at run time, whatever the elements are (ARCHITECTURE 9.6).
//
// Immutable by design: a search assigns the narrowed range, so no copy can silently hold a stale bound.
/// <summary>The candidates that can still be the first yes, or the end when every answer is no.</summary>
/// <typeparam name="Integer">The type the candidates are counted in.</typeparam>
/// <param name="First">The first candidate not yet known to be a no. The answer, once the range is closed.</param>
/// <param name="End">The first candidate known to be a yes, or one past the last.</param>
public readonly record struct SearchRange<Integer>(Integer First, Integer End)
    where Integer : IBinaryInteger<Integer>
{
    /// <summary>Gets whether a candidate is left to ask about.</summary>
    public bool IsOpen => First < End;

    // The width is halved and not the sum of the ends, so this never overflows.
    /// <summary>Gets the candidate whose answer halves the range.</summary>
    public Integer Middle => First + ((End - First) >> 1);

    /// <summary>The range that is left once the middle has answered.</summary>
    /// <param name="middle">The candidate that was asked about.</param>
    /// <param name="isYes">Its answer.</param>
    /// <returns>The candidates before it when it is a yes, and those after it when it is not.</returns>
    public SearchRange<Integer> Narrowed(Integer middle, bool isYes) =>
        isYes ? new(First, middle) : new(middle + Integer.One, End);
}
