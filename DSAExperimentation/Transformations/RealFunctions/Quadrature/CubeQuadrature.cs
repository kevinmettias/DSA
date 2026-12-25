using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

// Panels in many dimensions cost their number to the power of the dimensions; the mean over points costs their
// number. Points that avoid one another give the better mean but say nothing of its error, so the same points are used
// several times, each time shifted by an amount drawn at random and wrapped round (Cranley and Patterson, 1976). Every
// shifted mean is right on average, and how far the means lie apart is how far off they are.
/// <summary>Integrals over the unit cube by the mean over points.</summary>
public static class CubeQuadrature
{
    private const int Shifts = 16;

    /// <summary>Integrates a function of many variables, each from 0 to 1.</summary>
    /// <typeparam name="TPoints">The points.</typeparam>
    /// <param name="function">The function, which must not keep its argument.</param>
    /// <param name="points">The points, from wherever they are.</param>
    /// <param name="count">How often to look at the function, at least 16 times; rounded down to a multiple of that.</param>
    /// <param name="seed">Which shifts.</param>
    /// <returns>The integral. Its error is one standard deviation, so it is exceeded about one time in three.</returns>
    public static (double Value, double Error) Integrate<TPoints>(Func<double[], double> function, TPoints points, int count, ulong seed = 1)
        where TPoints : IPointSequence
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, Shifts);
        var random = new Pcg32(seed, sequence: 1);
        var shifts = new double[Shifts][];

        for (var index = 0; index < Shifts; index++)
        {
            shifts[index] = new double[points.Dimension];

            for (var axis = 0; axis < points.Dimension; axis++)
            {
                shifts[index][axis] = random.NextFraction();
            }
        }

        var means = new double[Shifts];
        var (point, shifted) = (new double[points.Dimension], new double[points.Dimension]);
        var rounds = count / Shifts;

        for (var round = 0; round < rounds; round++)
        {
            points.Next(point);

            for (var index = 0; index < Shifts; index++)
            {
                for (var axis = 0; axis < point.Length; axis++)
                {
                    var place = point[axis] + shifts[index][axis];
                    shifted[axis] = place >= 1 ? place - 1 : place;
                }

                means[index] += function(shifted) / rounds;
            }
        }

        var value = means.Average();
        var error = Math.Sqrt(means.Sum(mean => (mean - value) * (mean - value)) / (Shifts - 1) / Shifts);

        return (value, error);
    }
}
