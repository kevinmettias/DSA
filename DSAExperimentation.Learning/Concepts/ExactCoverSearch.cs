using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The constraint-satisfaction family's specialization (ARCHITECTURE 21.4): the constraints stated as
// a cover - every primary column met exactly once, every secondary column at most once - searched by
// Knuth's Algorithm X over dancing links, where the next choice is the row meeting the sparsest
// uncovered primary column and choosing a row removes every row clashing with it. It refines
// BacktrackingSearch: the constraint check becomes the matrix's cover-and-restore, and the sparsest
// column is the branch bound. Its variations are the two computations a cover question can ask -
// the first cover, or every one.
internal sealed record ExactCoverSearch : Concept
{
    public override string Title => "Exact cover search";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.ConstraintSatisfaction];

    // Stop at the first cover, the answer-a-puzzle shape.
    public static Variation FirstCover { get; } = new()
    {
        Concept = typeof(ExactCoverSearch),
        Title = "First cover",
        Change = "the first cover found is kept and the search stops, which is the one-answer shape",
    };

    // Count or enumerate every cover, the how-many-solutions shape.
    public static Variation EveryCover { get; } = new()
    {
        Concept = typeof(ExactCoverSearch),
        Title = "Every cover",
        Change = "every cover is reported and the search runs to the end, which is the counting and enumeration shape",
    };
}
