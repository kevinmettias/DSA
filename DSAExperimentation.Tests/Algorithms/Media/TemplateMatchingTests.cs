using DSAExperimentation.Algorithms.Media;

namespace DSAExperimentation.Tests.Algorithms.Media;

// Sliding-window squared-difference template matching.
public sealed class TemplateMatchingTests
{
    [Fact]
    public void FindBest_RecoversTheTemplateOrigin()
    {
        var image = new double[5, 5];
        double[,] template = { { 1.0, 2.0 }, { 3.0, 4.0 } };

        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                image[row + 1, column + 2] = template[row, column];
            }
        }

        var match = TemplateMatching.FindBest(image, template);

        Assert.Equal(1, match.Row);
        Assert.Equal(2, match.Column);
        Assert.Equal(0.0, match.Score, 12);
    }
}
