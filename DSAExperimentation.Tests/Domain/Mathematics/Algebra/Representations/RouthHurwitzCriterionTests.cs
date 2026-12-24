using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// The criterion against polynomials built from chosen roots, so the answer is known before the array is.
public sealed class RouthHurwitzCriterionTests
{
    // Products of (s - r) and ((s - a)^2 + b^2): stable exactly when every r and every a is negative.
    [Fact]
    public void HasOnlyLeftHalfPlaneRoots_AgreesWithTheRootsThePolynomialWasBuiltFrom()
    {
        int[] realParts = [-3, -1, 0, 2];
        var checkedCount = 0;

        foreach (var real in realParts)
        {
            foreach (var firstPair in realParts)
            {
                foreach (var secondPair in realParts)
                {
                    foreach (var leading in new[] { 1.0, -0.25 })
                    {
                        double[] polynomial = [leading];
                        polynomial = Multiply(polynomial, [-real, 1]);
                        polynomial = Multiply(polynomial, [(firstPair * firstPair) + 4, -2 * firstPair, 1]);
                        polynomial = Multiply(polynomial, [(secondPair * secondPair) + 1, -2 * secondPair, 1]);

                        Assert.Equal(
                            real < 0 && firstPair < 0 && secondPair < 0,
                            RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots(polynomial));
                        checkedCount++;
                    }
                }
            }
        }

        Assert.Equal(128, checkedCount);
    }

    // s^2 + e s + 1 is stable for every positive e, down to the smallest double, and never for e <= 0.
    [Theory]
    [InlineData(double.Epsilon, true)]
    [InlineData(1e-300, true)]
    [InlineData(0.0, false)]
    [InlineData(-double.Epsilon, false)]
    [InlineData(1e300, true)]
    public void HasOnlyLeftHalfPlaneRoots_IsExactAtTheBoundary(double damping, bool expected) =>
        Assert.Equal(expected, RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots([1, damping, 1]));

    [Fact]
    public void HasOnlyLeftHalfPlaneRoots_IgnoresZeroLeadingCoefficientsAndRefusesInvalidPolynomials()
    {
        Assert.True(RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots([1, 1, 0, 0]));
        Assert.True(RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots([-2]));
        Assert.Throws<ArgumentException>(() => RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots([0, 0]));
        Assert.Throws<ArgumentException>(() => RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots([]));
        Assert.Throws<ArgumentException>(() => RouthHurwitzCriterion.HasOnlyLeftHalfPlaneRoots([1, double.NaN]));
    }

    private static double[] Multiply(double[] left, double[] right)
    {
        var product = new double[left.Length + right.Length - 1];

        for (var first = 0; first < left.Length; first++)
        {
            for (var second = 0; second < right.Length; second++)
            {
                product[first + second] += left[first] * right[second];
            }
        }

        return product;
    }
}
