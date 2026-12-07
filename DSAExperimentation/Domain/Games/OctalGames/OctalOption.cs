namespace DSAExperimentation.Domain.Games.OctalGames;

// What one take does to one heap: how many counters it takes and the heaps it leaves in the heap's
// place, smaller first, a zero standing for no heap. Taking a whole heap is (take, 0, 0), leaving one
// heap is (take, 0, rest), and splitting is (take, smaller, larger). Since a heap of no counters has
// Grundy number zero, an option is worth the exclusive or of its two sizes' numbers in all three cases.
/// <summary>One take from a heap and the heaps it leaves, smaller first, zero for none.</summary>
/// <param name="Take">How many counters the take removes.</param>
/// <param name="Smaller">The smaller heap left, or zero when the take leaves at most one heap.</param>
/// <param name="Larger">The larger heap left, or zero when the take empties the heap.</param>
public readonly record struct OctalOption(int Take, int Smaller, int Larger);
