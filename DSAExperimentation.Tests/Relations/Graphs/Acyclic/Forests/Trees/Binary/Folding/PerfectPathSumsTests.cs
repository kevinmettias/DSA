using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

using Node = BinaryTreeNode<int>;

// The theorem is held to the general sum: for complete trees of every size, below every vertex, in three semirings.
public sealed class PerfectPathSumsTests
{
    private const int Sizes = 70;

    [Fact]
    public void TryGetValue_OfAWeightThatIsCounted_IsTheGeneralSumWhereThePartIsPerfect()
    {
        AssertIsTheSumWherePerfect<PlusTimes<int>>(weight: 1);
        AssertIsTheSumWherePerfect<PlusTimes<int>>(weight: 3);
    }

    [Fact]
    public void TryGetValue_OfALengthOrAShortestWay_IsTheGeneralSumWhereThePartIsPerfect()
    {
        AssertIsTheSumWherePerfect<MaxPlus<int>>(weight: 1);
        AssertIsTheSumWherePerfect<MinPlus<int>>(weight: 2);
    }

    // Everything that is not perfect lies on one way down, so the general sum is asked for at most once on each level.
    [Fact]
    public void AsAShortcut_CountsACompleteTreeWhileLookingAtOneWayDown()
    {
        for (var count = 1; count <= Sizes; count++)
        {
            var root = Complete(count)[0];
            var working = new Counted(General<PlusTimes<int>>(1));
            var shortcut = new ShortcutRecurrence<Node, int, PerfectPathSums<BinaryTreeSlotsSource<int>, Node, BinaryTreeSlots<int>, PlusTimes<int>, int>>(
                new(default, new(1)), working);

            Assert.Equal(count, shortcut.Replay(root, shortcut));
            Assert.InRange(working.Asked, 0, BitOperations.Log2((uint)count));
        }
    }

    // The condition matters: this tree has equal sides and is not complete. The type says nothing about that, so the result is
    // the one of a perfect tree of the same height, which is not the number of vertices.
    [Fact]
    public void TryGetValue_InATreeThatIsNotComplete_IsNotTheSum()
    {
        var root = new Node(0) { Left = new Node(1) { Left = new Node(2) }, Right = new Node(3) { Right = new Node(4) } };
        var perfect = new PerfectPathSums<BinaryTreeSlotsSource<int>, Node, BinaryTreeSlots<int>, PlusTimes<int>, int>(default, new(1));

        Assert.True(perfect.TryGetValue(root, out var sum));
        Assert.Equal((7, 5), (sum, Sum<PlusTimes<int>>(root, 1)));
    }

    private static void AssertIsTheSumWherePerfect<TSemiring>(int weight)
        where TSemiring : struct, ISemiringOperations<int>
    {
        var perfect = new PerfectPathSums<BinaryTreeSlotsSource<int>, Node, BinaryTreeSlots<int>, TSemiring, int>(default, new(weight));

        for (var count = 1; count <= Sizes; count++)
        {
            foreach (var vertex in Complete(count))
            {
                var isKnown = perfect.TryGetValue(vertex, out var sum);

                Assert.Equal(BitOperations.IsPow2(Sum<PlusTimes<int>>(vertex, 1) + 1), isKnown);
                Assert.Equal(isKnown ? Sum<TSemiring>(vertex, weight) : 0, sum);
            }
        }
    }

    private static int Sum<TSemiring>(Node vertex, int weight)
        where TSemiring : struct, ISemiringOperations<int>
    {
        var general = General<TSemiring>(weight);

        return general.Replay(vertex, general);
    }

    private static TwoSlotFoldRecurrence<BinaryTreeSlotsSource<int>, Node, BinaryTreeSlots<int>, DownwardPathSumAlgebra<Node, TSemiring, int, EqualWeight<Node, int>>, int>
        General<TSemiring>(int weight)
        where TSemiring : struct, ISemiringOperations<int> =>
        new(default, new(new(weight)));

    private static Node[] Complete(int count)
    {
        var places = default(BinaryHeapIndex);
        var nodes = Enumerable.Range(0, count).Select(place => new Node(place)).ToArray();

        for (var place = 1; place < count; place++)
        {
            var parent = nodes[places.Parent(place)];

            if (place == places.FirstChild(places.Parent(place)))
            {
                parent.Left = nodes[place];
            }
            else
            {
                parent.Right = nodes[place];
            }
        }

        return nodes;
    }

    private sealed class Counted(IRecurrence<Node, int> recurrence) : IRecurrence<Node, int>
    {
        public int Asked { get; private set; }

        public int Replay(Node state, IRecurrence<Node, int> rest)
        {
            Asked++;

            return recurrence.Replay(state, rest);
        }
    }
}
