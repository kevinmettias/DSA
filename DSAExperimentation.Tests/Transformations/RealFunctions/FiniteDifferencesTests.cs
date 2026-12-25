using DSAExperimentation.Transformations.RealFunctions;

namespace DSAExperimentation.Tests.Transformations.RealFunctions;

public sealed class FiniteDifferencesTests
{
    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(-30.0)]
    public void Slope_KeepsTenDigits(double at) => Assert.Equal(Math.Cos(at), FiniteDifferences.Slope(Math.Sin, at), 8);

    [Fact]
    public void Slopes_PutsValuesInRowsAndVariablesInColumns()
    {
        var slopes = FiniteDifferences.Slopes(point => [point[0] * point[1], point[2], Math.Exp(point[0])], [2, 3, 5]);
        double[] expected = [3, 2, 0, 0, 0, 1, Math.Exp(2), 0, 0];

        Assert.Equal((3, 3), (slopes.GetLength(0), slopes.GetLength(1)));
        Assert.All(slopes.Cast<double>().Zip(expected), pair => Assert.Equal(pair.Second, pair.First, 8));
    }

    // A function that gives back one array each time would otherwise be compared with itself.
    [Fact]
    public void Slopes_OfAFunctionThatReusesItsAnswer()
    {
        var answer = new double[1];
        var slopes = FiniteDifferences.Slopes(
            point =>
            {
                answer[0] = 7 * point[0];
                return answer;
            },
            [1]);

        Assert.Equal(7, slopes[0, 0], 8);
    }
}
