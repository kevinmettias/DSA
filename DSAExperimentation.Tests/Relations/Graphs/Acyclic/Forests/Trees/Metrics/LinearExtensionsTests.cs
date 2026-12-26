using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

// Held to counting the orders one by one: at each step any vertex may come next whose parent has come already.
public sealed class LinearExtensionsTests
{
    private const int Trees = 80;
    private const int MostVertices = 9;

    [Fact]
    public void CountModulo_OverRandomTrees_IsTheNumberOfOrdersOneByOne()
    {
        var random = new Random(20261225);

        for (var tree = 0; tree < Trees; tree++)
        {
            var root = TestTrees.Random(1 + random.Next(MostVertices), random);

            Assert.Equal(OrdersFrom([root]) % LargePrime.Value, CountModulo<LargePrime>(root));
        }
    }

    // A star with six points has 6! = 720 orders, a line one, and 720 is 5 modulo 11.
    [Fact]
    public void CountModulo_OfAStarAndOfALine_IsKnown()
    {
        var star = TestTrees.Of("top", [.. Enumerable.Range(0, 6).Select(point => TestTrees.Of($"{point}"))]);
        var line = TestTrees.Line(3);

        Assert.Equal(720, CountModulo<LargePrime>(star));
        Assert.Equal(5, CountModulo<Eleven>(star));
        Assert.Equal(1, CountModulo<Eleven>(line));
    }

    [Fact]
    public void CountModulo_OfNoTree_IsTheEmptyOrder() => Assert.Equal(1, CountModulo<Eleven>(null));

    // With as many vertices as the modulus the size of the whole tree is zero, and nothing can be divided by it.
    [Fact]
    public void CountModulo_WithAsManyVerticesAsTheModulus_IsRefused()
    {
        var random = new Random(3);

        Assert.InRange(CountModulo<Eleven>(TestTrees.Random(10, random)), 0, 10);
        Assert.Throws<ArgumentException>(() => CountModulo<Eleven>(TestTrees.Random(11, random)));
        Assert.Throws<ArgumentException>(() => CountModulo<Eleven>(TestTrees.Random(12, random)));
    }

    private static long CountModulo<TModulus>(TestNode? root)
        where TModulus : struct, IPrimeModulus =>
        LinearExtensions.CountModulo<TestNode, TestTopology, ListChildren<TestNode>, TModulus>(root);

    private static long OrdersFrom(List<TestNode> ready)
    {
        if (ready.Count == 0)
        {
            return 1;
        }

        return ready.Sum(next => OrdersFrom([.. ready.Where(other => other != next), .. next.Children]));
    }

    private readonly struct LargePrime : IPrimeModulus
    {
        public static long Value => 1_000_000_007;
    }

    private readonly struct Eleven : IPrimeModulus
    {
        public static long Value => 11;
    }
}
