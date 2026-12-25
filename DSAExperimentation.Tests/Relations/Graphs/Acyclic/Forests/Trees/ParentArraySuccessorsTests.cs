using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees;

// The parent-array witness held to P2.5's tree suite, to ParentArrayTree.Build plus RootedTreeTopology
// (the class-node tree over the same array), and to the construction rule the promise rests on:
// a cyclic, second-root or unreachable array is refused rather than becoming a tree-tier vertex.
public sealed partial class ParentArraySuccessorsTests
{
    private const int Root = 0;

    // A five-node tree, deep enough that the root's children are not its only ones.
    private static readonly int[] Parent = [-1, 0, 0, 1, 1];

    // Each fails one rule the witness must keep: a cycle off the root, a self-parent, a second root,
    // an entry outside the ids, no root at all, and an empty array.
    public static TheoryData<int[]> InvalidParentArrays =>
        new() { new[] { -1, 2, 1 }, new[] { -1, 0, 2 }, new[] { -1, 0, 0, -1 }, new[] { -1, 3 }, new[] { 0, 0 }, new int[0] };

    [Fact]
    public void TreeLaw_EveryNonRootHasOneParentAndEveryNodeIsReachedOnce() =>
        Assert.Empty(SuccessorLaws.TreeViolations<int, ParentArraySuccessors, OffsetChildren>(
            new(Parent), [Root]));

    [Fact]
    public void Successors_AgreeWithTheBuiltTreeAndItsTopology()
    {
        var nodes = ParentArrayTree.Build(Parent);
        var successors = new ParentArraySuccessors(Parent);

        for (var node = 0; node < Parent.Length; node++)
        {
            var children = successors.Successors(node);
            var ids = new int[children.Count];

            for (var index = 0; index < children.Count; index++)
            {
                ids[index] = children.Get(index);
            }

            Assert.Equal(ids, nodes[node].Children.Select(child => child.Id));
            Assert.Equal(ids, ChildrenOf(RootedTreeTopology.GetChildren(nodes[node])));
        }
    }

    [Fact]
    public void Walk_FromTheRoot_VisitsTheIdsParentArrayTreeBuilds() =>
        Assert.Equal(
            Enumerable.Range(0, Parent.Length),
            Walk(new ParentArraySuccessors(Parent), [Root]).OrderBy(id => id));

    [Theory]
    [MemberData(nameof(InvalidParentArrays))]
    public void Constructor_InvalidParentArray_Throws(int[] parent) =>
        Assert.Throws<ArgumentException>(() => new ParentArraySuccessors(parent));

    [Fact]
    public void Constructor_BuildsItsOwnTables_SoTheCallersArrayCannotChangeTheWitness()
    {
        int[] parent = [-1, 0, 0];
        var successors = new ParentArraySuccessors(parent);

        parent[1] = 1;

        Assert.Equal([1, 2], ChildrenOfSuccessors(successors, 0));
        Assert.Empty(ChildrenOfSuccessors(successors, 1));
    }

    private static int[] ChildrenOfSuccessors(ParentArraySuccessors successors, int vertex)
    {
        var children = successors.Successors(vertex);
        var ids = new int[children.Count];

        for (var index = 0; index < children.Count; index++)
        {
            ids[index] = children.Get(index);
        }

        return ids;
    }

    private static HashSet<int> Walk(ParentArraySuccessors successors, IReadOnlyList<int> roots)
    {
        var visited = new HashSet<int>();

        foreach (var root in roots)
        {
            Collect(root, successors, visited);
        }

        return visited;
    }

    private static void Collect(int node, ParentArraySuccessors successors, HashSet<int> visited)
    {
        if (!visited.Add(node))
        {
            return;
        }

        var children = successors.Successors(node);

        for (var index = 0; index < children.Count; index++)
        {
            Collect(children.Get(index), successors, visited);
        }
    }

    private static int[] ChildrenOf(ListChildren<RootedTreeNode> children)
    {
        var ids = new int[children.Count];

        for (var index = 0; index < children.Count; index++)
        {
            ids[index] = children.Get(index).Id;
        }

        return ids;
    }
}
