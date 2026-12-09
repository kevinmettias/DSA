using DSAExperimentation.DataStructures.Associative.Bitwise;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The scanned set held to IMaxXorSet's contract: it inherits every fact MaxXorSetContractTests states, the facts the
// two bit tries meet, and adds that a value inserted twice is held once and that a prefix must match a held one.
public sealed partial class ScanXorSetTests : MaxXorSetContractTests<ScanXorSet>
{
    private const int Value = 7;
    private const int SecondBitSet = 1 << 30;
    private const int TwoBits = 2;

    [Fact]
    public void Insert_AValueTwice_HoldsItOnce()
    {
        var set = ScanXorSet.Empty();
        set.Insert(Value);
        set.Insert(Value);

        Assert.Equal(1, set.Count);
    }

    // A held value whose top two bits are 01 does not give zero's prefix 00: the prefixes must match, not compare.
    [Fact]
    public void HasPrefix_APrefixBelowEveryHeldOne_IsFalse()
    {
        var set = ScanXorSet.Empty();
        set.Insert(SecondBitSet);

        Assert.False(set.HasPrefix(0, TwoBits));
    }
}
