using System.Reflection;

using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// One merge for three heaps (Program Y, proof D). Each composed heap is held to its dedicated class over
// the same operations, and not on the elements it releases alone: the tree is compared after every one of
// them, because releasing the elements in order is what any correct heap does and says nothing about
// whether two procedures are the same procedure. A heap that descended into the other child, or repaired
// differently, or merged the two roots the other way round, would pass the first comparison and fail this
// one.
public sealed class MeldableHeapTests
{
    private static readonly int[] Pushed = [50, 10, 90, 30, 70, 20, 80, 40, 60, 5, 95, 35, 65, 15, 85];
    private static readonly int[] Melded = [45, 25, 75, 55, 11, 99, 1];

    // The same numbers with only five priorities among them, so that nearly every merge meets a tie.
    private static readonly Ticket[] PushedTickets = [.. Pushed.Select(TicketOf)];
    private static readonly Ticket[] MeldedTickets = [.. Melded.Select(TicketOf)];

    private static MeldableHeap<int, MinHeapOrder<int>, RankedMeldNode<int>, RankedMeld<int>>
        Leftist => new();

    private static MeldableHeap<int, MinHeapOrder<int>, MeldNode<int>, SwappedMeld<int>> Skew => new();

    private static MeldableHeap<int, MinHeapOrder<int>, MeldNode<int>, CoinMeld<int>> Coin => new();

    // The leftist heap is its rank repair and nothing else.
    [Fact]
    public void TheHeapComposedWithTheRankRepair_IsTheLeftistHeap() =>
        TheSameOperations(
            () => new LeftistHeap<Ticket, ByKey>(),
            () => new MeldableHeap<Ticket, ByKey, RankedMeldNode<Ticket>, RankedMeld<Ticket>>(),
            heap => heap.Shape(),
            heap => heap.Shape());

    // What makes a heap leftist, at every node and after every push and pop: no right child has a greater rank than the left
    // one, and the rank a node keeps is the one its children give it. A leaf counts as one node, so a single child is on the
    // left.
    [Fact]
    public void TheRankRepair_KeepsEveryNodeLeftist()
    {
        List<(RankedMeldNode<int> Node, bool Right)> path = [];
        RankedMeld<int> choice = default;
        RankedMeldNode<int>? root = null;

        foreach (var item in Pushed.Concat(Melded))
        {
            root = TreeMeld.Merge<RankedMeldNode<int>, int, MinHeapOrder<int>, RankedMeld<int>>(root, new(item), ref choice, path);
            CheckedRank(root);
        }

        while (root is not null)
        {
            root = TreeMeld.Merge<RankedMeldNode<int>, int, MinHeapOrder<int>, RankedMeld<int>>(root.Left, root.Right, ref choice, path);
            CheckedRank(root);
        }
    }

    private static int CheckedRank(RankedMeldNode<int>? node)
    {
        if (node is null)
        {
            return 0;
        }

        var (left, right) = (CheckedRank(node.Left), CheckedRank(node.Right));
        Assert.True(left >= right);
        Assert.Equal(right + 1, node.Rank);
        return node.Rank;
    }

    // The skew heap is its unconditional swap and nothing else.
    [Fact]
    public void TheHeapComposedWithTheUnconditionalSwap_IsTheSkewHeap() =>
        TheSameOperations(
            () => new SkewHeap<Ticket, ByKey>(),
            () => new MeldableHeap<Ticket, ByKey, MeldNode<Ticket>, SwappedMeld<Ticket>>(),
            heap => heap.Shape(),
            heap => heap.Shape());

    // The randomized heap is its coin and nothing else, down to the sequence the coin draws: the composed
    // heap starts from the same seed and asks for one flip per level of each merge, in the same order.
    [Fact]
    public void TheHeapComposedWithTheCoin_IsTheRandomizedMeldableHeap() =>
        TheSameOperations(
            () => new RandomizedMeldableHeap<Ticket, ByKey>(),
            () => new MeldableHeap<Ticket, ByKey, MeldNode<Ticket>, CoinMeld<Ticket>>(),
            heap => heap.Shape(),
            heap => heap.Shape());

