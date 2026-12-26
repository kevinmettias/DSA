using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Folding.Maintenance;

// What tells the schedules and the repairs apart. That their answers agree is MaintainedFoldContractTests.
public sealed class MaintainedFoldTests
{
    // Two ways lead from the leaf to the root, one longer than the other. The root is combined once, after both.
    [Fact]
    public void ResultAt_AVertexReachedTwoWays_IsCombinedOnce()
    {
        int[] ownValues = [1, 0, 0, 0, 0];
        var combined = new List<int>();
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var shortWay = graph.AddVertex(leaf);
        var longWay = graph.AddVertex(leaf);
        var longer = graph.AddVertex(longWay);
        var root = graph.AddVertex(shortWay, longer);
        var folds = Both(graph, new Recorded(vertex => ownValues[vertex], combined));

        foreach (var fold in folds)
        {
            Assert.Equal(2, fold.ResultAt(root));
            combined.Clear();
            ownValues[leaf]++;
            fold.Refresh(leaf);
            Assert.Equal(4, fold.ResultAt(root));
            Assert.Equal([leaf, shortWay, longWay, longer, root], combined.Order());
            Assert.Equal(root, combined[^1]);
            ownValues[leaf]--;
        }
    }

    // The middle vertex says only whether its child is even, so the change from 2 to 4 ends there.
    [Fact]
    public void ResultAt_AChangeThatEndsHalfWay_LeavesTheRestAlone()
    {
        int[] ownValues = [2, 0, 7];
        var combined = new List<int>();
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var parity = graph.AddVertex(leaf);
        var root = graph.AddVertex(parity);
        var folds = Both(graph, new Recorded(
            vertex => ownValues[vertex], combined, (vertex, sum) => vertex == parity ? sum % 2 : sum));

        foreach (var fold in folds)
        {
            ownValues[leaf] = 2;
            fold.Refresh(leaf);
            Assert.Equal(7, fold.ResultAt(root));
            combined.Clear();

            ownValues[leaf] = 4;
            fold.Refresh(leaf);
            Assert.Equal(7, fold.ResultAt(root));
            Assert.Equal([leaf, parity], combined);

            combined.Clear();
            Assert.Equal(7, fold.ResultAt(root));
            Assert.Empty(combined);

            ownValues[leaf] = 5;
            fold.Refresh(leaf);
            Assert.Equal(8, fold.ResultAt(root));
            Assert.Equal([leaf, parity, root], combined);
        }
    }

    // One of the two trees cannot be combined at the moment. Pulling never looks at it when the other is asked for. Pushing
    // does, and gives no answer until it is mended; then both are right again.
    [Fact]
    public void ResultAt_ARepairThatThrows_StandsInTheWayOnlyWhenPushed()
    {
        int[] ownValues = [1, 0, 1, 0];
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var root = graph.AddVertex(leaf);
        var otherLeaf = graph.AddVertex();
        var otherRoot = graph.AddVertex(otherLeaf);
        var algebra = new Recorded(vertex => ownValues[vertex], [], (_, sum) => sum < 0 ? throw new OverflowException() : sum);
        var pushed = Pushed(graph, algebra);
        var pulled = Pulled(graph, algebra);

        foreach (var fold in new[] { pushed, pulled })
        {
            Assert.Equal([1, 1], new[] { fold.ResultAt(root), fold.ResultAt(otherRoot) });
        }

        (ownValues[leaf], ownValues[otherLeaf]) = (5, -1);

        foreach (var fold in new[] { pushed, pulled })
        {
            fold.Refresh(leaf);
            fold.Refresh(otherLeaf);
            Assert.Throws<OverflowException>(() => fold.ResultAt(otherRoot));
        }

        Assert.Throws<OverflowException>(() => pushed.ResultAt(root));
        Assert.Equal(5, pulled.ResultAt(root));
        ownValues[otherLeaf] = 2;

        foreach (var fold in new[] { pushed, pulled })
        {
            fold.Refresh(otherLeaf);
            Assert.Equal([5, 2], new[] { fold.ResultAt(root), fold.ResultAt(otherRoot) });
        }
    }

