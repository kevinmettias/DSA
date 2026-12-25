using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Reducing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Reducing;
using Node = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>, int>;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Reducing;

// The cursor experiment (program B, item 2): over random hashed tries, the sweeping breadth-first reduce
// enters exactly the nodes, at exactly the depths and in exactly the order, that Reduce.Tree's
// breadth-first order enters through the same view's indexes; a node's sweep gives its children in rank
// order; changing a node's children mid-sweep ends the sweep, as the live view it rides on promises; and
// an algebra that stops early stops the sweep at once.
public sealed class SweepReduceTests
{
    private const int Seed = 2026;
    private const int Tries = 40;
    private const int MostWords = 60;
    private const int LongestWord = 6;

    [Fact]
    public void RandomHashedTries_TheSweepEntersWhatTheIndexedWalkEnters()
    {
        var random = new Random(Seed);

        for (var trie = 0; trie < Tries; trie++)
        {
            var root = RandomTrie(random);

            var swept = SweepReduce.BreadthFirst<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>, HashedChildrenCursor<int>, Recording, List<(Node, int)>>(
                default, root, []);
            var indexed = Reduce.Tree<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>, BreadthFirstReduceOrder<Node>, Recording, List<(Node, int)>>(
                default, root, []);

            Assert.Equal(indexed.Count, swept.Count);
            Assert.True(indexed.Zip(swept).All(pair => ReferenceEquals(pair.First.Item1, pair.Second.Item1) && pair.First.Item2 == pair.Second.Item2));
        }
    }

    [Fact]
    public void ASweep_GivesTheChildrenInRankOrder()
    {
        var root = new Node();

        foreach (var letter in "qwertyuiopasdfghjklzxcvbnm")
        {
            root.Children.GetOrAddChildFor(letter);
        }

        var cursor = root.Children.Sweep();
        var swept = new List<Node>();

        while (cursor.TryNext(out var child))
        {
            swept.Add(child);
        }

        Assert.Equal(26, swept.Count);
        Assert.All(Enumerable.Range(0, 26), rank => Assert.Same(root.Children.ChildOfRank(rank), swept[rank]));
    }

    [Fact]
    public void AddingAChildMidSweep_EndsTheSweep()
    {
        var root = new Node();
        root.Children.GetOrAddChildFor('a');
        root.Children.GetOrAddChildFor('b');
        var cursor = root.Children.Sweep();

        Assert.True(cursor.TryNext(out _));
        root.Children.GetOrAddChildFor('c');

        Assert.True(Throws(ref cursor));
    }

    [Fact]
    public void AnAlgebraThatStopsEarly_StopsTheSweep()
    {
        var root = new Node();
        root.Children.GetOrAddChildFor('a').Children.GetOrAddChildFor('b').Children.GetOrAddChildFor('c');
        root.Children.GetOrAddChildFor('x');

        var entered = SweepReduce.BreadthFirst<HashedTrieSuccessors<int>, Node, HashedTrieChildren<int>, HashedChildrenCursor<int>, FirstThree, List<Node>>(
            default, root, []);

        Assert.Equal(3, entered.Count);
    }

    private static Node RandomTrie(Random random)
    {
        var root = new Node();

        for (var word = random.Next(1, MostWords); word > 0; word--)
        {
            var node = root;

            for (var length = random.Next(1, LongestWord + 1); length > 0; length--)
            {
                node = node.Children.GetOrAddChildFor((char)('a' + random.Next(26)));
            }
        }

        return root;
    }

    // A ref struct cannot be captured by Assert.Throws' lambda, so the refusal is caught here.
    private static bool Throws(ref HashedChildrenCursor<int> cursor)
    {
        try
        {
            cursor.TryNext(out _);
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    private readonly struct Recording : IReduceAlgebra<Node, List<(Node, int)>>
    {
        public static List<(Node, int)> Seed => [];

        public static List<(Node, int)> Enter(List<(Node, int)> state, Node node, int depth)
        {
            state.Add((node, depth));
            return state;
        }
    }

    private readonly struct FirstThree : IReduceAlgebra<Node, List<Node>>
    {
        public static List<Node> Seed => [];

        public static bool StopsEarly => true;

        public static List<Node> Enter(List<Node> state, Node node, int depth)
        {
            state.Add(node);
            return state;
        }

        public static bool IsDone(List<Node> state) => state.Count == 3;
    }
}
