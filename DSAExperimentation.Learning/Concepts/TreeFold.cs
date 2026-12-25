using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Learning.Concepts;

// The tree fold (ARCHITECTURE 21.4): combining each node with its children's results once the
// topology's unique ancestry is taken as trusted, so the memo of the DAG fold leaves too. Its
// variations say what the fold's algebra computes - a height, a diameter, or a level-order walk that
// stops at the first leaf. Its library implementation is TreeFold.
internal sealed record TreeFold : Concept
{
    public override string Title => "Tree fold";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.RecursiveDecomposition];

    // The range aggregation record: the tree fold over a full binary tree of a sequence's halves, every
    // node's result kept, so a query or an update folds only the nodes it cannot settle from what a
    // node stores. BinaryCutFold is the fold that stops, and the segment tree's four operations are
    // algebras over it. RangeSumQueryMutableBenchmarks is the evidence: it measures the segment tree's
    // point updates and range sums against rescanning the array.
    public static SpecializationRecord ToRangeAggregation { get; } = new(
        RelationshipEnd.Concept(typeof(TreeFold)),
        RelationshipEnd.Concept(typeof(RangeAggregation)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding.TreeFold)),
                RelationshipEnd.LibraryType(typeof(BinaryCutFold)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(SegmentTree<,>)),
                RelationshipEnd.LibraryType(typeof(SegmentTree<,,>)),
            ]),
        typeof(RangeSumQueryMutableBenchmarks),
        SpecializationKind.Composition);

    // The binary-tree fold as a library rung (program S, S5): arity bound to two positions, the children view
    // and the span algebra eliminated; its evidence is the fold-form experiment, whose slot arm now runs it.
    // SlotTreeFold is TreeFold over the two positions themselves, each a child even where it is empty.
    public static SpecializationRecord ToBinaryTreeFold { get; } = new(
        RelationshipEnd.Concept(typeof(TreeFold)),
        RelationshipEnd.Concept(typeof(BinaryTreeFold)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding.TreeFold))],
            [
                RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding.BinarySlotFold)),
                RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding.SlotTreeFold)),
            ]),
        typeof(DSAExperimentation.Benchmarks.StrategySwaps.BinaryTreeFoldFormBenchmarks),
        SpecializationKind.Refinement);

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

    // Each node returns its subtree size and its number of valid build orders, interleaving
    // child subtrees by the multinomial coefficient (size - 1)! / (s1! × s2! × ...).
    public static Variation SubtreeOrderingCount { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Subtree ordering count",
        Change = "each node returns its subtree size and its number of valid build orders, interleaving child subtrees by a multinomial coefficient",
    };

    // Each node returns its longest valid downward chain and the best valid path in its
    // subtree, counting an edge only when the endpoint labels differ.
    public static Variation LabelFilteredDiameter { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Label-filtered diameter",
        Change = "each node returns its longest label-valid downward chain and best path, combining children only across edges whose labels differ",
    };

    // Each node returns per-digit-mask best subset sums drawn from its subtree, merging
    // child masks without reusing a decimal digit, and the sum of all subtree maxima.
    public static Variation DigitDisjointSubtreeScore { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Digit-disjoint subtree score",
        Change = "each node returns per-digit-mask best subset sums from its subtree and sums every node's maximum across the tree",
    };

    // Each node returns whether its subtree still needs the edge to its parent toggled and
    // which child edges were chosen, resolving bottom-up against the root's remaining parity.
    public static Variation BottomUpParityToggles { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Bottom-up parity toggles",
        Change = "each node returns whether its subtree leaves a parent-facing toggle requirement and which child edges were chosen",
    };

    // A root-to-node XOR is accumulated once in a preorder pass, and subtree queries read the
    // distinct XOR values of the contiguous preorder interval below each node.
    public static Variation RootPathXorProjection { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Root-path XOR projection",
        Change = "each node inherits its parent's root-path XOR combined with its own value, and subtree queries read the distinct XOR values under the node",
    };

    // Node ids encode a complete binary tree by heap indexing, so ancestors and LCA are found by
    // halving ids rather than materializing parent links.
    public static Variation HeapParentIndexWalk { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Heap-parent index walk",
        Change = "a complete tree is implicit in heap-indexed ids, so distances between nodes follow from repeatedly halving ids toward their lowest common ancestor",
    };

    // Each subtree reports the smallest missing value from its set, computed along the ancestor chain
    // that carries value 1's presence boundary.
    public static Variation SubtreeMissingValue { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Subtree missing value",
        Change = "each subtree's smallest missing value is found by walking the ancestor chain where the first missing value's location changes",
    };

    // A full ancestor-descendant pair set is validated as a tree by degree ordering and candidate
    // parent checks, counting how many rooted trees reproduce the relation.
    public static Variation AncestorRelationValidation { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Ancestor relation validation",
        Change = "degrees from the ancestor relation order candidate parents and verify whether zero, one, or two rooted trees realize the pairs",
    };

    // A jump table stores each node's 2^j-th ancestor, so k-th ancestor queries decompose k into
    // binary bits and follow O(log k) jump entries.
    public static Variation BinaryLiftingAncestor { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Binary-lifting ancestor",
        Change = "each node stores its 2^j-th ancestor in a jump table, so k-th ancestor queries follow O(log k) jumps",
    };

    // Repeated doubling defines an implicit full binary tree, and a leaf position is traced
    // backward through its ancestors, accumulating the bit flips along that single root path.
    public static Variation ImplicitDoublingTrace { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Implicit doubling trace",
        Change = "repeated doubling defines an implicit binary expansion tree, so a position's character is read by walking its single ancestor path backward and accumulating flips",
    };

    // Each row surrounds the previous row with a middle separator and its inverted reverse,
    // so a position follows one ancestor path while carrying whether the result is inverted.
    public static Variation ImplicitMirrorBisection { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Implicit mirror bisection",
        Change = "successive rows surround the previous row with a middle bit and its inverted reverse, so a position follows one ancestor path while tracking an inversion flag",
    };

    // A balanced string is parsed into its nested subtrees at balance-zero splits; each child
    // interior is folded recursively and sibling pieces are ordered to maximize the result.
    public static Variation BalancedStringSubtreeRewrite { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Balanced-string subtree rewrite",
        Change = "a balanced string splits into nested child pieces at balance-zero returns, each interior is folded recursively, and sibling pieces are reordered descending",
    };

    // Nested parenthesis scopes form an implicit rooted tree; closing a scope folds its
    // child score into the enclosing scope by doubling an atomic pair or summing siblings.
    public static Variation BalancedScopeFold { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Balanced-scope fold",
        Change = "each parenthesis scope folds its child score into the enclosing scope, scoring an empty pair as one and doubling a nested interior",
    };

    // Bracketed repeat groups form nested scopes; pushing a group captures the enclosing
    // accumulator, and closing the group repeats the inner expansion into that accumulator.
    public static Variation NestedScopeExpansion { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Nested-scope expansion",
        Change = "each bracketed repeat group captures its enclosing accumulator, recursively expands its interior, and appends that result the requested number of times",
    };

    // Fully nested operator groups form an expression tree whose operators combine their
    // evaluated operands as each closing delimiter collapses the innermost subtree.
    public static Variation ExpressionScopeFold { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Expression-scope fold",
        Change = "nested operator groups form an expression tree, so each closing delimiter folds the innermost operator over its already-evaluated operands",
    };

    // Postfix tokens are leaves and operators; each operator combines the two most recent
    // subtree values on the stack, reducing an implicit expression tree bottom-up.
    public static Variation PostfixStackFold { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Postfix stack fold",
        Change = "postfix operands push subtree values and each operator combines the two most recent results, folding the implicit expression tree bottom-up",
    };

    // Nested list expressions evaluate each subexpression against its lexical scope, extending
    // the environment on "let" and resolving names along the parent-scope chain.
    public static Variation LexicalScopeFold { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Lexical-scope fold",
        Change = "nested expressions evaluate against their lexical environment, with let extending the scope chain and atoms resolving names along the parent links",
    };

    // Bracketed substrings form nested scopes whose reversed interiors fold into the enclosing
    // buffer when each closing delimiter is reached.
    public static Variation NestedScopeReversal { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Nested-scope reversal",
        Change = "each bracketed substring is a child scope whose buffer is reversed and folded into its enclosing buffer as the closing delimiter is scanned",
    };

    // A square region splits into four quadrants recursively, with each quadrant's result
    // combined into its parent to merge trees or fill the grid.
    public static Variation QuadrantRecursion { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Quadrant recursion",
        Change = "each square region splits into four recursive quadrants, and the four child results are combined or collapsed into the parent",
    };

    // Nested bracket pairs form an implicit scope tree; a stack of unmatched openers checks
    // that every closing bracket matches the most recently opened one.
    public static Variation NestedScopeValidation { get; } = new()
    {
        Concept = typeof(TreeFold),
        Title = "Nested-scope validation",
        Change = "each closing bracket must match the most recently opened unmatched bracket, so a stack validates the implicit nesting tree in one scan",
    };
}
