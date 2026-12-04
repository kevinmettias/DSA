using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The binary-tree fold (ARCHITECTURE 21.4): the tree fold once each node has at most two ordered child
// slots, so a node's result combines its left and right results by name. It is the tier a hand-written
// BinaryTreeNode recursion occupies; its variations say what the two-child algebra computes.
internal sealed record BinaryTreeFold : Concept
{
    public override string Title => "Binary-tree fold";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.RecursiveDecomposition];

    // Each node returns one plus the taller of its two children's results.
    public static Variation HeightMeasure { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Height measure",
        Change = "each node's result is one plus the taller of its two child results, and the root's result is the answer",
    };

    // A subtree that is unbalanced reports a marker instead of its height, which prunes its ancestors.
    public static Variation BalancedVerdict { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Balanced verdict",
        Change = "a subtree reports a marker in place of its height once unbalanced, so its ancestors stop combining",
    };

    // A missing side defers to the side that is present, so the walk may follow a one-child node's long side.
    public static Variation ShortestLeaf { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Shortest leaf",
        Change = "a missing side defers to the side that is present, so a one-child node may be followed down its long side",
    };

    // A side accumulator keeps the best path that bends through a node, which no parent may extend.
    public static Variation BentPathExtremum { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Bent path extremum",
        Change = "each node returns the best gain a parent may extend upward while a side accumulator keeps the best path that bends through it",
    };

    // Each node returns the best path through it beside its height, and the root's best is the answer.
    public static Variation DiameterMeasure { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Diameter measure",
        Change = "each node returns the best path through it beside its height, and the best seen at the root is the answer",
    };
}
