using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Experiments.Families.PatternSets;
using DSAExperimentation.Experiments.Families.PriorityQueues;
using DSAExperimentation.Experiments.Families.RangeQueries;
using DSAExperimentation.Experiments.Families.Sequences;
using DSAExperimentation.Experiments.Families.SubstringIndexes;
using DSAExperimentation.Experiments.Families.Traversal;
using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Experiments.Families.Tries;
using DSAExperimentation.Experiments.Families.Windows;

namespace DSAExperimentation.Experiments.Declarations;

// The strategy-dimension declarations (ARCHITECTURE 21.10): implementation templates and the
// realizations their configurations select. The model starts with the binary-tree derivation and
// fold-form families the external review named and the stack and queue families (including the
// dedicated stacks' not-applicable balancing); more families extend it without changing the
// declaration attributes. Findings holds the structural checks the declaration tests run.
/// <summary>The declared implementation templates and configuration dimension selections.</summary>
public static class StrategyDimensionDeclarations
{
    /// <summary>Gets every declared implementation template.</summary>
    public static IReadOnlyList<ImplementationTemplate> Templates { get; } =
    [
        // Right-to-left binary tree construction family.
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "RightToLeftBinaryTree",
            Rung.FullySpecialized,
            "Encodes the tree guarantee, two child slots, right-to-left child order and dedicated storage directly.",
            Bound(StrategyDimension.Identity, "dense integer vertex indices", "dense integer indices"),
            Bound(StrategyDimension.Topology, "the constructor validates slots, unique parent, one root and reachability", "tree"),
            Eliminated(StrategyDimension.Arity, "two child slots are fixed in the left and right arrays; no arity witness remains"),
            Eliminated(StrategyDimension.ChildOrder, "right-to-left order is encoded in the fixed slot layout"),
            Eliminated(StrategyDimension.Storage, "two arrays are owned directly; no storage abstraction remains"),
            NotApplicable(StrategyDimension.Balance, "the tree is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "vertices are dense indices; the constructor finds the root", "root and child slot arrays"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            NotApplicable(StrategyDimension.Workspace, "the only storage is the copied tree arrays"),
            Bound(StrategyDimension.Execution, "construction copies and validates the arrays once", "direct array copy")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "BoundedTree",
            Rung.PartiallyBound,
            "Fixes tree topology and a flattened positions array; arity and child order remain type parameters.",
            Bound(StrategyDimension.Identity, "vertices are dense positions in the flattened array", "dense integer indices"),
            Bound(StrategyDimension.Topology, "the bounded tree checks the tree shape over its positions", "tree"),
            Open(StrategyDimension.Arity, "the degree is an IArity type argument", "two", "d-ary"),
            Open(StrategyDimension.ChildOrder, "the child order is a type argument", "left-before-right", "right-before-left"),
            Bound(StrategyDimension.Storage, "children live in one array indexed by vertex times degree", "flattened positions array"),
            NotApplicable(StrategyDimension.Balance, "the tree is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "a child is read by its position slot", "position slots"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            NotApplicable(StrategyDimension.Workspace, "the positions array is the representation itself"),
            Bound(StrategyDimension.Execution, "construction copies and checks the positions array once", "array copy and validation")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "PositionalDag",
            Rung.Closed,
            "Compresses edges into runs and proves acyclicity with the library's topological sort.",
            Bound(StrategyDimension.Identity, "vertices are dense integer indices", "dense integer indices"),
            Bound(StrategyDimension.Topology, "positional DAG construction proves acyclicity", "acyclic"),
            Open(StrategyDimension.Arity, "the consumer fixes the slot count", "two", "d-ary"),
            Open(StrategyDimension.ChildOrder, "the consumer fixes the child order", "left-before-right", "right-before-left"),
            Bound(StrategyDimension.Storage, "edges are stored as compressed flat runs", "compressed flat edge arrays"),
            NotApplicable(StrategyDimension.Balance, "a DAG is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "successors are read in position order", "position-ordered successors"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            Bound(StrategyDimension.Workspace, "the compressed edge runs are the representation", "compressed edge run arrays"),
            Bound(StrategyDimension.Execution, "construction sorts runs, checks acyclicity and wraps the DAG", "sort runs, topological check and wrappers")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "PositionalGraph",
            Rung.StaticallyComposed,
            "Stores the graph positionally; topology, arity and child order stay open while the representation is bound.",
            Open(StrategyDimension.Identity, "the graph indexes its vertices densely", "dense integer indices"),
            Open(StrategyDimension.Topology, "the consumer may rely on any graph shape it verifies", "general graph", "acyclic", "tree"),
            Open(StrategyDimension.Arity, "the consumer fixes the slot count", "two", "d-ary"),
            Open(StrategyDimension.ChildOrder, "the consumer fixes the child order", "left-before-right", "right-before-left"),
            Bound(StrategyDimension.Storage, "edges are stored positionally as flat arrays", "flat edge arrays"),
            NotApplicable(StrategyDimension.Balance, "a graph is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "successors are read in position order", "position-ordered successors"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            Bound(StrategyDimension.Workspace, "the flat edge arrays are the representation", "flat edge arrays"),
            Bound(StrategyDimension.Execution, "construction sorts positional edges and runs the shape check", "positional edge sort and shape checks")),
        Template(
            typeof(RightToLeftBinaryTreeConstructionConfigurations),
            "BinaryTreeForm",
            Rung.Closed,
            "Validates the neutral binary-tree form once; a slot view encodes the two fixed slots.",
            Bound(StrategyDimension.Identity, "form nodes are dense integer indices", "dense integer node indices"),
            Bound(StrategyDimension.Topology, "the form validates slots, unique parent, root and reachability once", "tree"),
            Bound(StrategyDimension.Arity, "every node owns exactly two slots", "two fixed slots"),
            Open(StrategyDimension.ChildOrder, "the caller reads the two slots in its chosen order", "left-before-right", "right-before-left"),
            Open(StrategyDimension.Storage, "the slot view reads either the form arrays or linked nodes", "form arrays", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the tree is given and construction never rebalances it"),
            Bound(StrategyDimension.Access, "a child is read through its left or right slot", "two slots per node"),
            NotApplicable(StrategyDimension.Algebra, "construction builds a representation and combines no elements"),
            Bound(StrategyDimension.Workspace, "the validated form arrays are the workspace", "form arrays"),
            Bound(StrategyDimension.Execution, "validation runs once, then a slot read reaches the root", "validate once then slot read")),

        // Binary-tree fold-form family.
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "HandWrittenRecursion",
            Rung.FullySpecialized,
            "Hand-written recursion over the node's own left and right fields.",
            Bound(StrategyDimension.Topology, "the recursion assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "the node exposes left and right by name", "two named slots"),
            Bound(StrategyDimension.ChildOrder, "left is folded before right by the field names", "left then right"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children are the node's Left and Right fields", "node fields"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Eliminated(StrategyDimension.Workspace, "no temporary result arrays: the call stack holds recursive results"),
            Bound(StrategyDimension.Execution, "the recursion is written by hand", "hand-written recursion")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "MaterializedProjections",
            Rung.Closed,
            "TreeMetrics' general fold materializes child results into arrays at every node.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Open(StrategyDimension.Arity, "the children view accepts a node's slots", "two slots", "n-ary children"),
            Open(StrategyDimension.ChildOrder, "the source order reaches the fold", "left then right", "right then left"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children arrive through a children view", "children view"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Bound(StrategyDimension.Workspace, "each node materializes child result pairs into arrays", "two arrays per node"),
            Bound(StrategyDimension.Execution, "the general engine materializes projections", "materialized projections")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "ProjectedChildViews",
            Rung.Closed,
            "The general fold reads projected child views in place rather than copying them.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Open(StrategyDimension.Arity, "the children view accepts a node's slots", "two slots", "n-ary children"),
            Open(StrategyDimension.ChildOrder, "the source order reaches the fold", "left then right", "right then left"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "each component reads its half of the child pairs in place", "projected child views"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Bound(StrategyDimension.Workspace, "views over the children's result pairs, no copy per node", "views over children"),
            Bound(StrategyDimension.Execution, "the general engine reads projected views", "projected child views")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "IncrementalCombination",
            Rung.Closed,
            "The general fold accumulates each child result one at a time.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Open(StrategyDimension.Arity, "the children view accepts a node's slots", "two slots", "n-ary children"),
            Open(StrategyDimension.ChildOrder, "the source order reaches the fold", "left then right", "right then left"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children are added one at a time into an accumulator", "incremental child accumulation"),
            Bound(StrategyDimension.Algebra, "the fold computes the height-and-size product", "height-and-size product"),
            Eliminated(StrategyDimension.Workspace, "no per-node child arrays: the accumulator holds the running result"),
            Bound(StrategyDimension.Execution, "the general engine combines incrementally", "incremental combination")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "BinarySlotFold",
            Rung.PartiallySpecialized,
            "Binds arity to two named slots and eliminates the children view and span algebra; representation and algebra stay open.",
            Bound(StrategyDimension.Topology, "the fold assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "two slots are named left and right by IBinaryChildSlots", "two named slots"),
            Bound(StrategyDimension.ChildOrder, "left and right results are combined by name", "left then right"),
            Open(StrategyDimension.Storage, "the slots source reaches linked nodes or value vertices", "linked nodes", "value vertices"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            Open(StrategyDimension.Identity, "the slots source supplies the vertex identity", "node references", "value vertices"),
            Eliminated(StrategyDimension.Access, "the children view is gone: left and right results are named directly"),
            Open(StrategyDimension.Algebra, "any IBinarySlotFoldAlgebra combines the two child results", "height-and-size product", "any binary slot algebra"),
            Eliminated(StrategyDimension.Workspace, "no children view, span or result stack is allocated"),
            Bound(StrategyDimension.Execution, "recursion combines each node's two slot results directly", "recursive slot fold")),
        Template(
            typeof(BinaryTreeFoldFormConfigurations),
            "HandFusedProduct",
            Rung.Closed,
            "A hand-fused recursion computes the height-and-size product without generic algebra machinery.",
            Bound(StrategyDimension.Topology, "the recursion assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "the node exposes left and right by name", "two named slots"),
            Bound(StrategyDimension.ChildOrder, "left is folded before right by the field names", "left then right"),
            Bound(StrategyDimension.Storage, "the tree is linked BinaryTreeNode instances", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given tree"),
            NotApplicable(StrategyDimension.Identity, "the node reference is the identity; no identity strategy varies"),
            Bound(StrategyDimension.Access, "children are the node's Left and Right fields", "node fields"),
            Bound(StrategyDimension.Algebra, "the height-and-size product is hand-fused", "hand-fused height-and-size"),
            Eliminated(StrategyDimension.Workspace, "no temporary result arrays or child views are allocated"),
            Bound(StrategyDimension.Execution, "the recursion is hand-fused for the product", "hand-fused recursion")),

        // Stack family.
        Template(
            typeof(StackConfigurations),
            "Stack",
            Rung.FullySpecialized,
            "A growable array holding the items in LIFO order.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "a growable array owns the items", "dynamic array"),
            NotApplicable(StrategyDimension.Balance, "a stack has no balancing policy; its order is fixed LIFO by its contract"),
            Bound(StrategyDimension.Access, "only the top is reachable", "top only"),
            Bound(StrategyDimension.Workspace, "one growable array is the storage", "one growable array"),
            Bound(StrategyDimension.Execution, "push and pop operate on the array end", "array push and pop")),
        Template(
            typeof(StackConfigurations),
            "LinkedStack",
            Rung.FullySpecialized,
            "A singly linked list holding the items in LIFO order.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one node per item links the stack", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "a stack has no balancing policy; its order is fixed LIFO by its contract"),
            Bound(StrategyDimension.Access, "only the top is reachable", "top only"),
            Bound(StrategyDimension.Workspace, "node links carry the stack", "node links"),
            Bound(StrategyDimension.Execution, "push and pop operate on the head node", "linked push and pop")),
        Template(
            typeof(StackConfigurations),
            "BoundedStack",
            Rung.Closed,
            "A bounded stack over a fixed indexed buffer closed to its capacity.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "a fixed indexed buffer holds the items", "fixed indexed buffer"),
            NotApplicable(StrategyDimension.Balance, "a stack has no balancing policy; its order is fixed LIFO by its contract"),
            Bound(StrategyDimension.Access, "only the top is reachable", "top only"),
            Bound(StrategyDimension.Workspace, "the fixed buffer is the storage", "fixed buffer"),
            Bound(StrategyDimension.Execution, "push and pop operate on the buffer end", "buffer push and pop")),
        Template(
            typeof(StackConfigurations),
            "DequeAsStack",
            Rung.StaticallyComposed,
            "Restricts any deque to its back, forwarding the stack operations and reaching no front operation.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "any deque realization can hold the items", "circular deque", "linked deque", "two-stack deque", "block deque", "shifting deque", "three-stack deque"),
            NotApplicable(StrategyDimension.Balance, "a stack has no balancing policy; its order is fixed LIFO by its contract"),
            Bound(StrategyDimension.Access, "only the top is reachable through the deque's back", "top only"),
            Bound(StrategyDimension.Workspace, "the injected deque owns all storage", "deque storage"),
            Bound(StrategyDimension.Execution, "each stack operation forwards to the deque's back", "forward to deque back")),

        // Queue family.
        Template(
            typeof(QueueConfigurations),
            "Queue",
            Rung.FullySpecialized,
            "A circular array buffer holding the items in FIFO order.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "a circular array buffer owns the items", "circular array buffer"),
            NotApplicable(StrategyDimension.Balance, "a queue has no balancing policy; its order is fixed FIFO by its contract"),
            Bound(StrategyDimension.Access, "only the front and back are reachable", "front and back only"),
            Bound(StrategyDimension.Workspace, "the circular buffer is the storage", "circular buffer"),
            Bound(StrategyDimension.Execution, "enqueue and dequeue operate on the buffer ends", "array enqueue and dequeue")),
        Template(
            typeof(QueueConfigurations),
            "LinkedQueue",
            Rung.FullySpecialized,
            "A linked list holding the items in FIFO order.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one node per item links the queue", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "a queue has no balancing policy; its order is fixed FIFO by its contract"),
            Bound(StrategyDimension.Access, "only the front and back are reachable", "front and back only"),
            Bound(StrategyDimension.Workspace, "head and tail links carry the queue", "node links"),
            Bound(StrategyDimension.Execution, "enqueue and dequeue operate on the list ends", "linked enqueue and dequeue")),
        Template(
            typeof(QueueConfigurations),
            "DequeAsQueue",
            Rung.StaticallyComposed,
            "Restricts any deque to its back for insertion and front for removal, reaching no other deque operation.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "any deque realization can hold the items", "circular deque", "linked deque", "two-stack deque", "block deque", "shifting deque", "three-stack deque"),
            NotApplicable(StrategyDimension.Balance, "a queue has no balancing policy; its order is fixed FIFO by its contract"),
            Bound(StrategyDimension.Access, "only the front and back are reachable through the deque", "front and back only"),
            Bound(StrategyDimension.Workspace, "the injected deque owns all storage", "deque storage"),
            Bound(StrategyDimension.Execution, "enqueue forwards to the deque's back and removal to its front", "forward to deque ends")),
        Template(
            typeof(QueueConfigurations),
            "StackPairQueue",
            Rung.StaticallyComposed,
            "Composes a queue from an inbox and an outbox stack, refilling the outbox when empty.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "each half is an injected stack realization", "array stacks", "linked stacks"),
            NotApplicable(StrategyDimension.Balance, "a queue has no balancing policy; its order is fixed FIFO by its contract"),
            Bound(StrategyDimension.Access, "only the front and back are reachable", "front and back only"),
            Bound(StrategyDimension.Workspace, "the two injected stacks own all storage", "two stacks"),
            Bound(StrategyDimension.Execution, "enqueue pushes the inbox and dequeue refills the outbox", "inbox push and outbox refill")),

        // Deque family.
        Template(
            typeof(DequeConfigurations),
            "CircularDeque",
            Rung.FullySpecialized,
            "A circular array buffer with head and tail indices serving both ends.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one circular array buffer holds the items", "circular array buffer"),
            NotApplicable(StrategyDimension.Balance, "a deque has no balancing policy; both ends are fixed storage positions"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "the circular buffer is the storage", "circular buffer"),
            Bound(StrategyDimension.Execution, "push and pop adjust the head and tail indices by ring arithmetic", "ring buffer indexing")),
        Template(
            typeof(DequeConfigurations),
            "LinkedDeque",
            Rung.FullySpecialized,
            "A doubly linked list with head and tail references serving both ends.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one doubly linked node per item", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "a deque has no balancing policy; both ends are list ends"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "node links carry the deque", "node links"),
            Bound(StrategyDimension.Execution, "push and pop operate on the head or tail node", "linked end operations")),
        Template(
            typeof(DequeConfigurations),
            "TwoStackDeque",
            Rung.Closed,
            "Keeps the front half reversed in one stack and the back half in another, splitting the older half when a side runs out.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "two array stacks hold the halves", "two array stacks"),
            NotApplicable(StrategyDimension.Balance, "no tree balancing policy: the split is storage movement between stacks, not shape balance"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "two arrays hold the halves", "two stacks"),
            Bound(StrategyDimension.Execution, "split the older half onto the empty side when it runs out", "split and move older half")),
        Template(
            typeof(DequeConfigurations),
            "BlockDeque",
            Rung.Closed,
            "A list of fixed-size blocks with block-index arithmetic locating both ends.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "linked blocks of arrays hold the items", "linked blocks of arrays"),
            NotApplicable(StrategyDimension.Balance, "a deque has no balancing policy; block placement is storage, not tree balance"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "blocks of arrays hold the items", "blocks of arrays"),
            Bound(StrategyDimension.Execution, "locate an end by block index and offset", "block index arithmetic")),
        Template(
            typeof(DequeConfigurations),
            "ShiftingDeque",
            Rung.ProblemMinimal,
            "One shifting array whose front operations move elements.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one contiguous shifting array", "single shifting array"),
            NotApplicable(StrategyDimension.Balance, "a deque has no balancing policy; the array simply shifts elements"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "one array is the storage", "one array"),
            Bound(StrategyDimension.Execution, "front push and pop shift the elements", "shift elements on front changes")),
        Template(
            typeof(DequeConfigurations),
            "StackTripleDeque",
            Rung.StaticallyComposed,
            "Keeps the two ends on two stacks and a spare, refilling a side from the spare when it runs out.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "each of the three stacks is an injected realization", "array stacks", "linked stacks", "deque stacks"),
            NotApplicable(StrategyDimension.Balance, "no tree balancing policy: the spare stack refills a side by moving items"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "three injected stacks hold the items", "three stacks"),
            Bound(StrategyDimension.Execution, "refill a side from the spare when it runs out", "split and refill sides")),

        // Bounded deque family.
        Template(
            typeof(BoundedDequeConfigurations),
            "BoundedDeque",
            Rung.Closed,
            "A fixed array of exactly the derived capacity with head and tail indices.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one fixed array of exactly the capacity", "fixed array of capacity"),
            NotApplicable(StrategyDimension.Balance, "a bounded deque has no balancing policy; both ends are fixed buffer positions"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "the fixed array is the storage", "fixed array"),
            Bound(StrategyDimension.Execution, "ring arithmetic over the derived capacity", "ring arithmetic over derived capacity")),
        Template(
            typeof(BoundedDequeConfigurations),
            "CappedDeque",
            Rung.StaticallyComposed,
            "Wraps any deque with a capacity, refusing a push once full and forwarding reads and removals.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "any deque realization can hold the items", "circular deque", "two-stack deque", "block deque", "linked deque", "shifting deque"),
            NotApplicable(StrategyDimension.Balance, "a bounded deque has no balancing policy; the cap only refuses past capacity"),
            Bound(StrategyDimension.Access, "both ends are reachable through the wrapped deque", "both ends"),
            Bound(StrategyDimension.Workspace, "the wrapped deque owns the storage", "wrapped deque storage"),
            Bound(StrategyDimension.Execution, "check the cap then forward the deque operation", "cap check then forward to wrapped deque")),

        // Bounded queue family.
        Template(
            typeof(BoundedQueueConfigurations),
            "BoundedQueue",
            Rung.Closed,
            "A fixed array of exactly the derived capacity with front and tail indices.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one fixed array of exactly the capacity", "fixed array of capacity"),
            NotApplicable(StrategyDimension.Balance, "a bounded queue has no balancing policy; its order is fixed FIFO"),
            Bound(StrategyDimension.Access, "only the front and back are reachable", "front and back only"),
            Bound(StrategyDimension.Workspace, "the fixed array is the storage", "fixed array"),
            Bound(StrategyDimension.Execution, "ring arithmetic over the derived capacity", "ring arithmetic over derived capacity")),
        Template(
            typeof(BoundedQueueConfigurations),
            "BoundedDequeAsBoundedQueue",
            Rung.Closed,
            "Restricts a bounded deque to its back for insertion and its front for removal.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "the bounded deque's fixed array holds the items", "bounded deque fixed array"),
            NotApplicable(StrategyDimension.Balance, "a bounded queue has no balancing policy; its order is fixed FIFO"),
            Bound(StrategyDimension.Access, "only the front and back are reachable", "front and back only"),
            Bound(StrategyDimension.Workspace, "the bounded deque owns the storage", "bounded deque storage"),
            Bound(StrategyDimension.Execution, "forward enqueue to the back and dequeue to the front", "forward to deque ends")),
        Template(
            typeof(BoundedQueueConfigurations),
            "CappedQueue",
            Rung.StaticallyComposed,
            "Wraps any queue with a capacity, refusing an enqueue once full and forwarding reads and removals.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "any queue realization can hold the items", "circular queue", "linked queue", "two-stack deque"),
            NotApplicable(StrategyDimension.Balance, "a bounded queue has no balancing policy; the cap only refuses past capacity"),
            Bound(StrategyDimension.Access, "only the front and back are reachable through the wrapped queue", "front and back only"),
            Bound(StrategyDimension.Workspace, "the wrapped queue owns the storage", "wrapped queue storage"),
            Bound(StrategyDimension.Execution, "check the cap then forward the queue operation", "cap check then forward to wrapped queue")),

        // Heap-sift family.
        Template(
            typeof(HeapSiftConfigurations),
            "HandWrittenSift",
            Rung.FullySpecialized,
            "Heap's hand-written SiftUp and SiftDown over a growable array.",
            Bound(StrategyDimension.Topology, "a complete binary heap by index arithmetic", "binary heap"),
            Bound(StrategyDimension.Arity, "each node has up to two children", "two child slots"),
            Bound(StrategyDimension.Storage, "a growable array buffer holds the heap", "growable array buffer"),
            NotApplicable(StrategyDimension.Balance, "a binary heap's shape is complete by index arithmetic; no balancing policy maintains it"),
            Bound(StrategyDimension.Access, "nodes are read by array index", "array indices"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Eliminated(StrategyDimension.Workspace, "sifting swaps or moves elements within the buffer; no auxiliary storage"),
            Bound(StrategyDimension.Execution, "hand-written swap sift", "hand-written swap sift")),
        Template(
            typeof(HeapSiftConfigurations),
            "GeneralWalkSift",
            Rung.Closed,
            "The general top-down walk reading its child table from the heap-array witness.",
            Bound(StrategyDimension.Topology, "a complete binary heap by index arithmetic", "binary heap"),
            Bound(StrategyDimension.Arity, "each node has up to two children", "two child slots"),
            Bound(StrategyDimension.Storage, "a growable array buffer holds the heap", "growable array buffer"),
            NotApplicable(StrategyDimension.Balance, "a binary heap's shape is complete by index arithmetic; no balancing policy maintains it"),
            Bound(StrategyDimension.Access, "nodes are read by array index", "array indices"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Eliminated(StrategyDimension.Workspace, "the walk tracks indices in place; no auxiliary storage"),
            Bound(StrategyDimension.Execution, "general top-down walk", "general top-down walk")),
        Template(
            typeof(HeapSiftConfigurations),
            "ComposedHeapSift",
            Rung.StaticallyComposed,
            "ComposedHeap closed over binary shape, growable indexed buffer and min order; the maintenance strategy stays open.",
            Bound(StrategyDimension.Topology, "the binary shape fixes a complete index tree", "binary heap"),
            Bound(StrategyDimension.Arity, "the binary shape gives two child slots", "two child slots"),
            Bound(StrategyDimension.Storage, "a growable indexed buffer holds the heap", "growable indexed buffer"),
            NotApplicable(StrategyDimension.Balance, "a binary heap's shape is complete by index arithmetic; no balancing policy maintains it"),
            Bound(StrategyDimension.Access, "nodes are read by indexed buffer position", "indexed buffer"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Eliminated(StrategyDimension.Workspace, "each sift moves within the buffer; no auxiliary collection"),
            Open(StrategyDimension.Execution, "the maintenance strategy is the one changed choice", "swap sift", "hole sift", "bottom-up sift", "general walk sift")),

        // Meld experiment family.
        Template(
            typeof(MeldImplementationConfigurations),
            "PairingMeld",
            Rung.FullySpecialized,
            "The pairing heap's meld links two roots in constant time.",
            Bound(StrategyDimension.Topology, "a heap-ordered rooted tree", "heap-ordered tree"),
            Bound(StrategyDimension.Storage, "one linked node per element", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "a pairing heap keeps no rank or height invariant across melds"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Bound(StrategyDimension.Execution, "link two roots", "link two roots")),
        Template(
            typeof(MeldImplementationConfigurations),
            "LeftistMeld",
            Rung.FullySpecialized,
            "The leftist heap merges right spines by rank.",
            Bound(StrategyDimension.Topology, "a heap-ordered rooted tree", "heap-ordered tree"),
            Bound(StrategyDimension.Storage, "one linked node per element", "linked nodes"),
            Bound(StrategyDimension.Balance, "the leftist rank invariant keeps the right spine logarithmic", "leftist rank"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Bound(StrategyDimension.Execution, "merge right spines by rank", "merge right spines by rank")),
        Template(
            typeof(MeldImplementationConfigurations),
            "SkewMeld",
            Rung.FullySpecialized,
            "The skew heap merges right spines and swaps children without storing rank.",
            Bound(StrategyDimension.Topology, "a heap-ordered rooted tree", "heap-ordered tree"),
            Bound(StrategyDimension.Storage, "one linked node per element", "linked nodes"),
            Eliminated(StrategyDimension.Balance, "no rank is stored; the merge swaps children instead"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Bound(StrategyDimension.Execution, "merge right spines with a swap", "merge right spines with a swap")),
        Template(
            typeof(MeldImplementationConfigurations),
            "RandomizedMeld",
            Rung.FullySpecialized,
            "The randomized meldable heap merges into a child chosen by a coin.",
            Bound(StrategyDimension.Topology, "a heap-ordered rooted tree", "heap-ordered tree"),
            Bound(StrategyDimension.Storage, "one linked node per element", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the random child choice keeps no deterministic balancing invariant"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Bound(StrategyDimension.Execution, "merge into a randomly chosen child", "merge into a random child")),
        Template(
            typeof(MeldImplementationConfigurations),
            "BinomialMeld",
            Rung.FullySpecialized,
            "The binomial heap melds by binary addition over its rank table.",
            Bound(StrategyDimension.Topology, "a forest of binomial trees by degree", "heap-ordered tree"),
            Bound(StrategyDimension.Storage, "one linked node per element", "linked nodes"),
            Bound(StrategyDimension.Balance, "binomial trees are maintained by degree", "binomial rank table"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Bound(StrategyDimension.Execution, "meld by binary addition", "binary addition")),
        Template(
            typeof(MeldImplementationConfigurations),
            "QueueAsMeldable",
            Rung.StaticallyComposed,
            "Makes any priority queue meldable by moving the smaller queue's elements into the larger.",
            Bound(StrategyDimension.Topology, "the underlying queue keeps its heap order", "heap-ordered priority queue"),
            Open(StrategyDimension.Storage, "the injected priority queue realizes the storage", "array heap", "pairing heap linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the underlying queue keeps its shape; meld only moves elements"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Bound(StrategyDimension.Execution, "move the smaller queue's elements into the larger", "move smaller elements")),
        Template(
            typeof(MeldImplementationConfigurations),
            "ScanMeldQueue",
            Rung.ProblemMinimal,
            "An unordered list appended on meld and scanned for release.",
            Bound(StrategyDimension.Topology, "the elements form an unordered list", "unordered list"),
            Bound(StrategyDimension.Storage, "one array list holds the elements", "array list"),
            NotApplicable(StrategyDimension.Balance, "an unordered list has no shape to balance"),
            Bound(StrategyDimension.Algebra, "the min order decides priority", "min order"),
            Eliminated(StrategyDimension.Workspace, "no auxiliary storage: release scans the list"),
            Bound(StrategyDimension.Execution, "append on meld, scan for pop", "append on meld and scan for pop")),

        // Prefix map family.
        Template(
            typeof(PrefixMapConfigurations),
            "Trie",
            Rung.StaticallyComposed,
            "A trie over text keys whose child store and alphabet layout remain open.",
            Bound(StrategyDimension.Identity, "keys are character strings walked from the root", "text keys"),
            Bound(StrategyDimension.Topology, "a tree of prefixes with one node per prefix", "prefix tree"),
            Open(StrategyDimension.ChildOrder, "the child store either orders children or not", "alphabet order", "unordered"),
            Open(StrategyDimension.Storage, "the child store is dense, packed or hashed", "dense slots", "packed slots", "hashed children"),
            NotApplicable(StrategyDimension.Balance, "a trie has no balancing policy; its shape is the keys' prefixes"),
            Bound(StrategyDimension.Access, "a key is reached by a root-to-key walk", "root-to-key walk"),
            Bound(StrategyDimension.Workspace, "nodes and their child stores hold the prefixes", "nodes and child stores"),
            Bound(StrategyDimension.Execution, "walk the key prefix by prefix", "prefix walk")),
        Template(
            typeof(PrefixMapConfigurations),
            "EdgeMap",
            Rung.Closed,
            "A trie whose nodes store outgoing edges in an edge map.",
            Bound(StrategyDimension.Identity, "keys are character strings walked from the root", "text keys"),
            Bound(StrategyDimension.Topology, "a tree of prefixes with one node per prefix", "prefix tree"),
            Bound(StrategyDimension.ChildOrder, "the edge map keeps no child order", "unordered"),
            Bound(StrategyDimension.Storage, "each node maps a letter to its edge in an edge map", "edge map per node"),
            NotApplicable(StrategyDimension.Balance, "a trie has no balancing policy; its shape is the keys' prefixes"),
            Bound(StrategyDimension.Access, "a key is reached by a root-to-key walk", "root-to-key walk"),
            Bound(StrategyDimension.Workspace, "nodes and their edge maps hold the prefixes", "edge map nodes"),
            Bound(StrategyDimension.Execution, "walk the key prefix by prefix", "prefix walk")),
        Template(
            typeof(PrefixMapConfigurations),
            "SortedPrefixMap",
            Rung.ProblemMinimal,
            "Keys are kept sorted and prefix questions are answered by scanning or searching the sorted array.",
            Bound(StrategyDimension.Identity, "keys are character strings", "text keys"),
            Bound(StrategyDimension.Topology, "a sorted sequence of keys has no prefix tree", "sorted key sequence"),
            NotApplicable(StrategyDimension.ChildOrder, "a flat sorted sequence has no child branches"),
            Bound(StrategyDimension.Storage, "one sorted array holds the keys", "sorted array of keys"),
            NotApplicable(StrategyDimension.Balance, "a sorted array has no tree shape to balance"),
            Bound(StrategyDimension.Access, "keys are located by comparing against the sorted array", "sorted array search"),
            Bound(StrategyDimension.Workspace, "the sorted array is the storage", "sorted array"),
            Bound(StrategyDimension.Execution, "search the sorted keys for each prefix query", "search sorted keys")),
        Template(
            typeof(PrefixMapConfigurations),
            "PrefixClosureMap",
            Rung.Closed,
            "Every prefix of every key is stored as its own map entry.",
            Bound(StrategyDimension.Identity, "keys are character strings", "text keys"),
            Bound(StrategyDimension.Topology, "the prefix closure is a flat map, not a tree", "opened prefix closure"),
            NotApplicable(StrategyDimension.ChildOrder, "the flat map has no child order"),
            Bound(StrategyDimension.Storage, "a hash map holds every prefix entry", "hash map of prefixes"),
            NotApplicable(StrategyDimension.Balance, "a flat map keeps no tree shape to balance"),
            Bound(StrategyDimension.Access, "a prefix is a direct map lookup", "direct prefix lookup"),
            Bound(StrategyDimension.Workspace, "one map entry per distinct prefix", "prefix map entries"),
            Bound(StrategyDimension.Execution, "hash lookup of each stored prefix", "hash lookup per prefix")),

        // Max-XOR set family.
        Template(
            typeof(MaxXorSetConfigurations),
            "TwoFieldBitTrie",
            Rung.FullySpecialized,
            "A binary trie over an integer's bits with each node held in two integer fields.",
            Bound(StrategyDimension.Identity, "values are integers seen as bit strings", "integer bit strings"),
            Bound(StrategyDimension.Topology, "a binary trie over the bit positions", "binary bit trie"),
            Bound(StrategyDimension.Arity, "each node has two bit branches", "two bit branches"),
            Bound(StrategyDimension.Storage, "each node is two child index fields", "two int fields per node"),
            NotApplicable(StrategyDimension.Balance, "a bit trie's height is fixed by the integer width; no balancing policy"),
            Bound(StrategyDimension.Access, "a value is reached by bitwise descent", "bitwise descent"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor against the stored set", "maximum xor"),
            Bound(StrategyDimension.Workspace, "the node field arrays are the storage", "node field arrays"),
            Bound(StrategyDimension.Execution, "walk one bit per level, preferring the opposite branch", "bitwise walk")),
        Template(
            typeof(MaxXorSetConfigurations),
            "BitTrieSet",
            Rung.FullySpecialized,
            "The shared BitTrie viewed as a set over indexed node slots.",
            Bound(StrategyDimension.Identity, "values are integers seen as bit strings", "integer bit strings"),
            Bound(StrategyDimension.Topology, "a binary trie over the bit positions", "binary bit trie"),
            Bound(StrategyDimension.Arity, "each node has two bit branches", "two bit branches"),
            Bound(StrategyDimension.Storage, "node children live in indexed slots", "indexed slots"),
            NotApplicable(StrategyDimension.Balance, "a bit trie's height is fixed by the integer width; no balancing policy"),
            Bound(StrategyDimension.Access, "a value is reached by bitwise descent", "bitwise descent"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor against the stored set", "maximum xor"),
            Bound(StrategyDimension.Workspace, "the indexed slot arrays are the storage", "indexed slot array"),
            Bound(StrategyDimension.Execution, "walk one bit per level, preferring the opposite branch", "bitwise walk")),
        Template(
            typeof(MaxXorSetConfigurations),
            "SortedXorSet",
            Rung.Closed,
            "A sorted array of values queried for the maximum xor.",
            Bound(StrategyDimension.Identity, "values are integers", "integer bit strings"),
            Bound(StrategyDimension.Topology, "a sorted sequence of values has no trie", "sorted sequence"),
            NotApplicable(StrategyDimension.Arity, "a sorted sequence has no child branches"),
            Bound(StrategyDimension.Storage, "one sorted array holds the values", "sorted array"),
            NotApplicable(StrategyDimension.Balance, "a sorted array has no tree shape to balance"),
            Bound(StrategyDimension.Access, "values are located by comparing with the sorted order", "sorted array search"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor against the stored set", "maximum xor"),
            Bound(StrategyDimension.Workspace, "the sorted array is the storage", "sorted array"),
            Bound(StrategyDimension.Execution, "search the sorted values per xor query", "sorted search per query")),
        Template(
            typeof(MaxXorSetConfigurations),
            "ScanXorSet",
            Rung.ProblemMinimal,
            "A flat array of inserted values scanned for each maximum-xor query.",
            Bound(StrategyDimension.Identity, "values are integers", "integer bit strings"),
            NotApplicable(StrategyDimension.Topology, "a scanned flat set has no shape"),
            NotApplicable(StrategyDimension.Arity, "a scanned flat set has no child branches"),
            Bound(StrategyDimension.Storage, "one flat array holds the values", "flat array"),
            NotApplicable(StrategyDimension.Balance, "a scanned set has no tree shape to balance"),
            Bound(StrategyDimension.Access, "every value is visited by linear scan", "linear scan"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor against the stored set", "maximum xor"),
            Bound(StrategyDimension.Workspace, "the flat array is the storage", "flat array"),
            Bound(StrategyDimension.Execution, "scan every value per query", "linear scan per query")),

        // XOR multiset family.
        Template(
            typeof(XorMultisetConfigurations),
            "PooledCountedBitTrie",
            Rung.FullySpecialized,
            "A counted binary trie over bit strings whose nodes live in pooled arrays.",
            Bound(StrategyDimension.Identity, "values are integers seen as bit strings", "integer bit strings"),
            Bound(StrategyDimension.Topology, "a binary trie over the bit positions", "binary bit trie"),
            Bound(StrategyDimension.Arity, "each node has two bit branches", "two bit branches"),
            Bound(StrategyDimension.Storage, "node arrays are pooled across the trie", "pooled arrays"),
            NotApplicable(StrategyDimension.Balance, "a bit trie's height is fixed by the integer width; no balancing policy"),
            Bound(StrategyDimension.Access, "a value is reached by bitwise descent", "bitwise descent"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor over counted values", "maximum xor over counts"),
            Bound(StrategyDimension.Workspace, "the pooled node arrays are the storage", "pooled arrays"),
            Bound(StrategyDimension.Execution, "walk one bit per level, preferring the opposite branch", "bitwise walk")),
        Template(
            typeof(XorMultisetConfigurations),
            "CountedBitTrie",
            Rung.FullySpecialized,
            "The shared CountedBitTrie viewed as a multiset over linked nodes.",
            Bound(StrategyDimension.Identity, "values are integers seen as bit strings", "integer bit strings"),
            Bound(StrategyDimension.Topology, "a binary trie over the bit positions", "binary bit trie"),
            Bound(StrategyDimension.Arity, "each node has two bit branches", "two bit branches"),
            Bound(StrategyDimension.Storage, "one linked node per traversed bit path", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "a bit trie's height is fixed by the integer width; no balancing policy"),
            Bound(StrategyDimension.Access, "a value is reached by bitwise descent", "bitwise descent"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor over counted values", "maximum xor over counts"),
            Bound(StrategyDimension.Workspace, "linked nodes hold the trie", "node links"),
            Bound(StrategyDimension.Execution, "walk one bit per level, preferring the opposite branch", "bitwise walk")),
        Template(
            typeof(XorMultisetConfigurations),
            "SortedXorMultiset",
            Rung.Closed,
            "A sorted array of values with multiplicities queried for the maximum xor.",
            Bound(StrategyDimension.Identity, "values are integers", "integer bit strings"),
            Bound(StrategyDimension.Topology, "a sorted sequence of values has no trie", "sorted sequence"),
            NotApplicable(StrategyDimension.Arity, "a sorted sequence has no child branches"),
            Bound(StrategyDimension.Storage, "one sorted array holds the values with counts", "sorted array"),
            NotApplicable(StrategyDimension.Balance, "a sorted array has no tree shape to balance"),
            Bound(StrategyDimension.Access, "values are located by comparing with the sorted order", "sorted array search"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor over counted values", "maximum xor over counts"),
            Bound(StrategyDimension.Workspace, "the sorted array is the storage", "sorted array"),
            Bound(StrategyDimension.Execution, "search the sorted values per xor query", "sorted search per query")),
        Template(
            typeof(XorMultisetConfigurations),
            "ScanXorMultiset",
            Rung.ProblemMinimal,
            "A flat scanned list of counted values.",
            Bound(StrategyDimension.Identity, "values are integers", "integer bit strings"),
            NotApplicable(StrategyDimension.Topology, "a scanned list has no shape"),
            NotApplicable(StrategyDimension.Arity, "a scanned list has no child branches"),
            Bound(StrategyDimension.Storage, "one flat list holds the values with counts", "flat list"),
            NotApplicable(StrategyDimension.Balance, "a scanned list has no tree shape to balance"),
            Bound(StrategyDimension.Access, "every value is visited by linear scan", "linear scan"),
            Bound(StrategyDimension.Algebra, "queries maximize bitwise xor over counted values", "maximum xor over counts"),
            Bound(StrategyDimension.Workspace, "the flat list is the storage", "flat list"),
            Bound(StrategyDimension.Execution, "scan every value per query", "linear scan per query")),

        // Tree-fold evaluation family.
        Template(
            typeof(TreeFoldEvaluationConfigurations),
            "TreeFoldEvaluation",
            Rung.StaticallyComposed,
            "Evaluates a tree fold recursively or with an explicit frame stack, holding the tree and algebra fixed.",
            Bound(StrategyDimension.Topology, "the evaluation assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "the linked node exposes two named child slots", "two child slots"),
            Bound(StrategyDimension.Storage, "the tree is linked nodes", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the evaluation never restructures the given tree"),
            Open(StrategyDimension.Workspace, "the evaluation keeps its pending work on the call stack or an explicit frame stack", "call stack", "explicit frame stack"),
            Open(StrategyDimension.Execution, "evaluation is recursive or iterative", "recursive fold", "iterative fold"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra")),

        // Fold-tier family.
        Template(
            typeof(FoldTierConfigurations),
            "TreeFoldTier",
            Rung.FullySpecialized,
            "Tree-tier fold trusts unique ancestry and keeps no memo or guard.",
            Bound(StrategyDimension.Topology, "the topology promise is a tree with unique ancestry", "tree"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology's children view", "children view"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra"),
            Eliminated(StrategyDimension.Workspace, "no memo of completed results and no in-progress guard"),
            Bound(StrategyDimension.Execution, "recursive fold over the given topology", "recursive fold")),
        Template(
            typeof(FoldTierConfigurations),
            "DagFoldTier",
            Rung.Closed,
            "DAG-tier fold keeps a memo of completed results and drops cycle detection.",
            Bound(StrategyDimension.Topology, "the topology promise is acyclic", "acyclic"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology's children view", "children view"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra"),
            Bound(StrategyDimension.Workspace, "a memo holds each completed result once", "memo of completed results"),
            Bound(StrategyDimension.Execution, "recursive memoized fold", "recursive memoized fold")),
        Template(
            typeof(FoldTierConfigurations),
            "GraphFoldTier",
            Rung.Closed,
            "Graph-tier fold keeps both a result memo and an in-progress guard against cycles.",
            Bound(StrategyDimension.Topology, "the topology may be any graph and may hold cycles", "general graph"),
            NotApplicable(StrategyDimension.Balance, "the fold never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology's children view", "children view"),
            Bound(StrategyDimension.Algebra, "the configured fold algebra combines children", "configured fold algebra"),
            Bound(StrategyDimension.Workspace, "a memo holds results and an in-progress set guards cycles", "memo and in-progress cycle guard"),
            Bound(StrategyDimension.Execution, "checked recursive fold", "checked recursive fold")),

        // Array tree-walk family.
        Template(
            typeof(ArrayTreeWalkConfigurations),
            "ClassNodeWalk",
            Rung.FullySpecialized,
            "Walks a linked-node tree through its child fields.",
            Bound(StrategyDimension.Topology, "the walk assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "each node exposes two named slots", "two slots"),
            Bound(StrategyDimension.Storage, "the tree is linked nodes", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given tree"),
            Bound(StrategyDimension.Access, "children are the node's fields", "node fields"),
            Bound(StrategyDimension.Algebra, "the walk counts visited nodes", "count walk"),
            Bound(StrategyDimension.Execution, "recursive tree walk", "recursive walk")),
        Template(
            typeof(ArrayTreeWalkConfigurations),
            "ArrayIndexWalk",
            Rung.Closed,
            "Walks the same tree through an array-indexed witness.",
            Bound(StrategyDimension.Topology, "the walk assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "each node exposes two named slots", "two slots"),
            Bound(StrategyDimension.Storage, "the tree is stored in arrays indexed by node", "indexed array"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given tree"),
            Bound(StrategyDimension.Access, "children are array indices", "array indices"),
            Bound(StrategyDimension.Algebra, "the walk counts visited nodes", "count walk"),
            Bound(StrategyDimension.Execution, "recursive tree walk", "recursive walk")),

        // Visit-guard family.
        Template(
            typeof(VisitGuardConfigurations),
            "UnguardedWalk",
            Rung.FullySpecialized,
            "Walks a tree with no visited guard, relying on unique ancestry.",
            Bound(StrategyDimension.Topology, "the topology promise is a tree with unique ancestry", "tree"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology", "children view"),
            Bound(StrategyDimension.Algebra, "the walk computes its configured reduction", "configured walk algebra"),
            Eliminated(StrategyDimension.Workspace, "no visited guard is kept"),
            Bound(StrategyDimension.Execution, "recursive walk", "recursive walk")),
        Template(
            typeof(VisitGuardConfigurations),
            "TrackedWalk",
            Rung.Closed,
            "Walks any graph carrying a visited guard.",
            Bound(StrategyDimension.Topology, "the topology may be any graph", "general graph"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given topology"),
            Bound(StrategyDimension.Access, "children arrive through the topology", "children view"),
            Bound(StrategyDimension.Algebra, "the walk computes its configured reduction", "configured walk algebra"),
            Bound(StrategyDimension.Workspace, "a visited guard tracks expanded vertices", "visited guard set"),
            Bound(StrategyDimension.Execution, "guarded walk", "guarded walk")),

        // Reduce-order family.
        Template(
            typeof(ReduceOrderConfigurations),
            "ReduceOrder",
            Rung.StaticallyComposed,
            "Runs one reduce algebra over a graph under a traversal frontier order.",
            Bound(StrategyDimension.Topology, "the reduce accepts any graph topology", "general graph"),
            NotApplicable(StrategyDimension.Balance, "a traversal frontier has no balancing policy"),
            Open(StrategyDimension.Access, "the frontier decides which discovered node is read next", "queue frontier", "stack frontier"),
            Bound(StrategyDimension.Algebra, "the configured reduce algebra threads state through the walk", "configured reduce algebra"),
            Open(StrategyDimension.Workspace, "the frontier is a queue or a stack", "queue", "stack"),
            Open(StrategyDimension.Execution, "nodes are expanded breadth-first or depth-first", "breadth-first reduce order", "depth-first reduce order")),

        // Sliding-window aggregate family.
        Template(
            typeof(WindowAggregateConfigurations),
            "MonotonicDeque",
            Rung.FullySpecialized,
            "A monotonic deque keeps the window maximum by evicting dominated keys from its ends.",
            Bound(StrategyDimension.Topology, "the window is a contiguous linear sequence", "linear window"),
            NotApplicable(StrategyDimension.Arity, "a linear window has no branching arity"),
            Bound(StrategyDimension.Storage, "an unbounded circular buffer holds the keys", "unbounded circular buffer"),
            NotApplicable(StrategyDimension.Balance, "window order is maintained by monotonic comparison, not tree balancing"),
            Bound(StrategyDimension.Access, "both ends of the deque are used", "both window ends"),
            Bound(StrategyDimension.Algebra, "the maximum monoid combines window values", "maximum monoid"),
            Bound(StrategyDimension.Execution, "compare and evict dominated keys", "monotonic comparison and eviction")),
        Template(
            typeof(WindowAggregateConfigurations),
            "TwoStackWindow",
            Rung.Closed,
            "Two stacks of running maxima answer the maximum of the current window.",
            Bound(StrategyDimension.Topology, "the window is a contiguous linear sequence", "linear window"),
            NotApplicable(StrategyDimension.Arity, "a linear window has no branching arity"),
            Bound(StrategyDimension.Storage, "two entry stacks hold the window halves", "two stacks"),
            NotApplicable(StrategyDimension.Balance, "window order is maintained by stack transfer, not tree balancing"),
            Bound(StrategyDimension.Access, "both ends of the window are used", "both window ends"),
            Bound(StrategyDimension.Algebra, "the maximum monoid combines window values", "maximum monoid"),
            Bound(StrategyDimension.Workspace, "two stacks of running maxima hold the window", "two entry stacks"),
            Bound(StrategyDimension.Execution, "combine running maxima from two stacks", "two-stack running maximum")),
        Template(
            typeof(WindowAggregateConfigurations),
            "HeapWindow",
            Rung.Closed,
            "A max-heap with lazy deletion answers the maximum while expired keys are skipped.",
            Bound(StrategyDimension.Topology, "the window is a contiguous linear sequence", "linear window"),
            NotApplicable(StrategyDimension.Arity, "a linear window has no branching arity"),
            Bound(StrategyDimension.Storage, "a growable max-heap array holds the keys", "max-heap array"),
            NotApplicable(StrategyDimension.Balance, "heap order is maintained by sifting, not by a balancing policy"),
            Bound(StrategyDimension.Access, "the heap top and window frontier are read", "heap top and front pointer"),
            Bound(StrategyDimension.Algebra, "the maximum monoid combines window values", "maximum monoid"),
            Bound(StrategyDimension.Workspace, "the heap and position frontier hold the window", "heap and position frontier"),
            Bound(StrategyDimension.Execution, "lazy deletion from the heap top", "lazy deletion heap")),
        Template(
            typeof(WindowAggregateConfigurations),
            "ScanWindow",
            Rung.ProblemMinimal,
            "Scans every key currently inside the window.",
            Bound(StrategyDimension.Topology, "the window is a contiguous linear sequence", "linear window"),
            NotApplicable(StrategyDimension.Arity, "a linear window has no branching arity"),
            Bound(StrategyDimension.Storage, "the input sequence window is read in place", "input sequence window"),
            NotApplicable(StrategyDimension.Balance, "a scan keeps no structure to balance"),
            Bound(StrategyDimension.Access, "every key in the window is visited", "every key in window"),
            Bound(StrategyDimension.Algebra, "the maximum monoid combines window values", "maximum monoid"),
            Eliminated(StrategyDimension.Workspace, "no auxiliary storage: the window is scanned in place"),
            Bound(StrategyDimension.Execution, "scan every key", "scan every key")),
        Template(
            typeof(WindowAggregateConfigurations),
            "BoundedMonotonicWindow",
            Rung.StaticallyComposed,
            "Runs compare-and-evict over an injected bounded deque storage.",
            Bound(StrategyDimension.Topology, "the window is a contiguous linear sequence", "linear window"),
            NotApplicable(StrategyDimension.Arity, "a linear window has no branching arity"),
            Open(StrategyDimension.Storage, "any bounded deque realization can hold the compare-and-evict keys", "bounded deque", "capped circular deque", "capped linked deque", "capped stack-triple deque"),
            NotApplicable(StrategyDimension.Balance, "window order is maintained by monotonic comparison, not tree balancing"),
            Bound(StrategyDimension.Access, "both ends of the bounded storage are used", "both window ends"),
            Bound(StrategyDimension.Algebra, "the maximum monoid combines window values", "maximum monoid"),
            Bound(StrategyDimension.Workspace, "the injected bounded deque holds the keys", "bounded storage deque"),
            Bound(StrategyDimension.Execution, "compare and evict over bounded storage", "compare and evict over bounded storage")),

        // Range-add range-query family.
        Template(
            typeof(RangeAddRangeQueryConfigurations),
            "RangeFenwick",
            Rung.FullySpecialized,
            "Two Fenwick arrays over the sequence's difference transform answer range sums under range adds.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Bound(StrategyDimension.Storage, "two Fenwick arrays hold the difference coefficients", "two fenwick arrays"),
            NotApplicable(StrategyDimension.Balance, "Fenwick index arithmetic is fixed; no balancing policy"),
            Bound(StrategyDimension.Access, "a range is read at its two endpoints", "range endpoints"),
            Bound(StrategyDimension.Algebra, "addition with inverses supports the difference transform", "addition group with difference"),
            Bound(StrategyDimension.Workspace, "the two Fenwick arrays are the storage", "two fenwick arrays"),
            Bound(StrategyDimension.Execution, "range update as difference points and prefix sums at the endpoints", "difference prefix queries")),
        Template(
            typeof(RangeAddRangeQueryConfigurations),
            "LazySumSegmentTree",
            Rung.FullySpecialized,
            "A segment tree with sum aggregates and lazy propagation over range additions.",
            Bound(StrategyDimension.Topology, "a complete binary segment tree over the sequence", "binary segment tree"),
            Bound(StrategyDimension.Storage, "a segment tree array with lazy tags", "segment tree array with lazy tags"),
            NotApplicable(StrategyDimension.Balance, "a segment tree's shape is fixed by index arithmetic; no balancing policy"),
            Bound(StrategyDimension.Access, "a range is read at its two endpoints", "range endpoints"),
            Bound(StrategyDimension.Algebra, "addition monoid with a lazy range addition tag", "addition monoid"),
            Bound(StrategyDimension.Workspace, "the tree and its lazy tags are the storage", "tree and lazy tags"),
            Bound(StrategyDimension.Execution, "propagate lazy tags and combine segment sums", "lazy propagation updates")),
        Template(
            typeof(RangeAddRangeQueryConfigurations),
            "DifferenceTrees",
            Rung.StaticallyComposed,
            "A pair of difference trees answers range sums after range additions; the backing range structure stays open.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Open(StrategyDimension.Storage, "the difference pair can be backed by a Fenwick tree, sum Fenwick tree or sqrt blocks", "fenwick trees", "sum fenwick trees", "sqrt blocks"),
            NotApplicable(StrategyDimension.Balance, "the backing structure's shape is fixed by its own representation; no balancing policy"),
            Bound(StrategyDimension.Access, "a range is read at its two endpoints", "range endpoints"),
            Bound(StrategyDimension.Algebra, "addition with inverses supports the difference transform", "addition group with difference"),
            Bound(StrategyDimension.Workspace, "two backing structures hold the difference coefficients", "pair of backing structures"),
            Bound(StrategyDimension.Execution, "range update as difference points and prefix queries", "difference prefix queries")),
        Template(
            typeof(RangeAddRangeQueryConfigurations),
            "SumRangeFenwick",
            Rung.FullySpecialized,
            "A specialised two-prefix Fenwick representation for range addition and range sum.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Bound(StrategyDimension.Storage, "two specialised prefix arrays hold the transform", "two specialised prefix arrays"),
            NotApplicable(StrategyDimension.Balance, "Fenwick index arithmetic is fixed; no balancing policy"),
            Bound(StrategyDimension.Access, "a range is read at its two endpoints", "range endpoints"),
            Bound(StrategyDimension.Algebra, "addition with inverses supports the difference transform", "addition group with difference"),
            Bound(StrategyDimension.Workspace, "the two prefix arrays are the storage", "two specialised prefix arrays"),
            Bound(StrategyDimension.Execution, "range update and range sum by low-bit prefix walks", "difference prefix queries")),
        Template(
            typeof(RangeAddRangeQueryConfigurations),
            "RangeAddArray",
            Rung.ProblemMinimal,
            "A plain array writing every element of an added range.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Bound(StrategyDimension.Storage, "one plain array holds the values", "plain array"),
            NotApplicable(StrategyDimension.Balance, "a plain array has no structure to balance"),
            Bound(StrategyDimension.Access, "a range is read at its two endpoints", "range endpoints"),
            Bound(StrategyDimension.Algebra, "addition accumulates each element", "addition"),
            Bound(StrategyDimension.Workspace, "the plain array is the storage", "plain array"),
            Bound(StrategyDimension.Execution, "write every element of the range", "write each element of the range")),

        // Point-add range-query family.
        Template(
            typeof(PointAddRangeQueryConfigurations),
            "FenwickTree",
            Rung.FullySpecialized,
            "A Fenwick tree over the sequence answers prefix sums under point additions.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Bound(StrategyDimension.Storage, "one Fenwick array holds block sums", "fenwick array"),
            NotApplicable(StrategyDimension.Balance, "Fenwick index arithmetic is fixed; no balancing policy"),
            Bound(StrategyDimension.Access, "a point update and prefix range endpoints are read", "index and prefix"),
            Bound(StrategyDimension.Algebra, "addition monoid combines the blocks", "addition monoid"),
            Bound(StrategyDimension.Workspace, "the Fenwick array is the storage", "fenwick array"),
            Bound(StrategyDimension.Execution, "low-bit prefix update and query", "low-bit prefix update and query")),
        Template(
            typeof(PointAddRangeQueryConfigurations),
            "SumFenwickTree",
            Rung.FullySpecialized,
            "A specialised sum Fenwick representation over the sequence.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Bound(StrategyDimension.Storage, "one specialised sum prefix array holds the tree", "specialised fenwick array"),
            NotApplicable(StrategyDimension.Balance, "Fenwick index arithmetic is fixed; no balancing policy"),
            Bound(StrategyDimension.Access, "a point update and prefix range endpoints are read", "index and prefix"),
            Bound(StrategyDimension.Algebra, "addition combines the blocks", "addition"),
            Bound(StrategyDimension.Workspace, "the specialised Fenwick array is the storage", "specialised fenwick array"),
            Bound(StrategyDimension.Execution, "low-bit prefix update and query", "low-bit prefix update and query")),
        Template(
            typeof(PointAddRangeQueryConfigurations),
            "PointAssignAsPointAdd",
            Rung.StaticallyComposed,
            "Answers point updates as point additions over an accumulating segment structure.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Open(StrategyDimension.Storage, "the accumulating tree can be a recursive segment tree, sum segment tree or bottom-up tree", "segment tree", "sum segment tree", "bottom-up segment tree"),
            NotApplicable(StrategyDimension.Balance, "the accumulating tree's shape is fixed by index arithmetic; no balancing policy"),
            Bound(StrategyDimension.Access, "a point update and prefix range endpoints are read", "index and range"),
            Bound(StrategyDimension.Algebra, "addition combines the stored partial aggregates", "addition"),
            Bound(StrategyDimension.Workspace, "the backing tree is the storage", "backing tree"),
            Bound(StrategyDimension.Execution, "point assign as a point add through the accumulating tree", "point assign as point add")),
        Template(
            typeof(PointAddRangeQueryConfigurations),
            "SqrtBlocks",
            Rung.ProblemMinimal,
            "Splits the sequence into blocks with per-block sums and edge scans.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Bound(StrategyDimension.Storage, "the values and block sums form sqrt-decomposed blocks", "sqrt-decomposed blocks"),
            NotApplicable(StrategyDimension.Balance, "blocks are fixed-size ranges; no balancing policy"),
            Bound(StrategyDimension.Access, "a point update and prefix range endpoints are read", "index and range"),
            Bound(StrategyDimension.Algebra, "addition combines the block sums", "addition"),
            Bound(StrategyDimension.Workspace, "the blocks and their sums are the storage", "blocks and block sums"),
            Bound(StrategyDimension.Execution, "update the block sum and scan the range's edge blocks", "block update and block/edge scan")),
        Template(
            typeof(PointAddRangeQueryConfigurations),
            "PointAddArray",
            Rung.ProblemMinimal,
            "A plain array scanning the queried range after a point update.",
            Bound(StrategyDimension.Topology, "the sequence is a linear index range", "linear sequence"),
            Bound(StrategyDimension.Storage, "one plain array holds the values", "plain array"),
            NotApplicable(StrategyDimension.Balance, "a plain array has no structure to balance"),
            Bound(StrategyDimension.Access, "a point update and prefix range endpoints are read", "index and range"),
            Bound(StrategyDimension.Algebra, "addition accumulates the scanned values", "addition"),
            Bound(StrategyDimension.Workspace, "the plain array is the storage", "plain array"),
            Bound(StrategyDimension.Execution, "update the element and scan the range", "update element and scan range")),

        // Rectangle query family.
        Template(
            typeof(RectangleQueryConfigurations),
            "MatrixPrefixSums",
            Rung.FullySpecialized,
            "A two-dimensional prefix sum matrix answers any rectangle from its four corners.",
            Bound(StrategyDimension.Topology, "the data is a two-dimensional grid", "two-dimensional grid"),
            Bound(StrategyDimension.Storage, "one prefix sum matrix holds every rectangle prefix", "prefix sum matrix"),
            NotApplicable(StrategyDimension.Balance, "a fixed rectangular matrix has no tree shape to balance"),
            Bound(StrategyDimension.Access, "a rectangle is read at its four corners", "rectangle corners"),
            Bound(StrategyDimension.Algebra, "inclusion-exclusion combines the four prefix sums by addition", "inclusion-exclusion over addition"),
            Bound(StrategyDimension.Workspace, "the prefix matrix is the storage", "prefix matrix"),
            Bound(StrategyDimension.Execution, "four-corner constant-time query", "four-corner constant-time query")),
        Template(
            typeof(RectangleQueryConfigurations),
            "RowRangeQueries",
            Rung.StaticallyComposed,
            "Answers a rectangle by querying each covered row's range structure and adding the results.",
            Bound(StrategyDimension.Topology, "the data is a two-dimensional grid", "two-dimensional grid"),
            Open(StrategyDimension.Storage, "each row can be held by a prefix sum, Fenwick, sum Fenwick, sqrt block or accumulating tree structure", "prefix sum rows", "fenwick tree rows", "sum fenwick rows", "sqrt block rows", "accumulating sum segment tree rows"),
            NotApplicable(StrategyDimension.Balance, "row structures have fixed shapes by index arithmetic; no balancing policy"),
            Bound(StrategyDimension.Access, "a rectangle is read at its four corners", "rectangle corners"),
            Bound(StrategyDimension.Algebra, "addition combines the row results", "addition over rows"),
            Bound(StrategyDimension.Workspace, "the per-row structures hold the storage", "row structures"),
            Bound(StrategyDimension.Execution, "query each covered row and add the results", "query each row and add")),
        Template(
            typeof(RectangleQueryConfigurations),
            "MatrixFenwickTree",
            Rung.Closed,
            "A two-dimensional Fenwick tree answers rectangle sums by four prefix queries.",
            Bound(StrategyDimension.Topology, "the data is a two-dimensional grid", "two-dimensional grid"),
            Bound(StrategyDimension.Storage, "one two-dimensional Fenwick array holds the blocks", "two-dimensional fenwick array"),
            NotApplicable(StrategyDimension.Balance, "Fenwick index arithmetic is fixed; no balancing policy"),
            Bound(StrategyDimension.Access, "a rectangle is read at its four corners", "rectangle corners"),
            Bound(StrategyDimension.Algebra, "addition combines the prefix blocks", "addition over rows"),
            Bound(StrategyDimension.Workspace, "the matrix Fenwick array is the storage", "matrix fenwick array"),
            Bound(StrategyDimension.Execution, "four prefix queries over the two-dimensional Fenwick tree", "four prefix queries over 2D Fenwick")),
        Template(
            typeof(RectangleQueryConfigurations),
            "MatrixFenwickScan",
            Rung.ProblemMinimal,
            "Scans every cell of the rectangle in the input grid.",
            Bound(StrategyDimension.Topology, "the data is a two-dimensional grid", "two-dimensional grid"),
            Bound(StrategyDimension.Storage, "the input grid is read in place", "input grid"),
            NotApplicable(StrategyDimension.Balance, "a scanned grid has no structure to balance"),
            Bound(StrategyDimension.Access, "every cell in the rectangle is visited", "every cell in rectangle"),
            Bound(StrategyDimension.Algebra, "addition accumulates the scanned cells", "addition"),
            Eliminated(StrategyDimension.Workspace, "no auxiliary storage: the rectangle is scanned in place"),
            Bound(StrategyDimension.Execution, "scan every cell in the rectangle", "scan every cell in rectangle")),

        // Point-add rectangle query family.
        Template(
            typeof(PointAddRectangleQueryConfigurations),
            "PointAddMatrixFenwick",
            Rung.Closed,
            "A two-dimensional Fenwick tree answers rectangle sums under point updates.",
            Bound(StrategyDimension.Topology, "the data is a two-dimensional grid", "two-dimensional grid"),
            Bound(StrategyDimension.Storage, "one two-dimensional Fenwick array holds the blocks", "two-dimensional fenwick array"),
            NotApplicable(StrategyDimension.Balance, "Fenwick index arithmetic is fixed; no balancing policy"),
            Bound(StrategyDimension.Access, "a point update and rectangle corners are read", "point and rectangle corners"),
            Bound(StrategyDimension.Algebra, "addition combines the prefix blocks", "addition over rows"),
            Bound(StrategyDimension.Workspace, "the matrix Fenwick array is the storage", "matrix fenwick array"),
            Bound(StrategyDimension.Execution, "point update and four prefix queries", "point update and four prefix queries")),
        Template(
            typeof(PointAddRectangleQueryConfigurations),
            "PointAddRowQueries",
            Rung.StaticallyComposed,
            "Answers a rectangle under point updates by updating one row and querying each covered row.",
            Bound(StrategyDimension.Topology, "the data is a two-dimensional grid", "two-dimensional grid"),
            Open(StrategyDimension.Storage, "each row can be held by a row Fenwick, Fenwick, sum Fenwick, sqrt block or accumulating tree structure", "row fenwick trees", "fenwick tree rows", "sum fenwick rows", "sqrt block rows", "accumulating sum segment tree rows"),
            NotApplicable(StrategyDimension.Balance, "row structures have fixed shapes by index arithmetic; no balancing policy"),
            Bound(StrategyDimension.Access, "a point update and rectangle corners are read", "point and rectangle corners"),
            Bound(StrategyDimension.Algebra, "addition combines the row results", "addition over rows"),
            Bound(StrategyDimension.Workspace, "the per-row structures hold the storage", "row structures"),
            Bound(StrategyDimension.Execution, "update the point's row, then query each covered row", "point update then row range queries")),
        Template(
            typeof(PointAddRectangleQueryConfigurations),
            "PointAddMatrixScan",
            Rung.ProblemMinimal,
            "Updates one grid cell and scans every cell of the queried rectangle.",
            Bound(StrategyDimension.Topology, "the data is a two-dimensional grid", "two-dimensional grid"),
            Bound(StrategyDimension.Storage, "one mutable grid holds every cell", "mutable grid"),
            NotApplicable(StrategyDimension.Balance, "a scanned grid has no structure to balance"),
            Bound(StrategyDimension.Access, "a point update and every rectangle cell are visited", "point and rectangle cells"),
            Bound(StrategyDimension.Algebra, "addition accumulates the scanned cells", "addition"),
            Eliminated(StrategyDimension.Workspace, "no auxiliary storage: the rectangle is scanned in place"),
            Bound(StrategyDimension.Execution, "update the cell and scan the rectangle", "update cell and scan rectangle")),

        // Substring index family (law-suite configurations).
        Template(
            typeof(SubstringIndexConfigurations),
            "SuffixArrayIndex",
            Rung.Closed,
            "Sorts every suffix of the fixed text and records adjacent common-prefix lengths.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            Bound(StrategyDimension.Topology, "the suffixes form a sorted order, not a tree", "sorted suffix order"),
            Bound(StrategyDimension.Storage, "suffix order and common-prefix arrays hold the index", "suffix order and lcp arrays"),
            NotApplicable(StrategyDimension.Balance, "the lexicographic suffix order is fixed by the text; no balancing policy"),
            Bound(StrategyDimension.Access, "a pattern is located by binary search on the suffix order", "binary search on suffix order"),
            Bound(StrategyDimension.Algebra, "pattern comparisons read the suffix text", "substring matching over order"),
            Bound(StrategyDimension.Workspace, "the order and common-prefix arrays are the storage", "order and common-prefix arrays"),
            Bound(StrategyDimension.Execution, "binary search over the sorted suffixes", "binary search over sorted suffixes")),
        Template(
            typeof(SubstringIndexConfigurations),
            "SuffixTree",
            Rung.Closed,
            "A compressed trie of the suffixes whose edges are labelled by text ranges.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            Bound(StrategyDimension.Topology, "a compressed trie of every suffix", "compressed suffix trie"),
            Bound(StrategyDimension.Storage, "edge labels are text ranges", "text-range edge labels"),
            NotApplicable(StrategyDimension.Balance, "a suffix tree's shape is fixed by the text; no balancing policy"),
            Bound(StrategyDimension.Access, "a pattern walks edge labels", "edge-label walk"),
            Bound(StrategyDimension.Algebra, "pattern characters compare against edge labels", "substring matching over edge labels"),
            Bound(StrategyDimension.Workspace, "the compressed trie nodes and edges are the storage", "trie nodes and edges"),
            Bound(StrategyDimension.Execution, "walk edge labels character by character", "walk edge labels")),
        Template(
            typeof(SubstringIndexConfigurations),
            "SuffixAutomaton",
            Rung.FullySpecialized,
            "A minimal automaton recognising exactly the text's substrings.",
            Bound(StrategyDimension.Identity, "states represent end-position equivalence classes", "text positions"),
            Bound(StrategyDimension.Topology, "states and transitions form the minimal substring automaton", "minimal substring automaton"),
            Bound(StrategyDimension.Storage, "automaton states hold transitions and end counts", "automaton states and transitions"),
            NotApplicable(StrategyDimension.Balance, "state minimisation is the automaton's construction, not a balancing policy"),
            Bound(StrategyDimension.Access, "a pattern follows one transition per character", "transition per character"),
            Bound(StrategyDimension.Algebra, "state counts answer pattern occurrence counts", "occurrence counts on states"),
            Bound(StrategyDimension.Workspace, "the states and transitions are the storage", "automaton states"),
            Bound(StrategyDimension.Execution, "walk transitions one character at a time", "walk transitions")),
        Template(
            typeof(SubstringIndexConfigurations),
            "HashedTextIndex",
            Rung.Closed,
            "Rolling polynomial hashes over the text answer substring questions without a suffix structure.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            NotApplicable(StrategyDimension.Topology, "rolling hashes live over text windows; there is no index shape"),
            Bound(StrategyDimension.Storage, "rolling prefix hash arrays hold the text hashes", "prefix hash arrays"),
            NotApplicable(StrategyDimension.Balance, "rolling hashes keep no shape to balance"),
            Bound(StrategyDimension.Access, "a pattern is tested by hash window comparison", "hash window comparison"),
            Bound(StrategyDimension.Algebra, "polynomial hash equality compares windows", "polynomial hash equality"),
            Bound(StrategyDimension.Workspace, "the prefix hash arrays are the storage", "prefix hash arrays"),
            Bound(StrategyDimension.Execution, "slide a hash window per pattern", "slide hash window per pattern")),

        // Substring index benchmark-strategy family.
        Template(
            typeof(SubstringIndexBenchmarkConfigurations),
            "SortedSuffixArrayStrategy",
            Rung.Closed,
            "The sorted suffix array through the benchmark's query strategy.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            Bound(StrategyDimension.Topology, "the suffixes form a sorted order, not a tree", "sorted suffix order"),
            Bound(StrategyDimension.Storage, "suffix order and common-prefix arrays hold the index", "suffix order and lcp arrays"),
            NotApplicable(StrategyDimension.Balance, "the lexicographic suffix order is fixed by the text; no balancing policy"),
            Bound(StrategyDimension.Access, "a pattern is located by binary search on the suffix order", "binary search on suffix order"),
            Bound(StrategyDimension.Algebra, "pattern comparisons read the suffix text", "substring matching over order"),
            Bound(StrategyDimension.Workspace, "the order and common-prefix arrays are the storage", "order and common-prefix arrays"),
            Bound(StrategyDimension.Execution, "binary search over the sorted suffixes", "binary search over sorted suffixes")),
        Template(
            typeof(SubstringIndexBenchmarkConfigurations),
            "CompressedSuffixTreeStrategy",
            Rung.Closed,
            "The compressed suffix tree through the benchmark's query strategy.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            Bound(StrategyDimension.Topology, "a compressed trie of every suffix", "compressed suffix trie"),
            Bound(StrategyDimension.Storage, "edge labels are text ranges", "text-range edge labels"),
            NotApplicable(StrategyDimension.Balance, "a suffix tree's shape is fixed by the text; no balancing policy"),
            Bound(StrategyDimension.Access, "a pattern walks edge labels", "edge-label walk"),
            Bound(StrategyDimension.Algebra, "pattern characters compare against edge labels", "substring matching over edge labels"),
            Bound(StrategyDimension.Workspace, "the compressed trie nodes and edges are the storage", "trie nodes and edges"),
            Bound(StrategyDimension.Execution, "walk edge labels character by character", "walk edge labels")),
        Template(
            typeof(SubstringIndexBenchmarkConfigurations),
            "MinimalSuffixAutomatonStrategy",
            Rung.FullySpecialized,
            "The minimal suffix automaton through the benchmark's query strategy.",
            Bound(StrategyDimension.Identity, "states represent end-position equivalence classes", "text positions"),
            Bound(StrategyDimension.Topology, "states and transitions form the minimal substring automaton", "minimal substring automaton"),
            Bound(StrategyDimension.Storage, "automaton states hold transitions and end counts", "automaton states and transitions"),
            NotApplicable(StrategyDimension.Balance, "state minimisation is the automaton's construction, not a balancing policy"),
            Bound(StrategyDimension.Access, "a pattern follows one transition per character", "transition per character"),
            Bound(StrategyDimension.Algebra, "state counts answer pattern occurrence counts", "occurrence counts on states"),
            Bound(StrategyDimension.Workspace, "the states and transitions are the storage", "automaton states"),
            Bound(StrategyDimension.Execution, "walk transitions one character at a time", "walk transitions")),
        Template(
            typeof(SubstringIndexBenchmarkConfigurations),
            "HashedTextStrategy",
            Rung.Closed,
            "The hashed text index through the benchmark's query strategy.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            NotApplicable(StrategyDimension.Topology, "rolling hashes live over text windows; there is no index shape"),
            Bound(StrategyDimension.Storage, "rolling prefix hash arrays hold the text hashes", "prefix hash arrays"),
            NotApplicable(StrategyDimension.Balance, "rolling hashes keep no shape to balance"),
            Bound(StrategyDimension.Access, "a pattern is tested by hash window comparison", "hash window comparison"),
            Bound(StrategyDimension.Algebra, "polynomial hash equality compares windows", "polynomial hash equality"),
            Bound(StrategyDimension.Workspace, "the prefix hash arrays are the storage", "prefix hash arrays"),
            Bound(StrategyDimension.Execution, "slide a hash window per pattern", "slide hash window per pattern")),

        // Common-prefix query family.
        Template(
            typeof(CommonPrefixConfigurations),
            "LongestCommonPrefixQueries",
            Rung.StaticallyComposed,
            "Builds the suffix array and answers common-prefix queries through a range-minimum structure over adjacent lcp values.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            Bound(StrategyDimension.Topology, "the suffix array and its adjacent common-prefix array answer queries", "suffix array with lcp table"),
            Open(StrategyDimension.Storage, "the range-minimum structure can be a recursive segment tree, bottom-up tree or sparse table", "segment tree", "bottom-up segment tree", "sparse table"),
            NotApplicable(StrategyDimension.Balance, "the lcp range structure's shape is fixed by index arithmetic; no balancing policy"),
            Bound(StrategyDimension.Access, "a query reads the range between two suffixes", "suffix range between two suffixes"),
            Bound(StrategyDimension.Algebra, "range minimum over the lcp array gives the common prefix", "range minimum over adjacent lcp"),
            Bound(StrategyDimension.Workspace, "the backing range-minimum structure holds the storage", "backing range-minimum structure"),
            Bound(StrategyDimension.Execution, "find each suffix then query the range minimum", "suffix array search then range-minimum query")),
        Template(
            typeof(CommonPrefixConfigurations),
            "HashedCommonPrefix",
            Rung.Closed,
            "Rolling prefix hashes answer common-prefix lengths by binary search on hash equality.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            NotApplicable(StrategyDimension.Topology, "rolling hashes answer over text positions; no index shape"),
            Bound(StrategyDimension.Storage, "rolling prefix hash arrays hold the text hashes", "prefix hash arrays"),
            NotApplicable(StrategyDimension.Balance, "rolling hashes keep no shape to balance"),
            Bound(StrategyDimension.Access, "a query checks hash equality of a prefix window", "hash equality of a prefix window"),
            Bound(StrategyDimension.Algebra, "polynomial hash equality compares substrings", "polynomial hash equality"),
            Bound(StrategyDimension.Workspace, "the prefix hash arrays are the storage", "prefix hash arrays"),
            Bound(StrategyDimension.Execution, "binary search on hash equality", "binary search on hash equality")),
        Template(
            typeof(CommonPrefixConfigurations),
            "DirectCommonPrefix",
            Rung.ProblemMinimal,
            "Compares the two text positions character by character.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            NotApplicable(StrategyDimension.Topology, "direct comparison has no index shape"),
            Bound(StrategyDimension.Storage, "the input text is read in place", "input text"),
            NotApplicable(StrategyDimension.Balance, "direct comparison keeps no structure to balance"),
            Bound(StrategyDimension.Access, "a query compares characters directly", "compare characters directly"),
            Bound(StrategyDimension.Algebra, "character equality ends the common prefix", "character equality"),
            Eliminated(StrategyDimension.Workspace, "no auxiliary storage: characters are compared in place"),
            Bound(StrategyDimension.Execution, "scan characters until the first mismatch", "direct character scan")),

        // Multi-pattern matcher family.
        Template(
            typeof(MultiPatternMatcherConfigurations),
            "AhoCorasick",
            Rung.Closed,
            "Builds a trie of patterns with failure links and scans the text once through the automaton.",
            Bound(StrategyDimension.Identity, "patterns are character strings", "pattern strings"),
            Bound(StrategyDimension.Topology, "a trie with failure links recognises every pattern in one pass", "automaton with failure links"),
            Bound(StrategyDimension.Storage, "trie nodes, transitions and failure links hold the automaton", "automaton trie with fail links"),
            NotApplicable(StrategyDimension.Balance, "failure links are part of the automaton's construction, not a balancing policy"),
            Bound(StrategyDimension.Access, "the text is scanned once through automaton transitions", "single pass over text"),
            Bound(StrategyDimension.Algebra, "output sets report matched patterns", "pattern output sets"),
            Bound(StrategyDimension.Workspace, "the automaton nodes and failure links are the storage", "automaton nodes and failure links"),
            Bound(StrategyDimension.Execution, "one pass through automaton transitions", "one pass through automaton transitions")),
        Template(
            typeof(MultiPatternMatcherConfigurations),
            "PerPatternMatcher",
            Rung.StaticallyComposed,
            "Runs the text through each pattern's own linear-time search, with the per-pattern algorithm open.",
            Bound(StrategyDimension.Identity, "patterns are character strings", "pattern strings"),
            Bound(StrategyDimension.Topology, "each pattern is matched by its own linear scan", "per-pattern linear scan"),
            Bound(StrategyDimension.Storage, "one preprocessed pattern structure per pattern", "one preprocessed pattern structure"),
            NotApplicable(StrategyDimension.Balance, "per-pattern scans keep no index shape to balance"),
            Bound(StrategyDimension.Access, "the text is scanned once per pattern", "scan text per pattern"),
            Bound(StrategyDimension.Algebra, "pattern match detection", "pattern match detection"),
            Bound(StrategyDimension.Workspace, "each pattern's preprocessing is its workspace", "per-pattern preprocessing"),
            Open(StrategyDimension.Execution, "the per-pattern search algorithm is chosen by the configuration", "prefix function", "z function", "rolling hash")),
        Template(
            typeof(MultiPatternMatcherConfigurations),
            "LengthBucketMatcher",
            Rung.Closed,
            "Groups patterns by length and tests text windows only against buckets of the matching length.",
            Bound(StrategyDimension.Identity, "patterns are character strings", "pattern strings"),
            Bound(StrategyDimension.Topology, "patterns are grouped into buckets by length", "length-bucketed pattern lists"),
            Bound(StrategyDimension.Storage, "buckets indexed by pattern length hold the patterns", "buckets by pattern length"),
            NotApplicable(StrategyDimension.Balance, "length buckets have no shape to balance"),
            Bound(StrategyDimension.Access, "a text window looks up its length's bucket", "bucket lookup by window length"),
            Bound(StrategyDimension.Algebra, "pattern match detection", "pattern match detection"),
            Bound(StrategyDimension.Workspace, "the pattern buckets are the storage", "pattern buckets"),
            Bound(StrategyDimension.Execution, "bucket lookup per text window length", "bucket lookup per text window length")),
        Template(
            typeof(MultiPatternMatcherConfigurations),
            "NaivePatternMatcher",
            Rung.ProblemMinimal,
            "Compares every pattern at every position of the text.",
            Bound(StrategyDimension.Identity, "patterns are character strings", "pattern strings"),
            NotApplicable(StrategyDimension.Topology, "a naive scan has no index shape"),
            Bound(StrategyDimension.Storage, "the pattern list and text are read in place", "pattern list and text"),
            NotApplicable(StrategyDimension.Balance, "a naive scan keeps no structure to balance"),
            Bound(StrategyDimension.Access, "every pattern is compared at every text position", "scan every pattern at every position"),
            Bound(StrategyDimension.Algebra, "pattern match detection", "pattern match detection"),
            Eliminated(StrategyDimension.Workspace, "no auxiliary storage: patterns and text are compared in place"),
            Bound(StrategyDimension.Execution, "compare each pattern at each position", "compare each pattern at each position")),
    ];

    /// <summary>Gets every declared configuration's template and selected realizations.</summary>
    public static IReadOnlyList<ConfigurationDimensions> Configurations { get; } =
    [
        // Right-to-left binary tree construction family.
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "Dedicated", "RightToLeftBinaryTree",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Access, "root and child slot arrays"),
            Select(StrategyDimension.Execution, "direct array copy")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "BoundedTree", "BoundedTree",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two"),
            Select(StrategyDimension.ChildOrder, "left-before-right"),
            Select(StrategyDimension.Storage, "flattened positions array"),
            Select(StrategyDimension.Access, "position slots"),
            Select(StrategyDimension.Execution, "array copy and validation")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "PositionalDagConfigured", "PositionalDag",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "acyclic"),
            Select(StrategyDimension.Arity, "two"),
            Select(StrategyDimension.ChildOrder, "right-before-left"),
            Select(StrategyDimension.Storage, "compressed flat edge arrays"),
            Select(StrategyDimension.Access, "position-ordered successors"),
            Select(StrategyDimension.Workspace, "compressed edge run arrays"),
            Select(StrategyDimension.Execution, "sort runs, topological check and wrappers")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "PositionalGraphConfigured", "PositionalGraph",
            Select(StrategyDimension.Identity, "dense integer indices"),
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Arity, "two"),
            Select(StrategyDimension.ChildOrder, "right-before-left"),
            Select(StrategyDimension.Storage, "flat edge arrays"),
            Select(StrategyDimension.Access, "position-ordered successors"),
            Select(StrategyDimension.Workspace, "flat edge arrays"),
            Select(StrategyDimension.Execution, "positional edge sort and shape checks")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "SlotTreeOverForm", "BinaryTreeForm",
            Select(StrategyDimension.Identity, "dense integer node indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two fixed slots"),
            Select(StrategyDimension.ChildOrder, "left-before-right"),
            Select(StrategyDimension.Storage, "form arrays"),
            Select(StrategyDimension.Access, "two slots per node"),
            Select(StrategyDimension.Workspace, "form arrays"),
            Select(StrategyDimension.Execution, "validate once then slot read")),
        Configure(
            typeof(RightToLeftBinaryTreeConstructionConfigurations), "SlotTreeOverLinkedNodes", "BinaryTreeForm",
            Select(StrategyDimension.Identity, "dense integer node indices"),
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two fixed slots"),
            Select(StrategyDimension.ChildOrder, "left-before-right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "two slots per node"),
            Select(StrategyDimension.Workspace, "form arrays"),
            Select(StrategyDimension.Execution, "validate once then slot read")),

        // Binary-tree fold-form family.
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "HandWrittenRecursion", "HandWrittenRecursion",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two named slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "node fields"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Execution, "hand-written recursion")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "MaterializedProjections", "MaterializedProjections",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Workspace, "two arrays per node"),
            Select(StrategyDimension.Execution, "materialized projections")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "ProjectedChildViews", "ProjectedChildViews",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "projected child views"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Workspace, "views over children"),
            Select(StrategyDimension.Execution, "projected child views")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "IncrementalCombination", "IncrementalCombination",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "incremental child accumulation"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Execution, "incremental combination")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "BinaryFoldOverSlots", "BinarySlotFold",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two named slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Identity, "node references"),
            Select(StrategyDimension.Algebra, "height-and-size product"),
            Select(StrategyDimension.Execution, "recursive slot fold")),
        Configure(
            typeof(BinaryTreeFoldFormConfigurations), "HandFusedProduct", "HandFusedProduct",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two named slots"),
            Select(StrategyDimension.ChildOrder, "left then right"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "node fields"),
            Select(StrategyDimension.Algebra, "hand-fused height-and-size"),
            Select(StrategyDimension.Execution, "hand-fused recursion")),

        // Stack family.
        Configure(
            typeof(StackConfigurations), "DirectOverStack", "Stack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "dynamic array"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "one growable array"),
            Select(StrategyDimension.Execution, "array push and pop")),
        Configure(
            typeof(StackConfigurations), "DequeAsStackOverCircular", "DequeAsStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular deque"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque back")),
        Configure(
            typeof(StackConfigurations), "DequeAsStackOverLinked", "DequeAsStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked deque"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque back")),
        Configure(
            typeof(StackConfigurations), "DequeAsStackOverTwoStacks", "DequeAsStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "two-stack deque"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque back")),
        Configure(
            typeof(StackConfigurations), "DequeAsStackOverBlocks", "DequeAsStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "block deque"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque back")),
        Configure(
            typeof(StackConfigurations), "DequeAsStackOverShifting", "DequeAsStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "shifting deque"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque back")),
        Configure(
            typeof(StackConfigurations), "Array", "Stack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "dynamic array"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "one growable array"),
            Select(StrategyDimension.Execution, "array push and pop")),
        Configure(
            typeof(StackConfigurations), "Linked", "LinkedStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "node links"),
            Select(StrategyDimension.Execution, "linked push and pop")),
        Configure(
            typeof(StackConfigurations), "Bounded", "BoundedStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "fixed indexed buffer"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "fixed buffer"),
            Select(StrategyDimension.Execution, "buffer push and pop")),
        Configure(
            typeof(StackConfigurations), "DequeAsStackOverStackTriple", "DequeAsStack",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "three-stack deque"),
            Select(StrategyDimension.Access, "top only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque back")),

        // Queue family.
        Configure(
            typeof(QueueConfigurations), "DirectOverQueue", "Queue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular array buffer"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "circular buffer"),
            Select(StrategyDimension.Execution, "array enqueue and dequeue")),
        Configure(
            typeof(QueueConfigurations), "DequeAsQueueOverCircular", "DequeAsQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),
        Configure(
            typeof(QueueConfigurations), "DequeAsQueueOverLinked", "DequeAsQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),
        Configure(
            typeof(QueueConfigurations), "DequeAsQueueOverTwoStacks", "DequeAsQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "two-stack deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),
        Configure(
            typeof(QueueConfigurations), "DequeAsQueueOverBlocks", "DequeAsQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "block deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),
        Configure(
            typeof(QueueConfigurations), "DequeAsQueueOverShifting", "DequeAsQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "shifting deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),
        Configure(
            typeof(QueueConfigurations), "StackPairOverArrayStacks", "StackPairQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "array stacks"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "two stacks"),
            Select(StrategyDimension.Execution, "inbox push and outbox refill")),
        Configure(
            typeof(QueueConfigurations), "StackPairOverLinkedStacks", "StackPairQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked stacks"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "two stacks"),
            Select(StrategyDimension.Execution, "inbox push and outbox refill")),
        Configure(
            typeof(QueueConfigurations), "Circular", "Queue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular array buffer"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "circular buffer"),
            Select(StrategyDimension.Execution, "array enqueue and dequeue")),
        Configure(
            typeof(QueueConfigurations), "Linked", "LinkedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "node links"),
            Select(StrategyDimension.Execution, "linked enqueue and dequeue")),
        Configure(
            typeof(QueueConfigurations), "DequeAsQueueOverStackTriple", "DequeAsQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "three-stack deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),

        // Deque family.
        Configure(
            typeof(DequeConfigurations), "Circular", "CircularDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular array buffer"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "circular buffer"),
            Select(StrategyDimension.Execution, "ring buffer indexing")),
        Configure(
            typeof(DequeConfigurations), "Linked", "LinkedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "node links"),
            Select(StrategyDimension.Execution, "linked end operations")),
        Configure(
            typeof(DequeConfigurations), "TwoStacks", "TwoStackDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "two array stacks"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "two stacks"),
            Select(StrategyDimension.Execution, "split and move older half")),
        Configure(
            typeof(DequeConfigurations), "Blocks", "BlockDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked blocks of arrays"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "blocks of arrays"),
            Select(StrategyDimension.Execution, "block index arithmetic")),
        Configure(
            typeof(DequeConfigurations), "Shifting", "ShiftingDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "single shifting array"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "one array"),
            Select(StrategyDimension.Execution, "shift elements on front changes")),
        Configure(
            typeof(DequeConfigurations), "StackTriple", "StackTripleDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "array stacks"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "three stacks"),
            Select(StrategyDimension.Execution, "split and refill sides")),
        Configure(
            typeof(DequeConfigurations), "StackTripleOverLinkedStacks", "StackTripleDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked stacks"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "three stacks"),
            Select(StrategyDimension.Execution, "split and refill sides")),
        Configure(
            typeof(DequeConfigurations), "StackTripleOverDequeStacks", "StackTripleDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "deque stacks"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "three stacks"),
            Select(StrategyDimension.Execution, "split and refill sides")),

        // Bounded deque family.
        Configure(
            typeof(BoundedDequeConfigurations), "FixedArray", "BoundedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "fixed array of capacity"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "fixed array"),
            Select(StrategyDimension.Execution, "ring arithmetic over derived capacity")),
        Configure(
            typeof(BoundedDequeConfigurations), "CappedCircular", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure(
            typeof(BoundedDequeConfigurations), "CappedTwoStacks", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "two-stack deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure(
            typeof(BoundedDequeConfigurations), "CappedBlocks", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "block deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure(
            typeof(BoundedDequeConfigurations), "CappedLinked", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure(
            typeof(BoundedDequeConfigurations), "CappedShifting", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "shifting deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),

        // Bounded queue family.
        Configure(
            typeof(BoundedQueueConfigurations), "FixedArray", "BoundedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "fixed array of capacity"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "fixed array"),
            Select(StrategyDimension.Execution, "ring arithmetic over derived capacity")),
        Configure(
            typeof(BoundedQueueConfigurations), "FixedArrayDeque", "BoundedDequeAsBoundedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "bounded deque fixed array"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "bounded deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),
        Configure(
            typeof(BoundedQueueConfigurations), "CappedCircular", "CappedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular queue"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "wrapped queue storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped queue")),
        Configure(
            typeof(BoundedQueueConfigurations), "CappedLinked", "CappedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked queue"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "wrapped queue storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped queue")),
        Configure(
            typeof(BoundedQueueConfigurations), "CappedTwoStacks", "CappedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "two-stack deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "wrapped queue storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped queue")),

        // Heap-sift family.
        Configure(
            typeof(HeapSiftConfigurations), "HandWritten", "HandWrittenSift",
            Select(StrategyDimension.Topology, "binary heap"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "growable array buffer"),
            Select(StrategyDimension.Access, "array indices"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "hand-written swap sift")),
        Configure(
            typeof(HeapSiftConfigurations), "GeneralWalk", "GeneralWalkSift",
            Select(StrategyDimension.Topology, "binary heap"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "growable array buffer"),
            Select(StrategyDimension.Access, "array indices"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "general top-down walk")),
        Configure(
            typeof(HeapSiftConfigurations), "ComposedSwapSift", "ComposedHeapSift",
            Select(StrategyDimension.Topology, "binary heap"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "growable indexed buffer"),
            Select(StrategyDimension.Access, "indexed buffer"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "swap sift")),
        Configure(
            typeof(HeapSiftConfigurations), "ComposedHoleSift", "ComposedHeapSift",
            Select(StrategyDimension.Topology, "binary heap"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "growable indexed buffer"),
            Select(StrategyDimension.Access, "indexed buffer"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "hole sift")),
        Configure(
            typeof(HeapSiftConfigurations), "ComposedBottomUpSift", "ComposedHeapSift",
            Select(StrategyDimension.Topology, "binary heap"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "growable indexed buffer"),
            Select(StrategyDimension.Access, "indexed buffer"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "bottom-up sift")),
        Configure(
            typeof(HeapSiftConfigurations), "ComposedWalkSift", "ComposedHeapSift",
            Select(StrategyDimension.Topology, "binary heap"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "growable indexed buffer"),
            Select(StrategyDimension.Access, "indexed buffer"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "general walk sift")),

        // Meld experiment family.
        Configure(
            typeof(MeldImplementationConfigurations), "Pairing", "PairingMeld",
            Select(StrategyDimension.Topology, "heap-ordered tree"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "link two roots")),
        Configure(
            typeof(MeldImplementationConfigurations), "Leftist", "LeftistMeld",
            Select(StrategyDimension.Topology, "heap-ordered tree"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Balance, "leftist rank"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "merge right spines by rank")),
        Configure(
            typeof(MeldImplementationConfigurations), "Skew", "SkewMeld",
            Select(StrategyDimension.Topology, "heap-ordered tree"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "merge right spines with a swap")),
        Configure(
            typeof(MeldImplementationConfigurations), "Randomized", "RandomizedMeld",
            Select(StrategyDimension.Topology, "heap-ordered tree"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "merge into a random child")),
        Configure(
            typeof(MeldImplementationConfigurations), "Binomial", "BinomialMeld",
            Select(StrategyDimension.Topology, "heap-ordered tree"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Balance, "binomial rank table"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "binary addition")),
        Configure(
            typeof(MeldImplementationConfigurations), "ArrayHeapMovingElements", "QueueAsMeldable",
            Select(StrategyDimension.Topology, "heap-ordered priority queue"),
            Select(StrategyDimension.Storage, "array heap"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "move smaller elements")),
        Configure(
            typeof(MeldImplementationConfigurations), "PairingHeapMovingElements", "QueueAsMeldable",
            Select(StrategyDimension.Topology, "heap-ordered priority queue"),
            Select(StrategyDimension.Storage, "pairing heap linked nodes"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "move smaller elements")),
        Configure(
            typeof(MeldImplementationConfigurations), "ScannedList", "ScanMeldQueue",
            Select(StrategyDimension.Topology, "unordered list"),
            Select(StrategyDimension.Storage, "array list"),
            Select(StrategyDimension.Algebra, "min order"),
            Select(StrategyDimension.Execution, "append on meld and scan for pop")),

        // Prefix map family.
        Configure(
            typeof(PrefixMapConfigurations), "TrieOverDenseSlots", "Trie",
            Select(StrategyDimension.Identity, "text keys"),
            Select(StrategyDimension.Topology, "prefix tree"),
            Select(StrategyDimension.ChildOrder, "alphabet order"),
            Select(StrategyDimension.Storage, "dense slots"),
            Select(StrategyDimension.Access, "root-to-key walk"),
            Select(StrategyDimension.Workspace, "nodes and child stores"),
            Select(StrategyDimension.Execution, "prefix walk")),
        Configure(
            typeof(PrefixMapConfigurations), "TrieOverPackedSlots", "Trie",
            Select(StrategyDimension.Identity, "text keys"),
            Select(StrategyDimension.Topology, "prefix tree"),
            Select(StrategyDimension.ChildOrder, "alphabet order"),
            Select(StrategyDimension.Storage, "packed slots"),
            Select(StrategyDimension.Access, "root-to-key walk"),
            Select(StrategyDimension.Workspace, "nodes and child stores"),
            Select(StrategyDimension.Execution, "prefix walk")),
        Configure(
            typeof(PrefixMapConfigurations), "TrieOverHashedChildren", "Trie",
            Select(StrategyDimension.Identity, "text keys"),
            Select(StrategyDimension.Topology, "prefix tree"),
            Select(StrategyDimension.ChildOrder, "unordered"),
            Select(StrategyDimension.Storage, "hashed children"),
            Select(StrategyDimension.Access, "root-to-key walk"),
            Select(StrategyDimension.Workspace, "nodes and child stores"),
            Select(StrategyDimension.Execution, "prefix walk")),
        Configure(
            typeof(PrefixMapConfigurations), "EdgeMap", "EdgeMap",
            Select(StrategyDimension.Identity, "text keys"),
            Select(StrategyDimension.Topology, "prefix tree"),
            Select(StrategyDimension.ChildOrder, "unordered"),
            Select(StrategyDimension.Storage, "edge map per node"),
            Select(StrategyDimension.Access, "root-to-key walk"),
            Select(StrategyDimension.Workspace, "edge map nodes"),
            Select(StrategyDimension.Execution, "prefix walk")),
        Configure(
            typeof(PrefixMapConfigurations), "SortedArray", "SortedPrefixMap",
            Select(StrategyDimension.Identity, "text keys"),
            Select(StrategyDimension.Topology, "sorted key sequence"),
            Select(StrategyDimension.Storage, "sorted array of keys"),
            Select(StrategyDimension.Access, "sorted array search"),
            Select(StrategyDimension.Workspace, "sorted array"),
            Select(StrategyDimension.Execution, "search sorted keys")),
        Configure(
            typeof(PrefixMapConfigurations), "PrefixClosure", "PrefixClosureMap",
            Select(StrategyDimension.Identity, "text keys"),
            Select(StrategyDimension.Topology, "opened prefix closure"),
            Select(StrategyDimension.Storage, "hash map of prefixes"),
            Select(StrategyDimension.Access, "direct prefix lookup"),
            Select(StrategyDimension.Workspace, "prefix map entries"),
            Select(StrategyDimension.Execution, "hash lookup per prefix")),

        // Max-XOR set family.
        Configure(
            typeof(MaxXorSetConfigurations), "TwoFields", "TwoFieldBitTrie",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Topology, "binary bit trie"),
            Select(StrategyDimension.Arity, "two bit branches"),
            Select(StrategyDimension.Storage, "two int fields per node"),
            Select(StrategyDimension.Access, "bitwise descent"),
            Select(StrategyDimension.Algebra, "maximum xor"),
            Select(StrategyDimension.Workspace, "node field arrays"),
            Select(StrategyDimension.Execution, "bitwise walk")),
        Configure(
            typeof(MaxXorSetConfigurations), "IndexedSlots", "BitTrieSet",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Topology, "binary bit trie"),
            Select(StrategyDimension.Arity, "two bit branches"),
            Select(StrategyDimension.Storage, "indexed slots"),
            Select(StrategyDimension.Access, "bitwise descent"),
            Select(StrategyDimension.Algebra, "maximum xor"),
            Select(StrategyDimension.Workspace, "indexed slot array"),
            Select(StrategyDimension.Execution, "bitwise walk")),
        Configure(
            typeof(MaxXorSetConfigurations), "Scanned", "ScanXorSet",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Storage, "flat array"),
            Select(StrategyDimension.Access, "linear scan"),
            Select(StrategyDimension.Algebra, "maximum xor"),
            Select(StrategyDimension.Workspace, "flat array"),
            Select(StrategyDimension.Execution, "linear scan per query")),
        Configure(
            typeof(MaxXorSetConfigurations), "Sorted", "SortedXorSet",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Topology, "sorted sequence"),
            Select(StrategyDimension.Storage, "sorted array"),
            Select(StrategyDimension.Access, "sorted array search"),
            Select(StrategyDimension.Algebra, "maximum xor"),
            Select(StrategyDimension.Workspace, "sorted array"),
            Select(StrategyDimension.Execution, "sorted search per query")),

        // XOR multiset family.
        Configure(
            typeof(XorMultisetConfigurations), "PooledArrays", "PooledCountedBitTrie",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Topology, "binary bit trie"),
            Select(StrategyDimension.Arity, "two bit branches"),
            Select(StrategyDimension.Storage, "pooled arrays"),
            Select(StrategyDimension.Access, "bitwise descent"),
            Select(StrategyDimension.Algebra, "maximum xor over counts"),
            Select(StrategyDimension.Workspace, "pooled arrays"),
            Select(StrategyDimension.Execution, "bitwise walk")),
        Configure(
            typeof(XorMultisetConfigurations), "LinkedNodes", "CountedBitTrie",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Topology, "binary bit trie"),
            Select(StrategyDimension.Arity, "two bit branches"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "bitwise descent"),
            Select(StrategyDimension.Algebra, "maximum xor over counts"),
            Select(StrategyDimension.Workspace, "node links"),
            Select(StrategyDimension.Execution, "bitwise walk")),
        Configure(
            typeof(XorMultisetConfigurations), "ScannedList", "ScanXorMultiset",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Storage, "flat list"),
            Select(StrategyDimension.Access, "linear scan"),
            Select(StrategyDimension.Algebra, "maximum xor over counts"),
            Select(StrategyDimension.Workspace, "flat list"),
            Select(StrategyDimension.Execution, "linear scan per query")),
        Configure(
            typeof(XorMultisetConfigurations), "SortedArray", "SortedXorMultiset",
            Select(StrategyDimension.Identity, "integer bit strings"),
            Select(StrategyDimension.Topology, "sorted sequence"),
            Select(StrategyDimension.Storage, "sorted array"),
            Select(StrategyDimension.Access, "sorted array search"),
            Select(StrategyDimension.Algebra, "maximum xor over counts"),
            Select(StrategyDimension.Workspace, "sorted array"),
            Select(StrategyDimension.Execution, "sorted search per query")),

        // Tree-fold evaluation family.
        Configure(
            typeof(TreeFoldEvaluationConfigurations), "Recursive", "TreeFoldEvaluation",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Workspace, "call stack"),
            Select(StrategyDimension.Execution, "recursive fold"),
            Select(StrategyDimension.Algebra, "configured fold algebra")),
        Configure(
            typeof(TreeFoldEvaluationConfigurations), "Iterative", "TreeFoldEvaluation",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two child slots"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Workspace, "explicit frame stack"),
            Select(StrategyDimension.Execution, "iterative fold"),
            Select(StrategyDimension.Algebra, "configured fold algebra")),

        // Fold-tier family.
        Configure(
            typeof(FoldTierConfigurations), "TreeTier", "TreeFoldTier",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured fold algebra"),
            Select(StrategyDimension.Execution, "recursive fold")),
        Configure(
            typeof(FoldTierConfigurations), "DagTier", "DagFoldTier",
            Select(StrategyDimension.Topology, "acyclic"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured fold algebra"),
            Select(StrategyDimension.Workspace, "memo of completed results"),
            Select(StrategyDimension.Execution, "recursive memoized fold")),
        Configure(
            typeof(FoldTierConfigurations), "GraphTier", "GraphFoldTier",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured fold algebra"),
            Select(StrategyDimension.Workspace, "memo and in-progress cycle guard"),
            Select(StrategyDimension.Execution, "checked recursive fold")),

        // Array tree-walk family.
        Configure(
            typeof(ArrayTreeWalkConfigurations), "ClassNodes", "ClassNodeWalk",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "node fields"),
            Select(StrategyDimension.Algebra, "count walk"),
            Select(StrategyDimension.Execution, "recursive walk")),
        Configure(
            typeof(ArrayTreeWalkConfigurations), "ArrayIndices", "ArrayIndexWalk",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.Storage, "indexed array"),
            Select(StrategyDimension.Access, "array indices"),
            Select(StrategyDimension.Algebra, "count walk"),
            Select(StrategyDimension.Execution, "recursive walk")),

        // Visit-guard family.
        Configure(
            typeof(VisitGuardConfigurations), "Unguarded", "UnguardedWalk",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured walk algebra"),
            Select(StrategyDimension.Execution, "recursive walk")),
        Configure(
            typeof(VisitGuardConfigurations), "Tracked", "TrackedWalk",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "children view"),
            Select(StrategyDimension.Algebra, "configured walk algebra"),
            Select(StrategyDimension.Workspace, "visited guard set"),
            Select(StrategyDimension.Execution, "guarded walk")),

        // Reduce-order family.
        Configure(
            typeof(ReduceOrderConfigurations), "BreadthFirst", "ReduceOrder",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "queue frontier"),
            Select(StrategyDimension.Algebra, "configured reduce algebra"),
            Select(StrategyDimension.Workspace, "queue"),
            Select(StrategyDimension.Execution, "breadth-first reduce order")),
        Configure(
            typeof(ReduceOrderConfigurations), "DepthFirst", "ReduceOrder",
            Select(StrategyDimension.Topology, "general graph"),
            Select(StrategyDimension.Access, "stack frontier"),
            Select(StrategyDimension.Algebra, "configured reduce algebra"),
            Select(StrategyDimension.Workspace, "stack"),
            Select(StrategyDimension.Execution, "depth-first reduce order")),

        // Sliding-window aggregate family.
        Configure(
            typeof(WindowAggregateConfigurations), "Monotonic", "MonotonicDeque",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "unbounded circular buffer"),
            Select(StrategyDimension.Access, "both window ends"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Execution, "monotonic comparison and eviction")),
        Configure(
            typeof(WindowAggregateConfigurations), "TwoStacks", "TwoStackWindow",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "two stacks"),
            Select(StrategyDimension.Access, "both window ends"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Workspace, "two entry stacks"),
            Select(StrategyDimension.Execution, "two-stack running maximum")),
        Configure(
            typeof(WindowAggregateConfigurations), "HeapLazy", "HeapWindow",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "max-heap array"),
            Select(StrategyDimension.Access, "heap top and front pointer"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Workspace, "heap and position frontier"),
            Select(StrategyDimension.Execution, "lazy deletion heap")),
        Configure(
            typeof(WindowAggregateConfigurations), "Scanned", "ScanWindow",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "input sequence window"),
            Select(StrategyDimension.Access, "every key in window"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Execution, "scan every key")),
        Configure(
            typeof(WindowAggregateConfigurations), "MonotonicOverBoundedDeque", "BoundedMonotonicWindow",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "bounded deque"),
            Select(StrategyDimension.Access, "both window ends"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Workspace, "bounded storage deque"),
            Select(StrategyDimension.Execution, "compare and evict over bounded storage")),
        Configure(
            typeof(WindowAggregateConfigurations), "MonotonicOverCappedCircular", "BoundedMonotonicWindow",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "capped circular deque"),
            Select(StrategyDimension.Access, "both window ends"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Workspace, "bounded storage deque"),
            Select(StrategyDimension.Execution, "compare and evict over bounded storage")),
        Configure(
            typeof(WindowAggregateConfigurations), "MonotonicOverCappedLinked", "BoundedMonotonicWindow",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "capped linked deque"),
            Select(StrategyDimension.Access, "both window ends"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Workspace, "bounded storage deque"),
            Select(StrategyDimension.Execution, "compare and evict over bounded storage")),
        Configure(
            typeof(WindowAggregateConfigurations), "MonotonicOverCappedStackTriple", "BoundedMonotonicWindow",
            Select(StrategyDimension.Topology, "linear window"),
            Select(StrategyDimension.Storage, "capped stack-triple deque"),
            Select(StrategyDimension.Access, "both window ends"),
            Select(StrategyDimension.Algebra, "maximum monoid"),
            Select(StrategyDimension.Workspace, "bounded storage deque"),
            Select(StrategyDimension.Execution, "compare and evict over bounded storage")),

        // Range-add range-query family.
        Configure(
            typeof(RangeAddRangeQueryConfigurations), "RangeFenwick", "RangeFenwick",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "two fenwick arrays"),
            Select(StrategyDimension.Access, "range endpoints"),
            Select(StrategyDimension.Algebra, "addition group with difference"),
            Select(StrategyDimension.Workspace, "two fenwick arrays"),
            Select(StrategyDimension.Execution, "difference prefix queries")),
        Configure(
            typeof(RangeAddRangeQueryConfigurations), "LazySegment", "LazySumSegmentTree",
            Select(StrategyDimension.Topology, "binary segment tree"),
            Select(StrategyDimension.Storage, "segment tree array with lazy tags"),
            Select(StrategyDimension.Access, "range endpoints"),
            Select(StrategyDimension.Algebra, "addition monoid"),
            Select(StrategyDimension.Workspace, "tree and lazy tags"),
            Select(StrategyDimension.Execution, "lazy propagation updates")),
        Configure(
            typeof(RangeAddRangeQueryConfigurations), "DifferencesInFenwickTrees", "DifferenceTrees",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "fenwick trees"),
            Select(StrategyDimension.Access, "range endpoints"),
            Select(StrategyDimension.Algebra, "addition group with difference"),
            Select(StrategyDimension.Workspace, "pair of backing structures"),
            Select(StrategyDimension.Execution, "difference prefix queries")),
        Configure(
            typeof(RangeAddRangeQueryConfigurations), "DifferencesInSumFenwickTrees", "DifferenceTrees",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "sum fenwick trees"),
            Select(StrategyDimension.Access, "range endpoints"),
            Select(StrategyDimension.Algebra, "addition group with difference"),
            Select(StrategyDimension.Workspace, "pair of backing structures"),
            Select(StrategyDimension.Execution, "difference prefix queries")),
        Configure(
            typeof(RangeAddRangeQueryConfigurations), "DifferencesInSqrtBlocks", "DifferenceTrees",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "sqrt blocks"),
            Select(StrategyDimension.Access, "range endpoints"),
            Select(StrategyDimension.Algebra, "addition group with difference"),
            Select(StrategyDimension.Workspace, "pair of backing structures"),
            Select(StrategyDimension.Execution, "difference prefix queries")),
        Configure(
            typeof(RangeAddRangeQueryConfigurations), "SumRangeFenwick", "SumRangeFenwick",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "two specialised prefix arrays"),
            Select(StrategyDimension.Access, "range endpoints"),
            Select(StrategyDimension.Algebra, "addition group with difference"),
            Select(StrategyDimension.Workspace, "two specialised prefix arrays"),
            Select(StrategyDimension.Execution, "difference prefix queries")),
        Configure(
            typeof(RangeAddRangeQueryConfigurations), "PlainArray", "RangeAddArray",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "plain array"),
            Select(StrategyDimension.Access, "range endpoints"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "plain array"),
            Select(StrategyDimension.Execution, "write each element of the range")),

        // Point-add range-query family.
        Configure(
            typeof(PointAddRangeQueryConfigurations), "Fenwick", "FenwickTree",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "fenwick array"),
            Select(StrategyDimension.Access, "index and prefix"),
            Select(StrategyDimension.Algebra, "addition monoid"),
            Select(StrategyDimension.Workspace, "fenwick array"),
            Select(StrategyDimension.Execution, "low-bit prefix update and query")),
        Configure(
            typeof(PointAddRangeQueryConfigurations), "SumFenwick", "SumFenwickTree",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "specialised fenwick array"),
            Select(StrategyDimension.Access, "index and prefix"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "specialised fenwick array"),
            Select(StrategyDimension.Execution, "low-bit prefix update and query")),
        Configure(
            typeof(PointAddRangeQueryConfigurations), "AccumulatingSegmentTree", "PointAssignAsPointAdd",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "segment tree"),
            Select(StrategyDimension.Access, "index and range"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "backing tree"),
            Select(StrategyDimension.Execution, "point assign as point add")),
        Configure(
            typeof(PointAddRangeQueryConfigurations), "AccumulatingSumSegmentTree", "PointAssignAsPointAdd",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "sum segment tree"),
            Select(StrategyDimension.Access, "index and range"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "backing tree"),
            Select(StrategyDimension.Execution, "point assign as point add")),
        Configure(
            typeof(PointAddRangeQueryConfigurations), "AccumulatingBottomUp", "PointAssignAsPointAdd",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "bottom-up segment tree"),
            Select(StrategyDimension.Access, "index and range"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "backing tree"),
            Select(StrategyDimension.Execution, "point assign as point add")),
        Configure(
            typeof(PointAddRangeQueryConfigurations), "SqrtBlocks", "SqrtBlocks",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "sqrt-decomposed blocks"),
            Select(StrategyDimension.Access, "index and range"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "blocks and block sums"),
            Select(StrategyDimension.Execution, "block update and block/edge scan")),
        Configure(
            typeof(PointAddRangeQueryConfigurations), "PlainArray", "PointAddArray",
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "plain array"),
            Select(StrategyDimension.Access, "index and range"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "plain array"),
            Select(StrategyDimension.Execution, "update element and scan range")),

        // Rectangle query family.
        Configure(
            typeof(RectangleQueryConfigurations), "MatrixPrefix", "MatrixPrefixSums",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "prefix sum matrix"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "inclusion-exclusion over addition"),
            Select(StrategyDimension.Workspace, "prefix matrix"),
            Select(StrategyDimension.Execution, "four-corner constant-time query")),
        Configure(
            typeof(RectangleQueryConfigurations), "RowPrefix", "RowRangeQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "prefix sum rows"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "query each row and add")),
        Configure(
            typeof(RectangleQueryConfigurations), "RowsOfPrefixSums", "RowRangeQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "prefix sum rows"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "query each row and add")),
        Configure(
            typeof(RectangleQueryConfigurations), "RowFenwick", "RowRangeQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "fenwick tree rows"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "query each row and add")),
        Configure(
            typeof(RectangleQueryConfigurations), "RowsOfFenwickTrees", "RowRangeQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "fenwick tree rows"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "query each row and add")),
        Configure(
            typeof(RectangleQueryConfigurations), "RowsOfSumFenwickTrees", "RowRangeQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "sum fenwick rows"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "query each row and add")),
        Configure(
            typeof(RectangleQueryConfigurations), "RowsOfSqrtBlocks", "RowRangeQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "sqrt block rows"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "query each row and add")),
        Configure(
            typeof(RectangleQueryConfigurations), "RowsOfAccumulatingSumSegmentTrees", "RowRangeQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "accumulating sum segment tree rows"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "query each row and add")),
        Configure(
            typeof(RectangleQueryConfigurations), "MatrixFenwick", "MatrixFenwickTree",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "two-dimensional fenwick array"),
            Select(StrategyDimension.Access, "rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "matrix fenwick array"),
            Select(StrategyDimension.Execution, "four prefix queries over 2D Fenwick")),
        Configure(
            typeof(RectangleQueryConfigurations), "Scan", "MatrixFenwickScan",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "input grid"),
            Select(StrategyDimension.Access, "every cell in rectangle"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Execution, "scan every cell in rectangle")),

        // Point-add rectangle query family.
        Configure(
            typeof(PointAddRectangleQueryConfigurations), "MatrixFenwick", "PointAddMatrixFenwick",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "two-dimensional fenwick array"),
            Select(StrategyDimension.Access, "point and rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "matrix fenwick array"),
            Select(StrategyDimension.Execution, "point update and four prefix queries")),
        Configure(
            typeof(PointAddRectangleQueryConfigurations), "RowFenwick", "PointAddRowQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "row fenwick trees"),
            Select(StrategyDimension.Access, "point and rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "point update then row range queries")),
        Configure(
            typeof(PointAddRectangleQueryConfigurations), "RowsOfFenwickTrees", "PointAddRowQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "fenwick tree rows"),
            Select(StrategyDimension.Access, "point and rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "point update then row range queries")),
        Configure(
            typeof(PointAddRectangleQueryConfigurations), "RowsOfSumFenwickTrees", "PointAddRowQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "sum fenwick rows"),
            Select(StrategyDimension.Access, "point and rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "point update then row range queries")),
        Configure(
            typeof(PointAddRectangleQueryConfigurations), "RowsOfSqrtBlocks", "PointAddRowQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "sqrt block rows"),
            Select(StrategyDimension.Access, "point and rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "point update then row range queries")),
        Configure(
            typeof(PointAddRectangleQueryConfigurations), "RowsOfAccumulatingSumSegmentTrees", "PointAddRowQueries",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "accumulating sum segment tree rows"),
            Select(StrategyDimension.Access, "point and rectangle corners"),
            Select(StrategyDimension.Algebra, "addition over rows"),
            Select(StrategyDimension.Workspace, "row structures"),
            Select(StrategyDimension.Execution, "point update then row range queries")),
        Configure(
            typeof(PointAddRectangleQueryConfigurations), "Scan", "PointAddMatrixScan",
            Select(StrategyDimension.Topology, "two-dimensional grid"),
            Select(StrategyDimension.Storage, "mutable grid"),
            Select(StrategyDimension.Access, "point and rectangle cells"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Execution, "update cell and scan rectangle")),

        // Substring index family (law-suite configurations).
        Configure(
            typeof(SubstringIndexConfigurations), "SortedSuffixArray", "SuffixArrayIndex",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "sorted suffix order"),
            Select(StrategyDimension.Storage, "suffix order and lcp arrays"),
            Select(StrategyDimension.Access, "binary search on suffix order"),
            Select(StrategyDimension.Algebra, "substring matching over order"),
            Select(StrategyDimension.Workspace, "order and common-prefix arrays"),
            Select(StrategyDimension.Execution, "binary search over sorted suffixes")),
        Configure(
            typeof(SubstringIndexConfigurations), "CompressedSuffixTree", "SuffixTree",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "compressed suffix trie"),
            Select(StrategyDimension.Storage, "text-range edge labels"),
            Select(StrategyDimension.Access, "edge-label walk"),
            Select(StrategyDimension.Algebra, "substring matching over edge labels"),
            Select(StrategyDimension.Workspace, "trie nodes and edges"),
            Select(StrategyDimension.Execution, "walk edge labels")),
        Configure(
            typeof(SubstringIndexConfigurations), "MinimalSuffixAutomaton", "SuffixAutomaton",
            Select(StrategyDimension.Identity, "text positions"),
            Select(StrategyDimension.Topology, "minimal substring automaton"),
            Select(StrategyDimension.Storage, "automaton states and transitions"),
            Select(StrategyDimension.Access, "transition per character"),
            Select(StrategyDimension.Algebra, "occurrence counts on states"),
            Select(StrategyDimension.Workspace, "automaton states"),
            Select(StrategyDimension.Execution, "walk transitions")),
        Configure(
            typeof(SubstringIndexConfigurations), "HashedText", "HashedTextIndex",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Storage, "prefix hash arrays"),
            Select(StrategyDimension.Access, "hash window comparison"),
            Select(StrategyDimension.Algebra, "polynomial hash equality"),
            Select(StrategyDimension.Workspace, "prefix hash arrays"),
            Select(StrategyDimension.Execution, "slide hash window per pattern")),

        // Substring index benchmark-strategy family.
        Configure(
            typeof(SubstringIndexBenchmarkConfigurations), "SortedSuffixArray", "SortedSuffixArrayStrategy",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "sorted suffix order"),
            Select(StrategyDimension.Storage, "suffix order and lcp arrays"),
            Select(StrategyDimension.Access, "binary search on suffix order"),
            Select(StrategyDimension.Algebra, "substring matching over order"),
            Select(StrategyDimension.Workspace, "order and common-prefix arrays"),
            Select(StrategyDimension.Execution, "binary search over sorted suffixes")),
        Configure(
            typeof(SubstringIndexBenchmarkConfigurations), "CompressedSuffixTree", "CompressedSuffixTreeStrategy",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "compressed suffix trie"),
            Select(StrategyDimension.Storage, "text-range edge labels"),
            Select(StrategyDimension.Access, "edge-label walk"),
            Select(StrategyDimension.Algebra, "substring matching over edge labels"),
            Select(StrategyDimension.Workspace, "trie nodes and edges"),
            Select(StrategyDimension.Execution, "walk edge labels")),
        Configure(
            typeof(SubstringIndexBenchmarkConfigurations), "MinimalSuffixAutomaton", "MinimalSuffixAutomatonStrategy",
            Select(StrategyDimension.Identity, "text positions"),
            Select(StrategyDimension.Topology, "minimal substring automaton"),
            Select(StrategyDimension.Storage, "automaton states and transitions"),
            Select(StrategyDimension.Access, "transition per character"),
            Select(StrategyDimension.Algebra, "occurrence counts on states"),
            Select(StrategyDimension.Workspace, "automaton states"),
            Select(StrategyDimension.Execution, "walk transitions")),
        Configure(
            typeof(SubstringIndexBenchmarkConfigurations), "HashedText", "HashedTextStrategy",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Storage, "prefix hash arrays"),
            Select(StrategyDimension.Access, "hash window comparison"),
            Select(StrategyDimension.Algebra, "polynomial hash equality"),
            Select(StrategyDimension.Workspace, "prefix hash arrays"),
            Select(StrategyDimension.Execution, "slide hash window per pattern")),

        // Common-prefix query family.
        Configure(
            typeof(CommonPrefixConfigurations), "SuffixArrayOverSegmentTree", "LongestCommonPrefixQueries",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "suffix array with lcp table"),
            Select(StrategyDimension.Storage, "segment tree"),
            Select(StrategyDimension.Access, "suffix range between two suffixes"),
            Select(StrategyDimension.Algebra, "range minimum over adjacent lcp"),
            Select(StrategyDimension.Workspace, "backing range-minimum structure"),
            Select(StrategyDimension.Execution, "suffix array search then range-minimum query")),
        Configure(
            typeof(CommonPrefixConfigurations), "SuffixArrayOverBottomUpTree", "LongestCommonPrefixQueries",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "suffix array with lcp table"),
            Select(StrategyDimension.Storage, "bottom-up segment tree"),
            Select(StrategyDimension.Access, "suffix range between two suffixes"),
            Select(StrategyDimension.Algebra, "range minimum over adjacent lcp"),
            Select(StrategyDimension.Workspace, "backing range-minimum structure"),
            Select(StrategyDimension.Execution, "suffix array search then range-minimum query")),
        Configure(
            typeof(CommonPrefixConfigurations), "SuffixArrayOverSparseTable", "LongestCommonPrefixQueries",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "suffix array with lcp table"),
            Select(StrategyDimension.Storage, "sparse table"),
            Select(StrategyDimension.Access, "suffix range between two suffixes"),
            Select(StrategyDimension.Algebra, "range minimum over adjacent lcp"),
            Select(StrategyDimension.Workspace, "backing range-minimum structure"),
            Select(StrategyDimension.Execution, "suffix array search then range-minimum query")),
        Configure(
            typeof(CommonPrefixConfigurations), "Hashed", "HashedCommonPrefix",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Storage, "prefix hash arrays"),
            Select(StrategyDimension.Access, "hash equality of a prefix window"),
            Select(StrategyDimension.Algebra, "polynomial hash equality"),
            Select(StrategyDimension.Workspace, "prefix hash arrays"),
            Select(StrategyDimension.Execution, "binary search on hash equality")),
        Configure(
            typeof(CommonPrefixConfigurations), "Direct", "DirectCommonPrefix",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Storage, "input text"),
            Select(StrategyDimension.Access, "compare characters directly"),
            Select(StrategyDimension.Algebra, "character equality"),
            Select(StrategyDimension.Execution, "direct character scan")),

        // Multi-pattern matcher family.
        Configure(
            typeof(MultiPatternMatcherConfigurations), "Automaton", "AhoCorasick",
            Select(StrategyDimension.Identity, "pattern strings"),
            Select(StrategyDimension.Topology, "automaton with failure links"),
            Select(StrategyDimension.Storage, "automaton trie with fail links"),
            Select(StrategyDimension.Access, "single pass over text"),
            Select(StrategyDimension.Algebra, "pattern output sets"),
            Select(StrategyDimension.Workspace, "automaton nodes and failure links"),
            Select(StrategyDimension.Execution, "one pass through automaton transitions")),
        Configure(
            typeof(MultiPatternMatcherConfigurations), "PerPatternPrefixFunction", "PerPatternMatcher",
            Select(StrategyDimension.Identity, "pattern strings"),
            Select(StrategyDimension.Topology, "per-pattern linear scan"),
            Select(StrategyDimension.Storage, "one preprocessed pattern structure"),
            Select(StrategyDimension.Access, "scan text per pattern"),
            Select(StrategyDimension.Algebra, "pattern match detection"),
            Select(StrategyDimension.Workspace, "per-pattern preprocessing"),
            Select(StrategyDimension.Execution, "prefix function")),
        Configure(
            typeof(MultiPatternMatcherConfigurations), "PerPatternZFunction", "PerPatternMatcher",
            Select(StrategyDimension.Identity, "pattern strings"),
            Select(StrategyDimension.Topology, "per-pattern linear scan"),
            Select(StrategyDimension.Storage, "one preprocessed pattern structure"),
            Select(StrategyDimension.Access, "scan text per pattern"),
            Select(StrategyDimension.Algebra, "pattern match detection"),
            Select(StrategyDimension.Workspace, "per-pattern preprocessing"),
            Select(StrategyDimension.Execution, "z function")),
        Configure(
            typeof(MultiPatternMatcherConfigurations), "PerPatternRollingHash", "PerPatternMatcher",
            Select(StrategyDimension.Identity, "pattern strings"),
            Select(StrategyDimension.Topology, "per-pattern linear scan"),
            Select(StrategyDimension.Storage, "one preprocessed pattern structure"),
            Select(StrategyDimension.Access, "scan text per pattern"),
            Select(StrategyDimension.Algebra, "pattern match detection"),
            Select(StrategyDimension.Workspace, "per-pattern preprocessing"),
            Select(StrategyDimension.Execution, "rolling hash")),
        Configure(
            typeof(MultiPatternMatcherConfigurations), "LengthBuckets", "LengthBucketMatcher",
            Select(StrategyDimension.Identity, "pattern strings"),
            Select(StrategyDimension.Topology, "length-bucketed pattern lists"),
            Select(StrategyDimension.Storage, "buckets by pattern length"),
            Select(StrategyDimension.Access, "bucket lookup by window length"),
            Select(StrategyDimension.Algebra, "pattern match detection"),
            Select(StrategyDimension.Workspace, "pattern buckets"),
            Select(StrategyDimension.Execution, "bucket lookup per text window length")),
        Configure(
            typeof(MultiPatternMatcherConfigurations), "Naive", "NaivePatternMatcher",
            Select(StrategyDimension.Identity, "pattern strings"),
            Select(StrategyDimension.Storage, "pattern list and text"),
            Select(StrategyDimension.Access, "scan every pattern at every position"),
            Select(StrategyDimension.Algebra, "pattern match detection"),
            Select(StrategyDimension.Execution, "compare each pattern at each position")),
    ];

    /// <summary>Gets the templates declared for a family declaration class.</summary>
    /// <param name="family">The family declaration class.</param>
    /// <returns>The family's templates, in declaration order.</returns>
    public static IReadOnlyList<ImplementationTemplate> TemplatesOf(Type family) =>
        [.. Templates.Where(template => template.Family == family)];

    /// <summary>Gets the dimension selections of one configuration, or null when the family is not modeled yet.</summary>
    /// <param name="family">The family declaration class.</param>
    /// <param name="configuration">The configuration's name.</param>
    /// <returns>The configuration's template and selections, or null.</returns>
    public static ConfigurationDimensions? ConfigurationOf(Type family, string configuration) =>
        Configurations.FirstOrDefault(entry => entry.Family == family && entry.Configuration == configuration);

    /// <summary>Checks the model against the declared families and configurations.</summary>
    /// <param name="families">Every declared family.</param>
    /// <returns>One finding for each structural defect; empty when the model is consistent.</returns>
    public static IReadOnlyList<string> Findings(IReadOnlyList<DeclaredFamily> families)
    {
        var findings = new List<string>();
        var familyByType = families.ToDictionary(family => family.Declaration);
        var configurationNames = families.ToDictionary(family => family.Declaration, family => family.Configurations.Select(configuration => configuration.Name).ToHashSet(StringComparer.Ordinal));

        foreach (var group in Templates.GroupBy(template => template.Family))
        {
            if (!familyByType.ContainsKey(group.Key))
            {
                findings.Add($"template family {group.Key.Name} is not declared");
                continue;
            }

            foreach (var duplicate in group.GroupBy(template => template.Name, StringComparer.Ordinal).Where(names => names.Count() > 1))
            {
                findings.Add($"{group.Key.Name} declares template {duplicate.Key} more than once");
            }

            foreach (var template in group)
            {
                CheckTemplate(template, findings);
            }

            var modeled = Configurations.Where(entry => entry.Family == group.Key).Select(entry => entry.Configuration).ToHashSet(StringComparer.Ordinal);
            foreach (var missing in configurationNames[group.Key].Where(name => !modeled.Contains(name)).Order(StringComparer.Ordinal))
            {
                findings.Add($"{group.Key.Name} models templates but its configuration {missing} has no dimension declaration");
            }
        }

        CheckConfigurations(familyByType, configurationNames, findings);
        return findings;
    }

    private static void CheckTemplate(ImplementationTemplate template, List<string> findings)
    {
        if (string.IsNullOrWhiteSpace(template.Machinery))
        {
            findings.Add($"{template.Family.Name}.{template.Name} states no machinery");
        }

        foreach (var duplicate in template.Dimensions.GroupBy(dimension => dimension.Dimension).Where(group => group.Count() > 1))
        {
            findings.Add($"{template.Family.Name}.{template.Name} declares dimension {duplicate.Key} more than once");
        }

        foreach (var dimension in template.Dimensions)
        {
            if (string.IsNullOrWhiteSpace(dimension.Compatibility))
            {
                findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} has no compatibility statement");
            }

            if (dimension.State is ImplementationDimensionState.Open or ImplementationDimensionState.Bound)
            {
                if (dimension.ValidRealizations.Count == 0)
                {
                    findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} is {dimension.State} with no valid realization");
                }

                if (dimension.ValidRealizations.Distinct(StringComparer.Ordinal).Count() != dimension.ValidRealizations.Count)
                {
                    findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} repeats a valid realization");
                }
            }
            else if (dimension.ValidRealizations.Count != 0)
            {
                findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} is {dimension.State} but lists valid realizations");
            }
        }
    }

    private static void CheckConfigurations(
        IReadOnlyDictionary<Type, DeclaredFamily> families,
        IReadOnlyDictionary<Type, HashSet<string>> configurationNames,
        List<string> findings)
    {
        foreach (var entry in Configurations)
        {
            if (!families.ContainsKey(entry.Family))
            {
                findings.Add($"configuration {entry.Family.Name}.{entry.Configuration} names an undeclared family");
                continue;
            }

            if (!configurationNames[entry.Family].Contains(entry.Configuration))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} is not a declared configuration");
            }

            var template = Templates.FirstOrDefault(candidate => candidate.Family == entry.Family && candidate.Name == entry.Template);
            if (template is null)
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} names template {entry.Template}, which the family does not declare");
                continue;
            }

            var applicable = template.Dimensions
                .Where(dimension => dimension.State is ImplementationDimensionState.Open or ImplementationDimensionState.Bound)
                .ToDictionary(dimension => dimension.Dimension);

            foreach (var duplicate in entry.Selections.GroupBy(selection => selection.Dimension).Where(group => group.Count() > 1))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} selects dimension {duplicate.Key} more than once");
            }

            foreach (var selection in entry.Selections)
            {
                if (!applicable.TryGetValue(selection.Dimension, out var dimension))
                {
                    findings.Add($"{entry.Family.Name}.{entry.Configuration} selects {selection.Dimension}, which template {template.Name} does not make applicable");

                    continue;
                }

                if (!dimension.ValidRealizations.Contains(selection.Realization, StringComparer.Ordinal))
                {
                    findings.Add($"{entry.Family.Name}.{entry.Configuration} selects {selection.Realization} for {selection.Dimension}, not one of template {template.Name}'s valid realizations");
                }
            }

            foreach (var missing in applicable.Keys.Where(dimension => entry.Selections.All(selection => selection.Dimension != dimension)))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} does not select a realization for {missing}");
            }
        }
    }

    private static ImplementationTemplate Template(
        Type family,
        string name,
        Rung rung,
        string machinery,
        params ImplementationDimension[] dimensions) =>
        new(family, name, rung, machinery, dimensions);

    private static ConfigurationDimensions Configure(
        Type family,
        string configuration,
        string template,
        params DimensionRealization[] selections) =>
        new(family, configuration, template, selections);

    private static DimensionRealization Select(StrategyDimension dimension, string realization) =>
        new(dimension, realization);

    private static ImplementationDimension Open(StrategyDimension dimension, string compatibility, params string[] validRealizations) =>
        new(dimension, ImplementationDimensionState.Open, validRealizations, compatibility);

    private static ImplementationDimension Bound(StrategyDimension dimension, string compatibility, params string[] validRealizations) =>
        new(dimension, ImplementationDimensionState.Bound, validRealizations, compatibility);

    private static ImplementationDimension Eliminated(StrategyDimension dimension, string compatibility) =>
        new(dimension, ImplementationDimensionState.Eliminated, [], compatibility);

    private static ImplementationDimension NotApplicable(StrategyDimension dimension, string compatibility) =>
        new(dimension, ImplementationDimensionState.NotApplicable, [], compatibility);
}
