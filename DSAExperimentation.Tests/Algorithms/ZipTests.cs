using DSAExperimentation.Algorithms.Metrics;
using DSAExperimentation.Algorithms.Folding;
using DSAExperimentation.Algorithms.Folding.Dags.Trees;
using DSAExperimentation.Algorithms.Reducing;
using DSAExperimentation.Tests.Algorithms.Folding.Fixtures;
using DSAExperimentation.Tests.Algorithms.Reducing.Fixtures;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Algorithms;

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
}
