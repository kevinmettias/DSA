using DSAExperimentation.Algorithms.Sequences.Text;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Text;

public sealed class BytePairEncodingTests
{
    [Fact]
    public void Train_LearnsFrequentMergesAndEncodes()
    {
        var words = new[]
        {
            new[] { "l", "o", "w" },
            new[] { "l", "o", "w" },
            new[] { "l", "o", "e" },
        };

        var merges = BytePairEncoding.Train(words, 2);

        Assert.Equal([("l", "o"), ("lo", "w")], merges);
        Assert.Equal(["low"], BytePairEncoding.Encode(["l", "o", "w"], merges));
        Assert.Equal(["lo", "e"], BytePairEncoding.Encode(["l", "o", "e"], merges));
    }
}
