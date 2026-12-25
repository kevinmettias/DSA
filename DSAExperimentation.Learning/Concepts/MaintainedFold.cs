using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Learning.Concepts;

// The maintained fold: the DAG fold over a graph that goes on changing, with its results kept from one question to the
// next. What is folded and how it is kept are stated apart, so one computation can be kept in several ways, and folding
// afresh is the answer every one of them is checked against.
internal sealed record MaintainedFold : Concept
{
    public override string Title => "Maintained fold";

    public override IReadOnlyList<ConceptFamily> Families =>
        [ConceptFamily.DependencyEvaluation, ConceptFamily.IncrementalAggregation];

    // A vertex with many children of which one has changed: the children's results are the leaves of a balanced tree, and
    // one path of it is combined again.
    public static Variation TreeOverChildren { get; } = new()
    {
        Concept = typeof(MaintainedFold),
        Title = "Tree over the children",
        Change = "each vertex keeps a segment tree over its children's results, so one changed child costs the logarithm of their number",
    };

    // Over a complete binary tree with values at the leaves, a change goes up one path and each vertex on it combines two
    // results: that is a segment tree's point update, which needs no parent lists and no order because the places say both.
    // FoldMaintenanceBenchmarks has that tree among its shapes.
    public static SpecializationRecord ToRangeAggregation { get; } = new(
        RelationshipEnd.Concept(typeof(MaintainedFold)),
        RelationshipEnd.Concept(typeof(RangeAggregation)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(MaintainedFold<,,>))],
            [
                RelationshipEnd.LibraryType(typeof(BottomUpSegmentTree<,>)),
                RelationshipEnd.LibraryType(typeof(SegmentTree<,>)),
            ]),
        typeof(FoldMaintenanceBenchmarks),
        SpecializationKind.Refinement);
}