    // Asked for one of two roots, pulling leaves the other as it is, and does its share when it is asked for later.
    [Fact]
    public void PullOnDemand_CombinesOnlyWhatIsAskedFor()
    {
        int[] ownValues = [1, 0, 0];
        var combined = new List<int>();
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var (left, right) = (graph.AddVertex(leaf), graph.AddVertex(leaf));
        var fold = Pulled(graph, new Recorded(vertex => ownValues[vertex], combined));

        Assert.Equal(1, fold.ResultAt(left));
        Assert.Equal([leaf, left], combined);
        Assert.Equal(1, fold.ResultAt(right));
        Assert.Equal([leaf, left, right], combined);
    }

    // The fold is the word of a vertex followed by the words of its children, so an answer that takes the children in
    // another order, or puts the vertex's own word elsewhere, is a wrong one.
    [Fact]
    public void KeepChildTree_AMonoidWithoutCommutativity_KeepsTheOrderOfTheChildren()
    {
        var random = new Random(20261225);
        var graph = new EditableDag();
        string[] ownWords = [.. Enumerable.Range(0, 9).Select(vertex => $"{(char)('a' + vertex)}")];

        foreach (var _ in ownWords)
        {
            graph.AddVertex();
        }

        IMaintainedFold<string>[] folds =
        [
            new MaintainedFold<string, KeepChildTree<string, Concatenation>, PushInOrder>(graph, new(vertex => ownWords[vertex])),
            new MaintainedFold<string, KeepChildTree<string, Concatenation>, PullOnDemand>(graph, new(vertex => ownWords[vertex])),
        ];
        var afresh = new RecomputedFold<string, SumWithChildren<string, Concatenation>>(graph, new(vertex => ownWords[vertex]));

        for (var round = 0; round < 400; round++)
        {
            var vertex = random.Next(1, ownWords.Length);
            var row = graph.RowOf(vertex);
            var isMade = row.Count > 0 && random.Next(2) == 0
                ? graph.TryEdit(RowEdit.Set(vertex, random.Next(row.Count), random.Next(vertex)))
                : graph.TryReplaceChildren(vertex, [.. Enumerable.Range(0, random.Next(4)).Select(_ => random.Next(vertex))]);
            Assert.True(isMade);

            var renamed = random.Next(ownWords.Length);
            ownWords[renamed] = $"{(char)('a' + renamed)}{round % 10}";

            foreach (var fold in folds)
            {
                fold.Refresh(renamed);
                Assert.All(Enumerable.Range(0, ownWords.Length), asked => Assert.Equal(afresh.ResultAt(asked), fold.ResultAt(asked)));
            }
        }
    }

    // One vertex over a row of leaves is a segment tree over the row, with the vertex's own word in front.
    [Fact]
    public void KeepChildTree_AVertexOverItsLeaves_IsTheSegmentTreeOverThem()
    {
        var random = new Random(20261225);
        var graph = new EditableDag();
        string[] words = [.. Enumerable.Range(0, 11).Select(vertex => $"{(char)('a' + vertex)}")];
        int[] leaves = [.. words.Select(_ => graph.AddVertex())];
        var root = graph.AddVertex(leaves);
        var tree = new BottomUpSegmentTree<string, Concatenation>(words);
        var fold = new MaintainedFold<string, KeepChildTree<string, Concatenation>, PushInOrder>(graph, new(vertex => vertex == root ? "root " : words[vertex]));

        for (var round = 0; round < 100; round++)
        {
            Assert.Equal("root " + tree.Query(0, words.Length - 1), fold.ResultAt(root));

            var renamed = random.Next(words.Length);
            words[renamed] = $"{(char)('a' + renamed)}{round}";
            tree.Update(renamed, words[renamed]);
            fold.Refresh(renamed);
        }
    }

    // A largest value has no inverse. Taking the largest child away still leaves the right answer.
    [Fact]
    public void KeepChildTree_TheLargestChildGoes_FindsTheNextLargest()
    {
        var graph = new EditableDag();
        int[] leaves = [.. Enumerable.Range(0, 100).Select(_ => graph.AddVertex())];
        var root = graph.AddVertex(leaves);
        var fold = new MaintainedFold<int, KeepChildTree<int, Maximum<int>>, PushInOrder>(graph, new(vertex => vertex == root ? 0 : vertex));

        Assert.Equal(99, fold.ResultAt(root));
        Assert.True(graph.TryEdit(RowEdit.Set(root, 99, leaves[3])));
        Assert.Equal(98, fold.ResultAt(root));
        Assert.True(graph.TryEdit(new RowEdit(root, 50, 50, [])));
        Assert.Equal(49, fold.ResultAt(root));
    }

