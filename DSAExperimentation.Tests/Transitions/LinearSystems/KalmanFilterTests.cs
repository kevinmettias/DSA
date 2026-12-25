using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using DSAExperimentation.Transitions.LinearSystems;

namespace DSAExperimentation.Tests.Transitions.LinearSystems;

public sealed class KalmanFilterTests
{
    // One number with variance 1, moved with noise 0.01 and measured with noise 0.1.
    [Fact]
    public void OneNumber_IsUpdatedByTheShareOfItsVariance()
    {
        var filter = new KalmanFilter([0], new double[,] { { 1 } });
        filter.Predict(new double[,] { { 1 } }, new double[,] { { 0.01 } });
        Assert.Equal(1.01, filter.Covariance[0, 0], 12);

        var gain = filter.Update([1.0], new double[,] { { 1 } }, new double[,] { { 0.1 } });
        Assert.Equal(1.01 / 1.11, gain[0, 0], 12);
        Assert.Equal(1.01 / 1.11, filter.Estimate[0], 12);
        Assert.Equal(0.101 / 1.11, filter.Covariance[0, 0], 12);
    }

    // Every start, step and measurement is one equation for the whole path, missed by an error of known variance. The path that
    // misses them by the least weighted square is found in one go, and its end and the covariance of its end are the filter's.
    [Fact]
    public void Estimate_IsTheEndOfThePathThatFitsAllMeasurementsBest()
    {
        const int Steps = 7;
        double[,] transition = { { 1, 0.5 }, { -0.3, 0.9 } };
        double[] shift = [0.2, -0.1];
        double[] start = [1, -2];
        double[] startVariance = [2, 0.5];
        double[] stepVariance = [0.04, 0.09];
        double[] measured = [0.3, -0.4, 0.8, 1.1, -0.2, 0.5, 0.9];
        double[,] observation = { { 1, 2 } };
        const double MeasuredVariance = 0.25;
        var filter = new KalmanFilter(start, Diagonal(startVariance));
        var equations = new double[(3 * Steps) + 2, 2 * (Steps + 1)];
        var right = new double[(3 * Steps) + 2];
        var row = 0;

        for (var part = 0; part < 2; part++, row++)
        {
            equations[row, part] = 1 / Math.Sqrt(startVariance[part]);
            right[row] = start[part] / Math.Sqrt(startVariance[part]);
        }

        for (var step = 0; step < Steps; step++)
        {
            filter.Predict(transition, Diagonal(stepVariance), shift);
            filter.Update([measured[step]], observation, new[,] { { MeasuredVariance } });

            for (var part = 0; part < 2; part++, row++)
            {
                var weight = 1 / Math.Sqrt(stepVariance[part]);
                equations[row, (2 * step) + 2 + part] = weight;
                equations[row, 2 * step] = -weight * transition[part, 0];
                equations[row, (2 * step) + 1] = -weight * transition[part, 1];
                right[row] = weight * shift[part];
            }

            equations[row, (2 * step) + 2] = observation[0, 0] / Math.Sqrt(MeasuredVariance);
            equations[row, (2 * step) + 3] = observation[0, 1] / Math.Sqrt(MeasuredVariance);
            right[row++] = measured[step] / Math.Sqrt(MeasuredVariance);
        }

        var path = QrFactorization.Of(equations).SolveLeastSquares(right, out _);
        var information = RealMatrix.Product(RealMatrix.Transpose(equations), equations);
        var covariance = RealMatrix.Solve(LuFactorization.Of(information), Diagonal([.. Enumerable.Repeat(1.0, path.Length)]));

        for (var part = 0; part < 2; part++)
        {
            Assert.Equal(path[^(2 - part)], filter.Estimate[part], 10);

            for (var other = 0; other < 2; other++)
            {
                Assert.Equal(covariance[path.Length - 2 + part, path.Length - 2 + other], filter.Covariance[part, other], 10);
            }
        }
    }

    // A measurement a billion times as exact as the state leaves no variance below zero, and what it says is taken over.
    [Fact]
    public void Update_WithAnAlmostExactMeasurement_KeepsTheCovarianceACovariance()
    {
        var filter = new KalmanFilter([0, 0], new double[,] { { 1e9, 0 }, { 0, 1e9 } });

        for (var round = 0; round < 20; round++)
        {
            filter.Update([3], new double[,] { { 1, 1 } }, new double[,] { { 1e-9 } });
            filter.Update([1], new double[,] { { 1, -1 } }, new double[,] { { 1e-9 } });
            var covariance = filter.Covariance;
            Assert.True(covariance[0, 0] >= 0 && covariance[1, 1] >= 0);
        }

        Assert.Equal(2, filter.Estimate[0], 6);
        Assert.Equal(1, filter.Estimate[1], 6);
    }

    [Fact]
    public void WhatIsNoCovarianceOrDoesNotFit_IsRefused()
    {
        var one = new double[,] { { 1 } };
        var filter = new KalmanFilter([0, 0], Diagonal([1, 0]));

        Assert.Throws<ArgumentException>(() => new KalmanFilter([0], Diagonal([1, 1])));
        Assert.Throws<ArgumentException>(() => new KalmanFilter([0], new double[,] { { -1 } }));
        Assert.Throws<ArgumentException>(() => new KalmanFilter([0, 0], new double[,] { { 1, 2 }, { 2, 1 } }));
        Assert.Throws<ArgumentException>(() => filter.Predict(one, one));
        Assert.Throws<ArgumentException>(() => filter.Update([1], one, one));

        // The second entry is known for certain, and so is what an exact instrument will read.
        Assert.Throws<ArgumentException>(() => filter.Update([1], new double[,] { { 0, 1 } }, new double[,] { { 0 } }));
    }

    private static double[,] Diagonal(double[] entries) =>
        RealMatrix.Tabulate(entries.Length, entries.Length, (row, column) => row == column ? entries[row] : 0);
}
