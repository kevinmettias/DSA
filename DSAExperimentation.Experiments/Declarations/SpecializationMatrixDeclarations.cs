using DSAExperimentation.Experiments.Families.Graphs;
using DSAExperimentation.Experiments.Families.OrderedSets;
using DSAExperimentation.Experiments.Families.PriorityQueues;
using DSAExperimentation.Experiments.Families.RangeQueries;
using DSAExperimentation.Experiments.Families.Sequences;
using DSAExperimentation.Experiments.Families.SubstringIndexes;
using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Experiments.Families.Tries;

namespace DSAExperimentation.Experiments.Declarations;

// The representation-by-algorithm specialization matrices (ARCHITECTURE 21.10): the right-to-left
// binary-tree experiment is the worked model, and the major families record their representation
// tiers and algorithm tiers the same way. Each representation relation carries its kind, so a
// representation change that adds no guarantee is not recorded as a refinement; each legal cell
// names its experiment configuration when one exists, and a null experiment records a combination
// the matrix admits but does not yet configure. Findings validates the structural invariants the
// declaration tests and the learning view rely on.
/// <summary>The declared specialization matrices and their structural checks.</summary>
public static class SpecializationMatrixDeclarations
{
    /// <summary>Gets every declared specialization matrix.</summary>
    public static IReadOnlyList<SpecializationMatrix> Matrices { get; } =
    [
        Matrix(
            "BinaryTree",
            "Binary tree",
            [
                Representation("General graph", "an arbitrary graph over vertices and successors"),
                Representation("Validated DAG", "a graph whose acyclicity is checked at construction; descendants may be shared"),
                Representation("Validated tree", "a tree with one root and a unique parent for every other vertex"),
                Representation("Binary tree", "a tree whose vertices have at most two ordered child slots"),
            ],
            [
                Relates(from: "General graph", to: "Validated DAG", kind: SpecializationRelationKind.Refinement, reason: "adds acyclicity, checked once; a vertex may still have several parents", separations: [RefinementSeparations.Cycle]),
                Relates(from: "Validated DAG", to: "Validated tree", kind: SpecializationRelationKind.Refinement, reason: "adds one parent for every vertex but one root, so each is reached by one path", separations: [RefinementSeparations.Diamond, RefinementSeparations.TwoRoots]),
                Relates(from: "Validated tree", to: "Binary tree", kind: SpecializationRelationKind.Refinement, reason: "binds arity to two ordered child slots", separations: [RefinementSeparations.ThreeChildren]),
            ],
            [
                Algorithm("Graph walk", "graph reduction over successors"),
                Algorithm("DAG fold", "memoized fold over a valid DAG"),
                Algorithm("Tree fold", "fold over a unique-ancestry tree"),
                Algorithm("Binary-slot fold", "fold over two ordered child slots"),
            ],
            [
                Cell(representation: "General graph", algorithm: "Graph walk", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "GraphTierOverGraphForm"),
                Cell(representation: "Validated DAG", algorithm: "Graph walk", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "GraphTierOverDagForm"),
                Cell(representation: "Validated DAG", algorithm: "DAG fold", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "DagTierOverDagForm"),
                Cell(representation: "Validated tree", algorithm: "Graph walk", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "GraphTierOverTreeForm"),
                Cell(representation: "Validated tree", algorithm: "DAG fold", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "DagTierOverTreeForm"),
                Cell(representation: "Validated tree", algorithm: "Tree fold", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "TreeTierOverTreeForm"),
                Cell(representation: "Binary tree", algorithm: "Graph walk", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "GraphTierOverDedicatedTree"),
                Cell(representation: "Binary tree", algorithm: "DAG fold", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "DagTierOverDedicatedTree"),
                Cell(representation: "Binary tree", algorithm: "Tree fold", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "TreeTierOverDedicatedTree"),
                Cell(representation: "Binary tree", algorithm: "Binary-slot fold", family: typeof(BinaryTreeRepresentationConfigurations), configuration: "BinaryTierOverDedicatedSlots"),
            ]),

        Matrix(
            "Sequences",
            "Sequences and endpoint facades",
            [
                Representation("General sequence", "indexed read and write over an arbitrary length"),
                Representation("Bounded buffer", "front and back operations with an optional capacity bound"),
                Representation("Deque", "insertion, reading and removal at either endpoint"),
                Representation("Queue", "insertion at the back and removal at the front"),
                Representation("Stack", "insertion, reading and removal at one end in last-in first-out order"),
            ],
            [
                Relates(from: "General sequence", to: "Bounded buffer", kind: SpecializationRelationKind.Refinement, reason: "adds the capacity bound and refuses a push that has no room", separations: [RefinementSeparations.ThirdValue]),
                Relates(from: "Bounded buffer", to: "Deque", kind: SpecializationRelationKind.Representation, reason: "the circular deque derives from the circular buffer and exposes both endpoints"),
                Relates(from: "Deque", to: "Queue", kind: SpecializationRelationKind.Restriction, reason: "gives up insertion at the front and removal at the back, and gains first-in first-out order", separations: [RefinementSeparations.NewestFirst]),
                Relates(from: "Deque", to: "Stack", kind: SpecializationRelationKind.Restriction, reason: "gives up one end, and gains last-in first-out order", separations: [RefinementSeparations.OldestFirst]),
                Relates(from: "Queue", to: "Stack", kind: SpecializationRelationKind.AlternativeImplementation, reason: "two one-ended facades with opposite orders; neither refines the other"),
            ],
            [
                Algorithm("Indexed read/write", "read and write elements by position"),
                Algorithm("Cursor edit", "insert and delete at a movable cursor"),
                Algorithm("Endpoint push/pop", "insert, read and remove at either end"),
                Algorithm("Bounded push", "push at an end with capacity refusal"),
                Algorithm("FIFO enqueue/dequeue", "insert at the back and remove the front"),
                Algorithm("LIFO push/pop", "insert and remove at the top"),
            ],
            [
                Cell(representation: "General sequence", algorithm: "Indexed read/write", family: typeof(MutableSequenceConfigurations), configuration: "OverArray"),
                Cell(representation: "General sequence", algorithm: "Cursor edit", family: typeof(CursorSequenceConfigurations), configuration: "TwoStacks"),
                Cell(representation: "Bounded buffer", algorithm: "Endpoint push/pop", family: typeof(BufferCapacityConfigurations), configuration: "Unbounded"),
                Cell(representation: "Bounded buffer", algorithm: "Bounded push", family: typeof(BufferCapacityConfigurations), configuration: "Bounded"),
                Cell(representation: "Deque", algorithm: "Endpoint push/pop", family: typeof(DequeConfigurations), configuration: "Circular"),
                Cell(representation: "Deque", algorithm: "FIFO enqueue/dequeue", family: typeof(QueueConfigurations), configuration: "DequeAsQueueOverCircular"),
                Cell(representation: "Deque", algorithm: "LIFO push/pop", family: typeof(StackConfigurations), configuration: "DequeAsStackOverCircular"),
                Cell(representation: "Queue", algorithm: "FIFO enqueue/dequeue", family: typeof(QueueConfigurations), configuration: "Circular"),
                Cell(representation: "Stack", algorithm: "LIFO push/pop", family: typeof(StackConfigurations), configuration: "Array"),
            ]),

        Matrix(
            "RootedTree",
            "Rooted trees, complete trees and binary heaps",
            [
                Representation("General rooted tree", "a root with arbitrary children, unique ancestry and acyclicity"),
                Representation("Complete tree", "every level filled before the next and the last level left-filled"),
                Representation("Binary heap", "a complete tree with heap order between every parent and child"),
            ],
            [
                Relates(from: "General rooted tree", to: "Complete tree", kind: SpecializationRelationKind.Refinement, reason: "fills levels left to right and binds the arity to two", separations: [RefinementSeparations.ChainOfThree]),
                Relates(from: "Complete tree", to: "Binary heap", kind: SpecializationRelationKind.Refinement, reason: "adds heap order along the complete tree's parent-child edges", separations: [RefinementSeparations.GreaterParent]),
            ],
            [
                Algorithm("Tree successor enumeration", "walk a rooted tree's successors"),
                Algorithm("Top-down heap walk", "walk a complete tree from the root down"),
                Algorithm("Heap sift", "restore heap order after a push or pop"),
            ],
            [
                Cell(representation: "General rooted tree", algorithm: "Tree successor enumeration", family: typeof(TreeSuccessorContractsConfigurations), configuration: "RootedTree"),
                Cell(representation: "Complete tree", algorithm: "Top-down heap walk", family: typeof(HeapSiftConfigurations), configuration: "GeneralWalk"),
                Cell(representation: "Complete tree", algorithm: "Heap sift", family: typeof(HeapSiftConfigurations), configuration: "ComposedHoleSift"),
                Cell(representation: "Binary heap", algorithm: "Heap sift", family: typeof(HeapSiftConfigurations), configuration: "HandWritten"),
            ]),

        Matrix(
            "SearchTrees",
            "Search trees and balanced variants",
            [
                Representation("General search tree", "a binary search tree whose order, balance and augmentation are open policies"),
                Representation("Binary search tree", "a binary tree whose in-order sequence is sorted"),
                Representation("AVL tree", "a binary search tree kept height-balanced by rotations"),
                Representation("Red-black tree", "a binary search tree kept balanced by colour invariants and rotations"),
                Representation("Treap", "a binary search tree kept balanced by random heap priorities"),
            ],
            [
                Relates(from: "General search tree", to: "Binary search tree", kind: SpecializationRelationKind.Representation, reason: "the dedicated binary search tree fixes the open balance and augmentation policies to none, presenting the composed general tree as its simplest rung"),
                Relates(from: "Binary search tree", to: "AVL tree", kind: SpecializationRelationKind.Refinement, reason: "adds height balance restored by rotations", separations: [RefinementSeparations.AscendingChainAgainstHeightBalance]),
                Relates(from: "Binary search tree", to: "Red-black tree", kind: SpecializationRelationKind.Refinement, reason: "adds the red-black colour invariants restored by rotations", separations: [RefinementSeparations.AscendingChainAgainstColours]),
                Relates(from: "Binary search tree", to: "Treap", kind: SpecializationRelationKind.Refinement, reason: "adds heap priorities restored by rotations", separations: [RefinementSeparations.AscendingChainAgainstPriorities]),
                Relates(from: "AVL tree", to: "Red-black tree", kind: SpecializationRelationKind.AlternativeImplementation, reason: "two balance schemes answering the same ordered-set capability; neither refines the other"),
                Relates(from: "AVL tree", to: "Treap", kind: SpecializationRelationKind.AlternativeImplementation, reason: "height balance and randomized priorities are alternative mechanisms for one guarantee"),
                Relates(from: "Red-black tree", to: "Treap", kind: SpecializationRelationKind.AlternativeImplementation, reason: "colour invariants and randomized priorities are alternative mechanisms for one guarantee"),
            ],
            [
                Algorithm("Ordered set membership and extremes", "insert, remove, test membership and read the least and greatest"),
                Algorithm("Order statistics", "maintain subtree sizes and answer the k-th smallest or a rank"),
            ],
            [
                Cell(representation: "General search tree", algorithm: "Ordered set membership and extremes", family: typeof(OrderedSetConfigurations), configuration: "ComposedUnbalancedTree"),
                Cell(representation: "Binary search tree", algorithm: "Ordered set membership and extremes", family: typeof(OrderedSetConfigurations), configuration: "UnbalancedTree"),
                Cell(representation: "AVL tree", algorithm: "Ordered set membership and extremes", family: typeof(OrderedSetConfigurations), configuration: "AvlTree"),
                Cell(representation: "Red-black tree", algorithm: "Ordered set membership and extremes", family: typeof(OrderedSetConfigurations), configuration: "LeftLeaningRedBlackTree"),
                Cell(representation: "Treap", algorithm: "Ordered set membership and extremes", family: typeof(OrderedSetConfigurations), configuration: "Treap"),
                Cell(representation: "Binary search tree", algorithm: "Order statistics", family: typeof(OrderStatisticSetConfigurations), configuration: "ComposedUnbalanced"),
                Cell(representation: "AVL tree", algorithm: "Order statistics", family: typeof(OrderStatisticSetConfigurations), configuration: "ComposedAvl"),
                Cell(representation: "Red-black tree", algorithm: "Order statistics", family: typeof(OrderStatisticSetConfigurations), configuration: "LeftLeaningRedBlack"),
                Cell(representation: "Treap", algorithm: "Order statistics", family: typeof(OrderStatisticSetConfigurations), configuration: "Treap"),
            ]),

        Matrix(
            "PrefixTries",
            "Labeled transition trees, tries, radix tries and suffix trees",
            [
                Representation("General labeled transition tree", "nodes reached by labeled transitions with no key or prefix contract"),
                Representation("Trie", "keys are root-to-node paths with one edge per letter and a node per prefix"),
                Representation("Radix trie", "single-child paths compressed into edge labels"),
                Representation("Suffix tree", "a radix trie over all suffixes of one fixed text"),
            ],
            [
                Relates(from: "General labeled transition tree", to: "Trie", kind: SpecializationRelationKind.Refinement, reason: "fixes root-to-node paths as keys, one edge per letter and one node per prefix", separations: [RefinementSeparations.PathWithoutAKey]),
                Relates(from: "Trie", to: "Radix trie", kind: SpecializationRelationKind.Representation, reason: "compresses single-child paths into edge labels without changing the key set"),
                Relates(from: "Radix trie", to: "Suffix tree", kind: SpecializationRelationKind.Refinement, reason: "fixes the keys to all suffixes of one text and adds substring and common-prefix queries", separations: [RefinementSeparations.KeyWithoutItsSuffix]),
            ],
            [
                Algorithm("Labeled transition walk", "follow labeled transitions from a start node"),
                Algorithm("Prefix lookup", "set, look up and test prefix presence for string keys"),
                Algorithm("Substring occurrence", "count and enumerate occurrences of a pattern in one text"),
            ],
            [
                Cell(representation: "General labeled transition tree", algorithm: "Labeled transition walk", family: typeof(LabeledTransitionTreeConfigurations), configuration: "GeneralTransitionTree"),
                Cell(representation: "Trie", algorithm: "Labeled transition walk", family: typeof(LabeledTransitionTreeConfigurations), configuration: "PrefixTrie"),
                Cell(representation: "Trie", algorithm: "Prefix lookup", family: typeof(PrefixMapConfigurations), configuration: "TrieOverDenseSlots"),
                Cell(representation: "Radix trie", algorithm: "Prefix lookup", family: typeof(PrefixMapConfigurations), configuration: "RadixTrie"),
                Cell(representation: "Suffix tree", algorithm: "Substring occurrence", family: typeof(SubstringIndexConfigurations), configuration: "CompressedSuffixTree"),
            ]),

        Matrix(
            "SegmentTrees",
            "Hierarchical aggregation, segment trees and lazy segment trees",
            [
                Representation("General hierarchical aggregation", "combine any contiguous range by reading the sequence's elements"),
                Representation("Segment tree", "store every node's partial aggregate over a binary halving of the sequence"),
                Representation("Lazy segment tree", "defer range updates as pending tags composed into the tree"),
            ],
            [
                Relates(from: "General hierarchical aggregation", to: "Segment tree", kind: SpecializationRelationKind.Representation, reason: "stores the partials of a binary halving instead of scanning the range"),
                Relates(from: "Segment tree", to: "Lazy segment tree", kind: SpecializationRelationKind.Composition, reason: "composes the segment tree with a range-update action and pending tags"),
            ],
            [
                Algorithm("Point-add range query", "add to one point and combine any range"),
                Algorithm("Range-add range query", "add to every point of a range and combine any range"),
            ],
            [
                Cell(representation: "General hierarchical aggregation", algorithm: "Point-add range query", family: typeof(PointAddRangeQueryConfigurations), configuration: "PlainArray"),
                Cell(representation: "Segment tree", algorithm: "Point-add range query", family: typeof(PointAddRangeQueryConfigurations), configuration: "AccumulatingSegmentTree"),
                Cell(representation: "Lazy segment tree", algorithm: "Range-add range query", family: typeof(RangeAddRangeQueryConfigurations), configuration: "LazySegment"),
            ]),

        Matrix(
            "FenwickTrees",
            "Prefix accumulation, Fenwick trees and dedicated sum Fenwick trees",
            [
                Representation("General prefix accumulation", "prefix totals over any group, scanned or stored"),
                Representation("Fenwick tree", "low-bit blocks over an arbitrary abelian group"),
                Representation("Sum Fenwick tree", "low-bit blocks storing sums directly for an addition group"),
            ],
            [
                Relates(from: "General prefix accumulation", to: "Fenwick tree", kind: SpecializationRelationKind.Representation, reason: "stores low-bit blocks so a range combines O(log n) blocks instead of scanning prefixes"),
                Relates(from: "Fenwick tree", to: "Sum Fenwick tree", kind: SpecializationRelationKind.Representation, reason: "fixes the algebra to addition and stores sums directly, changing machinery without adding a guarantee"),
            ],
            [
                Algorithm("Static range query", "combine any range of a fixed sequence"),
                Algorithm("Point-add range query", "add to one point and combine any range"),
                Algorithm("Range-add range query", "add to every point of a range and combine any range"),
            ],
            [
                Cell(representation: "General prefix accumulation", algorithm: "Static range query", family: typeof(PrefixAccumulationConfigurations), configuration: "PrefixSums"),
                Cell(representation: "Fenwick tree", algorithm: "Static range query", family: typeof(PrefixAccumulationConfigurations), configuration: "Fenwick"),
                Cell(representation: "Fenwick tree", algorithm: "Point-add range query", family: typeof(PointAddRangeQueryConfigurations), configuration: "Fenwick"),
                Cell(representation: "Fenwick tree", algorithm: "Range-add range query", family: typeof(RangeAddRangeQueryConfigurations), configuration: "RangeFenwick"),
                Cell(representation: "Sum Fenwick tree", algorithm: "Static range query", family: typeof(PrefixAccumulationConfigurations), configuration: "SumFenwick"),
                Cell(representation: "Sum Fenwick tree", algorithm: "Point-add range query", family: typeof(PointAddRangeQueryConfigurations), configuration: "SumFenwick"),
                Cell(representation: "Sum Fenwick tree", algorithm: "Range-add range query", family: typeof(RangeAddRangeQueryConfigurations), configuration: "SumRangeFenwick"),
            ]),
    ];