    // Changes that cancel leave a difference of zero, and the vertex above hears nothing.
    [Fact]
    public void AddDifferences_ChangesThatCancel_StopAtTheVertex()
    {
        var graph = new EditableDag();
        int[] ownValues = [5, 7, 0, 0];
        var (five, seven) = (graph.AddVertex(), graph.AddVertex());
        var middle = graph.AddVertex(five);
        var root = graph.AddVertex(middle);
        var heard = new List<int>();
        var fold = new MaintainedFold<int, Overheard, PushInOrder>(graph, new(new(vertex => ownValues[vertex]), heard));

        Assert.Equal(5, fold.ResultAt(root));
        heard.Clear();
        Assert.True(graph.TryEdit(RowEdit.Set(middle, 0, seven)));
        Assert.True(graph.TryEdit(RowEdit.Set(middle, 0, five)));
        Assert.Equal(5, fold.ResultAt(root));
        Assert.Empty(heard);
        Assert.True(graph.TryEdit(RowEdit.Set(middle, 0, seven)));
        Assert.Equal(7, fold.ResultAt(root));
        Assert.Equal([root], heard);
    }

    // Two folds taken in one pass give what each gives alone, and go on doing so while the graph changes.
    [Fact]
    public void ResultAt_AZipOfTwoFolds_IsThePairOfTheirResults()
    {
        var random = new Random(20261225);
        var graph = new EditableDag();

        for (var vertex = 0; vertex < 10; vertex++)
        {
            graph.AddVertex();
        }

        SumWithChildren<int, Addition<int>> size = new(_ => 1);
        SumWithChildren<int, Maximum<int>> largest = new(vertex => vertex);
        var both = new MaintainedFold<
            (int, int),
            RecombineChildren<(int, int), ZipFoldAlgebra<int, int, int, SumWithChildren<int, Addition<int>>, SumWithChildren<int, Maximum<int>>>>,
            PullOnDemand>(graph, new(new(size, largest)));
        var sizes = new RecomputedFold<int, SumWithChildren<int, Addition<int>>>(graph, size);
        var largests = new RecomputedFold<int, SumWithChildren<int, Maximum<int>>>(graph, largest);

        for (var round = 0; round < 300; round++)
        {
            graph.TryReplaceChildren(random.Next(10), [.. Enumerable.Range(0, random.Next(3)).Select(_ => random.Next(10))]);
            var asked = random.Next(10);
            Assert.Equal((sizes.ResultAt(asked), largests.ResultAt(asked)), both.ResultAt(asked));
        }
    }

    // A segment tree's update of one element is the maintained fold of a complete binary tree: the leaf changes and the
    // vertices above it are combined again, one on each level.
    [Fact]
    public void ResultAt_OverACompleteBinaryTree_IsASegmentTreesUpdate()
    {
        const int Leaves = 64;
        const int Levels = 7;
        var random = new Random(20261225);
        int[] elements = [.. Enumerable.Range(0, Leaves).Select(_ => random.Next(1_000))];
        var combined = new List<int>();
        var graph = new EditableDag();
        int[] level = [.. elements.Select(_ => graph.AddVertex())];

        while (level.Length > 1)
        {
            level = [.. level.Chunk(2).Select(pair => graph.AddVertex(pair))];
        }

        var fold = Pushed(graph, new Recorded(vertex => vertex < Leaves ? elements[vertex] : 0, combined));
        var segments = new SegmentTree<int, Addition<int>>(elements);
        Assert.Equal(segments.Query(0, Leaves - 1), fold.ResultAt(level[0]));

        for (var round = 0; round < 100; round++)
        {
            var index = random.Next(Leaves);
            elements[index] += random.Next(1, 100);
            segments.Update(index, elements[index]);
            fold.Refresh(index);
            combined.Clear();

            Assert.Equal(segments.Query(0, Leaves - 1), fold.ResultAt(level[0]));
            Assert.Equal(Levels, combined.Count);
        }
    }

