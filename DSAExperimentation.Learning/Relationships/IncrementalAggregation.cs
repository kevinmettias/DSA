using DSAExperimentation.Domain.Mathematics.Algebra;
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
        "DSAExperimentation/DataStructures/Sequences/Aggregates/PrefixSums.cs";

    private const string AlgebraFolder = "DSAExperimentation/Domain/Mathematics/Algebra/";
    private const string AdditionSource = $"{AlgebraFolder}Addition.cs";
    private const string BitwiseXorSource = $"{AlgebraFolder}BitwiseXor.cs";
    private const string MinimumSource = $"{AlgebraFolder}Minimum.cs";
    private const string MaximumSource = $"{AlgebraFolder}Maximum.cs";
    private const string DirectProductSource = $"{AlgebraFolder}DirectProduct.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(PrefixDifference), typeof(RangeAggregation), PrefixTotalsSource),
        Relationship.Requires(typeof(RangeAggregation), typeof(AlgebraicLaw), AdditionSource),

        // The family's law and its witnesses, all in Domain/Mathematics/Algebra.
        Relationship.ImplementsDomain(typeof(Addition<>), typeof(AlgebraicLaw), AdditionSource),
        Relationship.ImplementsDomain(typeof(BitwiseXor<>), typeof(AlgebraicLaw), BitwiseXorSource),
        Relationship.ImplementsDomain(typeof(Minimum<>), typeof(AlgebraicLaw), MinimumSource),
        Relationship.ImplementsDomain(typeof(Maximum<>), typeof(AlgebraicLaw), MaximumSource),
        Relationship.ImplementsDomain(typeof(DirectProduct<,,,>), typeof(AlgebraicLaw), DirectProductSource),
    ];
}
