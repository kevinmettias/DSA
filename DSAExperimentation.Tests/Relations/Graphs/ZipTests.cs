using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;
using DSAExperimentation.Tests.Relations.Graphs.Folding.Fixtures;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs;

public sealed partial class ZipTests
{
    [Fact]
    public void Fold_Zip_ComputesBothAlgebrasInOnePass()
    {
        var root = TestTrees.NArySample();

        var (count, height) = TreeFold.Fold<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            ZipFoldAlgebra<TestNode, int, int, CountNodesFoldAlgebra, HeightAlgebra<TestNode>>,
            (int, int)>(root);

        Assert.Equal(7, count);
        Assert.Equal(3, height);
    }

    [Fact]
    public void Reduce_Zip_ComputesBothAlgebrasInOnePass()
    {
        var root = TestTrees.NArySample();

        var (count, path) = Reduce.Tree<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>,
            ZipReduceAlgebra<TestNode, int, string, CountNodesReduceAlgebra, PathReduceAlgebra>,
            (int, string)>(root);

        Assert.Equal(7, count);
        Assert.Equal("ABEFCDG", path);
    }

    // The half that stops keeps the answer it stopped with - alone it is "ABE" too - while the other
    // half walks on to the last node.
    [Fact]
    public void Reduce_ZipWithOneHalfThatStops_GivesEachHalfItsOwnAnswer()
    {
        var (count, names) = Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>, DepthFirstReduceOrder<TestNode>,
            ZipReduceAlgebra<TestNode, int, string, CountNodesReduceAlgebra, FirstThreeNamesReduceAlgebra>,
            (int, string)>(TestTrees.NArySample());

        Assert.Equal(7, count);
        Assert.Equal("ABE", names);
    }

    // Done at the third node and at the fourth: the walk ends when the later half is done, so the sixth
    // and seventh nodes are never entered.
    [Fact]
    public void Reduce_ZipOfTwoHalvesThatStop_StopsWhenBothAreDone()
    {
        FirstFourEntered.Entries = 0;

        var (three, four) = Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>, BreadthFirstReduceOrder<TestNode>,
            ZipReduceAlgebra<TestNode, string, string, FirstThreeEnteredReduceAlgebra, FirstFourEntered>,
            (string, string)>(TestTrees.NArySample());

        Assert.Equal("ABC", three);
        Assert.Equal("ABCD", four);
        Assert.Equal(4, FirstFourEntered.Entries);
    }

    // Counts its own Enter calls, so a walk that went on after both halves were done would show.
    private readonly struct FirstFourEntered : IReduceAlgebra<TestNode, string>
    {
        private const int NamesWanted = 4;

        public static int Entries { get; set; }

        public static string Seed => "";

        public static bool StopsEarly => true;

        public static string Enter(string state, TestNode node, int depth)
        {
            Entries++;
            return $"{state}{node.Name}";
        }

        public static bool IsDone(string state) => state.Length >= NamesWanted;
    }

    // An algebra that has its answer before the first node - a count that wants none - is entered nowhere, alone or
    // in a pair, whatever the order: a walk would otherwise hand it the root it no longer asks for.
    [Fact]
    public void Reduce_ZipWithAHalfDoneAtItsSeed_GivesTheHalfWhatItGivesAlone()
    {
        AssertEqualAlone<DepthFirstReduceOrder<TestNode>>();
        AssertEqualAlone<BreadthFirstReduceOrder<TestNode>>();

        static void AssertEqualAlone<TOrder>()
            where TOrder : struct, IReduceOrderStrategy<TestNode>
        {
            var root = TestTrees.NArySample();
            var alone = Reduce.Tree<TestNode, TestTopology, ListChildren<TestNode>, TOrder, NoneWanted, string>(root);
            var (count, paired) = Reduce.Tree<
                TestNode, TestTopology, ListChildren<TestNode>, TOrder,
                ZipReduceAlgebra<TestNode, int, string, CountNodesReduceAlgebra, NoneWanted>, (int, string)>(root);

            Assert.Equal("", alone);
            Assert.Equal(alone, paired);
            Assert.Equal(7, count);
        }
    }

    private readonly struct NoneWanted : IReduceAlgebra<TestNode, string>
    {
        public static string Seed => "";

        public static bool StopsEarly => true;

        public static string Enter(string state, TestNode node, int depth) => $"{state}{node.Name}";

        public static bool IsDone(string state) => state.Length >= 0;
    }
}
