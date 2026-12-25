using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Learning.Relationships;

// The incremental-aggregation family's curation (ARCHITECTURE 21.4): the group's prefix difference
// refining the general monoid's range aggregation; range aggregation composing the tree fold through
// its hierarchical-halving (segment-tree) variation only; and the Fenwick and segment trees, which
// both realize range aggregation by different decompositions, stated as alternative implementations.
// The library types that realize each side, and the evidence the specialization rests on, are the
// record on RangeAggregation; this states the concept-to-concept relationships the specialization
// records cannot, since a record pairs implementations while a relationship states the concepts alone.
internal static class IncrementalAggregationRelationships
{
    private const string PrefixTotalsSource =
        "DSAExperimentation/DataStructures/Sequences/Aggregates/PrefixSums.cs";

    private const string SegmentTreeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Binary/Segment/SegmentTree.cs";

    private const string FenwickTreeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Fenwick/FenwickTree.cs";

    private const string MonoidsFolder = "DSAExperimentation/Domain/Mathematics/Algebra/Monoids/";
    private const string GroupsFolder = $"{MonoidsFolder}Groups/";
    private const string AdditionSource = $"{GroupsFolder}Addition.cs";
    private const string BitwiseXorSource = $"{GroupsFolder}BitwiseXor.cs";
    private const string MinimumSource = $"{MonoidsFolder}Minimum.cs";
    private const string MaximumSource = $"{MonoidsFolder}Maximum.cs";
    private const string DirectProductSource = $"{GroupsFolder}DirectProduct.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(PrefixDifference), typeof(RangeAggregation), PrefixTotalsSource),
        Relationship.Composes(
            typeof(RangeAggregation),
            typeof(TreeFold),
            RangeAggregation.HierarchicalHalving,
            SegmentTreeSource),
        Relationship.AlternativeImplementation(typeof(FenwickTree<,>), typeof(SegmentTree<,>), FenwickTreeSource),
        Relationship.Requires(typeof(RangeAggregation), typeof(AlgebraicLaw), AdditionSource),

        // The family's law and its witnesses, in Domain/Mathematics/Algebra/Monoids and its Groups.
        Relationship.ImplementsDomain(typeof(Addition<>), typeof(AlgebraicLaw), AdditionSource),
        Relationship.ImplementsDomain(typeof(BitwiseXor<>), typeof(AlgebraicLaw), BitwiseXorSource),
        Relationship.ImplementsDomain(typeof(Minimum<>), typeof(AlgebraicLaw), MinimumSource),
        Relationship.ImplementsDomain(typeof(Maximum<>), typeof(AlgebraicLaw), MaximumSource),
        Relationship.ImplementsDomain(typeof(DirectProduct<,,,>), typeof(AlgebraicLaw), DirectProductSource),
    ];
}
