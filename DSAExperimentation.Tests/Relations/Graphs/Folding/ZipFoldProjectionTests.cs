using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Folding;

// A joined fold promises that each half of its answer is the answer of that algebra's own walk. The two halves here
// are as different as they can be: one adds and does not see the order of the children, the other writes the order
// down, so a half that was handed the other's children, or its own in another order, gives another text.
public sealed class ZipFoldProjectionTests
{
    private const int Trees = 60;
    private const int MostVertices = 40;

    [Fact]
    public void Fold_EachHalf_IsTheAnswerOfItsOwnWalk()
    {
        var random = new Random(20261225);

        for (var tree = 0; tree < Trees; tree++)
        {
            var root = TreeOf(1 + random.Next(MostVertices), random);
            var joined = Fold<ZipFoldAlgebra<TestNode, int, string, SizeAlgebra<TestNode>, OutlineAlgebra>, (int, string)>(root);

            Assert.Equal((Fold<SizeAlgebra<TestNode>, int>(root), Fold<OutlineAlgebra, string>(root)), joined);
        }
    }

    // Joined twice, the pairs nest: the three answers do not depend on which two were joined first.
    [Fact]
    public void Fold_JoinedTwice_GivesTheSameThreeAnswersEitherWay()
    {
        var root = TreeOf(MostVertices, new Random(7));

        var ((size, height), outline) = Fold<
            ZipFoldAlgebra<
                TestNode, (int A, int B), string,
                ZipFoldAlgebra<TestNode, int, int, SizeAlgebra<TestNode>, HeightAlgebra<TestNode>>, OutlineAlgebra>,
            ((int, int), string)>(root);
        var other = Fold<
            ZipFoldAlgebra<
                TestNode, int, (int A, string B),
                SizeAlgebra<TestNode>, ZipFoldAlgebra<TestNode, int, string, HeightAlgebra<TestNode>, OutlineAlgebra>>,
            (int, (int, string))>(root);

        Assert.Equal((size, (height, outline)), other);
    }

    // The two halves share one walk, so they also share its failure: the size of this tree has an answer, and whoever
    // asks for it together with a product that no int holds gets none. Whoever can do without the second answer asks
    // for the first alone.
    [Fact]
    public void Fold_WhereOneHalfFails_FailsForBoth()
    {
        var root = TreeOf(MostVertices, new Random(7));

        Assert.Equal(MostVertices, Fold<SizeAlgebra<TestNode>, int>(root));
        Assert.Throws<OverflowException>(() => Fold<ProductAlgebra, int>(root));
        Assert.Throws<OverflowException>(
            () => Fold<ZipFoldAlgebra<TestNode, int, int, SizeAlgebra<TestNode>, ProductAlgebra>, (int, int)>(root));
    }

    private static TResult Fold<TAlgebra, TResult>(TestNode root)
        where TAlgebra : struct, IFoldAlgebra<TestNode, TResult>
        => TreeFold.Fold<TestNode, TestTopology, ListChildren<TestNode>, TAlgebra, TResult>(root);

    // Each vertex goes below one that was made before it, so every shape from a line to a star can come up.
    private static TestNode TreeOf(int vertexCount, Random random)
    {
        var made = new List<TestNode> { new("0") };

        while (made.Count < vertexCount)
        {
            var next = new TestNode($"{made.Count}");
            made[random.Next(made.Count)].Children.Add(next);
            made.Add(next);
        }

        return made[0];
    }

    // The tree written down: 0(1,2(3)).
    private readonly struct OutlineAlgebra : IFoldAlgebra<TestNode, string>
    {
        public string Empty => "";

        public string Combine(TestNode node, ReadOnlySpan<string> children) =>
            children.IsEmpty ? node.Name : $"{node.Name}({string.Join(',', children.ToArray())})";
    }

    // Three to the power of the tree's size, which an int holds up to nineteen vertices.
    private readonly struct ProductAlgebra : IFoldAlgebra<TestNode, int>
    {
        public int Empty => 1;

        public int Combine(TestNode node, ReadOnlySpan<int> children)
        {
            var product = 3;

            foreach (var child in children)
            {
                product = checked(product * child);
            }

            return product;
        }
    }
}
