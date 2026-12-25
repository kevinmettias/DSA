using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The one merge of two heap-ordered binary trees (Program Y, proof D). The higher-priority root stands
// above, the rest of the merge goes into one of its children, and that node is repaired once the merged
// child is back; which child and which repair are the choice's, and everything else is here. Push, pop and
// meld are all this merge, which is why three classes that differ in two decisions were three copies of
// one procedure.
//
// The descent is a loop and not a recursion, because a skew heap's right spine can be as long as the heap
// is large and one adversarial sequence would overflow the stack; a leftist heap's cannot, but the merge
// does not know which choice it has. The repair happens on the way back up, which the rank needs - a
// node's rank is not known until its merged child has one - so the nodes passed on the way down are kept
// with the side the merge went into and read back in reverse. The caller lends the list it keeps them in,
// so a heap merging over and over allocates nothing per merge, as the array heaps lend their buffers.
//
// A tie leaves the node already there above the one arriving, because HasPriority is asked of the second
// tree against the first and answers for strict priority alone. Which of two equal elements leaves first
// is a dimension IPriorityQueue deliberately does not fix, so this is a choice and not a law.
internal static class TreeMeld
{
    // Merges two heap-ordered trees and returns the root of the result; both arguments are consumed.
    internal static TNode? Merge<TNode, TElement, TOrder, TChoice>(
        TNode? left, TNode? right, ref TChoice choice, List<(TNode Node, bool Right)> path)
        where TNode : class, IMeldNode<TNode, TElement>
        where TOrder : struct, IHeapOrder<TElement>
        where TChoice : struct, IMeldChoice<TNode>
    {
        path.Clear();

        while (left is not null && right is not null)
        {
            if (TOrder.HasPriority(right.Value, left.Value))
            {
                (left, right) = (right, left);
            }

            var descendsRight = choice.DescendsRight();
            path.Add((left, descendsRight));
            left = descendsRight ? left.Right : left.Left;
        }

        var merged = left ?? right;

        for (var index = path.Count - 1; index >= 0; index--)
        {
            var (node, descendedRight) = path[index];

            if (descendedRight)
            {
                node.Right = merged;
            }
            else
            {
                node.Left = merged;
            }

            choice.Repair(node);
            merged = node;
        }

        path.Clear();

        return merged;
    }
}
