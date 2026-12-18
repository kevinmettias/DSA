using DSAExperimentation.DataStructures.Associative.Bitwise;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The scanned list's own facts: the contract's facts are generated under XorMultisetContracts (phase 5); this class
// adds that removing one copy of a duplicated value leaves the other.
public sealed partial class ScanXorMultisetTests
{
    private const int Value = 9;

    [Fact]
    public void TryRemove_OneOfTwoCopies_LeavesTheOther()
    {
        var multiset = ScanXorMultiset.Empty();
        multiset.Insert(Value);
        multiset.Insert(Value);

        Assert.Equal((true, 1, true), (multiset.TryRemove(Value), multiset.Count, multiset.TryRemove(Value)));
    }
}
