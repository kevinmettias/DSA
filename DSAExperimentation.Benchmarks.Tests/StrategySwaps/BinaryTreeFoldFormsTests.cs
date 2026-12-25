using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The fold forms' components and products, each held to the two laws they restate on small inputs:
// height is one more than the tallest child and size one more than the children's total, both zero
// for no tree.
public sealed partial class BinaryTreeFoldFormsTests
{
    private const int ShortHeight = 2;

    private const int ShortSize = 3;

    private const int TallHeight = 4;

    private const int TallSize = 5;

    private const int ParentHeight = TallHeight + 1;

    private const int ParentSize = ShortSize + TallSize + 1;

    private const int RootAndChild = 2;

    private static readonly (int Height, int Size)[] TwoChildren = [(ShortHeight, ShortSize), (TallHeight, TallSize)];

    [Fact]
    public void HandWritten_NoTree_IsZeroHeightAndSize() =>
        Assert.Equal((0, 0), BinaryTreeFoldForms.HandWritten(null));

    [Fact]
    public void BySlots_RightOnlyChild_CountsBothNodes()
    {
        var root = new BinaryTreeNode<int>(0) { Right = new BinaryTreeNode<int>(1) };

        Assert.Equal(
            (RootAndChild, RootAndChild),
            BinaryTreeFoldForms.BySlots<BinaryTreeFoldForms.HeightOfTwo, BinaryTreeFoldForms.SizeOfTwo>(root));
    }

    [Fact]
    public void Combine_EveryProductForm_AppliesBothLawsToTwoChildren()
    {
        var parent = (ParentHeight, ParentSize);

        Assert.Equal(parent, new BinaryTreeFoldForms.ProjectedProductAlgebra<
            int, BinaryTreeFoldForms.HeightOverView<int>, BinaryTreeFoldForms.SizeOverView<int>>().Combine(0, TwoChildren));
        Assert.Equal(parent, new BinaryTreeFoldForms.IncrementalProductAlgebra<
            int, BinaryTreeFoldForms.HeightIncrement<int>, BinaryTreeFoldForms.SizeIncrement<int>>().Combine(0, TwoChildren));
        Assert.Equal(parent, new BinaryTreeFoldForms.FusedHeightAndSizeAlgebra<int>().Combine(0, TwoChildren));
        Assert.Equal(parent, (
            new BinaryTreeFoldForms.HeightOfTwo().Combine(ShortHeight, TallHeight),
            new BinaryTreeFoldForms.SizeOfTwo().Combine(ShortSize, TallSize)));
    }

    [Fact]
    public void Empty_EveryForm_IsNoTree()
    {
        Assert.Equal((0, 0), new BinaryTreeFoldForms.ProjectedProductAlgebra<
            int, BinaryTreeFoldForms.HeightOverView<int>, BinaryTreeFoldForms.SizeOverView<int>>().Empty);
        Assert.Equal((0, 0), new BinaryTreeFoldForms.IncrementalProductAlgebra<
            int, BinaryTreeFoldForms.HeightIncrement<int>, BinaryTreeFoldForms.SizeIncrement<int>>().Empty);
        Assert.Equal((0, 0), new BinaryTreeFoldForms.FusedHeightAndSizeAlgebra<int>().Empty);
        Assert.Equal((0, 0), (new BinaryTreeFoldForms.HeightOfTwo().Empty, new BinaryTreeFoldForms.SizeOfTwo().Empty));
    }

    [Fact]
    public void StartAddFinish_Increments_FoldOneChildAtATime()
    {
        var height = new BinaryTreeFoldForms.HeightIncrement<int>();
        var size = new BinaryTreeFoldForms.SizeIncrement<int>();

        Assert.Equal(ParentHeight, height.Finish(height.Add(height.Add(height.Start(0), ShortHeight), TallHeight)));
        Assert.Equal(ParentSize, size.Finish(size.Add(size.Add(size.Start(0), ShortSize), TallSize)));
    }

    [Fact]
    public void Length_HeightsAndSizes_ViewEachHalfInPlace()
    {
        var heights = new BinaryTreeFoldForms.Heights(TwoChildren);
        var sizes = new BinaryTreeFoldForms.Sizes(TwoChildren);

        Assert.Equal((TwoChildren.Length, TwoChildren.Length), (heights.Length, sizes.Length));
        Assert.Equal((TallHeight, TallSize), (heights[^1], sizes[^1]));
    }
}
