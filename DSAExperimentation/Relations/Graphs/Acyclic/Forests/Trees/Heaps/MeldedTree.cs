using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;

// A priority queue that is one heap-ordered tree and a way to merge two: pushing merges a tree of one node into it, popping
// merges what stood below the root, and melding merges the two trees and leaves the other empty. The leftist, the skew, the
// randomized and the pairing heap are this over four merges, and MeldableHeap is this over a merge it is given.
//
// A merge that throws, because the order it asks does, leaves the root and the count as they were.
/// <summary>One heap-ordered tree with the operations of a priority queue, over a way to merge two trees.</summary>
/// <typeparam name="TElement">The element type.</typeparam>
/// <typeparam name="TNode">The node the tree is made of.</typeparam>
/// <typeparam name="TMeld">How two trees are made into one.</typeparam>
/// <param name="meld">The merge, which this tree alone then uses.</param>
internal struct MeldedTree<TElement, TNode, TMeld>(TMeld meld)
    where TNode : class
    where TMeld : struct, ITreeMeld<TNode, TElement>
{
    private TMeld _meld = meld;

    public TNode? Root { get; private set; }

    public int Count { get; private set; }

    public void Push(TElement item)
    {
        Root = _meld.Merge(Root, TMeld.NodeOf(item));
        Count++;
    }

    public readonly bool TryPeek(out TElement item)
    {
        if (Root is null)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = TMeld.ValueOf(Root);
        return true;
    }

    public bool TryPop(out TElement item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        Root = _meld.WithoutRoot(Root!);
        Count--;
        return true;
    }

    // Takes everything another tree holds and leaves it empty.
    public void TakeFrom(ref MeldedTree<TElement, TNode, TMeld> other)
    {
        Root = _meld.Merge(Root, other.Root);
        Count += other.Count;
        (other.Root, other.Count) = (null, 0);
    }
}
