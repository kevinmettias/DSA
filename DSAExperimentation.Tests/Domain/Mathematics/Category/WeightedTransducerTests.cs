using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class WeightedTransducerTests
{
    // One state that copies a letter for nothing, and changes, drops or adds one for 1.
    private static WeightedTransducer<int, MinPlus<int>> Edits { get; } = new(1, 0,
    [
        .. from read in Letters from written in Letters where (read, written) != (null, null)
           select new TransducerEdge<int>(0, read, written, 0, read == written ? 0 : 1),
    ], new Dictionary<int, int> { [0] = 0 });

    private static IEnumerable<char?> Letters => "eghiknstabc".Select(letter => (char?)letter).Append(null);

    [Theory]
    [InlineData("kitten", "sitting", 3)]
    [InlineData("", "aba", 3)]
    [InlineData("abc", "abc", 0)]
    [InlineData("abca", "bcab", 2)]
    public void TheCheapestEdits_AreLevenshteinsDistance(string read, string written, int distance)
    {
        Assert.Equal(distance, Edits.Weigh(read, written));

        // Going through a third word is never cheaper, and going through one of the two costs nothing more.
        Assert.Equal(distance, Edits.Then(Edits).Weigh(read, written));
    }

    // With whole numbers as weights the weight counts the ways, so an order that counts twice shows.
    [Fact]
    public void AComposition_CountsEveryWayOnce()
    {
        var random = new Random(12);
        var words = Words(4);
        var positive = 0;
        for (var round = 0; round < 60; round++)
        {
            var (first, second) = (Any(reads: true), Any(reads: false));
            var both = first.Then(second);
            foreach (var read in Words(2))
            {
                foreach (var written in Words(2))
                {
                    var expected = words.Aggregate(BigInteger.Zero, (sum, middle) => sum + (first.Weigh(read, middle) * second.Weigh(middle, written)));
                    Assert.Equal(expected, both.Weigh(read, written));
                    positive += expected.IsZero ? 0 : 1;
                }
            }
        }

        Assert.InRange(positive, 500, 2_900);

        // The first machine always reads and the second always writes, so there are at most as many steps as letters. The
        // word between them has at most two letters then, and four are more than enough.
        WeightedTransducer<BigInteger, Counting> Any(bool reads) => new(2, 0,
            Enumerable.Range(0, 7).Select(_ => (Always: (char?)"ab"[random.Next(2)], Maybe: random.Next(3) == 0 ? null : (char?)"ab"[random.Next(2)]))
                .Select(symbols => new TransducerEdge<BigInteger>(random.Next(2), reads ? symbols.Always : symbols.Maybe,
                    reads ? symbols.Maybe : symbols.Always, random.Next(2), random.Next(1, 4))),
            new Dictionary<int, BigInteger> { [0] = 1, [1] = 2 });
    }

    // Dropping two letters and then adding two can be paired in one order only: a⁺ → nothing → b⁺ has weight 1.
    [Fact]
    public void DroppingAndAdding_IsOneWay()
    {
        var final = new Dictionary<int, BigInteger> { [0] = 1 };
        var drop = new WeightedTransducer<BigInteger, Counting>(1, 0, [new(0, 'a', null, 0, 1)], final);
        var add = new WeightedTransducer<BigInteger, Counting>(1, 0, [new(0, null, 'b', 0, 1)], final);

        Assert.Equal(1, drop.Then(add).Weigh("aa", "bb"));
        Assert.Equal(1, drop.Then(add).Weigh("aaa", "b"));
        Assert.Equal(1, drop.Then(add).Weigh("", "bb"));
    }

    [Fact]
    public void SilentTransitions_AreFollowed()
    {
        // Two silent ways from 0 to 2, of weights 2·3 and 5, before the letter.
        var machine = new WeightedTransducer<BigInteger, Counting>(3, 0,
            [new(0, null, null, 1, 2), new(1, null, null, 2, 3), new(0, null, null, 2, 5), new(2, 'a', 'b', 2, 1)],
            new Dictionary<int, BigInteger> { [2] = 1 });

        Assert.Equal(11, machine.Weigh("a", "b"));
        Assert.Equal(0, machine.Weigh("a", "a"));
    }

    [Fact]
    public void ASilentCircle_HasATotalOnlyWhenItDoesNotImprove()
    {
        TransducerEdge<int>[] circle = [new(0, null, null, 1, 4), new(1, null, null, 0, 1), new(1, 'a', 'b', 1, 1)];
        var final = new Dictionary<int, int> { [0] = 0 };

        Assert.Equal(6, new WeightedTransducer<int, MinPlus<int>>(2, 0, circle, final).Weigh("a", "b"));
        Assert.Throws<ArgumentException>(() => new WeightedTransducer<BigInteger, Counting>(
            1, 0, [new(0, null, null, 0, 1)], new Dictionary<int, BigInteger> { [0] = 1 }));
    }

    private static List<string> Words(int longest)
    {
        var words = new List<string> { string.Empty };
        for (var from = 0; from < words.Count; from++)
        {
            if (words[from].Length < longest)
            {
                words.Add(words[from] + "a");
                words.Add(words[from] + "b");
            }
        }

        return words;
    }

    private readonly struct Counting : ISemiring<BigInteger>
    {
        public static BigInteger Zero => BigInteger.Zero;

        public static BigInteger One => BigInteger.One;

        public static BigInteger Add(BigInteger left, BigInteger right) => left + right;

        public static BigInteger Multiply(BigInteger left, BigInteger right) => left * right;
    }
}
