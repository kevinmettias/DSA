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

    // Both children's reports are compared structurally and by value, returning a boolean match
    // that propagates up the pair of trees.
    public static Variation StructuralEquality { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Structural equality",
        Change = "each node compares both children's results and its own value for structural equality, returning a boolean verdict",
    };

    // The fold rewrites the linked structure itself, swapping or splicing children to produce a
    // transformed tree rather than a value.
    public static Variation ShapeRewrite { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Shape rewrite",
        Change = "each node rewrites its child links before returning the transformed subtree, producing a reshaped tree",
    };

    // Each node reports which target values lie in its subtree, and the lowest node whose two
    // sides cover both targets is the branching ancestor.
    public static Variation BranchingAncestor { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Branching ancestor",
        Change = "each node reports which requested targets its subtree contains, and the lowest node whose branches cover both is the ancestor",
    };

    // A top-down state is threaded from root to leaves while a bottom-up summary collects counts or
    // sums over complete root-to-leaf paths.
    public static Variation RootPathSummary { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Root-path summary",
        Change = "a root-to-node state is threaded downward while the fold summarizes complete paths at leaves",
    };

    // Each node returns its subtree's value bounds and order statistic summary, using BST ordering
    // to prune one side or locate a rank.
    public static Variation BstOrderBounds { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "BST order bounds",
        Change = "each node carries its subtree's min/max bounds and order information, pruning one child by BST ordering",
    };

    // The fold groups node values by depth and projects each level to one value or list.
    public static Variation LevelProjection { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Level projection",
        Change = "each node combines its depth with children's level results, projecting values level by level",
    };

    // An in-order stream of a BST yields sorted values, so adjacent differences, modes, merged arrays,
    // and cumulative reversals are projected directly from that ordered traversal.
    public static Variation InOrderProjection { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "In-order projection",
        Change = "the in-order traversal streams keys in sorted order, projecting differences, frequencies, merged arrays, or cumulative sums",
    };

    // The fold rewrites the BST's links or values while descending by key comparison, returning the
    // updated subtree.
    public static Variation BstOrderedRewrite { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "BST ordered rewrite",
        Change = "each node compares its key against target bounds and rewrites itself or attaches the updated subtree from one side",
    };

    // Each node derives its value top-down from its parent's position, so the fold carries a derived
    // value down both children without inspecting the bottom-up results.
    public static Variation TopDownDerivation { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Top-down derivation",
        Change = "each node computes its value from its parent's derived position and propagates it to both children",
    };

    // The tree is rebuilt from traversal sequences by splitting around a root in one order and locating
    // that root in the other, recursing on the two segment halves.
    public static Variation TraversalReconstruction { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Traversal reconstruction",
        Change = "a root chosen from one traversal splits the other into left and right segments, rebuilding both subtrees recursively",
    };

    // The fold writes a tree into a linear encoding and reconstructs the identical tree from that encoding.
    public static Variation SerializationRoundTrip { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Serialization round trip",
        Change = "a traversal with null markers encodes the tree linearly and the same recursion rebuilds the exact tree from the encoding",
    };

    // The traversal carries a set of seen node values and tests each node against the complement of the target.
    public static Variation ComplementLookup { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Complement lookup",
        Change = "each visited node checks whether target minus its value has already been seen while adding its value to the set",
    };

    // Several trees merge into one when each non-root tree's root value matches a leaf of another
    // tree, replacing that leaf; the combined tree is then verified as a single BST.
    public static Variation LeafMergeUnion { get; } = new()
    {
        Concept = typeof(BinaryTreeFold),
        Title = "Leaf-merge union",
        Change = "a tree whose root value matches another tree's leaf replaces that leaf, and the combined structure is validated as one BST",
    };
}
