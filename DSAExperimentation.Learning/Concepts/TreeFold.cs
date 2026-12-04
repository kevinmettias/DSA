using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The tree fold (ARCHITECTURE 21.4): combining each node with its children's results once the
// topology's unique ancestry is taken as trusted, so the memo of the DAG fold leaves too. Its
// variations say what the fold's algebra computes - a height, a diameter, or a level-order walk that
// stops at the first leaf. Its library implementation is TreeFold.
internal sealed record TreeFold : Concept
{
    public override string Title => "Tree fold";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.RecursiveDecomposition];

    // Each node returns one plus its tallest child's result, and the root's result is the answer.
    public static Variation HeightMeasure { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Height measure",
        Change = "each node's result is one plus its tallest child's, and the root's result is the answer",
    };

    // Each node returns a height beside the best path through it, and the root's second part is the answer.
    public static Variation DiameterMeasure { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Diameter measure",
        Change = "each node returns its height beside the best path that ends within its subtree, and the root's second part is the answer",
    };

    // The walk is level order, and the first leaf it reaches ends it.
    public static Variation LevelOrderFirstLeaf { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Level-order first leaf",
        Change = "the walk is breadth-first and ends at the first leaf, so no level below that leaf is visited",
    };
}
