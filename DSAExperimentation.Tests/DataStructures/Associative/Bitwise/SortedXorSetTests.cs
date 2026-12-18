using DSAExperimentation.DataStructures.Associative.Bitwise;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The sorted set's own facts: the contract's facts are generated under MaxXorSetContracts (phase 5); this class adds
// that negative values, whose top bit is set, sort after every non-negative one, so the maximum XOR of zero is the
// most negative value held.
public sealed partial class SortedXorSetTests
{
    [Fact]
    public void TryMaxXor_OfZero_IsTheValueWithTheTopBitSet()
    {
        var set = SortedXorSet.Empty();
        set.Insert(int.MaxValue);
        set.Insert(int.MinValue);

        Assert.True(set.TryMaxXor(0, out var result) && result == int.MinValue);
    }
}
