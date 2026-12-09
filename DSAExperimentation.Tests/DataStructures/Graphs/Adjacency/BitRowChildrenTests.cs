using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// A row view counts its set bits once and selects the one with a given number of set bits below it, refusing an index
// past the last.
public sealed partial class BitRowChildrenTests
{
    private static readonly ulong[] Row = [0b1010UL, 0b1UL];

    [Fact]
    public void Count_TwoWords_IsEverySetBit() => Assert.Equal(3, new BitRowChildren(Row, 0, 2).Count);

    [Fact]
    public void Get_TheThirdSetBit_IsInTheSecondWord() => Assert.Equal(BitMatrixConstants.BitsPerWord, new BitRowChildren(Row, 0, 2).Get(2));

    [Fact]
    public void Get_AnIndexPastTheLast_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new BitRowChildren(Row, 0, 2).Get(3));
}
