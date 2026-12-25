using DSAExperimentation.Transformations.Codes.Channels;

namespace DSAExperimentation.Tests.Transformations.Codes.Channels;

public sealed class MatchedFilterTests
{
    [Fact]
    public void MatchedFilter_CorrelatesAndDetectsTheTemplate()
    {
        double[] template = [1, -1, 1];
        double[] received = [1, -1, 1];

        Assert.Equal(3, MatchedFilter.Correlate(received, template), 12);
        Assert.True(MatchedFilter.Detect(received, template, 2));
        Assert.False(MatchedFilter.Detect([-1, 1, -1], template, 0));
        Assert.Equal(6, MatchedFilter.OutputSnr(3, 1), 12);
    }
}
