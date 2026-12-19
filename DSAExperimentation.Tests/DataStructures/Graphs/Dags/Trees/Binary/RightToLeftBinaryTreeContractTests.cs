using DSAExperimentation.Algorithms.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The right-to-left binary tree's laws (IRightToLeftBinaryTree; program S, the owner's directive of
// 2026-12-08), held by every implementation of it - the general positional graph and DAG configured as one, the
// binary bounded tree with its order bound, any slots source configured as one (the arena form and linked nodes),
// and the dedicated tree - each built from the same random binary trees, their labels shuffled so the root is
// not always 0. An implementation's vertices need not be its labels - a linked node is a reference - so the suite
// reads every vertex back as its label. For every vertex the children view holds the right child first and then
// the left, each only when present, and the slots hold the model's left and right; a slot other than 0 or 1 is
// refused. The one consumer written against the contract reads from each the model's right side view and
// reverse in-order.
public abstract class RightToLeftBinaryTreeContractTests<TTree, TVertex, TChildren, TSlots, THooks>
    where TTree : struct, IRightToLeftBinaryTree<TVertex, TChildren, TSlots>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where THooks : RightToLeftBinaryTreeContractsConfigurations.IRightToLeftHooks<TTree, TVertex, TChildren, TSlots>
{
    private const int Seed = 2026;
    private const int Trees = 120;
    private const int LargestTree = 30;
    private const int SlotPastRight = 2;

    [Fact]
    public void Successors_ForEveryVertex_HoldTheRightChildThenTheLeft()
    {
        foreach (var (left, right, _) in RandomTrees())
        {
            var (tree, vertices) = Build(left, right);

            for (var label = 0; label < left.Length; label++)
            {
                Assert.Equal(Expected(left[label], right[label]), Labels(tree.Successors(vertices[label])));
            }
        }
    }

    [Fact]
    public void SlotsOf_ForEveryVertex_HoldTheModelsLeftAndRight()
    {
        foreach (var (left, right, _) in RandomTrees())
        {
            var (tree, vertices) = Build(left, right);

            for (var label = 0; label < left.Length; label++)
            {
                var slots = tree.SlotsOf(vertices[label]);

                Assert.Equal((left[label] >= 0, right[label] >= 0), (slots.HasChildIn(0), slots.HasChildIn(1)));
                Assert.Equal((left[label], right[label]), (LabelIn(slots, 0), LabelIn(slots, 1)));
            }
        }
    }

    [Fact]
    public void SlotsOf_ASlotPastTheRight_IsRefused()
    {
        var (tree, vertices) = Build([-1], [-1]);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.SlotsOf(vertices[0]).ChildIn(SlotPastRight));
    }

    [Fact]
    public void RightSideAndReverseInOrder_ReadTheModelsAnswers()
    {
        foreach (var (left, right, root) in RandomTrees())
        {
            var (tree, vertices) = Build(left, right);
            var rightSide = RightToLeftBinaryTreeViews.RightSide<TTree, TVertex, TChildren, TSlots>(tree, vertices[root]);
            var reverseInOrder = RightToLeftBinaryTreeViews.ReverseInOrder<TTree, TVertex, TChildren, TSlots>(tree, vertices[root]);

            Assert.Equal(ModelRightSide(left, right, root), rightSide.Select(LabelOf));
            Assert.Equal(ModelReverseInOrder(left, right, root), reverseInOrder.Select(LabelOf));
        }
    }

    // The implementation under test, built from each label's left and right child, -1 where there is none, and
    // the vertex standing for each label in it.
    private static (TTree Tree, IReadOnlyList<TVertex> Vertices) Build(int[] left, int[] right) => THooks.Build(left, right);

    // The label a vertex of the implementation stands for.
    private static int LabelOf(TVertex vertex) => THooks.LabelOf(vertex);

    private static IEnumerable<(int[] Left, int[] Right, int Root)> RandomTrees()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trees; trial++)
        {
            yield return RandomTree(random, random.Next(1, LargestTree + 1));
        }
    }

    // A tree grown one vertex at a time onto a random free slot, then relabelled by a random permutation.
    private static (int[] Left, int[] Right, int Root) RandomTree(Random random, int count)
    {
        var (left, right) = Grown(random, count);
        var label = Enumerable.Range(0, count).ToArray();
        random.Shuffle(label);

        return (Relabelled(left, label), Relabelled(right, label), label[0]);
    }

    // Vertex 0 first, then each later vertex attached at a free slot chosen at random among the earlier ones.
    private static (int[] Left, int[] Right) Grown(Random random, int count)
    {
        var (left, right) = (Enumerable.Repeat(-1, count).ToArray(), Enumerable.Repeat(-1, count).ToArray());

        for (var vertex = 1; vertex < count; vertex++)
        {
            var free = Enumerable.Range(0, vertex)
                .SelectMany(parent => new[] { (Parent: parent, Slots: left), (Parent: parent, Slots: right) })
                .Where(slot => slot.Slots[slot.Parent] < 0)
                .ToList();
            var (chosen, slots) = free[random.Next(free.Count)];
            slots[chosen] = vertex;
        }

        return (left, right);
    }

    // Each vertex's child under the permutation, at the vertex's new label; -1 stays -1.
    private static int[] Relabelled(int[] children, int[] label)
    {
        var relabelled = new int[children.Length];

        for (var vertex = 0; vertex < children.Length; vertex++)
        {
            relabelled[label[vertex]] = -1;

            if (children[vertex] >= 0)
            {
                relabelled[label[vertex]] = label[children[vertex]];
            }
        }

        return relabelled;
    }

    private static int[] Expected(int left, int right) => [.. new[] { right, left }.Where(child => child >= 0)];

    private int[] Labels(TChildren children) => [.. Enumerable.Range(0, children.Count).Select(index => LabelOf(children.Get(index)))];

    private int LabelIn(TSlots slots, int slot)
    {
        if (slots.HasChildIn(slot) && slots.ChildIn(slot) is { } child)
        {
            return LabelOf(child);
        }

        return -1;
    }

    private static List<int> ModelRightSide(int[] left, int[] right, int root)
    {
        var side = new List<int>();
        var level = new List<int> { root };

        while (level.Count > 0)
        {
            side.Add(level[0]);
            level = [.. level.SelectMany(vertex => Expected(left[vertex], right[vertex]))];
        }

        return side;
    }

    private static List<int> ModelReverseInOrder(int[] left, int[] right, int vertex)
    {
        if (vertex < 0)
        {
            return [];
        }

        return [.. ModelReverseInOrder(left, right, right[vertex]), vertex, .. ModelReverseInOrder(left, right, left[vertex])];
    }
}
