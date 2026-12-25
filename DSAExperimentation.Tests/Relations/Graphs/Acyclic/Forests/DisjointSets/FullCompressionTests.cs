using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// Full compression finds the root of the path 0 -> 1 -> 2 -> 3 -> 4 and points every element of it at the root.
public sealed partial class FullCompressionTests
{
    private const int Root = 4;

    private static readonly int[] Rewritten = [Root, Root, Root, Root, Root];

    [Fact]
    public void FindRoot_APath_IsItsLastElement() => Assert.Equal(Root, FullCompression.FindRoot(Path(), 0));

    [Fact]
    public void FindRoot_APath_RewritesItAsThePolicySays()
    {
        var parent = Path();

        FullCompression.FindRoot(parent, 0);

        Assert.Equal(Rewritten, parent);
    }

    private static int[] Path() => [1, 2, 3, Root, Root];
}
