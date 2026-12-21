using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The binary-tree fold (ARCHITECTURE 21.4): the tree fold once each node has at most two named child
// positions, a mathematical refinement of the general rooted tree rather than a representation choice;
// how those positions are represented is a separate decision. Its variations say what the two-child
// algebra computes, including the product reports for diameter and maximum path sum.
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

    // The product report carries both the best downward gain and the best path anywhere; generalizing the
    // result type keeps the fold pure and leaves a mutable accumulator as an implementation choice.
    public static Variation BentPathExtremum { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Bent path extremum",
        Change = "each node returns a product report of its best downward gain and the best path anywhere in its subtree, so the fold needs no external mutable state",
    };

    // Each node returns the best path through it beside its height, and the root's best is the answer.
    public static Variation DiameterMeasure { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Diameter measure",
        Change = "each node returns the best path through it beside its height, and the best seen at the root is the answer",
    };

    // Each node returns the best total under the include/exclude pair of mutually exclusive choices.
    public static Variation IncludeExcludeOptimum { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Include/exclude optimum",
        Change = "each node returns the best total when it is chosen and when it is not, so adjacent choices stay incompatible",
    };

    // Each node returns its subtree depth and the candidate root containing every deepest
    // leaf, promoting the current node whenever both children tie.
    public static Variation DeepestLeavesSubtree { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Deepest leaves subtree",
        Change = "each node returns its depth and the candidate root containing all deepest leaves, promoting itself on a depth tie",
    };

    // Each node returns whether its subtree is a binary search tree with its min, max, and sum,
    // and the best valid subtree sum seen anywhere beneath it.
    public static Variation BstSubtreeExtremum { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "BST subtree extremum",
        Change = "each node returns whether its subtree is a binary search tree with bounds and sum, and the best valid subtree sum",
    };
}
