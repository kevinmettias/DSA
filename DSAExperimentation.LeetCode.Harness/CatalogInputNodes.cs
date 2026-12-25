using System.Collections;
using System.Runtime.CompilerServices;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;

namespace DSAExperimentation.LeetCode.Harness;

// The nodes a node-shaped input reaches, in the order a depth-first walk first meets them; empty for any
// other input (ARCHITECTURE 17.13). CatalogInputText's text renders two equal-shaped graphs alike, so a
// link replaced by a different node holding the same value and shape still reads the same; the nodes
// themselves do not, and comparing them catches it.
internal static class CatalogInputNodes
{
    public static IReadOnlyList<object> Of(object? input)
    {
        var nodes = new List<object>();
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var pending = new Stack<object?>();
        pending.Push(input);

        while (pending.TryPop(out var item))
        {
            PushNodeChildren(item, seen, nodes, pending);
        }

        return nodes;
    }

    private static void PushNodeChildren(object? item, HashSet<object> seen, List<object> nodes, Stack<object?> pending)
    {
        switch (item)
        {
            case BinaryTreeNode<int> tree:
                PushTree(tree, seen, nodes, pending);
                break;
            case SinglyLinkedListNode<int> list:
                PushList(list, seen, nodes, pending);
                break;
            case QuadTreeNode quad:
                PushQuad(quad, seen, nodes, pending);
                break;
            case ITuple tuple:
                PushTuple(tuple, pending);
                break;
            case IEnumerable sequence:
                PushSequence(sequence, pending);
                break;
        }
    }

    private static void PushTree(BinaryTreeNode<int> tree, HashSet<object> seen, List<object> nodes, Stack<object?> pending)
    {
        if (!seen.Add(tree))
        {
            return;
        }

        nodes.Add(tree);
        pending.Push(tree.Right);
        pending.Push(tree.Left);
    }

    private static void PushList(SinglyLinkedListNode<int> list, HashSet<object> seen, List<object> nodes, Stack<object?> pending)
    {
        if (!seen.Add(list))
        {
            return;
        }

        nodes.Add(list);
        pending.Push(list.Next);
    }

    private static void PushQuad(QuadTreeNode quad, HashSet<object> seen, List<object> nodes, Stack<object?> pending)
    {
        if (!seen.Add(quad))
        {
            return;
        }

        nodes.Add(quad);
        pending.Push(quad.BottomRight);
        pending.Push(quad.BottomLeft);
        pending.Push(quad.TopRight);
        pending.Push(quad.TopLeft);
    }

    private static void PushTuple(ITuple tuple, Stack<object?> pending)
    {
        for (var index = tuple.Length - 1; index >= 0; index--)
        {
            pending.Push(tuple[index]);
        }
    }

    private static void PushSequence(IEnumerable sequence, Stack<object?> pending)
    {
        var items = sequence.Cast<object?>().ToList();

        for (var index = items.Count - 1; index >= 0; index--)
        {
            pending.Push(items[index]);
        }
    }
}
