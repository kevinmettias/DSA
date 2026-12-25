using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// The union-find forest's operation counts on its injected policies (the review's complexity contracts):
// a find asks the compression policy once, a union of two distinct roots asks it twice and links once,
// a union of already-connected elements links not at all, and reading a depth asks neither policy.
// A mutant that compresses twice or links an already single set fails here while answers stay the same.
public sealed partial class UnionFindForestTests
{
    [Fact]
    public void Find_AsksTheCompressionPolicyOnce()
    {
        var forest = new UnionFindForest<CountingLink, CountingCompression>(4);
        CountingCompression.Reset();

        Assert.Equal(2, forest.Find(2));
        Assert.Equal(1, CountingCompression.Calls);
    }

    [Fact]
    public void Union_DistinctRoots_CompressesBothOperandsAndLinksOnce()
    {
        var forest = new UnionFindForest<CountingLink, CountingCompression>(4);
        CountingLink.Reset();
        CountingCompression.Reset();

        forest.Union(0, 1);

        Assert.Equal((1, 2), (CountingLink.Calls, CountingCompression.Calls));
        Assert.True(forest.IsConnected(0, 1));
    }

    [Fact]
    public void Union_AlreadyConnected_MakesNoLink()
    {
        var forest = new UnionFindForest<CountingLink, CountingCompression>(4);
        forest.Union(0, 1);
        CountingLink.Reset();

        forest.Union(0, 1);

        Assert.Equal(0, CountingLink.Calls);
    }

    [Fact]
    public void IsConnected_CompressesEachOperandOnce()
    {
        var forest = new UnionFindForest<CountingLink, CountingCompression>(4);
        CountingCompression.Reset();

        Assert.False(forest.IsConnected(0, 1));
        Assert.Equal(2, CountingCompression.Calls);
    }

    private struct CountingLink : ILinkingPolicy
    {
        public static int Calls { get; private set; }

        public static int InitialWeight => 1;

        public static void Reset() => Calls = 0;

        public static void Link(int[] parent, int[] weight, int first, int second)
        {
            Calls++;
            LinkBySize.Link(parent, weight, first, second);
        }
    }

    private struct CountingCompression : ICompressionPolicy
    {
        public static int Calls { get; private set; }

        public static void Reset() => Calls = 0;

        public static int FindRoot(int[] parent, int element)
        {
            Calls++;
            return FullCompression.FindRoot(parent, element);
        }
    }
}
