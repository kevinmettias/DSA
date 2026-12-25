namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// What the composed interval tree keeps: the two ends, and the interval's place in the order of arrival. A search tree
// holds each value once, so the arrival number is what lets the same interval be kept twice.
/// <summary>A closed interval and the number of intervals kept before it.</summary>
/// <param name="Start">The interval's first endpoint.</param>
/// <param name="End">The interval's last endpoint, not before <paramref name="Start"/>.</param>
/// <param name="Arrival">How many intervals were kept before this one.</param>
public readonly record struct KeptInterval(int Start, int End, int Arrival);
