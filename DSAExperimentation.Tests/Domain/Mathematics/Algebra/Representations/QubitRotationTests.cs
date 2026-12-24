using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class QubitRotationTests
{
    [Fact]
    public void Of_AProductOfMatrices_IsTheProductOfTheTurns()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 100; round++)
        {
            var (first, second) = (RandomAngles(random), RandomAngles(random));
            var (left, right) = (SingleQubitSynthesis.FromAngles(first), SingleQubitSynthesis.FromAngles(second));
            var product = Enumerable.Range(0, 2).Select(row => Enumerable.Range(0, 2)
                .Select(column => (left[row][0] * right[0][column]) + (left[row][1] * right[1][column])).ToArray()).ToArray();

            Assert.Equal(0, ((QubitRotation.Of(left) * QubitRotation.Of(right)).Inverse * QubitRotation.Of(product)).Angle, 1e-14);
        }
    }

    [Theory]
    [InlineData(1e-12)]
    [InlineData(0.3)]
    [InlineData(3)]
    public void Angle_OfATurnAboutAnAxis_IsItsAngle(double angle)
    {
        Assert.Equal(angle, QubitRotation.About(1, -2, 2, angle).Angle, angle * 1e-14);
        Assert.Equal(angle, QubitRotation.About(1, -2, 2, (2 * Math.PI) - angle).Angle, 1e-14);
        Assert.Throws<ArgumentException>(() => QubitRotation.About(0, 0, 0, angle));
    }

    private static EulerAngles RandomAngles(Random random) =>
        new(random.NextDouble() * 6, random.NextDouble() * 3, random.NextDouble() * 6, random.NextDouble());
}
