using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Experiments.Families.PriorityQueues;
using DSAExperimentation.Experiments.Families.Sequences;
using DSAExperimentation.Experiments.Families.Trees;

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
