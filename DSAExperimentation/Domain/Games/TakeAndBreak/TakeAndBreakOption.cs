using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Games.TakeAndBreak;

// One move from a heap of a take-and-break game: how many counters it takes, and the heaps it leaves,
// smallest first, none when it empties the heap.
/// <summary>One move from a heap: the counters taken and the heaps left.</summary>
/// <param name="Take">How many counters the move takes; zero when it only splits.</param>
/// <param name="HeapsLeft">The sizes of the heaps it leaves, smallest first.</param>
public readonly record struct TakeAndBreakOption(int Take, ImmutableArray<int> HeapsLeft);
