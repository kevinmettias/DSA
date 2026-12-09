using DSAExperimentation.DataStructures.Associative.Bitwise;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The scanned list held to IXorMultiset's contract: it inherits every fact XorMultisetContractTests states, the facts
// the two counted tries meet, and adds that removing one copy of a duplicated value leaves the other.
public sealed partial class ScanXorMultisetTests : XorMultisetContractTests<ScanXorMultiset>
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
