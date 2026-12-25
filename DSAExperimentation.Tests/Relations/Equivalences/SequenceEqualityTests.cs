using DSAExperimentation.Relations.Equivalences;

namespace DSAExperimentation.Tests.Relations.Equivalences;

public sealed class SequenceEqualityTests
{
    [Theory]
    [InlineData(new[] { 1, 2 }, new[] { 1, 2 }, true)]
    [InlineData(new[] { 1, 2 }, new[] { 2, 1 }, false)]
    [InlineData(new[] { 1, 2 }, new[] { 1, 2, 3 }, false)]
    [InlineData(new int[0], new int[0], true)]
    [InlineData(null, null, true)]
    [InlineData(null, new int[0], false)]
    public void Equals_AsksForTheSameElementsInTheSameOrder(int[]? one, int[]? other, bool expected)
    {
        Assert.Equal(expected, SequenceEquality<int>.Instance.Equals(one, other));
        Assert.Equal(expected, SequenceEquality<int>.Instance.Equals(other, one));
    }

    [Fact]
    public void GetHashCode_EqualArrays_HaveOneHash()
    {
        Assert.Equal(SequenceEquality<int>.Instance.GetHashCode([3, 1, 2]), SequenceEquality<int>.Instance.GetHashCode([3, 1, 2]));
        Assert.Equal(2, new HashSet<int[]>([[1, 2], [2, 1], [1, 2]], SequenceEquality<int>.Instance).Count);
    }
}