    /// <summary>Gets the matrix with the given name.</summary>
    /// <param name="name">The matrix's name.</param>
    /// <returns>The matrix.</returns>
    public static SpecializationMatrix MatrixNamed(string name) =>
        Matrices.Single(matrix => string.Equals(matrix.Name, name, StringComparison.Ordinal));

    /// <summary>Checks the matrices against the declared families and configurations.</summary>
    /// <param name="families">Every declared family.</param>
    /// <returns>One finding for each structural defect; empty when the model is consistent.</returns>
    public static IReadOnlyList<string> Findings(IReadOnlyList<DeclaredFamily> families)
    {
        var findings = new List<string>();
        var familyByType = families.ToDictionary(family => family.Declaration);
        var configurationNames = families.ToDictionary(
            family => family.Declaration,
            family => family.Configurations.Select(configuration => configuration.Name).ToHashSet(StringComparer.Ordinal));

        foreach (var duplicate in Matrices.GroupBy(matrix => matrix.Name, StringComparer.Ordinal).Where(group => group.Count() > 1))
        {
            findings.Add($"specialization matrix {duplicate.Key} is declared more than once");
        }

        foreach (var matrix in Matrices)
        {
            CheckMatrix(matrix, familyByType, configurationNames, findings);
        }

        return findings;
    }

