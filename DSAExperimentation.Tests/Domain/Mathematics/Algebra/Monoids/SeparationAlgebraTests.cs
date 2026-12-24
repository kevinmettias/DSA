using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Monoids;

// The resources are pieces of a small memory. A piece is written with one character for each address: what is stored
// there, or a dot when the address does not belong to the piece.
public sealed class SeparationAlgebraTests
{
    private const char NotOwned = '.';

    private static readonly SeparationAlgebra<string> Two = Memory(2, "ab");

    [Fact]
    public void AResource_IsNeitherCopiedNorForgotten()
    {
        var first = Two.Of(piece => piece == "a.");
        var second = Two.Of(piece => piece == ".b");

        Assert.Equal(Two.Of(piece => piece == "ab"), Two.Star(first, second));
        Assert.Equal(BigInteger.Zero, Two.Star(first, first));
        Assert.False(SeparationAlgebra<string>.Entails(Two.Star(first, second), first));
        Assert.True(SeparationAlgebra<string>.Entails(Two.Star(first, second), Two.Star(first, Two.Anything)));
        Assert.Equal(first, Two.Star(first, Two.Empty));
    }

    [Fact]
    public void TheWand_AnswersToTheStar()
    {
        var random = new Random(182);
        for (var round = 0; round < 300; round++)
        {
            var (p, q, r) = (Some(Two, random), Some(Two, random), Some(Two, random));

            Assert.Equal(
                SeparationAlgebra<string>.Entails(Two.Star(p, q), r), SeparationAlgebra<string>.Entails(p, Two.Wand(q, r)));
            Assert.True(SeparationAlgebra<string>.Entails(Two.Star(Two.Wand(q, r), q), r));
            Assert.Equal(Two.Star(p, Two.Star(q, r)), Two.Star(Two.Star(p, q), r));
        }

        // The memory that gives "ab" when an a at the first address is added.
        var wand = Two.Wand(Two.Of(piece => piece == "a."), Two.Of(piece => piece == "ab"));
        Assert.Equal(Two.Of(piece => piece[0] != NotOwned || piece == ".b"), wand);
    }

    [Fact]
    public void ALocalCommand_KeepsItsFrame()
    {
        var random = new Random(4);
        Func<string, IReadOnlyList<string>?>[] commands =
        [
            piece => piece[0] == NotOwned ? null : ["b" + piece[1..]],
            piece => piece[0] == NotOwned ? null : [NotOwned + piece[1..]],
            piece => piece.Contains(NotOwned) ? null : [piece[1..] + piece[..1]],
            piece => [.. Enumerable.Range(0, 2).Where(address => piece[address] == NotOwned).Select(address => piece.Remove(address, 1).Insert(address, "a"))],
        ];

        Assert.All(commands, command => Assert.True(Two.IsLocal(command)));
        var framed = 0;
        for (var round = 0; round < 2_000; round++)
        {
            var command = commands[round % commands.Length];
            var (after, frame) = (Some(Two, random), Some(Two, random));
            var before = Two.WeakestBefore(command, after) & Some(Two, random);

            Assert.True(Two.IsTriple(before, command, after));
            Assert.True(Two.IsTriple(Two.Star(before, frame), command, Two.Star(after, frame)));
            framed += Two.Star(before, frame).IsZero ? 0 : 1;
        }

        Assert.True(framed > 1_000, $"{framed}");
    }

    // Clearing all the memory there is reaches beyond any part, so a frame does not survive it.
    [Fact]
    public void ACommandOnAllOfTheMemory_IsNotLocal()
    {
        static IReadOnlyList<string> Clear(string piece) => [new string([.. piece.Select(cell => cell == NotOwned ? cell : 'a')])];
        var (first, second) = (Two.Of(piece => piece == "b."), Two.Of(piece => piece == ".b"));

        Assert.False(Two.IsLocal(Clear));
        Assert.True(Two.IsTriple(first, Clear, Two.Of(piece => piece == "a.")));
        Assert.False(Two.IsTriple(Two.Star(first, second), Clear, Two.Star(Two.Of(piece => piece == "a."), second)));
    }

