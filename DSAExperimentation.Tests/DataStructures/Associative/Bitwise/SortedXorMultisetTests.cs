using DSAExperimentation.DataStructures.Associative.Bitwise;

namespace DSAExperimentation.Tests.DataStructures.Associative.Bitwise;

// The sorted array's own facts: the contract's facts are generated under XorMultisetContracts (phase 5); this class
// adds that a count below a limit counts duplicates, each copy once.
public sealed partial class SortedXorMultisetTests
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
