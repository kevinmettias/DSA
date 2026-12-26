using System.Runtime.CompilerServices;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// AssistedFold.Afresh is the definition, and the other two ways are held to it. The totals are written down as text: joining
// text does not commute, so a way that met the shares in another order would answer with another text.
public sealed class AssistedFoldTests
{
    private const int Trees = 60;
    private const int MostVertices = 30;

    [Fact]
    public void ThreeWays_OverRandomTrees_GiveTheSameHelpAndTheSameTotal()
    {
        foreach (var root in RandomTrees())
        {
            var defined = Afresh<int, string, SizeAlgebra<TestNode>, GatheredShares<TestNode, int, string, SizesNoted, Concatenation>>(root);

            Assert.Equal(
                defined,
                InPairs<int, string, SizeAlgebra<TestNode>, GatheredShares<TestNode, int, string, SizesNoted, Concatenation>>(root));
            Assert.Equal(defined, KeptAside<int, string, SizeAlgebra<TestNode>, SizesNoted, Concatenation>(root));
        }
    }

    // 0 with the children 1 and 2, and 3 below 1. The walk finishes 3, 1, 2 and then 0.
    [Fact]
    public void KeptAside_MeetsTheVerticesChildrenFirstAndInOrder()
    {
        var root = TestTrees.Of("0", TestTrees.Of("1", TestTrees.Of("3")), TestTrees.Of("2"));

        Assert.Equal((4, "3=1();1=2(1);2=1();0=4(2,1);"), KeptAside<int, string, SizeAlgebra<TestNode>, SizesNoted, Concatenation>(root));
    }

    // The name of the deepest vertex is no total: a vertex takes one of its children's answers, and the heights say which.
    [Fact]
    public void InPairs_WhereTheResultIsNoTotal_AgreesWithTheDefinition()
    {
        foreach (var root in RandomTrees())
        {
            Assert.Equal(
                Afresh<int, string, HeightAlgebra<TestNode>, DeepestName>(root),
                InPairs<int, string, HeightAlgebra<TestNode>, DeepestName>(root));
        }
    }

    [Fact]
    public void NoTree_GivesWhatBothFoldsGiveForNothing()
    {
        Assert.Equal((0, "none"), InPairs<int, string, HeightAlgebra<TestNode>, DeepestName>(null));
        Assert.Equal((0, int.MinValue), KeptAside<int, int, HeightAlgebra<TestNode>, HeightOfTheTwoTallest, Maximum<int>>(null));
    }

    // A line of n vertices. Asked afresh, the vertex k above the bottom is folded once for itself, once for its parent, and
    // once more in the walk of every vertex above, and it is helped for itself and for the child of each. The other two ask
    // once for each vertex.
    [Fact]
    public void OnALine_AfreshTakesQuadraticallyManySteps_AndTheOthersOneForEachVertex()
    {
        const int length = 40;
        var root = TestTrees.Line(length);

        Assert.Equal(length * length + length, StepsOf(steps => AssistedFold.Afresh<Tree, TestNode, ListChildren<TestNode>, int, int, CountedSize, NoShare>(
            default, root, new(steps), default)));
        Assert.Equal(length, StepsOf(steps => AssistedFold.InPairs<TestNode, TestTopology, ListChildren<TestNode>, int, int, CountedSize, NoShare>(
            root, new(steps), default)));
        Assert.Equal(length, StepsOf(steps => AssistedFold.KeptAside<
            TestNode, TestTopology, ListChildren<TestNode>, int, int, CountedSize, NothingEach, Addition<int>>(root, new(steps), default)));
    }

    // The two folds that are written as one pass by hand are this composition: the height with the greatest sum of two
    // heights, and the paths down with the paths that turn at each vertex.
    [Fact]
    public void Diameter_IsTheHeightsWithTheTwoTallestGathered()
    {
        foreach (var root in RandomTrees())
        {
            Assert.Equal(
                TreeMetrics.Diameter<TestNode, TestTopology, ListChildren<TestNode>>(root),
                KeptAside<int, int, HeightAlgebra<TestNode>, HeightOfTheTwoTallest, Maximum<int>>(root).Total);
        }
    }

    [Fact]
    public void PathSum_IsThePathsDownWithTheJoinedArmsGathered()
    {
        foreach (var root in RandomTrees())
        {
            AssertPathSum<PlusTimes<int>, Addition<int>>(root);
            AssertPathSum<MaxPlus<int>, Maximum<int>>(root);
        }
    }

