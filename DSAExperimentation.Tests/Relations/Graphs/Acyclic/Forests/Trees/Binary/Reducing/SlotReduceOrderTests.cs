using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Reducing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

using Node = BinaryTreeNode<int>;
using Slots = BinaryTreeSlots<int>;
using Source = BinaryTreeSlotsSource<int>;
using Swapped = MirroredSlots<BinaryTreeNode<int>, BinaryTreeSlots<int>>;
using SwappedSource = MirroredSlotsSource<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>;

// The walk by slot takes two decisions after its two slots are fixed: when a vertex is entered, and which side is first.
// Each is exchanged here with the other held, and all six orders are compared with the sentence that defines them, written
// out below with lists, over random trees.
public sealed class SlotReduceOrderTests
{
    private const int Trees = 200;
    private const int Seed = 20_261_225;

    [Fact]
    public void EachMomentOverEachSide_EntersInTheOrderItIsDefinedBy()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trees; trial++)
        {
            var root = Draw(random, random.Next(1, 40));

            Assert.Equal(Defined(root, 0, isMirrored: false), Entered<Source, Slots, EnteredFirst>(root));
            Assert.Equal(Defined(root, 1, isMirrored: false), Entered<Source, Slots, EnteredBetween>(root));
            Assert.Equal(Defined(root, 2, isMirrored: false), Entered<Source, Slots, EnteredLast>(root));
            Assert.Equal(Defined(root, 0, isMirrored: true), Entered<SwappedSource, Swapped, EnteredFirst>(root));
            Assert.Equal(Defined(root, 1, isMirrored: true), Entered<SwappedSource, Swapped, EnteredBetween>(root));
            Assert.Equal(Defined(root, 2, isMirrored: true), Entered<SwappedSource, Swapped, EnteredLast>(root));
        }
    }

    // The tree tier walks children that have lost their side, and still enters and leaves in these two orders.
    [Fact]
    public void FirstAndLast_AreTheTreeTiersEnterAndExit()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trees; trial++)
        {
            var root = Draw(random, random.Next(1, 40));

            Assert.Equal(BinaryOrders.PreOrder<Node, Slots, Source>(default, root).Select(node => node.Value), Entered<Source, Slots, EnteredFirst>(root).Select(entered => entered.Value));
            Assert.Equal(BinaryOrders.PostOrder<Node, Slots, Source>(default, root).Select(node => node.Value), Entered<Source, Slots, EnteredLast>(root).Select(entered => entered.Value));
        }
    }

    // Walking from the right is the walk from the left backwards only when a vertex stands between its subtrees.
    [Fact]
    public void Mirroring_TurnsInOrderRoundAndNoOtherOrder()
    {
        var root = Draw(new Random(Seed), 40);

        Assert.Equal(Entered<Source, Slots, EnteredBetween>(root).AsEnumerable().Reverse(), Entered<SwappedSource, Swapped, EnteredBetween>(root));
        Assert.NotEqual(Entered<Source, Slots, EnteredFirst>(root).AsEnumerable().Reverse(), Entered<SwappedSource, Swapped, EnteredFirst>(root));
        Assert.Equal(Entered<Source, Slots, EnteredLast>(root).AsEnumerable().Reverse(), Entered<SwappedSource, Swapped, EnteredFirst>(root));
    }

    [Fact]
    public void ADoneState_IsTheLastOneEntered()
    {
        const int Nodes = 25;
        var root = Draw(new Random(Seed), Nodes);

        for (var most = 1; most <= Nodes; most++)
        {
            StopsAfter<EnteredFirst>(root, most);
            StopsAfter<EnteredBetween>(root, most);
            StopsAfter<EnteredLast>(root, most);
        }
    }

    [Fact]
    public void TraversalWithHooks_GoesBothWays()
    {
        var root = Draw(new Random(Seed), 30);

        Assert.Equal(Defined(root, 1, isMirrored: false), InOrderTraversal.Walk(root, new Collected([])).Visits);
        Assert.Equal(Defined(root, 1, isMirrored: true), InOrderTraversal.WalkBackwards(root, new Collected([])).Visits);
        Assert.Equal(30, InOrderTraversal.WalkBackwards(root, default(Counted)).Count);
        Assert.Equal(0, InOrderTraversal.WalkBackwards<int, Counted>(null, default).Count);
    }

    private static void StopsAfter<TMoment>(Node root, int most)
        where TMoment : struct, IEntryMoment
    {
        var state = Reduce.Binary<Source, Node, Slots, SlotReduceOrder<Node, Slots, TMoment>, UntilFull, Bounded>(default, root, new([], most));

        Assert.Equal(Entered<Source, Slots, TMoment>(root).Take(most), state.Visits);
    }

    private static List<(int Value, int Depth)> Entered<TSource, TSlots, TMoment>(Node root)
        where TSource : struct, IBinaryChildSlotsSource<Node, TSlots>
        where TSlots : struct, IBinaryChildSlots<Node>
        where TMoment : struct, IEntryMoment =>
        Reduce.Binary<TSource, Node, TSlots, SlotReduceOrder<Node, TSlots, TMoment>, Recorded, List<(int Value, int Depth)>>(default, root, []);

    // The two subtrees in their order, and the vertex put in after so many of them.
    private static List<(int Value, int Depth)> Defined(Node root, int subtreesBefore, bool isMirrored, int depth = 0)
    {
        List<List<(int Value, int Depth)>> parts =
            [.. new[] { root.Left, root.Right }.Select(child => child is null ? [] : Defined(child, subtreesBefore, isMirrored, depth + 1))];

        if (isMirrored)
        {
            parts.Reverse();
        }

        parts.Insert(subtreesBefore, [(root.Value, depth)]);
        return [.. parts.SelectMany(part => part)];
    }

    private static Node Draw(Random random, int nodes)
    {
        var left = random.Next(nodes);
        var right = nodes - 1 - left;

        return new(random.Next(1_000_000)) { Left = left == 0 ? null : Draw(random, left), Right = right == 0 ? null : Draw(random, right) };
    }

    private sealed record Bounded(List<(int Value, int Depth)> Visits, int Most);

    private readonly struct Recorded : IReduceAlgebra<Node, List<(int Value, int Depth)>>
    {
        public static List<(int Value, int Depth)> Seed => [];

        public static List<(int Value, int Depth)> Enter(List<(int Value, int Depth)> state, Node node, int depth)
        {
            state.Add((node.Value, depth));
            return state;
        }
    }

    private readonly struct UntilFull : IReduceAlgebra<Node, Bounded>
    {
        public static Bounded Seed => new([], int.MaxValue);

        public static bool StopsEarly => true;

        public static bool IsDone(Bounded state) => state.Visits.Count == state.Most;

        public static Bounded Enter(Bounded state, Node node, int depth)
        {
            state.Visits.Add((node.Value, depth));
            return state;
        }
    }

    private readonly struct Collected(List<(int Value, int Depth)> visits) : IInOrderHooks<int>
    {
        public List<(int Value, int Depth)> Visits => visits;

        public void Visit(BinaryTreeNode<int> node, int depth) => visits.Add((node.Value, depth));
    }

    // Keeps its count by value, so it is right only where every visit acts on one and the same hook.
    private struct Counted : IInOrderHooks<int>
    {
        public int Count { get; private set; }

        public void Visit(BinaryTreeNode<int> node, int depth) => Count++;
    }
}