    private static void CheckMatrix(
        SpecializationMatrix matrix,
        IReadOnlyDictionary<Type, DeclaredFamily> families,
        IReadOnlyDictionary<Type, HashSet<string>> configurationNames,
        List<string> findings)
    {
        if (string.IsNullOrWhiteSpace(matrix.Title))
        {
            findings.Add($"specialization matrix {matrix.Name} states no title");
        }

        CheckNames(matrix, "representation", matrix.Representations.Select(tier => tier.Name), findings);
        CheckNames(matrix, "algorithm", matrix.Algorithms.Select(tier => tier.Name), findings);

        foreach (var tier in matrix.Representations.Where(tier => string.IsNullOrWhiteSpace(tier.Guarantee)))
        {
            findings.Add($"{matrix.Name} representation {tier.Name} states no guarantee");
        }

        foreach (var tier in matrix.Algorithms.Where(tier => string.IsNullOrWhiteSpace(tier.Operation)))
        {
            findings.Add($"{matrix.Name} algorithm {tier.Name} states no operation");
        }

        var representations = matrix.Representations.Select(tier => tier.Name).ToHashSet(StringComparer.Ordinal);
        var algorithms = matrix.Algorithms.Select(tier => tier.Name).ToHashSet(StringComparer.Ordinal);

        CheckRelations(matrix, representations, findings);
        CheckCells(matrix, representations, algorithms, families, configurationNames, findings);

        var usedRepresentations = matrix.Cells.Select(cell => cell.Representation).ToHashSet(StringComparer.Ordinal);
        var usedAlgorithms = matrix.Cells.Select(cell => cell.Algorithm).ToHashSet(StringComparer.Ordinal);

        foreach (var unused in matrix.Representations.Where(tier => !usedRepresentations.Contains(tier.Name)))
        {
            findings.Add($"{matrix.Name} representation {unused.Name} has no cell");
        }

        foreach (var unused in matrix.Algorithms.Where(tier => !usedAlgorithms.Contains(tier.Name)))
        {
            findings.Add($"{matrix.Name} algorithm {unused.Name} has no cell");
        }
    }