    // The plan asks that the skew heap still store no rank, and a comment would not be worth much: the node
    // a skew heap is composed over declares no rank at all, so there is nowhere for one to be kept, and the
    // ranked node declares exactly one member more. The compiler is what holds this - the rank repair
    // cannot be named over a node without a rank - and this is the part of it a test can read.
    [Fact]
    public void TheSkewHeapsNode_HasNoRankToStore()
    {
        const string rank = nameof(RankedMeldNode<int>.Rank);
        var plain = Members(typeof(MeldNode<int>));
        var ranked = Members(typeof(RankedMeldNode<int>));

        Assert.DoesNotContain(rank, plain);
        Assert.Contains(rank, ranked);
        Assert.Equal(plain, ranked.Where(name => name != rank));
    }

    // Melding leaves the other heap empty and usable, and a heap does not meld with itself: the laws
    // IMeldablePriorityQueue states, which a composed heap inherits from nothing and keeps itself.
    [Fact]
    public void MeldingEmptiesTheOtherHeap_AndAHeapDoesNotMeldWithItself()
    {
        var heap = Filled(Skew);
        var other = Skew;

        foreach (var item in Melded)
        {
            other.Push(item);
        }

        heap.Meld(other);

        Assert.Equal(Pushed.Length + Melded.Length, heap.Count);
        Assert.Equal(0, other.Count);
        Assert.False(other.TryPeek(out _));
        Assert.Throws<ArgumentException>(() => heap.Meld(heap));
        Assert.Throws<ArgumentNullException>(() => heap.Meld(null!));

        other.Push(7);

        Assert.True(other.TryPop(out var released));
        Assert.Equal(7, released);
        Assert.Equal([.. Pushed.Concat(Melded).Order()], Drain(heap));
    }

    // Each composed heap releases what it was given in the order its priority says, whichever choice it was
    // composed with: the one thing all three agree on, and the reason the shapes above are what tell them
    // apart. Composed with the maximum-first order, each releases the reverse.
    [Fact]
    public void WhicheverChoiceItIsComposedWith_ItReleasesEveryElementInOrder()
    {
        int[] ascending = [.. Pushed.Order()];
        int[] descending = [.. Pushed.OrderDescending()];

        Assert.Equal(ascending, Drain(Filled(Leftist)));
        Assert.Equal(ascending, Drain(Filled(Skew)));
        Assert.Equal(ascending, Drain(Filled(Coin)));
        Assert.Equal(
            descending,
            Drain(Filled(new MeldableHeap<int, MaxHeapOrder<int>, RankedMeldNode<int>, RankedMeld<int>>())));
        Assert.Equal(descending, Drain(Filled(new MeldableHeap<int, MaxHeapOrder<int>, MeldNode<int>, SwappedMeld<int>>())));
        Assert.Equal(descending, Drain(Filled(new MeldableHeap<int, MaxHeapOrder<int>, MeldNode<int>, CoinMeld<int>>())));
    }

    // IPriorityQueue leaves the order within one priority to each queue. These leave the element already there above the one
    // that arrives, whichever merge they are made of.
    [Fact]
    public void OnEqualPriorities_TheElementAlreadyThereStaysAbove()
    {
        const string firstAbove = "(1a (1b . .) .)";

        Assert.Equal(firstAbove, FirstThenSecond(new LeftistHeap<Ticket, ByKey>()).Shape());
        Assert.Equal(firstAbove, FirstThenSecond(new SkewHeap<Ticket, ByKey>()).Shape());
        Assert.Equal(firstAbove, FirstThenSecond(new MeldableHeap<Ticket, ByKey, MeldNode<Ticket>, SwappedMeld<Ticket>>()).Shape());
        Assert.Contains("(1b . .)", FirstThenSecond(new RandomizedMeldableHeap<Ticket, ByKey>()).Shape(), StringComparison.Ordinal);
    }

    private static THeap FirstThenSecond<THeap>(THeap heap)
        where THeap : IPriorityQueue<Ticket, ByKey>
    {
        heap.Push(new(1, "a"));
        heap.Push(new(1, "b"));
        return heap;
    }

    private static THeap Filled<THeap>(THeap heap)
        where THeap : IPriorityQueue<int, MinHeapOrder<int>>
    {
        foreach (var item in Pushed)
        {
            heap.Push(item);
        }

        return heap;
    }

    private static MeldableHeap<int, TOrder, TNode, TChoice> Filled<TOrder, TNode, TChoice>(
        MeldableHeap<int, TOrder, TNode, TChoice> heap)
        where TOrder : struct, IHeapOrder<int>
        where TNode : BinaryNode<TNode, int>
        where TChoice : struct, IMeldChoice<TNode, int>
    {
        foreach (var item in Pushed)
        {
            heap.Push(item);
        }

        return heap;
    }

