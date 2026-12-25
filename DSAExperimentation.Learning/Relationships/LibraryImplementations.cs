using BranchAndBoundSearch = DSAExperimentation.Algorithms.Search.BranchAndBound.BranchAndBound;
using DSAExperimentation.Algorithms.Search.Backtracking;
using DSAExperimentation.Algorithms.Search.DynamicProgramming;
using DSAExperimentation.Algorithms.Search.ExactCover;
using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.Prefixes;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Automata;
using DSAExperimentation.Relations.Graphs.Connectivity;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Graphs.Traversal.BreadthFirst;
using DSAExperimentation.Relations.Graphs.Traversal.DepthFirst;
using RetrogradeConcept = DSAExperimentation.Learning.Concepts.RetrogradeAnalysis;
using RetrogradeEngine = DSAExperimentation.Algorithms.Search.GameSearch.RetrogradeAnalysis;

namespace DSAExperimentation.Learning.Relationships;

// The library types each curated concept's implementations section names (ARCHITECTURE 21.4): the
// concepts whose specializations carry no record - and so no record-named implementations - say here,
// with typeof, which library types realize them, and the page's implementations section reads these
// rows instead of "none recorded". A concept whose record already names its implementations is left
// to the record, which pairs them with the specialization the reader is looking at.
internal static class LibraryImplementations
{
    internal static IReadOnlyList<Relationship> All { get; } =
    [
        // Frontier exploration: the topology walkers and the open-successor walker.
        Relationship.Implements(
            typeof(BreadthFirstTraversal),
            typeof(FrontierExploration),
            "DSAExperimentation/Relations/Graphs/Traversal/BreadthFirst/BreadthFirstTraversal.cs"),
        Relationship.Implements(
            typeof(DepthFirstTraversal),
            typeof(FrontierExploration),
            "DSAExperimentation/Relations/Graphs/Traversal/DepthFirst/DepthFirstTraversal.cs"),
        Relationship.Implements(
            typeof(DepthFirstSearch),
            typeof(FrontierExploration),
            "DSAExperimentation/Relations/Graphs/Traversal/DepthFirst/DepthFirstSearch.cs"),

        // The weighted search is the same loop over a priority frontier.
        Relationship.Implements(
            typeof(ShortestPath),
            typeof(ShortestPathRelaxation),
            "DSAExperimentation/Relations/Graphs/ShortestPaths/ShortestPath.cs"),
        Relationship.Implements(
            typeof(SlidingWindowSearch),
            typeof(SlidingWindowMaintenance),
            "DSAExperimentation/Algorithms/Sequences/SlidingWindow/SlidingWindowSearch.cs"),

        // Recursive decomposition: the binary-tree fold has no type of its own - it is TreeFold over
        // the positional topology - so its concept page names the configuration's types where no
        // specialization record names them.
        Relationship.Implements(
            typeof(BinaryTreeTopology<>),
            typeof(BinaryTreeFold),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Binary/BinaryTreeTopology.cs"),
        Relationship.Implements(
            typeof(BinaryTreeChildren<>),
            typeof(BinaryTreeFold),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Binary/BinaryTreeChildren.cs"),
        Relationship.Implements(
            typeof(TreeMetrics),
            typeof(BinaryTreeFold),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Metrics/TreeMetrics.cs"),

        // Candidate dominance: the monotone deque and the paired-extrema window.
        Relationship.Implements(
            typeof(MonotonicDeque<,>),
            typeof(CandidateDominance),
            "DSAExperimentation/DataStructures/Sequences/Deques/Monotonic/MonotonicDeque.cs"),
        Relationship.Implements(
            typeof(MinMaxWindow<>),
            typeof(CandidateDominance),
            "DSAExperimentation/DataStructures/Sequences/Deques/Monotonic/MinMaxWindow.cs"),
        Relationship.Implements(
            typeof(ParetoFrontier<,>),
            typeof(CandidateDominance),
            "DSAExperimentation/DataStructures/Associative/ParetoFrontier.cs"),

        // Equivalence relations: the partition and its two graph computations.
        Relationship.Implements(
            typeof(DisjointSet),
            typeof(PartitionMaintenance),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/DisjointSets/DisjointSet.cs"),
        Relationship.Implements(
            typeof(KeyedDisjointSet<>),
            typeof(PartitionMaintenance),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/DisjointSets/KeyedDisjointSet.cs"),
        Relationship.Implements(
            typeof(ConnectedComponents),
            typeof(ReachabilityComponents),
            "DSAExperimentation/Relations/Graphs/Connectivity/ConnectedComponents.cs"),
        Relationship.Implements(
            typeof(StronglyConnectedComponents),
            typeof(MutualReachabilityComponents),
            "DSAExperimentation/Relations/Graphs/Connectivity/StronglyConnectedComponents.cs"),

        // Constraint satisfaction: the shared-state search and its exact-cover specialization.
        Relationship.Implements(
            typeof(Backtrack),
            typeof(BacktrackingSearch),
            "DSAExperimentation/Algorithms/Search/Backtracking/Backtrack.cs"),
        Relationship.Implements(
            typeof(AlgorithmX),
            typeof(ExactCoverSearch),
            "DSAExperimentation/Algorithms/Search/ExactCover/AlgorithmX.cs"),

        // Prefix and suffix indexing: the word trie and the text's three indexes.
        Relationship.Implements(
            typeof(Trie<,>),
            typeof(PrefixKeyIndex),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Tries/Trie.cs"),
        Relationship.Implements(
            typeof(PrefixMapAsPrefixSet<>),
            typeof(PrefixKeyIndex),
            "DSAExperimentation/DataStructures/Capabilities/Prefixes/PrefixMapAsPrefixSet.cs"),
        Relationship.Implements(
            typeof(SuffixTree),
            typeof(SuffixTextIndex),
            "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Tries/SuffixTree.cs"),
        Relationship.Implements(
            typeof(SuffixArrayIndex),
            typeof(SuffixTextIndex),
            "DSAExperimentation/DataStructures/Sequences/Text/SuffixArrayIndex.cs"),
        Relationship.Implements(
            typeof(SuffixAutomaton),
            typeof(SuffixTextIndex),
            "DSAExperimentation/Relations/Graphs/Automata/SuffixAutomaton.cs"),

        // State-space optimization: the dictionary and dense caches.
        Relationship.Implements(
            typeof(Memoizer),
            typeof(MemoizedRecurrence),
            "DSAExperimentation/Algorithms/Search/DynamicProgramming/Memoizer.cs"),
        Relationship.Implements(
            typeof(DenseMemoizer),
            typeof(MemoizedRecurrence),
            "DSAExperimentation/Algorithms/Search/DynamicProgramming/DenseMemoizer.cs"),
        Relationship.Implements(
            typeof(Tabulation),
            typeof(MemoizedRecurrence),
            "DSAExperimentation/Algorithms/Search/DynamicProgramming/Tabulation.cs"),
        Relationship.Implements(
            typeof(RollingTabulation),
            typeof(MemoizedRecurrence),
            "DSAExperimentation/Algorithms/Search/DynamicProgramming/RollingTabulation.cs"),
        Relationship.Implements(
            typeof(BranchAndBoundSearch),
            typeof(BoundedOptimization),
            "DSAExperimentation/Algorithms/Search/BranchAndBound/BranchAndBound.cs"),

        // Adversarial search: the forward engine, its window-pruned configuration, and the two
        // specialized values.
        Relationship.Implements(
            typeof(Negamax),
            typeof(AdversarialSearch),
            "DSAExperimentation/Algorithms/Search/GameSearch/Negamax.cs"),
        Relationship.Implements(
            typeof(AlphaBeta),
            typeof(AdversarialSearch),
            "DSAExperimentation/Algorithms/Search/GameSearch/AlphaBeta.cs"),
        Relationship.Implements(
            typeof(RetrogradeEngine),
            typeof(RetrogradeConcept),
            "DSAExperimentation/Algorithms/Search/GameSearch/RetrogradeAnalysis.cs"),
        Relationship.Implements(
            typeof(SpragueGrundy),
            typeof(ImpartialGameValue),
            "DSAExperimentation/Algorithms/Search/GameSearch/SpragueGrundy.cs"),
    ];
}
