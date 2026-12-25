using DSAExperimentation.Algorithms.Search.Backtracking;
using DSAExperimentation.Algorithms.Search.BranchAndBound;
using DSAExperimentation.Algorithms.Search.DynamicProgramming;
using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.DataStructures.Capabilities.Prefixes;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using BinaryHeapConcept = DSAExperimentation.Learning.Concepts.BinaryHeap;
using PriorityQueueConcept = DSAExperimentation.Learning.Concepts.PriorityQueue;

namespace DSAExperimentation.Learning.Relationships;

// The contracts that state the curated concepts in code (owner, 2026-12-08; ARCHITECTURE 21.4, states): a
// concept is knowledge, its contract is the code that states its operations and laws, and the library types
// that implement the contract are found by the index from the interfaces themselves. One row per concept
// whose statement is a single contract; a concept with no such interface - partition maintenance over the
// disjoint-set classes, the folds over an algebra and a topology together - has none rather than a guess.
internal static class ContractStatements
{
    internal static IReadOnlyList<Relationship> All { get; } =
    [
        // A linked configuration is a rooted functional graph: the graph-tier capability states its
        // unary forward successor relation, while the node template and linked topology witnesses stay
        // in Sequences/Linked beside the node they read.
        Relationship.States(
            typeof(ITrySuccessor<>),
            typeof(LinkedListTraversal),
            "DSAExperimentation/DataStructures/Graphs/ITrySuccessor.cs"),

        Relationship.States(
            typeof(IPriorityQueue<,>),
            typeof(PriorityQueueConcept),
            "DSAExperimentation/Relations/Orders/PriorityQueues/IPriorityQueue.cs"),

        // The binary heap's contract is the composite's closed instance over BinaryHeapIndex (R4); the
        // generic definition is what the index names.
        Relationship.States(
            typeof(ICompleteTreeHeap<,,>),
            typeof(BinaryHeapConcept),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps/ICompleteTreeHeap.cs"),
        Relationship.States(
            typeof(IOrderedSet<>),
            typeof(OrderedSet),
            "DSAExperimentation/DataStructures/Capabilities/OrderedSets/IOrderedSet.cs"),
        Relationship.States(
            typeof(IRangeQuery<>),
            typeof(RangeAggregation),
            "DSAExperimentation/DataStructures/Capabilities/RangeQueries/IRangeQuery.cs"),
        Relationship.States(
            typeof(IPrefixSet),
            typeof(PrefixKeyIndex),
            "DSAExperimentation/DataStructures/Capabilities/Prefixes/IPrefixSet.cs"),
        Relationship.States(
            typeof(IRecurrence<,>),
            typeof(MemoizedRecurrence),
            "DSAExperimentation/Algorithms/Search/DynamicProgramming/IRecurrence.cs"),
        Relationship.States(
            typeof(IBacktrackingRules<,>),
            typeof(BacktrackingSearch),
            "DSAExperimentation/Algorithms/Search/Backtracking/IBacktrackingRules.cs"),
        Relationship.States(
            typeof(IBranchAndBoundRules<,>),
            typeof(BoundedOptimization),
            "DSAExperimentation/Algorithms/Search/BranchAndBound/IBranchAndBoundRules.cs"),

        // The algebraic laws are stated by the monoid chain's head, a Domain model.
        Relationship.StatesDomain(
            typeof(IMonoid<>),
            typeof(AlgebraicLaw),
            "DSAExperimentation/Domain/Mathematics/Algebra/Monoids/IMonoid.cs"),
    ];
}
