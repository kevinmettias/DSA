using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Domain.Games.OctalGames;

// Each preset's legal and illegal moves, stated from the game as it is played: Nim takes any number
// but never splits, Kayles knocks down one or two pins anywhere in the row, Dawson's Kayles exactly
// two. Every option list is written out in full for small heaps.
public sealed partial class OctalGameTests
{
    [Theory]
    [InlineData(5, 5, 0, true)]
    [InlineData(5, 3, 1, true)]
    [InlineData(5, 1, 1, true)]
    [InlineData(5, 3, 2, false)]
    [InlineData(5, 5, 1, false)]
    [InlineData(5, 4, 0, false)]
    [InlineData(5, 6, 0, false)]
    [InlineData(5, 0, 1, false)]
    public void Allows_Nim_TakesAnyNumberFromOneHeapAndNeverSplits(int heap, int take, int heapsLeft, bool expected) =>
        Assert.Equal(expected, OctalGame<Nim>.Allows(heap, take, heapsLeft));

    [Theory]
    [InlineData(1, 1, 0, true)]
    [InlineData(2, 2, 0, true)]
    [InlineData(5, 1, 1, true)]
    [InlineData(5, 1, 2, true)]
    [InlineData(5, 2, 2, true)]
    [InlineData(3, 1, 2, true)]
    [InlineData(2, 1, 2, false)]
    [InlineData(5, 3, 1, false)]
    [InlineData(3, 3, 0, false)]
    public void Allows_Kayles_KnocksDownOneOrTwoPinsAnywhere(int heap, int take, int heapsLeft, bool expected) =>
        Assert.Equal(expected, OctalGame<Kayles>.Allows(heap, take, heapsLeft));

    [Theory]
    [InlineData(2, 2, 0, true)]
    [InlineData(3, 2, 1, true)]
    [InlineData(4, 2, 2, true)]
    [InlineData(1, 1, 0, false)]
    [InlineData(4, 1, 1, false)]
    [InlineData(4, 1, 2, false)]
    [InlineData(3, 2, 2, false)]
    public void Allows_DawsonsKayles_KnocksDownExactlyTwoPins(int heap, int take, int heapsLeft, bool expected) =>
        Assert.Equal(expected, OctalGame<DawsonsKayles>.Allows(heap, take, heapsLeft));

    [Fact]
    public void AddOptions_Nim_ShrinksTheHeapToEverySmallerSize() =>
        Assert.Equal(
            [new OctalOption(1, 0, 2), new OctalOption(2, 0, 1), new OctalOption(3, 0, 0)],
            OptionsOf<Nim>(3));

    [Fact]
    public void AddOptions_Kayles_ListsEveryThrowAtAnEndAndInTheMiddle() =>
        Assert.Equal(
            [new OctalOption(1, 0, 3), new OctalOption(1, 1, 2), new OctalOption(2, 0, 2), new OctalOption(2, 1, 1)],
            OptionsOf<Kayles>(4));

    [Fact]
    public void AddOptions_DawsonsKayles_HasNoMoveFromASinglePin()
    {
        Assert.Empty(OptionsOf<DawsonsKayles>(1));
        Assert.Equal([new OctalOption(2, 0, 0)], OptionsOf<DawsonsKayles>(2));
    }

    [Fact]
    public void AddOptions_EmptyHeap_HasNoOption() => Assert.Empty(OptionsOf<Kayles>(0));

    [Fact]
    public void AddOptions_KeepsWhatTheListAlreadyHolds()
    {
        var held = new OctalOption(9, 4, 5);
        var options = new List<OctalOption> { held };

        OctalGame<DawsonsKayles>.AddOptions(2, options);

        Assert.Equal([held, new OctalOption(2, 0, 0)], options);
    }

    private static List<OctalOption> OptionsOf<TCode>(int heap)
        where TCode : struct, IOctalCode
    {
        var options = new List<OctalOption>();
        OctalGame<TCode>.AddOptions(heap, options);
        return options;
    }
}
