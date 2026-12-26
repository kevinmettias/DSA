namespace DSAExperimentation.Learning.Model;

// The systematic invariant-assurance model (ARCHITECTURE §21.7): every structural witness's claim has
// one realization kept apart from the others - construction-preserved when the representation cannot
// express the violation, validated when a check holds for a frozen input, trusted when the caller
// carries the precondition, or inherited when an adapter adds no check of its own - together with the
// basis that realization rests on. The catalog is knowledge-layer metadata, not a new DSA interface;
// the reflection test holds every concrete tier witness to it, and the knowledge export publishes it.
internal enum InvariantRealization
{
    ConstructionPreserved,
    Validated,
    Trusted,
    Inherited,
}

internal sealed record InvariantAssuranceRecord(
    string Witness,
    string Contract,
    InvariantRealization Realization,
    string Basis);

internal static class InvariantAssuranceCatalog
{
    internal static IReadOnlyList<InvariantAssuranceRecord> All { get; } =
    [
        new("BinaryTreeTopology", "tree topology", InvariantRealization.Trusted,
            "BinaryTreeNode's Left and Right are public and settable; the caller's precondition (D15)."),
        new("RootedTreeTopology", "tree topology", InvariantRealization.Trusted,
            "RootedTreeNode.Children is public and mutable; validation lasts only until the first mutation."),
        new("TrieTopology", "tree topology", InvariantRealization.ConstructionPreserved,
            "Nodes are created and attached only by the child store's walk; mutation takes over the promise."),
        new("TrieNodeTopology", "tree topology", InvariantRealization.ConstructionPreserved,
            "The same node store makes every node with one incoming edge; public store mutation is the caller's."),
        new("HeapArraySuccessors", "tree successors", InvariantRealization.ConstructionPreserved,
            "Children 2i+1 and 2i+2 below the captured Count cannot form a cycle or a second parent."),
        new("DaryHeapSuccessors", "tree successors", InvariantRealization.ConstructionPreserved,
            "Children d*i+1..d*i+d below the captured count are index arithmetic."),
        new("SegmentTreeSuccessors", "tree successors", InvariantRealization.ConstructionPreserved,
            "Its layout is computed from the leaf count and descended only by the segment split."),
        new("FenwickQueryTreeSuccessors", "tree successors", InvariantRealization.ConstructionPreserved,
            "Parent steps strictly decrease; the stopping position is never a vertex."),
        new("FenwickUpdateTreeSuccessors", "tree successors", InvariantRealization.ConstructionPreserved,
            "Parent steps strictly increase; positions past the end are the roots."),
        new("FenwickQueryTreeParent", "parent step", InvariantRealization.ConstructionPreserved,
            "Monotone index arithmetic makes acyclicity structural."),
        new("FenwickUpdateTreeParent", "parent step", InvariantRealization.ConstructionPreserved,
            "Monotone index arithmetic makes acyclicity structural."),
        new("HashedTrieSuccessors", "tree successors", InvariantRealization.ConstructionPreserved,
            "Nodes come from the trie's own child store; each has one incoming edge."),
        new("QuadTreeOccurrenceSuccessors", "tree successors", InvariantRealization.ConstructionPreserved,
            "Occurrence identity by path; full-or-none is checked per access."),
        new("QuadTreeSuccessors", "tree successors", InvariantRealization.Trusted,
            "Hand-built QuadTreeNode's full-or-none shape is checked per access, not frozen."),
        new("DagRows", "DAG successors", InvariantRealization.Validated,
            "EditableDag refuses an edit that would close a cycle and leaves the graph as it was."),
        new("DagReaders", "DAG successors", InvariantRealization.Validated,
            "The same edges turned round, and a graph without cycles has none in that direction either."),
        new("BinaryTreeForm", "DAG topology", InvariantRealization.Validated,
            "Validated and copied once into arrays unreachable through its API."),
        new("BinaryTreeFormSuccessors", "DAG successors", InvariantRealization.Validated,
            "Reads the validated, unexposed form arrays."),
        new("BinaryTreeFormTreeSuccessors", "tree successors", InvariantRealization.Validated,
            "Reads the validated, unexposed form arrays."),
        new("BinaryTreeFormDagSuccessors", "DAG successors", InvariantRealization.Validated,
            "Reads the validated, unexposed form arrays."),
        new("ParentArraySuccessors", "tree successors", InvariantRealization.Validated,
            "Validates the array at construction, then builds child tables never exposed for writing."),
        new("BoundedTree", "tree topology", InvariantRealization.Validated,
            "Validated at construction over state with no mutation surface."),
        new("BoundedTreeSuccessors", "tree successors", InvariantRealization.Validated,
            "Reads the validated bounded tree."),
        new("BoundedTreeAsRightToLeftTree", "tree successors", InvariantRealization.Validated,
            "Reads the validated bounded tree in reversed child order."),
        new("BoundedTreeAsRightToLeftBinaryTree", "tree successors", InvariantRealization.Validated,
            "Reads the validated binary bounded tree in reversed child order."),
        new("RightToLeftBinaryTree", "tree successors", InvariantRealization.Validated,
            "Validated at construction over state with no mutation surface."),
        new("PositionalDag", "DAG topology", InvariantRealization.Validated,
            "Validated at construction over state with no mutation surface."),
        new("PositionalDagSuccessors", "DAG successors", InvariantRealization.Validated,
            "Reads the validated positional DAG."),
        new("PositionalForest", "parent step", InvariantRealization.Validated,
            "Finding every vertex's parent is the single-parentage check; the DAG's graph exposes no mutation."),
        new("PositionalGraphAsRightToLeftBinaryTree", "tree successors", InvariantRealization.Validated,
            "Validated tree check over the graph's immutable relation."),
        new("PositionalDagAsRightToLeftBinaryTree", "tree successors", InvariantRealization.Validated,
            "Validated tree check over the DAG's validated relation."),
        new("TermTree", "tree successors", InvariantRealization.ConstructionPreserved,
            "A term's parts are made before it and never change, so no term is inside itself; one object at two places is met twice."),
        new("StaticTreeSuccessors", "tree successors", InvariantRealization.Inherited,
            "Adds no check; carries the wrapped topology's realization."),
        new("StaticDagSuccessors", "DAG successors", InvariantRealization.Inherited,
            "Adds no check; carries the wrapped topology's realization."),
        new("SlotTreeSuccessors", "tree successors", InvariantRealization.Inherited,
            "Adds no check; carries the slots source's realization."),
        new("SlotTreeAsBinaryTree", "tree successors", InvariantRealization.Inherited,
            "Adds no check; carries the slots source's realization."),
        new("SlotTreeAsRightToLeftBinaryTree", "tree successors", InvariantRealization.Inherited,
            "Adds no check; carries the slots source's realization."),
        new("PositionalRightToLeftBinaryTree", "tree successors", InvariantRealization.Inherited,
            "Binds a child order and checks nothing; carries the chain below it, which validated every condition."),
        new("RestrictedPathSuccessors", "DAG successors", InvariantRealization.ConstructionPreserved,
            "Built frozen after one Dijkstra run; every edge strictly decreases Dist."),
        new("WaysSuccessors", "DAG successors", InvariantRealization.ConstructionPreserved,
            "Built frozen after one Dijkstra run; every edge strictly decreases Dist."),
    ];
}