    private static List<int> Drain<TOrder>(IPriorityQueue<int, TOrder> heap)
        where TOrder : struct, IHeapOrder<int>
    {
        List<int> released = [];

        while (heap.TryPop(out var item))
        {
            released.Add(item);
        }

        return released;
    }

    private static string[] Members(Type node) =>
        [.. node.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(property => property.Name).Order()];

    // The same operations on both heaps, with the tree compared after each one.
    private static void TheSameOperations<TFirst, TSecond>(
        Func<TFirst> first, Func<TSecond> second, Func<TFirst, string> firstShape, Func<TSecond, string> secondShape)
        where TFirst : IMeldablePriorityQueue<Ticket, ByKey, TFirst>
        where TSecond : IMeldablePriorityQueue<Ticket, ByKey, TSecond>
    {
        var (dedicated, composed) = (first(), second());

        foreach (var item in PushedTickets)
        {
            dedicated.Push(item);
            composed.Push(item);

            Assert.Equal(firstShape(dedicated), secondShape(composed));
        }

        for (var removed = 0; removed < 3; removed++)
        {
            Assert.True(dedicated.TryPop(out var fromDedicated));
            Assert.True(composed.TryPop(out var fromComposed));
            Assert.Equal(fromDedicated, fromComposed);
            Assert.Equal(firstShape(dedicated), secondShape(composed));
        }

        var (dedicatedOther, composedOther) = (first(), second());

        foreach (var item in MeldedTickets)
        {
            dedicatedOther.Push(item);
            composedOther.Push(item);
        }

        dedicated.Meld(dedicatedOther);
        composed.Meld(composedOther);

        Assert.Equal(dedicated.Count, composed.Count);
        Assert.Equal(firstShape(dedicated), secondShape(composed));

        while (dedicated.TryPop(out var fromDedicated))
        {
            Assert.True(composed.TryPop(out var fromComposed));
            Assert.Equal(fromDedicated, fromComposed);
            Assert.Equal(firstShape(dedicated), secondShape(composed));
        }

        Assert.False(composed.TryPop(out _));
    }

    // The merge writes nothing on the way down: it reads the two roots, asks the choice which way to go and
    // records where it went, and every child it sets is set on the way back up. So an order that throws while it
    // is being asked leaves both heaps exactly as they were - the composed heap raises its count and empties the
    // melded heap only after the merge has returned. The merges written by hand change the trees as they descend, which is
    // why this is tested of the composed one.
    [Fact]
    public void AnOrderThatThrowsWhileDescending_LeavesBothHeapsAsTheyWere()
    {
        var heap = new MeldableHeap<int, Explosive, MeldNode<int>, SwappedMeld<int>>();
        var other = new MeldableHeap<int, Explosive, MeldNode<int>, SwappedMeld<int>>();

        heap.Push(1);
        heap.Push(2);
        other.Push(Explosive.Mine);

        var (shape, count) = (heap.Shape(), heap.Count);

        Assert.Throws<InvalidOperationException>(() => heap.Push(Explosive.Mine));
        Assert.Equal(shape, heap.Shape());
        Assert.Equal(count, heap.Count);

        Assert.Throws<InvalidOperationException>(() => heap.Meld(other));
        Assert.Equal(shape, heap.Shape());
        Assert.Equal(count, heap.Count);
        Assert.Equal(1, other.Count);
        Assert.True(other.TryPeek(out var kept));
        Assert.Equal(Explosive.Mine, kept);
    }

    // An order that refuses to compare one element, which stands for any comparison that can fail.
    private readonly struct Explosive : IHeapOrder<int>
    {
        internal const int Mine = 999;

        public static bool HasPriority(int candidate, int incumbent) =>
            candidate == Mine || incumbent == Mine
                ? throw new InvalidOperationException("This element refuses to be compared.")
                : candidate < incumbent;
    }

    private static Ticket TicketOf(int number) => new(number / 20, $"/{number}");

    // An element whose priority is its key alone, so that two of equal priority can still be told apart in
    // a written-out tree.
    private readonly record struct Ticket(int Key, string Tag)
    {
        public override string ToString() => $"{Key}{Tag}";
    }

    private readonly struct ByKey : IHeapOrder<Ticket>
    {
        public static bool HasPriority(Ticket candidate, Ticket incumbent) => candidate.Key < incumbent.Key;
    }
}
