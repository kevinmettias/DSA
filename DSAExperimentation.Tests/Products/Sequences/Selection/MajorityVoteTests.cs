using DSAExperimentation.Products.Sequences.Selection;

namespace DSAExperimentation.Tests.Products.Sequences.Selection;

public sealed class MajorityVoteTests
{
    [Fact]
    public void Majority_ValueInMoreThanHalf_IsReturned() => Assert.Equal(7, MajorityVote.Majority([1, 7, 7, 2, 7]));

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(1, 1, 2, 2)]
    [InlineData]
    public void Majority_NoValueInMoreThanHalf_IsNull(params int[] values) => Assert.Null(MajorityVote.Majority(values));
}