    private static void CheckNames(
        SpecializationMatrix matrix,
        string kind,
        IEnumerable<string> names,
        List<string> findings)
    {
        var values = names.ToList();

        if (values.Count == 0)
        {
            findings.Add($"{matrix.Name} declares no {kind}");
        }

        foreach (var blank in values.Where(string.IsNullOrWhiteSpace))
        {
            findings.Add($"{matrix.Name} declares a {kind} with no name");
        }

        foreach (var duplicate in values.GroupBy(name => name, StringComparer.Ordinal).Where(group => group.Count() > 1))
        {
            findings.Add($"{matrix.Name} declares {kind} {duplicate.Key} more than once");
        }
    }

    private static void CheckRelations(
        SpecializationMatrix matrix,
        IReadOnlySet<string> representations,
        List<string> findings)
    {
        var seen = new HashSet<(string, string)>();

        foreach (var relation in matrix.Relations)
        {
            if (!representations.Contains(relation.From))
            {
                findings.Add($"{matrix.Name} relation names unknown representation {relation.From}");
            }

            if (!representations.Contains(relation.To))
            {
                findings.Add($"{matrix.Name} relation names unknown representation {relation.To}");
            }

            if (string.Equals(relation.From, relation.To, StringComparison.Ordinal))
            {
                findings.Add($"{matrix.Name} relation {relation.From} relates a representation to itself");
            }

            if (!Enum.IsDefined(relation.Kind))
            {
                findings.Add($"{matrix.Name} relation {relation.From} to {relation.To} has unknown kind {relation.Kind}");
            }

            if (string.IsNullOrWhiteSpace(relation.Reason))
            {
                findings.Add($"{matrix.Name} relation {relation.From} to {relation.To} states no reason");
            }

            if (!seen.Add((relation.From, relation.To)))
            {
                findings.Add($"{matrix.Name} declares relation {relation.From} to {relation.To} more than once");
            }

            CheckSeparations(matrix, relation, findings);
        }
    }

