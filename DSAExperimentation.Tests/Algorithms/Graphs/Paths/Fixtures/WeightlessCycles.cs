using System.Numerics;
using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.Domain.Mathematics.Algebra.ExtendedReal;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths.Fixtures;

// Complete graphs in which every cycle is worth nothing: each vertex has a height p in whole tenths from 0 to 9.9, and
// the edge from i to j weighs p(j) - p(i). A tenth is not a double, so each weight is rounded up to the next one. No
// cycle is then negative, and every true distance lies between -9.9 and a little over 9.9. It is the hardest input for
// rounded sums, because going round a cycle costs nothing to discourage a gain in the last digit.
//
// The doubles are also read exactly, as whole numbers of 2^-60, so that the true answers come from exact arithmetic.
internal static class WeightlessCycles
{
    /// <summary>A bound on every true distance, and so on what any prefix of a shortest path adds up to.</summary>
    public const double Farthest = 10;

    private const int Heights = 100;
    private const int Tenths = 10;
    private const int ScaleBits = 60;

    public static double[,] Weights(Random random, int count)
    {
        var heights = Enumerable.Range(0, count).Select(_ => random.Next(Heights)).ToArray();
        var weights = new double[count, count];

        for (var from = 0; from < count; from++)
        {
            for (var to = 0; to < count; to++)
            {
                weights[from, to] = TenthsRoundedUp(heights[to] - heights[from]);
            }
        }

        return weights;
    }

    /// <summary>The true distances between all pairs for these doubles, in units of 2^-60.</summary>
    public static BigInteger[,] ExactDistances(double[,] weights)
    {
        var count = weights.GetLength(0);
        var matrix = new AffinelyExtendedReal<BigInteger>[count, count];
        var distances = new BigInteger[count, count];

        for (var from = 0; from < count; from++)
        {
            for (var to = 0; to < count; to++)
            {
                matrix[from, to] = new(Exact(weights[from, to]));
            }
        }

        AlgebraicPathClosure.Close<ExtendedMinPlus<BigInteger>, AffinelyExtendedReal<BigInteger>>(matrix);

        for (var from = 0; from < count; from++)
        {
            for (var to = 0; to < count; to++)
            {
                Assert.True(matrix[from, to].TryGetFinite(out distances[from, to]));
            }
        }

        return distances;
    }

    /// <summary>How far a double lies from an exact distance.</summary>
    public static double Error(double found, BigInteger exact) =>
        Math.ScaleB((double)BigInteger.Abs(Exact(found) - exact), -ScaleBits);

    /// <summary>An exact distance as the nearest double.</summary>
    public static double Rounded(BigInteger exact) => Math.ScaleB((double)exact, -ScaleBits);

    private static double TenthsRoundedUp(int tenths)
    {
        var nearest = tenths / (double)Tenths;
        return Exact(nearest) * Tenths < (BigInteger)tenths << ScaleBits ? Math.BitIncrement(nearest) : nearest;
    }

    // Exact for every double that is a whole number of 2^-60, as these weights and all their sums are.
    private static BigInteger Exact(double value) => new(Math.ScaleB(value, ScaleBits));
}
