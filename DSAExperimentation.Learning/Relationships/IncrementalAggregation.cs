using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic;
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
        "DSAExperimentation/Products/Sequences/Aggregates/PrefixSums.cs";

    private const string SegmentTreeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Binary/Segment/SegmentTree.cs";

    private const string FenwickTreeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Fenwick/FenwickTree.cs";

    private const string AcyclicFolder = "DSAExperimentation/Relations/Graphs/Acyclic/";
    private const string MaintainedFoldSource = $"{AcyclicFolder}Folding/Maintenance/MaintainedFold.cs";
    private const string KeepChildTreeSource = $"{AcyclicFolder}Folding/Maintenance/KeepChildTree.cs";
    private const string ComputationGraphSource = $"{AcyclicFolder}ComputationGraph.cs";

    private const string MonoidsFolder = "DSAExperimentation/Operations/Monoids/";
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

        // Results kept over any graph without cycles: one fold asked for again and again, and one of its repairs is a
        // range aggregation over the children of a vertex.
        Relationship.Requires(typeof(MaintainedFold), typeof(DagFold), MaintainedFoldSource),
        Relationship.AlternativeTo(typeof(MaintainedFold), typeof(DagFold), MaintainedFoldSource),
        Relationship.Composes(
            typeof(MaintainedFold),
            typeof(RangeAggregation),
            MaintainedFold.TreeOverChildren,
            KeepChildTreeSource),
        Relationship.Implements(typeof(ComputationGraph<>), typeof(MaintainedFold), ComputationGraphSource),

        // The family's law and its witnesses, in Operations/Monoids and its Groups.
        Relationship.Implements(typeof(Addition<>), typeof(AlgebraicLaw), AdditionSource),
        Relationship.Implements(typeof(BitwiseXor<>), typeof(AlgebraicLaw), BitwiseXorSource),
        Relationship.Implements(typeof(Minimum<>), typeof(AlgebraicLaw), MinimumSource),
        Relationship.Implements(typeof(Maximum<>), typeof(AlgebraicLaw), MaximumSource),
        Relationship.Implements(typeof(DirectProduct<,,,>), typeof(AlgebraicLaw), DirectProductSource),
    ];
}
