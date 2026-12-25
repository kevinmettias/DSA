using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// No compression finds the root of the path 0 -> 1 -> 2 -> 3 -> 4 and rewrites nothing.
public sealed partial class NoCompressionTests
{
    private const int Root = 4;

    private static readonly int[] Rewritten = [1, 2, 3, Root, Root];

    [Fact]
    public void FindRoot_APath_IsItsLastElement() => Assert.Equal(Root, NoCompression.FindRoot(Path(), 0));

    [Fact]
    public void FindRoot_APath_RewritesItAsThePolicySays()
    {
        var parent = Path();

        NoCompression.FindRoot(parent, 0);

        Assert.Equal(Rewritten, parent);
    }

    private static int[] Path() => [1, 2, 3, Root, Root];
}
