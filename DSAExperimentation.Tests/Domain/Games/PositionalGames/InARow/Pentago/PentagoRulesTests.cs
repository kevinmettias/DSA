using System.Numerics;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.Pentago;

namespace DSAExperimentation.Tests.Domain.Games.PositionalGames.InARow.Pentago;

// The classic board's 32 lines (twelve along rows, twelve along columns, eight along diagonals); a
// quarter turn carrying a block's corners round and leaving its center and every other block alone;
// four turns, or a turn and its reverse, changing nothing; and lines along a row and both kinds of
// diagonal, with four in a row no line.
public sealed partial class PentagoRulesTests
{
    private const int RandomMasks = 200;

    [Fact]
    public void LineCount_Classic_IsThirtyTwo() => Assert.Equal(32, PentagoRules<ClassicPentago>.LineCount);

    [Fact]
    public void BlockCount_Classic_IsFour() => Assert.Equal(4, PentagoRules<ClassicPentago>.BlockCount);

    [Theory]
    [InlineData(0, 0, true, 2)]
    [InlineData(2, 0, true, 14)]
    [InlineData(14, 0, true, 12)]
    [InlineData(12, 0, true, 0)]
    [InlineData(7, 0, true, 7)]
    [InlineData(1, 0, true, 8)]
    [InlineData(2, 0, false, 0)]
    [InlineData(21, 3, true, 23)]
    [InlineData(3, 1, true, 5)]
    [InlineData(18, 2, true, 20)]
    [InlineData(3, 0, true, 3)]
    [InlineData(0, 3, false, 0)]
    public void Turned_CarriesTheBlocksCellsAndLeavesTheRest(int cell, int block, bool clockwise, int expected) =>
        Assert.Equal(expected, PentagoRules<ClassicPentago>.Turned(cell, block, clockwise));

    [Fact]
    public void Turn_FourTimesOrThereAndBack_ChangesNothing()
    {
        var random = new Random(2005);

        for (var trial = 0; trial < RandomMasks; trial++)
        {
            var marbles = (ulong)random.NextInt64() & ((1UL << 36) - 1);
            var block = random.Next(PentagoRules<ClassicPentago>.BlockCount);
            var turned = marbles;

            for (var quarter = 0; quarter < 4; quarter++)
            {
                turned = PentagoRules<ClassicPentago>.Turn(turned, block, clockwise: true);
            }

            Assert.Equal(marbles, turned);
            Assert.Equal(marbles, PentagoRules<ClassicPentago>.Turn(PentagoRules<ClassicPentago>.Turn(marbles, block, clockwise: true), block, clockwise: false));
            Assert.Equal(BitOperations.PopCount(marbles), BitOperations.PopCount(PentagoRules<ClassicPentago>.Turn(marbles, block, clockwise: true)));
        }
    }

    [Theory]
    [InlineData(new[] { 0, 1, 2, 3, 4 }, true)]
    [InlineData(new[] { 7, 8, 9, 10, 11 }, true)]
    [InlineData(new[] { 0, 7, 14, 21, 28 }, true)]
    [InlineData(new[] { 1, 8, 15, 22, 29 }, true)]
    [InlineData(new[] { 5, 10, 15, 20, 25 }, true)]
    [InlineData(new[] { 0, 1, 2, 3 }, false)]
    [InlineData(new[] { 0, 1, 2, 3, 5 }, false)]
    public void HasLine_IsFiveAlongARowColumnOrDiagonal(int[] cells, bool expected) =>
        Assert.Equal(expected, PentagoRules<ClassicPentago>.HasLine(Mask(cells)));

    private static ulong Mask(int[] cells) => cells.Aggregate(0UL, (mask, cell) => mask | (1UL << cell));
}