    // A chain far longer than the call stack is deep, changed at the bottom and asked at the top.
    [Fact]
    public void ResultAt_AVeryLongChain_NeedsNoCallStack()
    {
        const int Length = 200_000;
        int[] first = [1];
        var graph = new EditableDag();
        graph.AddVertex();

        for (var vertex = 1; vertex < Length; vertex++)
        {
            graph.AddVertex(vertex - 1);
        }

        foreach (var fold in Both(graph, new Recorded(vertex => vertex == 0 ? first[0] : 1, [])))
        {
            first[0] = 1;
            fold.Refresh(0);
            Assert.Equal(Length, fold.ResultAt(Length - 1));
            first[0] = 2;
            fold.Refresh(0);
            Assert.Equal(Length + 1, fold.ResultAt(Length - 1));
        }
    }

    // Results that are lists come out the same when they hold the same, if the comparer says so.
    [Fact]
    public void ResultAt_WithAComparer_StopsWhereItCallsTheResultsEqual()
    {
        int[] ownValues = [2, 0, 0];
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var middle = graph.AddVertex(leaf);
        var root = graph.AddVertex(middle);
        var combined = new List<int>();
        var fold = new MaintainedFold<int[], RecombineChildren<int[], Parities>, PushInOrder>(
            graph, new(new(ownValues, combined)), EqualityComparer<int[]>.Create((left, right) => left!.AsSpan().SequenceEqual(right)));

        fold.ResultAt(root);
        combined.Clear();
        ownValues[leaf] = 4;
        fold.Refresh(leaf);
        Assert.Equal([0, 0, 0], fold.ResultAt(root));
        Assert.Equal([leaf], combined);
    }

    private static IMaintainedFold<int>[] Both(EditableDag graph, Recorded algebra) => [Pushed(graph, algebra), Pulled(graph, algebra)];

    private static IMaintainedFold<int> Pushed(EditableDag graph, Recorded algebra) =>
        new MaintainedFold<int, RecombineChildren<int, Recorded>, PushInOrder>(graph, new(algebra));

    private static IMaintainedFold<int> Pulled(EditableDag graph, Recorded algebra) =>
        new MaintainedFold<int, RecombineChildren<int, Recorded>, PullOnDemand>(graph, new(algebra));

    // The sum of a vertex's own value and its children, sent through a function, with a note of each vertex combined.
    private readonly struct Recorded(Func<int, int> ownValue, List<int> combined, Func<int, int, int>? then = null) : IFoldAlgebra<int, int>
    {
        public int Empty => 0;

        public int Combine(int node, ReadOnlySpan<int> children)
        {
            combined.Add(node);
            var sum = ownValue(node);

            foreach (var child in children)
            {
                sum += child;
            }

            return then is null ? sum : then(node, sum);
        }
    }

    // The parities of the vertex and of all below it.
    private readonly struct Parities(int[] ownValues, List<int> combined) : IFoldAlgebra<int, int[]>
    {
        public int[] Empty => [];

        public int[] Combine(int node, ReadOnlySpan<int[]> children)
        {
            combined.Add(node);
            var parities = new List<int> { ownValues[node] % 2 };

            foreach (var child in children)
            {
                parities.AddRange(child);
            }

            return [.. parities];
        }
    }

    // Adds differences and notes which vertices hear that a child changed.
    private sealed class Overheard(AddDifferences<int, Addition<int>> repair, List<int> heard) : IVertexRepair<int>
    {
        public int Unset => repair.Unset;

        public void RowChanged(int vertex, int start, RowResults<int> removed, RowResults<int> added) =>
            repair.RowChanged(vertex, start, removed, added);

        public void ChildChanged(int vertex, int slot, int before, int after)
        {
            heard.Add(vertex);
            repair.ChildChanged(vertex, slot, before, after);
        }

        public void Refresh(int vertex) => repair.Refresh(vertex);

        public int Repair(int vertex, int before, RowResults<int> children) => repair.Repair(vertex, before, children);
    }
}
