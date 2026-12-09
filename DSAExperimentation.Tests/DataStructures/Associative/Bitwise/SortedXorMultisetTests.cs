using DSAExperimentation.DataStructures.Associative.Bitwise;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The sorted array held to IXorMultiset's contract: it inherits every fact XorMultisetContractTests states, the facts
// the two counted tries meet, and adds that a count below a limit counts duplicates, each copy once.
public sealed partial class SortedXorMultisetTests : XorMultisetContractTests<SortedXorMultiset>
{
    private const int Value = 5;
    private const int Limit = 1;

    [Fact]
    public void CountXorBelow_DuplicateCopies_CountsEach()
    {
        var multiset = SortedXorMultiset.Empty();
        multiset.Insert(Value);
        multiset.Insert(Value);

        Assert.Equal(2, multiset.CountXorBelow(Value, Limit));
    }
}