    private static void AssertPathSum<TSemiring, TMonoid>(TestNode root)
        where TSemiring : struct, ISemiring<int>
        where TMonoid : struct, IMonoid<int>
    {
        var together = TreeFold.Fold<
            TestNode, TestTopology, ListChildren<TestNode>, PathSumAlgebra<TestNode, TSemiring, int, NameLength>, PathSums<int>>(root);

        Assert.Equal(
            (together.Downward, together.Anywhere),
            KeptAside<
                int, int, DownwardPathSumAlgebra<TestNode, TSemiring, int, NameLength>,
                JoinedArms<TestNode, TSemiring, int, NameLength>, TMonoid>(root));
    }

    private static (THelp Help, TResult Result) Afresh<THelp, TResult, THelper, TAssisted>(TestNode root)
        where THelper : struct, IFoldAlgebra<TestNode, THelp>
        where TAssisted : struct, IAssistedFoldAlgebra<TestNode, THelp, TResult> =>
        AssistedFold.Afresh<Tree, TestNode, ListChildren<TestNode>, THelp, TResult, THelper, TAssisted>(default, root, default, default);

    private static (THelp Help, TResult Result) InPairs<THelp, TResult, THelper, TAssisted>(TestNode? root)
        where THelper : struct, IFoldAlgebra<TestNode, THelp>
        where TAssisted : struct, IAssistedFoldAlgebra<TestNode, THelp, TResult> =>
        AssistedFold.InPairs<TestNode, TestTopology, ListChildren<TestNode>, THelp, TResult, THelper, TAssisted>(root, default, default);

    private static (THelp Help, TTotal Total) KeptAside<THelp, TTotal, THelper, TShare, TMonoid>(TestNode? root)
        where THelper : struct, IFoldAlgebra<TestNode, THelp>
        where TShare : struct, IVertexShare<TestNode, THelp, TTotal>
        where TMonoid : struct, IMonoid<TTotal> =>
        AssistedFold.KeptAside<TestNode, TestTopology, ListChildren<TestNode>, THelp, TTotal, THelper, TShare, TMonoid>(root, default, default);

    private static int StepsOf(Action<StrongBox<int>> run)
    {
        var steps = new StrongBox<int>();
        run(steps);

        return steps.Value;
    }

    private static IEnumerable<TestNode> RandomTrees()
    {
        var random = new Random(20261225);

        for (var tree = 0; tree < Trees; tree++)
        {
            yield return TestTrees.Random(1 + random.Next(MostVertices), random);
        }
    }

    private readonly struct Tree : ITreeSuccessors<TestNode, ListChildren<TestNode>>
    {
        public ListChildren<TestNode> Successors(TestNode vertex) => TestTopology.GetChildren(vertex);
    }

    // Everything a share is given: the vertex, its own help and its children's.
    private readonly struct SizesNoted : IVertexShare<TestNode, int, string>
    {
        public string Of(TestNode vertex, int help, ReadOnlySpan<int> childHelps) =>
            $"{vertex.Name}={help}({string.Join(',', childHelps.ToArray())});";
    }

    private readonly struct DeepestName : IAssistedFoldAlgebra<TestNode, int, string>
    {
        public string Empty => "none";

        public string Combine(TestNode vertex, int help, ReadOnlySpan<int> childHelps, ReadOnlySpan<string> children)
        {
            for (var place = 0; place < children.Length; place++)
            {
                if (childHelps[place] == help - 1)
                {
                    return children[place];
                }
            }

            return vertex.Name;
        }
    }

    private readonly struct HeightOfTheTwoTallest : IVertexShare<TestNode, int, int>
    {
        public int Of(TestNode vertex, int help, ReadOnlySpan<int> childHelps) =>
            childHelps.ToArray().OrderDescending().Take(2).Sum();
    }

    private readonly struct NameLength : IVertexWeight<TestNode, int>
    {
        public int Of(TestNode vertex) => vertex.Name.Length;
    }

    private readonly struct CountedSize(StrongBox<int> steps) : IFoldAlgebra<TestNode, int>
    {
        public int Empty => 0;

        public int Combine(TestNode node, ReadOnlySpan<int> children)
        {
            steps.Value++;

            return default(SizeAlgebra<TestNode>).Combine(node, children);
        }
    }

    private readonly struct NoShare : IAssistedFoldAlgebra<TestNode, int, int>
    {
        public int Empty => 0;

        public int Combine(TestNode vertex, int help, ReadOnlySpan<int> childHelps, ReadOnlySpan<int> children) => 0;
    }

    private readonly struct NothingEach : IVertexShare<TestNode, int, int>
    {
        public int Of(TestNode vertex, int help, ReadOnlySpan<int> childHelps) => 0;
    }
}
