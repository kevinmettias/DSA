namespace DSAExperimentation.Learning.Tests;

// Unchecked-precondition guard for library APIs: an API whose capability does not carry a guarantee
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
    ];

    private static readonly Dictionary<string, string[]> ExpectedPreconditions = new(StringComparer.Ordinal)
    {
        ["DSAExperimentation/Algorithms/Graphs/Traversal/DepthFirst/DepthFirstSearch.cs"] =
            ["Precondition law: successors must produce a finite reachable set from start", "unchecked-precondition shape"],
        ["DSAExperimentation/Algorithms/NumberTheory/LeastCommonMultiple.cs"] =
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
        ["DSAExperimentation/Algorithms/NumberTheory/GreatestCommonDivisor.cs"] =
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
    public void EveryFileDocumentingATrustedPrecondition_IsCoveredByTheGuard()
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