    // A refinement or a restriction is strict where an instance shows it, and the other kinds claim nothing of
    // the sort.
    private static void CheckSeparations(
        SpecializationMatrix matrix,
        RepresentationRelation relation,
        List<string> findings)
    {
        var relationName = $"{matrix.Name} relation {relation.From} to {relation.To}";
        var isStrict = relation.Kind is SpecializationRelationKind.Refinement or SpecializationRelationKind.Restriction;

        if (isStrict && relation.Separations.Count == 0)
        {
            findings.Add($"{relationName} is a {relation.Kind} and shows no instance that only the general tier takes");
        }

        if (!isStrict && relation.Separations.Count > 0)
        {
            findings.Add($"{relationName} is a {relation.Kind} and separates its tiers all the same");
        }

        foreach (var separation in relation.Separations)
        {
            if (!separation.GeneralTakes())
            {
                findings.Add($"{relationName} shows {separation.Instance}, which {relation.From} does not take");
            }

            if (separation.SpecializedTakes())
            {
                findings.Add($"{relationName} shows {separation.Instance}, which {relation.To} takes as well");
            }
        }
    }

    private static void CheckCells(
        SpecializationMatrix matrix,
        IReadOnlySet<string> representations,
        IReadOnlySet<string> algorithms,
        IReadOnlyDictionary<Type, DeclaredFamily> families,
        IReadOnlyDictionary<Type, HashSet<string>> configurationNames,
        List<string> findings)
    {
        var seen = new HashSet<(string, string)>();

        if (matrix.Cells.Count == 0)
        {
            findings.Add($"{matrix.Name} declares no cell");
        }

        foreach (var cell in matrix.Cells)
        {
            if (!representations.Contains(cell.Representation))
            {
                findings.Add($"{matrix.Name} cell names unknown representation {cell.Representation}");
            }

            if (!algorithms.Contains(cell.Algorithm))
            {
                findings.Add($"{matrix.Name} cell names unknown algorithm {cell.Algorithm}");
            }

            if (!seen.Add((cell.Representation, cell.Algorithm)))
            {
                findings.Add($"{matrix.Name} declares cell {cell.Representation} x {cell.Algorithm} more than once");
            }

            if (cell.Experiment is not { } experiment)
            {
                continue;
            }

            if (!families.ContainsKey(experiment.Family))
            {
                findings.Add($"{matrix.Name} cell {cell.Representation} x {cell.Algorithm} names undeclared family {experiment.Family.Name}");
                continue;
            }

            if (!configurationNames[experiment.Family].Contains(experiment.Configuration))
            {
                findings.Add($"{matrix.Name} cell {cell.Representation} x {cell.Algorithm} names undeclared configuration {experiment.Family.Name}.{experiment.Configuration}");
            }
        }
    }

    private static SpecializationMatrix Matrix(
        string name,
        string title,
        IReadOnlyList<RepresentationTier> representations,
        IReadOnlyList<RepresentationRelation> relations,
        IReadOnlyList<AlgorithmTier> algorithms,
        IReadOnlyList<MatrixCell> cells) =>
        new(name, title, representations, relations, algorithms, cells);

    private static RepresentationTier Representation(string name, string guarantee) => new(name, guarantee);

    private static RepresentationRelation Relates(
        string from,
        string to,
        SpecializationRelationKind kind,
        string reason,
        params TierSeparation[] separations) =>
        new(from, to, kind, reason, separations);

    private static AlgorithmTier Algorithm(string name, string operation) => new(name, operation);

    private static MatrixCell Cell(string representation, string algorithm, Type family, string configuration) =>
        new(representation, algorithm, new MatrixExperiment(family, configuration));

    private static MatrixCell Cell(string representation, string algorithm) =>
        new(representation, algorithm, null);
}
