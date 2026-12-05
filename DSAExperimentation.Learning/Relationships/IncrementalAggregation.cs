using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The incremental-aggregation family's curation (ARCHITECTURE 21.4): the one refinement in it, the
// group's prefix difference refining the general monoid's range aggregation. The library types that
// realize each side, and the evidence the specialization rests on, are the record on
// RangeAggregation; this states the concept-to-concept refinement the specialization records cannot,
// since a record pairs implementations while a relationship states the concepts alone.
internal static class IncrementalAggregationRelationships
{
    private const string PrefixTotalsSource =
        "DSAExperimentation/DataStructures/PrefixSums/PrefixSums.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(PrefixDifference), typeof(RangeAggregation), PrefixTotalsSource),
    ];
}
