using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing;

// The binary tier's laws and metamorphic properties over any slots source (§21.5, P3.2), handed a
// built binary search tree and its root: each order visits every node once and places each node
// against its two slot subtrees as the order says; in-order reads a search tree's values
// non-decreasing; and the mirror - every node's slots swapped - keeps size, height and diameter,
// reverses in-order, and is an involution. Laws only: agreement between derivations is the tier
// matrix's separate check.
public abstract class BinaryTreeOrderContractTests<TSource, TVertex, TSlots, THooks>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    where THooks : BinaryTreeOrderContractsConfigurations.IBinaryTreeOrderHooks<TSource, TVertex, TSlots>
{
    private static TSource Source => THooks.Source;

    private static TVertex Root => THooks.Root;

    private static int NodeCount => THooks.NodeCount;

    [Fact]
    public void PreOrder_VisitsEveryNodeOnce() =>
        Assert.Empty(BinaryOrderLaws.PermutationViolations(BinaryOrders.PreOrder<TVertex, TSlots, TSource>(Source, Root), NodeCount));

    [Fact]
    public void InOrder_VisitsEveryNodeOnce() =>
        Assert.Empty(BinaryOrderLaws.PermutationViolations(BinaryOrders.InOrder<TVertex, TSlots, TSource>(Source, Root), NodeCount));

    [Fact]
    public void PostOrder_VisitsEveryNodeOnce() =>
        Assert.Empty(BinaryOrderLaws.PermutationViolations(BinaryOrders.PostOrder<TVertex, TSlots, TSource>(Source, Root), NodeCount));

    [Fact]
    public void PreOrder_IsTheNodeThenTheLeftSubtreeThenTheRight() =>
        Assert.Empty(BinaryOrderLaws.PreOrderViolations<TVertex, TSlots, TSource>(
            BinaryOrders.PreOrder<TVertex, TSlots, TSource>(Source, Root), Source));

    [Fact]
    public void InOrder_IsTheLeftSubtreeThenTheNodeThenTheRight() =>
        Assert.Empty(BinaryOrderLaws.InOrderViolations<TVertex, TSlots, TSource>(
            BinaryOrders.InOrder<TVertex, TSlots, TSource>(Source, Root), Source));

    [Fact]
    public void PostOrder_IsTheTwoSubtreesThenTheNode() =>
        Assert.Empty(BinaryOrderLaws.PostOrderViolations<TVertex, TSlots, TSource>(
            BinaryOrders.PostOrder<TVertex, TSlots, TSource>(Source, Root), Source));

    [Fact]
    public void InOrder_SearchTree_ReadsNonDecreasingValues() =>
        Assert.Empty(BinaryOrderLaws.SearchOrderViolations(
            [.. BinaryOrders.InOrder<TVertex, TSlots, TSource>(Source, Root).Select(ValueOf)]));

    [Fact]
    public void Mirror_KeepsSizeHeightAndDiameter()
    {
        var mirror = new MirroredSlotsSource<TVertex, TSlots, TSource>(Source);

        Assert.Equal(
            BinaryOrders.InOrder<TVertex, TSlots, TSource>(Source, Root).Count,
            BinaryOrders.InOrder<TVertex, MirroredSlots<TVertex, TSlots>, MirroredSlotsSource<TVertex, TSlots, TSource>>(mirror, Root).Count);
        Assert.Equal(
            BinaryOrders.Height<TVertex, TSlots, TSource>(Source, Root),
            BinaryOrders.Height<TVertex, MirroredSlots<TVertex, TSlots>, MirroredSlotsSource<TVertex, TSlots, TSource>>(mirror, Root));
        Assert.Equal(
            BinaryOrders.Diameter<TVertex, TSlots, TSource>(Source, Root),
            BinaryOrders.Diameter<TVertex, MirroredSlots<TVertex, TSlots>, MirroredSlotsSource<TVertex, TSlots, TSource>>(mirror, Root));
    }

    [Fact]
    public void Mirror_ReversesTheInOrderSequence()
    {
        var forward = BinaryOrders.InOrder<TVertex, TSlots, TSource>(Source, Root);
        var mirrored = BinaryOrders.InOrder<TVertex, MirroredSlots<TVertex, TSlots>, MirroredSlotsSource<TVertex, TSlots, TSource>>(
            new MirroredSlotsSource<TVertex, TSlots, TSource>(Source), Root);

        forward.Reverse();
        Assert.Equal(forward, mirrored);
    }

    // Mirroring twice gives every node back its own slots: the same presence and the same child at each.
    [Fact]
    public void Mirror_IsAnInvolution()
    {
        var twice = new MirroredSlotsSource<TVertex, MirroredSlots<TVertex, TSlots>, MirroredSlotsSource<TVertex, TSlots, TSource>>(
            new MirroredSlotsSource<TVertex, TSlots, TSource>(Source));

        Assert.All(BinaryOrders.InOrder<TVertex, TSlots, TSource>(Source, Root), node =>
        {
            var original = Source.SlotsOf(node);
            var back = twice.SlotsOf(node);

            for (var slot = 0; slot < 2; slot++)
            {
                Assert.Equal(original.HasChildIn(slot), back.HasChildIn(slot));

                if (original.HasChildIn(slot))
                {
                    Assert.Equal(original.ChildIn(slot), back.ChildIn(slot));
                }
            }
        });
    }

    private static int ValueOf(TVertex vertex) => THooks.ValueOf(vertex);
}
