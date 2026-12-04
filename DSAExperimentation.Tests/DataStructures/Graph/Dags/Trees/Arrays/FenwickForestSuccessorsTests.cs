using DSAExperimentation.DataStructures.FenwickTree;
using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees.Arrays;

// The two Fenwick forests held to their structure's own steps: each position's children are exactly
// the positions whose step lands on it, the roots are exactly those whose step lands outside, and a
// walk from the roots reaches the 1-based positions and nothing else. The last is what the position 0
// the query loop stops at would break: made a child of the roots it leaves the universe.
public sealed partial class FenwickForestSuccessorsTests
{
    private const int Size = 10;

    [Fact]
    public void UpdateTree_Children_AreThePositionsWhoseStepReachesThePosition()
    {
        var successors = new FenwickUpdateTreeSuccessors(Size);

        AssertChildrenMatch(successors, FenwickIndex.UpdateTreeParent, successors.Roots);
    }

    [Fact]
    public void QueryTree_Children_AreThePositionsWhoseStepReachesThePosition()
    {
        var successors = new FenwickQueryTreeSuccessors(Size);

        AssertChildrenMatch(successors, FenwickIndex.QueryTreeParent, successors.Roots);
    }

    [Fact]
    public void UpdateTree_WalkFromItsRoots_ReachesEveryPositionExactlyOnce()
    {
        var successors = new FenwickUpdateTreeSuccessors(Size);

        Assert.Equal(Positions(), Walk(successors, successors.Roots).OrderBy(position => position));
    }

    [Fact]
    public void QueryTree_WalkFromItsRoots_ReachesEveryPositionExactlyOnce()
    {
        var successors = new FenwickQueryTreeSuccessors(Size);

        Assert.Equal(Positions(), Walk(successors, successors.Roots).OrderBy(position => position));
    }

    private static IEnumerable<int> Positions() => Enumerable.Range(1, Size);

    private static void AssertChildrenMatch<TSuccessors>(
        TSuccessors successors, Func<int, int> parentOf, IReadOnlyList<int> roots)
        where TSuccessors : struct, ITreeSuccessors<int, OffsetChildren>
    {
        var expectedRoots = new List<int>();

        foreach (var position in Positions())
        {
            if (IsInRange(parentOf(position)))
            {
                continue;
            }

            expectedRoots.Add(position);
        }

        Assert.Equal(expectedRoots, roots);

        foreach (var position in Positions())
        {
            Assert.Equal(ExpectedChildren(position, parentOf), ChildrenOf(successors, position));
        }
    }

    private static bool IsInRange(int position) => position >= 1 && position <= Size;

    private static int[] ExpectedChildren(int parent, Func<int, int> parentOf)
    {
        var children = new List<int>();

        foreach (var position in Positions())
        {
            if (parentOf(position) == parent)
            {
                children.Add(position);
            }
        }

        return [.. children];
    }

    private static int[] ChildrenOf<TSuccessors>(TSuccessors successors, int position)
        where TSuccessors : struct, ITreeSuccessors<int, OffsetChildren>
    {
        var children = successors.Successors(position);
        var ids = new int[children.Count];

        for (var index = 0; index < children.Count; index++)
        {
            ids[index] = children.Get(index);
        }

        return ids;
    }

    private static HashSet<int> Walk<TSuccessors>(TSuccessors successors, IReadOnlyList<int> roots)
        where TSuccessors : struct, ITreeSuccessors<int, OffsetChildren>
    {
        var visited = new HashSet<int>();

        foreach (var root in roots)
        {
            Collect(root, successors, visited);
        }

        return visited;
    }

    private static void Collect<TSuccessors>(
        int position, TSuccessors successors, HashSet<int> visited)
        where TSuccessors : struct, ITreeSuccessors<int, OffsetChildren>
    {
        if (!visited.Add(position))
        {
            return;
        }

        var children = successors.Successors(position);

        for (var index = 0; index < children.Count; index++)
        {
            Collect(children.Get(index), successors, visited);
        }
    }
}
