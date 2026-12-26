using DSAExperimentation.Learning.Model;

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
}
