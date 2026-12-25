using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing;

// The binary tier's entry points: one root from a seed or from the algebra's, several roots in turn,
// no roots at all, and a walk an algebra stops early.
public sealed partial class ReduceTests
{
    [Fact]
    public void Binary_FromTheAlgebrasSeed_EntersEveryNodeInOrder()
    {
        var form = SearchTreeForms.SearchTree();

        var order = Reduce.Binary<
            BinaryTreeFormSlotsSource<int>, int, BinaryTreeFormSlots<int>, InOrderSlotReduceOrder<int, BinaryTreeFormSlots<int>>,
            EnteredListReduceAlgebra<int>, List<int>>(new BinaryTreeFormSlotsSource<int>(form), form.Root);

        Assert.Equal(SearchTreeForms.SearchTreeInOrder, order.Select(form.ValueAt));
    }

    [Fact]
    public void BinaryFromAll_TwoTrees_WalksEachInTurn()
    {
        var first = SearchTreeForms.SearchTree().ToBinaryTreeNode();
        var second = SearchTreeForms.SearchTree().ToBinaryTreeNode();

        var order = Reduce.BinaryFromAll<
            BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
            InOrderSlotReduceOrder<BinaryTreeNode<int>, BinaryTreeSlots<int>>,
            EnteredListReduceAlgebra<BinaryTreeNode<int>>, List<BinaryTreeNode<int>>>(default, [first, second]);

        Assert.Equal(SearchTreeForms.SearchTreeInOrder.Concat(SearchTreeForms.SearchTreeInOrder), order.Select(node => node.Value));
    }

    [Fact]
    public void BinaryFromAll_NoRoots_ReturnsTheSeed() =>
        Assert.Equal(ExplicitSeed, Reduce.BinaryFromAll<
            BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
            InOrderSlotReduceOrder<BinaryTreeNode<int>, BinaryTreeSlots<int>>,
            FirstValuesReduceAlgebra, string>(default, [], ExplicitSeed));

    [Fact]
    public void Binary_AlgebraThatStops_EntersNoNodeAfterItsAnswer() =>
        Assert.Equal("#102030", Reduce.Binary<
            BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
            InOrderSlotReduceOrder<BinaryTreeNode<int>, BinaryTreeSlots<int>>,
            FirstValuesReduceAlgebra, string>(default, SearchTreeForms.SearchTree().ToBinaryTreeNode(), ExplicitSeed));

    // Appends each entered value and stops once three are in: an in-order walk that reads the three
    // smallest keys and no more.
    private readonly struct FirstValuesReduceAlgebra : IReduceAlgebra<BinaryTreeNode<int>, string>
    {
        private const int Wanted = 3;

        private const int ValueWidth = 2;

        public static string Seed => string.Empty;

        public static bool StopsEarly => true;

        public static string Enter(string state, BinaryTreeNode<int> node, int depth) => state + node.Value;

        public static bool IsDone(string state) => state.Length >= ExplicitSeed.Length + (Wanted * ValueWidth);
    }
}
