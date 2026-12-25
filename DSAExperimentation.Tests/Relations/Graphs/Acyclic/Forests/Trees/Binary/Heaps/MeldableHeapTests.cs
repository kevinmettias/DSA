using System.Reflection;

using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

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

    private static MeldableHeap<int, MinHeapOrder<int>, RankedMeldNode<int>, RankedMeld<RankedMeldNode<int>, int>>
        Leftist => new();

    private static MeldableHeap<int, MinHeapOrder<int>, MeldNode<int>, SwappedMeld<MeldNode<int>, int>> Skew => new();

    private static MeldableHeap<int, MinHeapOrder<int>, MeldNode<int>, CoinMeld<MeldNode<int>>> Coin => new();

    // The leftist heap is its rank repair and nothing else.
    [Fact]
    public void TheHeapComposedWithTheRankRepair_IsTheLeftistHeap() =>
        TheSameOperations(
            () => new LeftistHeap<int, MinHeapOrder<int>>(), () => Leftist, heap => heap.Shape(), heap => heap.Shape());

    // The skew heap is its unconditional swap and nothing else.
    [Fact]
    public void TheHeapComposedWithTheUnconditionalSwap_IsTheSkewHeap() =>
        TheSameOperations(
            () => new SkewHeap<int, MinHeapOrder<int>>(), () => Skew, heap => heap.Shape(), heap => heap.Shape());

    // The randomized heap is its coin and nothing else, down to the sequence the coin draws: the composed
    // heap starts from the same seed and asks for one flip per level of each merge, in the same order.
    [Fact]
    public void TheHeapComposedWithTheCoin_IsTheRandomizedMeldableHeap() =>
        TheSameOperations(
            () => new RandomizedMeldableHeap<int, MinHeapOrder<int>>(), () => Coin, heap => heap.Shape(), heap => heap.Shape());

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
            Drain(Filled(new MeldableHeap<int, MaxHeapOrder<int>, RankedMeldNode<int>, RankedMeld<RankedMeldNode<int>, int>>())));
        Assert.Equal(descending, Drain(Filled(new MeldableHeap<int, MaxHeapOrder<int>, MeldNode<int>, SwappedMeld<MeldNode<int>, int>>())));
        Assert.Equal(descending, Drain(Filled(new MeldableHeap<int, MaxHeapOrder<int>, MeldNode<int>, CoinMeld<MeldNode<int>>>())));
    }

    // Two elements of equal priority are the one place a composed heap is not its dedicated class, so it is
    // recorded rather than hidden. The composed merge asks for strict priority, and asks it of the tree
    // arriving, so the element already there stays above; the dedicated skew and randomized heaps push by
    // merging the new node as the first tree, so theirs rises. IPriorityQueue fixes the order of the
    // priorities released and leaves the order within one of them to each implementation, which is why
    // both are allowed - and why the tests above use distinct elements.
    [Fact]
    public void OnEqualPriorities_TheComposedHeapKeepsTheElementAlreadyThereAbove()
    {
        var composed = new MeldableHeap<Ticket, ByKey, MeldNode<Ticket>, SwappedMeld<MeldNode<Ticket>, Ticket>>();
        var dedicated = new SkewHeap<Ticket, ByKey>();

        foreach (var ticket in new Ticket[] { new(1, "a"), new(1, "b") })
        {
            composed.Push(ticket);
            dedicated.Push(ticket);
        }

        Assert.Equal("(1a (1b . .) .)", composed.Shape());
        Assert.Equal("(1b (1a . .) .)", dedicated.Shape());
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
        where TNode : class, IMeldNode<TNode, int>
        where TChoice : struct, IMeldChoice<TNode>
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
        where TFirst : IMeldablePriorityQueue<int, MinHeapOrder<int>, TFirst>
        where TSecond : IMeldablePriorityQueue<int, MinHeapOrder<int>, TSecond>
    {
        var (dedicated, composed) = (first(), second());

        foreach (var item in Pushed)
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

        foreach (var item in Melded)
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
    // melded heap only after the merge has returned. The three dedicated classes make no such promise, which is
    // why this is tested of the composed one.
    [Fact]
    public void AnOrderThatThrowsWhileDescending_LeavesBothHeapsAsTheyWere()
    {
        var heap = new MeldableHeap<int, Explosive, MeldNode<int>, SwappedMeld<MeldNode<int>, int>>();
        var other = new MeldableHeap<int, Explosive, MeldNode<int>, SwappedMeld<MeldNode<int>, int>>();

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
