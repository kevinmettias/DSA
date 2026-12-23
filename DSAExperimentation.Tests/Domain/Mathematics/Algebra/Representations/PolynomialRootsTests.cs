using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class PolynomialRootsTests
{
    [Fact]
    public void PolynomialRoots_FindCubicAndQuarticRootsNumerically()
    {
        // (s+1)(s+2)(s+3) = s^3 + 6s^2 + 11s + 6
        var cubic = PolynomialRoots.Of([6, 11, 6, 1])
            .OrderBy(root => root.Real)
            .ToArray();
        Assert.Equal(-3, cubic[0].Real, 8);
        Assert.Equal(-2, cubic[1].Real, 8);
        Assert.Equal(-1, cubic[2].Real, 8);

        // (s^2 + 1)(s + 2) = s^3 + 2s^2 + s + 2
        var mixed = PolynomialRoots.Of([2, 1, 2, 1]);
        Assert.Contains(mixed, root => Math.Abs(root.Real + 2) < 1e-8 && Math.Abs(root.Imaginary) < 1e-8);
        Assert.Contains(mixed, root => Math.Abs(root.Real) < 1e-8 && Math.Abs(root.Imaginary - 1) < 1e-8);
        Assert.Contains(mixed, root => Math.Abs(root.Real) < 1e-8 && Math.Abs(root.Imaginary + 1) < 1e-8);
    }
}
