using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// Path halving finds the root of the path 0 -> 1 -> 2 -> 3 -> 4 in one pass, pointing each visited element at its grandparent.
public sealed partial class PathHalvingTests
{
    private const int Root = 4;

    private static readonly int[] Rewritten = [2, 2, Root, Root, Root];

    [Fact]
    public void FindRoot_APath_IsItsLastElement() => Assert.Equal(Root, PathHalving.FindRoot(Path(), 0));

    [Fact]
    public void FindRoot_APath_RewritesItAsThePolicySays()
    {
        var parent = Path();

        PathHalving.FindRoot(parent, 0);

        Assert.Equal(Rewritten, parent);
    }

    private static int[] Path() => [1, 2, 3, Root, Root];
}
