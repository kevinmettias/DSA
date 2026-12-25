using DSAExperimentation.Transformations.RealFunctions.Interpolation;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Interpolation;

public sealed class BarycentricPolynomialTests
{
    private static double Cubic(double at) => (((2 * at) - 3) * at * at) + (at / 2) - 7;

    [Fact]
    public void Evaluate_ReadsThePolynomialThePointsCameFrom()
    {
        double[] places = [3, -1, 0.5, 2];
        var polynomial = BarycentricPolynomial.Through(places, [.. places.Select(Cubic)]);
        var fromChebyshev = BarycentricPolynomial.ThroughChebyshevPoints(Cubic, -2, 5, 3);

        Assert.Equal(3, polynomial.Degree);
        Assert.All(new[] { -2.0, -1, 0, 0.5, 1.7, 4 }, at =>
        {
            Assert.Equal(Cubic(at), polynomial.Evaluate(at), 11);
            Assert.Equal(Cubic(at), fromChebyshev.Evaluate(at), 11);
        });
        Assert.Equal(4, BarycentricPolynomial.Through([1], [4]).Evaluate(9));
    }

    // Runge's example (1901): with even spacing the error grows with the degree, with Chebyshev's places it falls, by
    // (1 + √26)/5 = 1.2198 for each degree.
    [Fact]
    public void ThroughChebyshevPoints_ConvergesWhereEvenSpacingDoesNot()
    {
        static double Runge(double at) => 1 / (1 + (25 * at * at));

        double ErrorOf(BarycentricPolynomial polynomial) =>
            Enumerable.Range(0, 2001).Select(index => -1 + (index / 1000.0)).Max(at => Math.Abs(Runge(at) - polynomial.Evaluate(at)));

        BarycentricPolynomial Even(int degree)
        {
            double[] places = [.. Enumerable.Range(0, degree + 1).Select(index => -1 + (2.0 * index / degree))];
            return BarycentricPolynomial.Through(places, [.. places.Select(Runge)]);
        }

        Assert.True(ErrorOf(Even(40)) > 100 * ErrorOf(Even(20)));
        var ratio = ErrorOf(BarycentricPolynomial.ThroughChebyshevPoints(Runge, -1, 1, 40)) / ErrorOf(BarycentricPolynomial.ThroughChebyshevPoints(Runge, -1, 1, 80));
        Assert.Equal((1 + Math.Sqrt(26)) / 5, Math.Pow(ratio, 1.0 / 40), 2);
    }

    // Products of 400 distances would leave the doubles if they were not measured in the right unit.
    [Fact]
    public void Through_ManyPlacesInAnyUnit()
    {
        foreach (var unit in new[] { 1e-3, 1.0, 1e3 })
        {
            double[] places = [.. Enumerable.Range(0, 401).Select(index => -unit * Math.Cos(Math.PI * index / 400))];
            var polynomial = BarycentricPolynomial.Through(places, [.. places.Select(place => Math.Sin(50 * place / unit))]);

            Assert.Equal(Math.Sin(50 * 0.1234), polynomial.Evaluate(0.1234 * unit), 11);
        }
    }

    [Fact]
    public void Through_RefusesPlacesThatDoNotFixIt()
    {
        Assert.Throws<ArgumentException>(() => BarycentricPolynomial.Through([1, 1], [2, 3]));
        Assert.Throws<ArgumentException>(() => BarycentricPolynomial.Through([1, 2], [2]));
        Assert.Throws<ArgumentException>(() => BarycentricPolynomial.Through([], []));
        Assert.Throws<ArgumentOutOfRangeException>(() => BarycentricPolynomial.ThroughChebyshevPoints(Math.Sin, 1, 1, 3));
    }
}
