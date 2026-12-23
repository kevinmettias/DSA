using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class NeymanPearsonTests
{
    [Fact]
    public void NeymanPearson_RejectsAboveTheThreshold()
    {
        Assert.True(NeymanPearson.RejectNull(4.0, 2.0));
        Assert.False(NeymanPearson.RejectNull(1.0, 2.0));
    }
}
