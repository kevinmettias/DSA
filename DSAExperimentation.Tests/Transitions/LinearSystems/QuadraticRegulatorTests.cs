using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using DSAExperimentation.Transitions.LinearSystems;

namespace DSAExperimentation.Tests.Transitions.LinearSystems;

public sealed class QuadraticRegulatorTests
{
    // x := x + u at cost x² + u²: the least cost h solves h² = h + 1, so it is the golden ratio, and the gain is one less.
    [Fact]
    public void TheSimplestSystem_CostsTheGoldenRatio()
    {
        var one = new double[,] { { 1 } };
        var regulator = QuadraticRegulator.Of(one, one, one, one);
        var golden = (1 + Math.Sqrt(5)) / 2;

        // The problem is well conditioned, and every step of it a handful of roundings.
        Assert.Equal(golden, regulator.Cost[0, 0], 1e-14);
        Assert.Equal(golden - 1, regulator.Gain[0, 0], 1e-14);
    }

    // Without feedback this system grows. All inputs of a long stretch are chosen at once by least squares, which knows nothing of
    // the recursion: the sum of squares left is the cost, and the first input is the feedback's.
    [Fact]
    public void Cost_IsTheLeastThatAnyInputsReach()
    {
        const int Steps = 60;
        double[,] transition = { { 1.2, 0.4 }, { -0.1, 0.9 } };
        double[,] input = { { 0 }, { 1 } };
        double[] start = [1, -0.5];
        const double InputCost = 0.5;
        var regulator = QuadraticRegulator.Of(transition, input, new double[,] { { 1, 0 }, { 0, 4 } }, new double[,] { { InputCost } });
        var equations = new double[3 * Steps, Steps];
        var right = new double[3 * Steps];
        double[][] reach = [new double[Steps], new double[Steps]];
        double[] free = [.. start];

        for (var step = 0; step < Steps; step++)
        {
            for (var chosen = 0; chosen < Steps; chosen++)
            {
                equations[3 * step, chosen] = reach[0][chosen];
                equations[(3 * step) + 1, chosen] = 2 * reach[1][chosen];
            }

            (right[3 * step], right[(3 * step) + 1]) = (-free[0], -2 * free[1]);
            equations[(3 * step) + 2, step] = Math.Sqrt(InputCost);
            free = Next(free[0], free[1]);

            for (var chosen = 0; chosen < Steps; chosen++)
            {
                (reach[0][chosen], reach[1][chosen]) = Next(reach[0][chosen], reach[1][chosen]) is [var first, var second] ? (first, second) : default;
            }

            reach[1][step] += 1;
        }

        var inputs = QrFactorization.Of(equations).SolveLeastSquares(right, out var misfit);
        var (cost, gain) = (regulator.Cost, regulator.Gain);
        var predicted = (cost[0, 0] * start[0] * start[0]) + (2 * cost[0, 1] * start[0] * start[1]) + (cost[1, 1] * start[1] * start[1]);

        Assert.Equal(misfit * misfit, predicted, 9);
        Assert.Equal(inputs[0], -((gain[0, 0] * start[0]) + (gain[0, 1] * start[1])), 9);

        double[] Next(double first, double second) =>
            [(transition[0, 0] * first) + (transition[0, 1] * second), (transition[1, 0] * first) + (transition[1, 1] * second)];
    }

    // The covariance that a filter settles at before each measurement is the cost of the transposed problem.
    [Fact]
    public void Cost_OfTheTransposedSystem_IsWhereTheFilterSettles()
    {
        double[,] transition = { { 1, 1 }, { 0, 1 } };
        double[,] observation = { { 1, 0 } };
        double[,] moved = { { 0.25, 0.5 }, { 0.5, 1 } };
        double[,] measured = { { 2 } };
        var filter = new KalmanFilter([0, 0], new double[,] { { 1, 0 }, { 0, 1 } });
        filter.Predict(transition, moved);

        for (var step = 0; step < 200; step++)
        {
            filter.Update([0], observation, measured);
            filter.Predict(transition, moved);
        }

        var settled = QuadraticRegulator.Of(RealMatrix.Transpose(transition), RealMatrix.Transpose(observation), moved, measured).Cost;
        Assert.True(RealMatrix.AreClose(settled, filter.Covariance, 1e-10));
    }

    // What grows, costs and cannot be reached costs without end. What grows and costs nothing is left to grow.
    [Fact]
    public void WhatNoInputReaches_CostsInfinitelyMuchOrNothing()
    {
        double[,] growing = { { 2, 0 }, { 0, 0.5 } };
        double[,] standing = { { 1, 0 }, { 0, 0.5 } };
        double[,] second = { { 0 }, { 1 } };
        double[,] both = { { 1, 0 }, { 0, 1 } };
        double[,] effort = { { 1 } };

        Assert.Throws<InvalidOperationException>(() => QuadraticRegulator.Of(growing, second, both, effort));
        Assert.Throws<InvalidOperationException>(() => QuadraticRegulator.Of(standing, second, both, effort));
        Assert.Equal(0, QuadraticRegulator.Of(growing, new double[,] { { 1 }, { 0 } }, new double[2, 2], effort).Gain[0, 0]);
        Assert.Throws<ArgumentException>(() => QuadraticRegulator.Of(growing, second, both, new double[,] { { 0 } }));
        Assert.Throws<ArgumentException>(() => QuadraticRegulator.Of(growing, second, new double[,] { { 1, 0 }, { 0, -1 } }, effort));
    }
}
