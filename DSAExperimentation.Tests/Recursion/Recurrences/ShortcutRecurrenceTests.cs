using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

public sealed class ShortcutRecurrenceTests
{
    private const string Letters = "abcdefghijklm";

    private static readonly Stretch Whole = new(0, Letters.Length - 1);

    [Fact]
    public void Replay_OfAKnownState_LeavesTheOtherUnasked()
    {
        var working = new CountedJoining();
        var shortcut = new ShortcutRecurrence<Stretch, string, KnownWithin>(new KnownWithin(Whole), working);

        Assert.Equal(Letters, shortcut.Replay(Whole, shortcut));
        Assert.Equal(0, working.Asked);
    }

    // The first half is known, and it is met one level below the start. What is worked out is the rest: the whole and what
    // lies below its second half.
    [Fact]
    public void Replay_BelowAnUnknownState_LooksForAKnownOneAgain()
    {
        var (all, some) = (new CountedJoining(), new CountedJoining());
        var shortcut = new ShortcutRecurrence<Stretch, string, KnownWithin>(new KnownWithin(new Stretch(0, 6)), some);

        Assert.Equal(Letters, all.Replay(Whole, all));
        Assert.Equal(Letters, shortcut.Replay(Whole, shortcut));
        Assert.Equal((25, 12), (all.Asked, some.Asked));
    }

    // Results that were kept are known results too. A run over them works out what they lack, and nothing twice when it
    // remembers besides.
    [Fact]
    public void Replay_OverResultsThatWereKept_WorksOutTheOthers()
    {
        var kept = new HashVertexMap<Stretch, string>();
        kept.Set(new Stretch(7, 12), Letters[7..]);
        var working = new CountedJoining();
        var shortcut = new ShortcutRecurrence<Stretch, string, HashVertexMap<Stretch, string>>(kept, working);

        Assert.Equal(Letters, Memoizer.Memoize(Whole, shortcut));
        Assert.Equal(14, working.Asked);
    }

    // A fold that stops where its algebra settles a vertex, which is what every query of a segment tree is, takes the same
    // step: the vertices it settles are the known ones, and the halves of the others are joined.
    [Fact]
    public void Replay_WithWhatACuttingFoldSettles_IsThatFold()
    {
        foreach (var (from, to) in from first in Enumerable.Range(0, Letters.Length) from last in Enumerable.Range(first, Letters.Length - first) select (first, last))
        {
            var asked = new Stretch(from, to);
            var working = new CountedJoining();
            var shortcut = new ShortcutRecurrence<Stretch, string, Settled>(new Settled(asked), working);
            var entered = new List<Stretch>();

            var folded = BinaryCutFold.Fold<Stretch, Halves, JoinedWithin, string>(Whole, default, new JoinedWithin(new Settled(asked), entered));

            Assert.Equal(Letters[from..(to + 1)], folded);
            Assert.Equal(folded, shortcut.Replay(Whole, shortcut));
            Assert.Equal(entered.Count, working.Asked);
        }
    }

    private readonly record struct Stretch(int First, int Last);

    private readonly struct Halves : IBinarySplit<Stretch>
    {
        public bool TrySplit(Stretch vertex, out Stretch left, out Stretch right)
        {
            var middle = (vertex.First + vertex.Last) / 2;
            (left, right) = (new Stretch(vertex.First, middle), new Stretch(middle + 1, vertex.Last));

            return vertex.First < vertex.Last;
        }
    }

    // The letters of a stretch, joined from its halves.
    private sealed class CountedJoining : IRecurrence<Stretch, string>
    {
        public int Asked { get; private set; }

        public string Replay(Stretch state, IRecurrence<Stretch, string> rest)
        {
            Asked++;

            return default(Halves).TrySplit(state, out var left, out var right)
                ? rest.Replay(left, rest) + rest.Replay(right, rest)
                : Letters[state.First].ToString();
        }
    }

    private readonly struct KnownWithin(Stretch known) : IPropertySource<Stretch, string>
    {
        public bool TryGetValue(Stretch key, out string value)
        {
            value = Letters[key.First..(key.Last + 1)];

            return key.First >= known.First && key.Last <= known.Last;
        }
    }

    // What a query over a stretch knows at once: nothing outside it, and all of what lies inside.
    private readonly struct Settled(Stretch asked) : IPropertySource<Stretch, string>
    {
        public bool TryGetValue(Stretch key, out string value)
        {
            var isOutside = key.Last < asked.First || key.First > asked.Last;
            value = isOutside ? string.Empty : Letters[key.First..(key.Last + 1)];

            return isOutside || (key.First >= asked.First && key.Last <= asked.Last);
        }
    }

    private readonly struct JoinedWithin(Settled settled, List<Stretch> entered) : IBinaryCutAlgebra<Stretch, string>
    {
        public bool TryCut(Stretch vertex, out string result) => settled.TryGetValue(vertex, out result);

        public void Enter(Stretch vertex) => entered.Add(vertex);

        public string Combine(Stretch vertex, string left, string right) => left + right;
    }
}
