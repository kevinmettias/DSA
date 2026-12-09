using DSAExperimentation.DataStructures.Associative.Bitwise;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The sorted set held to IMaxXorSet's contract: it inherits every fact MaxXorSetContractTests states, the facts the
// two bit tries meet, and adds that negative values, whose top bit is set, sort after every non-negative one, so the
// maximum XOR of zero is the most negative value held.
public sealed partial class SortedXorSetTests : MaxXorSetContractTests<SortedXorSet>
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
