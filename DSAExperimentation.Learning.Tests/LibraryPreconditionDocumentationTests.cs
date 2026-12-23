namespace DSAExperimentation.Learning.Tests;

// Precondition-documentation guard for library APIs: an API whose capability does not carry a guarantee
// must state that precondition in its own source documentation, keeping access capability separate
// from the mathematical guarantee the algorithm needs.
public sealed class LibraryPreconditionDocumentationTests
{
    private static readonly string[] UncheckedPreconditionMarkers =
    [
        "trusted precondition",
        "unchecked precondition",
        "unenforced precondition",
        "precondition is unenforced",
        "precondition law",
        "precondition law, unchecked",
        "precondition, unchecked",
        "caller's precondition",
        "precondition:",
        "precondition",
    ];

    private static readonly Dictionary<string, string[]> ExpectedPreconditions = new(StringComparer.Ordinal)
    {
        ["DSAExperimentation/Algorithms/Graphs/Traversal/DepthFirst/DepthFirstSearch.cs"] =
            ["Precondition law: successors must produce a finite reachable set from start", "unchecked-precondition shape"],
        ["DSAExperimentation/Domain/Mathematics/Algebra/Rings/LeastCommonMultiple.cs"] =
            ["Precondition law: the answer must fit in Integer", "wraps silently rather than throwing"],
        ["DSAExperimentation/Algorithms/Search/Backtracking/Backtrack.cs"] =
            ["Precondition law", "Candidates must eventually stop offering legal"],
        ["DSAExperimentation/Algorithms/Sequences/Sorting/MergeSort.cs"] =
            ["No precondition law analogous to BinarySearch's sortedness", "postcondition, not an assumed input"],
        ["DSAExperimentation/Algorithms/Graphs/Bipartiteness/BipartiteCheck.cs"] =
            ["Two unenforced preconditions", "caller's adjacency is symmetric"],
        ["DSAExperimentation/Algorithms/Graphs/Connectivity/BridgesAndArticulationPoints.cs"] =
            ["documented away as an unenforced precondition", "symmetric edge back to the immediate parent"],
        ["DSAExperimentation/Algorithms/Graphs/Connectivity/StronglyConnectedComponents.cs"] =
            ["Unenforced precondition", "nodes must include a representative from"],
        ["DSAExperimentation/Algorithms/Graphs/MinimumSpanningTrees/MinimumSpanningTree.cs"] =
            ["incomplete-vertices precondition violation", "same \"unchecked precondition\" treatment"],
        ["DSAExperimentation/Domain/Mathematics/Algebra/Rings/GreatestCommonDivisor.cs"] =
            ["Precondition law, unchecked", "Integer.MinValue has no magnitude"],
        ["DSAExperimentation/DataStructures/Associative/IParetoOrder.cs"] =
            ["Precondition law, unchecked", "strict partial order"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/Segment/SegmentTree.cs"] =
            ["unenforced precondition laws", "TOperation.Combine must be associative"],
        ["DSAExperimentation/DataStructures/Sequences/Deques/Monotonic/MinMaxWindow.cs"] =
            ["Precondition law, unchecked", "positions are pushed in non-decreasing order"],
        ["DSAExperimentation/Domain/Mathematics/Algebra/Monoids/IMonoid.cs"] =
            ["Associativity is an unenforced precondition law", "wrong combined value"],
        ["DSAExperimentation/DataStructures/Capabilities/PriorityQueues/BucketQueue.cs"] =
            ["IBucketKey's precondition law", "Memory is one bucket per key"],
        ["DSAExperimentation/DataStructures/Capabilities/PriorityQueues/IBucketKey.cs"] =
            ["both are precondition laws", "every key must be non-negative"],
        ["DSAExperimentation/Algorithms/Graphs/Dags/Trees/Folding/BinarySlotFold.cs"] =
            ["Trusted precondition: IBinaryChildSlotsSource promises slot access, not a tree", "acyclicity and unique ancestry"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/IBinaryChildSlots.cs"] =
            ["trusted precondition", "cyclic graph"],
        ["DSAExperimentation/Algorithms/Sequences/Searching/BinarySearch.cs"] =
            ["unchecked precondition", "already sorted"],
        ["DSAExperimentation/Algorithms/Sequences/Searching/IMonotonePredicate.cs"] =
            ["Monotonicity is a precondition law", "stated and never checked"],
        ["DSAExperimentation/DataStructures/Sequences/Deques/Monotonic/MonotonicDeque.cs"] =
            ["Precondition law, unchecked", "non-decreasing order"],
        ["DSAExperimentation/DataStructures/Sequences/Aggregates/PrefixSums.cs"] =
            ["TOperation must be a group", "precondition that is the caller's"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Forests/FenwickTree.cs"] =
            ["TOperation must be an abelian group", "Unenforced precondition law"],
        ["DSAExperimentation/Algorithms/Graphs/TopologicalSort/TopologicalSort.cs"] =
            ["precondition is unenforced", "missing ancestor"],
        ["DSAExperimentation/Algorithms/Search/DynamicProgramming/Memoizer.cs"] =
            ["Unchecked precondition", "well-founded"],
        ["DSAExperimentation/Algorithms/Search/DynamicProgramming/DenseMemoizer.cs"] =
            ["states must be well-founded", "IndexOutOfRangeException"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/BinaryTreeTopology.cs"] =
            ["claim is the caller's precondition", "unique ancestry"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/ITreeTopology.cs"] =
            ["unique ancestry", "caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Forests/DisjointSet.cs"] =
            ["unchecked-by-this-type precondition", "out-of-range"],
        ["DSAExperimentation/DataStructures/Sequences/Text/SuffixArrayIndex.cs"] =
            ["unenforced precondition", "same one"],
        ["DSAExperimentation/DataStructures/Graphs/Automata/SuffixAutomaton.cs"] =
            ["precondition like BinarySearch's sortedness", "no public method here mutates state"],
        ["DSAExperimentation/DataStructures/Sequences/Text/RollingHash.cs"] =
            ["unenforced precondition", "same shape as BinarySearch"],
        ["DSAExperimentation/Algorithms/Graphs/Dags/Trees/Reducing/IBinaryOrderStrategy.cs"] =
            ["BinaryTreeForm's slots", "caller's precondition for a"],
        ["DSAExperimentation/Algorithms/Graphs/ShortestPaths/ShortestPath.DecreaseKey.cs"] =
            ["non-negative weights are the caller's precondition"],
        ["DSAExperimentation/Algorithms/Sequences/SlidingWindow/SlidingWindowSteps.cs"] =
            ["states the monotonicity law", "caller's precondition"],
        ["DSAExperimentation/DataStructures/Capabilities/Windows/IWindowAggregate.cs"] =
            ["a precondition, unchecked", "after pushes at non-decreasing positions"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/IDagSuccessors.cs"] =
            ["construction-preserved, validated, or the caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/IDagTopology.cs"] =
            ["caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/Search/FindClosest.cs"] =
            ["Precondition: root, if non-null, roots a validly BST-ordered tree"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/Search/Treap.cs"] =
            ["adversarial priority stream could degrade it", "caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/SlotTreeAsRightToLeftBinaryTree.cs"] =
            ["validated at construction", "caller's precondition for BinaryTreeNode nodes"],
        ["DSAExperimentation/DataStructures/Graphs/ITrySuccessor.cs"] =
            ["Termination is the caller's precondition", "Nothing", "requires false ever to be reached"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/IParentStep.cs"] =
            ["this interface itself states only the caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/ParentChain.cs"] =
            ["acyclicity is the caller's precondition", "realize construction-preserved by arithmetic"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/ITreeSuccessors.cs"] =
            ["construction-preserved, validated, or the caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Quad/QuadTreeGrid.cs"] =
            ["Presumes what QuadTreeNode's own invariant promises", "caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Quad/QuadTreeNode.cs"] =
            ["by the caller's precondition, QuadTreeGrid presumes it"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Quad/QuadTreeSuccessors.cs"] =
            ["tree promise is trusted", "caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/RootedTreeTopology.cs"] =
            ["claim is the caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/SlotTreeSuccessors.cs"] =
            ["BinaryTreeForm's slots", "caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/StaticTreeSuccessors.cs"] =
            ["validated, or the caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/BinarySlots.cs"] =
            ["any other is the caller's precondition broken"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/BitTrie.cs"] =
            ["Precondition: Count > 0", "shared with CountedBitTrie"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/CountedBitTrie.cs"] =
            ["Precondition: Count > 0", "shared with BitTrie"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/ILetteredTrieChildStore.cs"] =
            ["caller's precondition to keep"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/MaxXorWalk.cs"] =
            ["Precondition: the root holds a value", "walk holds one (see the precondition)"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/PooledCountedBitTrie.cs"] =
            ["Precondition: Count > 0", "node's count is the sum of its children's"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/TwoFieldBitTrie.cs"] =
            ["Precondition: Count > 0", "Every Insert walks all 32 levels"],
        ["DSAExperimentation/DataStructures/Graphs/IDenseVertices.cs"] =
            ["a vertex outside the universe is the caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Properties/DenseVertexMap.cs"] =
            ["A vertex outside the universe is the caller's precondition"],
        ["DSAExperimentation/DataStructures/Graphs/Properties/DenseVertexSet.cs"] =
            ["the universe is the caller's precondition"],
        ["DSAExperimentation/Domain/Mathematics/Relation/ProgramSemantics.cs"] =
            ["weakest precondition for postcondition", "Weakest preconditions for while need a loop invariant"],
        ["DSAExperimentation/Domain/Mathematics/Algebra/Semirings/FloatingMinPlus.cs"] =
            ["NaN is the caller's precondition violation, unchecked", "NaN stays the caller's precondition"],
        ["DSAExperimentation/Domain/Mathematics/Algebra/Semirings/MaxTimes.cs"] =
            ["outside that range is the caller's precondition violation"],
        ["DSAExperimentation/Algorithms/Geometry/ConvexHull.cs"] =
            ["range precondition", "chain is built in one array"],
        ["DSAExperimentation/Algorithms/Graphs/Reducing/Reduce.Binary.cs"] =
            ["caller's trusted tree precondition", "cyclic graph satisfying the slot interface"],
        ["DSAExperimentation/Algorithms/Graphs/ShortestPaths/BellmanFord.cs"] =
            ["same precondition shape TopologicalSort.TrySort has"],
        ["DSAExperimentation/Algorithms/Graphs/ShortestPaths/DenseDistanceMatrix.cs"] =
            ["A dense universe answers a negative index for a vertex it does not have"],
        ["DSAExperimentation/Algorithms/Search/BranchAndBound/BranchAndBoundSteps.cs"] =
            ["unchecked-precondition shape as BinarySearch's sortedness"],
        ["DSAExperimentation/Algorithms/Search/GameSearch/SymmetricTranspositionTable.cs"] =
            ["a precondition the witness's per-game laws check, not this table"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/Search/BinarySearchTree.cs"] =
            ["precondition", "Self-balancing is out of scope here"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Binary/SlotTreeAsBinaryTree.cs"] =
            ["precondition for BinaryTreeNode nodes", "hand-wired or built by"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/IBinaryChildSlotsSource.cs"] =
            ["caller's tree precondition", "validated tree capability (IBinaryTree or ITreeTopology)"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/TreeShapeCheck.cs"] =
            ["which rules out cycles. It is a precondition", "every vertex reachable from it"],
        ["DSAExperimentation/DataStructures/Graphs/Dags/Trees/Tries/SuffixTree.cs"] =
            ["precondition, the same shape as RollingHash's own cross-instance lane/comparer law"],
        ["DSAExperimentation/DataStructures/RangeBounds.cs"] =
            ["Shared index/range precondition checks"],
        ["DSAExperimentation/DataStructures/Sequences/Arrays/ContiguousGroupBufferStorage.cs"] =
            ["no precondition checks, no throwing"],
        ["DSAExperimentation/DataStructures/Sequences/Arrays/IIndexedBuffer.cs"] =
            ["has stated the bound as a precondition"],
        ["DSAExperimentation/DataStructures/Sequences/Deques/Stacks/BoundedStack.cs"] =
            ["for a caller that sized the stack as a precondition"],
        ["DSAExperimentation/DataStructures/Sequences/Linked/DoublyLinkedList.cs"] =
            ["with no precondition checks"],
    };

    [Fact]
    public void LibraryApis_StateTheirTrustedOrUncheckedPreconditions()
    {
        var findings = new List<string>();

        foreach (var (relativePath, expected) in ExpectedPreconditions)
        {
            var path = Path.Combine(TestRepository.Root(), relativePath);
            if (!File.Exists(path))
            {
                findings.Add($"{relativePath} does not exist.");
                continue;
            }

            var text = File.ReadAllText(path);
            foreach (var phrase in expected.Where(phrase => !text.Contains(phrase, StringComparison.OrdinalIgnoreCase)))
            {
                findings.Add($"{relativePath} no longer documents `{phrase}`.");
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void EveryFileDocumentingAPrecondition_IsCoveredByTheGuard()
    {
        var root = TestRepository.Root();
        var libraries = new[]
        {
            Path.Combine(root, "DSAExperimentation", "Algorithms"),
            Path.Combine(root, "DSAExperimentation", "DataStructures"),
            Path.Combine(root, "DSAExperimentation", "Domain"),
        };
        var unknown = libraries
            .SelectMany(directory => Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories))
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(path =>
            {
                var text = File.ReadAllText(path);

                return UncheckedPreconditionMarkers.Any(marker => text.Contains(marker, StringComparison.OrdinalIgnoreCase));
            })
            .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/'))
            .Where(relative => !ExpectedPreconditions.ContainsKey(relative))
            .OrderBy(relative => relative, StringComparer.Ordinal)
            .ToList();

        Assert.True(unknown.Count == 0, $"Files documenting an unchecked precondition without a guard: {string.Join(", ", unknown)}.");
    }
}
