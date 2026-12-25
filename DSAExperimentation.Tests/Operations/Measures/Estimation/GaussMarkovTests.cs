using DSAExperimentation.Operations.Measures.Estimation;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class GaussMarkovTests
{
    [Fact]
    public void GaussMarkov_ResidualsAreOrthogonalToDesign()
    {
        double[][] features = [[1, 0], [0, 1], [1, 1], [2, 1]];
        double[] response = [6, 7, 9, 11];
        var residuals = GaussMarkov.Residuals(features, response);
        Assert.Equal(4, residuals.Length);
        Assert.True(GaussMarkov.ResidualsOrthogonalToDesign(features, response));
        Assert.Equal(0.0, residuals.Sum(), 9);
    }

    [Fact]
    public void Residuals_OfAYearlySeries_AreOrthogonalToTheDesign()
    {
        double[][] features = [.. Enumerable.Range(1990, 31).Select(year => new double[] { year })];
        double[] response = [.. Enumerable.Range(0, 31).Select(index => 1e4 + (37.0 * index) + (100 * Math.Sin(index)))];

        Assert.True(GaussMarkov.ResidualsOrthogonalToDesign(features, response));
        Assert.Equal(0.0, GaussMarkov.Residuals(features, response).Sum(), 6);
    }

    // Two readings with variances 1 and 4 are best averaged with weights 4/5 and 1/5, whose variance is 4/5. If their errors go
    // together, with covariance 2, the weights are 1 and 0: the second reading is then the first with more noise added.
    [Fact]
    public void BestWeights_OfTwoReadings_GoByTheirPrecision()
    {
        Rational[][] same = [[1], [1]];

        Assert.Equal<Rational[]?>([new(4, 5), new(1, 5)], GaussMarkov.BestWeights(same, [[1, 0], [0, 4]], [1]));
        Assert.Equal(new Rational(4, 5), GaussMarkov.Variance([new(4, 5), new(1, 5)], [[1, 0], [0, 4]]));
        Assert.Equal<Rational[]?>([1, 0], GaussMarkov.BestWeights(same, [[1, 1], [1, 4]], [1]));
    }

    // Any other weights that are right on average differ by weights that take every column of the design to 0. The errors have
    // covariances BBᵀ, for some of which several weights are as good.
    [Fact]
    public void BestWeights_InAnyModel_HaveTheLeastVarianceOfAllUnbiasedOnes()
    {
        var random = new Random(20261224);
        var unseen = 0;

        for (var round = 0; round < 300; round++)
        {
            var (responses, coefficients) = (random.Next(2, 7), random.Next(1, 4));
            var design = Matrix(responses, coefficients);
            var spread = Matrix(responses, random.Next(1, responses + 1));
            Rational[][] covariance = [.. spread.Select(row => spread.Select(other => Product(row, other)).ToArray())];
            var combination = Matrix(1, coefficients)[0];
            Rational[][] columns = [.. Enumerable.Range(0, coefficients).Select(column => design.Select(row => row[column]).ToArray())];

            if (GaussMarkov.BestWeights(design, covariance, combination) is not { } best)
            {
                Assert.Null(FieldElimination<Rational, Rational>.Solve(columns, combination, responses));
                unseen++;
                continue;
            }

            Assert.Equal(combination, columns.Select(column => Product(column, best)));

            foreach (var other in FieldElimination<Rational, Rational>.NullSpace(columns, responses))
            {
                var factor = new Rational(random.Next(-3, 4), 2);
                Rational[] changed = [.. best.Zip(other, (weight, change) => weight + (factor * change))];

                Assert.Equal(
                    GaussMarkov.Variance(best, covariance) + (factor * factor * GaussMarkov.Variance(other, covariance)),
                    GaussMarkov.Variance(changed, covariance));
            }
        }

        Assert.InRange(unseen, 1, 299);

        Rational[][] Matrix(int rows, int columns) =>
            [.. Enumerable.Range(0, rows).Select(_ => Enumerable.Range(0, columns).Select(_ => (Rational)random.Next(-2, 3)).ToArray())];

        static Rational Product(Rational[] left, Rational[] right) => left.Zip(right, Rational.Multiply).Aggregate(Rational.Identity, Rational.Combine);
    }

    // With errors that are alike and independent, the best estimate is the one of least squares.
    [Fact]
    public void BestWeights_ForErrorsThatAreAlike_AreThoseOfLeastSquares()
    {
        double[] predictor = [1, 2, 4, 7, 11];
        double[] response = [3, 1, 4, 1, 5];
        Rational[][] design = [.. predictor.Select(value => new Rational[] { 1, (long)value })];
        Rational[][] alike = [.. design.Select((_, own) => design.Select((_, other) => (Rational)(own == other ? 1 : 0)).ToArray())];

        var fitted = SecondMomentEstimators.OlsWithIntercept([.. predictor.Select(value => new[] { value })], response);

        Assert.Equal(fitted[0], Estimate([1, 0]), 1e-14);
        Assert.Equal(fitted[1], Estimate([0, 1]), 1e-14);

        double Estimate(Rational[] combination) => Assert.IsType<Rational[]>(GaussMarkov.BestWeights(design, alike, combination))
            .Zip(response, (weight, value) => (double)weight.Numerator / (double)weight.Denominator * value).Sum();
    }

    [Fact]
    public void BestWeights_RefusesCovariancesThatAreNone()
    {
        Assert.Throws<ArgumentException>(() => GaussMarkov.BestWeights([[1], [1]], [[1, 0], [1, 1]], [1]));
        Assert.Throws<ArgumentException>(() => GaussMarkov.BestWeights([[1], [1]], [[1]], [1]));
        Assert.Throws<ArgumentException>(() => GaussMarkov.BestWeights([[1], [1, 2]], [[1, 0], [0, 1]], [1]));
    }
}