    // Reversal in place: whatever list starts at the one address, the same cells hold a list at the end, back to front.
    // Each cell holds the address of the next one, counted from 1, and 0 ends a list.
    [Fact]
    public void ReversingAList_NeedsOnlyTheCellsOfTheList()
    {
        var memory = Memory(3, "0123");
        foreach (var start in "0123")
        {
            IReadOnlyList<string>? Reverse(string piece)
            {
                var (cells, done, next) = (piece.ToCharArray(), '0', start);
                for (var steps = 0; next != '0'; steps++)
                {
                    var address = next - '1';
                    if (cells[address] == NotOwned || steps > 3)
                    {
                        return null;
                    }

                    (cells[address], done, next) = (done, next, cells[address]);
                }

                return [new string(cells)];
            }

            var before = ListFrom(memory, start);
            var after = "0123".Aggregate(BigInteger.Zero, (any, end) => any | ListFrom(memory, end));
            var (count, reversed) = (memory.Resources.Count(piece => memory.Holds(before, piece)), 0);

            Assert.True(memory.IsLocal(Reverse));
            Assert.True(memory.IsTriple(before, Reverse, after));
            Assert.Equal(start == '0' ? 1 : 1 + 2 + 2, count);
            Assert.All(memory.Resources.Where(piece => memory.Holds(before, piece)), piece =>
            {
                var result = Assert.Single(Reverse(piece)!);
                reversed += Follow(piece, start).Reverse().SequenceEqual(Follow(result, Follow(piece, start).DefaultIfEmpty('0').Last())) ? 1 : 0;
            });
            Assert.Equal(count, reversed);
        }
    }

    // Rows are the left resource. The unit 0 moves the 1 in the first table. In the second 1 and 2 give 1 but 2 and 1 give
    // 2, and in the third (1 · 1) · 2 = 0 but 1 · (1 · 2) = 2.
    [Theory]
    [InlineData("000 111 222")]
    [InlineData("012 111 222")]
    [InlineData("012 121 210")]
    public void AJoinThatIsNoMonoid_IsRefused(string table)
    {
        Assert.Throws<ArgumentException>(() => new SeparationAlgebra<int>([0, 1, 2], 0, Join));

        bool Join(int left, int right, out int whole)
        {
            whole = table[(4 * left) + right] - '0';
            return true;
        }
    }

    // list(x) = (x = 0 and nothing) or (x ↦ y * list(y) for some y): the least solution, reached step by step.
    private static BigInteger ListFrom(SeparationAlgebra<string> memory, char start)
    {
        var lists = "0123".ToDictionary(address => address, address => address == '0' ? memory.Empty : BigInteger.Zero);
        for (var step = 0; step < 4; step++)
        {
            lists = lists.ToDictionary(pair => pair.Key, pair => pair.Key == '0' ? memory.Empty : "0123".Aggregate(
                BigInteger.Zero, (any, next) => any | memory.Star(memory.Of(piece => piece == "...".Remove(pair.Key - '1', 1).Insert(pair.Key - '1', next.ToString())), lists[next])));
        }

        return lists[start];
    }

    private static string Follow(string piece, char start)
    {
        var visited = string.Empty;
        for (var address = start; address != '0'; address = piece[address - '1'])
        {
            visited += address;
        }

        return visited;
    }

    private static BigInteger Some(SeparationAlgebra<string> memory, Random random) => memory.Of(_ => random.Next(2) == 0);

    private static SeparationAlgebra<string> Memory(int addresses, string values)
    {
        var pieces = Enumerable.Range(0, addresses).Aggregate(
            (string[])[string.Empty], (shorter, _) => [.. shorter.SelectMany(piece => (values + NotOwned).Select(cell => piece + cell))]);
        return new SeparationAlgebra<string>(pieces, new string(NotOwned, addresses), Join);

        static bool Join(string left, string right, out string whole)
        {
            whole = new string([.. left.Zip(right, (one, other) => one == NotOwned ? other : one)]);
            return left.Zip(right).All(pair => pair.First == NotOwned || pair.Second == NotOwned);
        }
    }
}
