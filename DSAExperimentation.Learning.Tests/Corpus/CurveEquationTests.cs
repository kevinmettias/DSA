using DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;
using DSAExperimentation.Learning.Corpus;

namespace DSAExperimentation.Learning.Tests.Corpus;

public sealed class CurveEquationTests
{
    [Theory]
    [InlineData("y^2=x^3+2*x+1", 2, 1)]
    [InlineData("y^2 = x^3 + x + 9", 1, 2)]
    [InlineData("y^2=x^3+3", 0, 3)]
    [InlineData("y^2=x^3+6*x", 6, 0)]
    [InlineData("y^2=x^3", 0, 0)]
    public void AnEquation_IsReadModuloThePrime(string equation, int a, int b) =>
        Assert.Equal(new CurveEquation(7, a, b), CurveEquation.Parse(equation, 7));

    [Theory]
    [InlineData("y^2=x^3-x", 7)]
    [InlineData("y^2+y=x^3", 7)]
    [InlineData("y^2=x^3+x", 9)]
    [InlineData("y^2=x^3+x", 3)]
    [InlineData("y^2=x^3+x", 101)]
    public void OtherEquationsAndFields_AreRefused(string equation, int prime) =>
        Assert.Throws<FormatException>(() => CurveEquation.Parse(equation, prime));

    [Theory]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(13)]
    public void ASmoothCurve_HasThePointsOfTheEllipticCurve(int prime)
    {
        for (var index = 0; index < prime * prime; index++)
        {
            var curve = new CurveEquation(prime, index / prime, index % prime);

            if (!curve.IsSmooth)
            {
                Assert.Throws<ArgumentException>(() => new EllipticCurve(prime, curve.A, curve.B));
                continue;
            }

            var elliptic = new EllipticCurve(prime, curve.A, curve.B);

            Assert.Equal(elliptic.Order(), curve.PointsOverTheField());
            Assert.Equal(EllipticCurveZeta.PointCountOverExtension(elliptic, 2), curve.PointsOverTheQuadraticExtension());
        }
    }

    // A line drawn through the singular point meets the curve in one more point, so the curve is a projective
    // line, with q + 1 points, whose two directions at a crossing fall together: q points when the directions
    // are in the field, q + 2 when only the larger field has them, where there are then q^2. A cusp loses none.
    [Theory]
    [InlineData(0, 0, 8, 50)]
    [InlineData(1, 2, 9, 49)]
    [InlineData(1, 5, 7, 49)]
    public void ASingularCurve_IsCountedAsALine(int a, int b, int points, int more)
    {
        var curve = new CurveEquation(7, a, b);

        Assert.False(curve.IsSmooth);
        Assert.Equal((points, more), (curve.PointsOverTheField(), curve.PointsOverTheQuadraticExtension()));
    }
}
