using DSAExperimentation.Relations.Graphs.Cuts;

namespace DSAExperimentation.Tests.Relations.Graphs.Cuts;

public sealed class MinCutPlacementTests
{
    // The wires of a 6 by 6 grid under shuffled names. Laid out as a grid they have length 60; at random, about 240.
    [Fact]
    public void AShuffledGrid_ComesOutShort()
    {
        var random = new Random(36);
        int[] names = [.. Enumerable.Range(0, 36).OrderBy(_ => random.Next())];
        int[][] nets =
        [
            .. from cell in Enumerable.Range(0, 36) where cell % 6 < 5 select (int[])[names[cell], names[cell + 1]],
            .. from cell in Enumerable.Range(0, 30) select (int[])[names[cell], names[cell + 6]],
        ];

        var slots = MinCutPlacement.Place(36, nets, 6, 6);

        Assert.Equal(36, slots.Distinct().Count());
        Assert.All(slots, slot => Assert.True(slot is { Row: >= 0 and < 6, Col: >= 0 and < 6 }));
        Assert.InRange(MinCutPlacement.WireLength(nets, slots), 60, 90);
    }

    // A chain is only laid out straight when each split knows on which side the rest of the chain is.
    [Fact]
    public void AChain_IsLaidOutStraight()
    {
        var random = new Random(16);
        int[] names = [.. Enumerable.Range(0, 16).OrderBy(_ => random.Next())];
        int[][] nets = [.. names.Zip(names.Skip(1), (one, next) => (int[])[one, next])];

        Assert.Equal(15, MinCutPlacement.WireLength(nets, MinCutPlacement.Place(16, nets, 1, 16)));
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(5, 2, 3)]
    [InlineData(7, 1, 9)]
    public void EmptySlots_AreLeftOver(int cells, int rows, int columns)
    {
        var slots = MinCutPlacement.Place(cells, [[.. Enumerable.Range(0, cells)]], rows, columns);

        Assert.Equal(cells, slots.Distinct().Count());
        Assert.All(slots, slot => Assert.True(slot.Row >= 0 && slot.Row < rows && slot.Col >= 0 && slot.Col < columns));
    }

    [Fact]
    public void TooManyCells_AreRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => MinCutPlacement.Place(5, [], 2, 2));

    [Fact]
    public void WireLength_IsHalfTheOutlineOfEachNet() =>
        Assert.Equal(5 + 1, MinCutPlacement.WireLength([[0, 1, 2], [1, 3]], [new(0, 0), new(2, 1), new(1, 3), new(2, 2)]));
}
