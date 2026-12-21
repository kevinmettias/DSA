using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The range aggregation family's specialization (ARCHITECTURE 21.4): once the monoid has inverses -
// once it is a group - one stored prefix total per position answers every range as the upper total
// combined with the inverse of the lower one. It is the family's prefix configuration, and the record
// on RangeAggregation points here.
internal sealed record PrefixDifference : Concept
{
    public override string Title => "Prefix difference";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.IncrementalAggregation];

    // One running total per position is built once, and a range is the upper total with the lower
    // total inverted out of it: O(1) per query on a sequence that never changes.
    public static Variation PrefixTotals { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Prefix totals",
        Change = "one running total per position is stored once, so every range is the upper total with the lower total inverted out of it",
    };

    // Start and end events are sorted by coordinate and folded into a running prefix sum
    // whose high-water mark is the maximum simultaneous overlap.
    public static Variation EventSweepDeltaTotals { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Event-sweep delta totals",
        Change = "sorted coordinate events are accumulated as a running prefix sum whose high-water mark is the maximum simultaneous overlap",
    };
}
