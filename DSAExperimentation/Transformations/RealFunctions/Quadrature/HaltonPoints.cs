using DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;

namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

// Halton (1960): the digits of 1, 2, 3, ... written backwards behind the point, in base 2 along the first axis, 3
// along the second, and so on through the primes. Each point falls where the earlier ones have left the most room, and
// the error falls almost with their number. With many axes the bases are large, and it takes that many points before
// the last axes are filled at all: past ten or so they are no better than random ones.
/// <summary>Points that avoid one another.</summary>
public sealed class HaltonPoints : IPointSequence
{
    private readonly int[] _bases;
    private long _index;

    /// <inheritdoc/>
    public int Dimension => _bases.Length;

    /// <summary>Starts the sequence.</summary>
    /// <param name="dimension">How many coordinates a point has.</param>
    public HaltonPoints(int dimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dimension);

        // The n-th prime is below n(ln n + ln ln n) from the sixth on (Rosser, 1938).
        var bound = 13 + (int)(dimension * (Math.Log(dimension + 1) + Math.Log(Math.Log(dimension + 2) + 1)));
        var smallestFactors = PrimeSieve.BuildSmallestPrimeFactors(bound);
        _bases = [.. Enumerable.Range(2, bound - 1).Where(number => smallestFactors[number] == number).Take(dimension)];
    }

    /// <inheritdoc/>
    public void Next(Span<double> point)
    {
        _index++;

        for (var axis = 0; axis < point.Length; axis++)
        {
            point[axis] = Reversed(_index, _bases[axis]);
        }
    }

    private static double Reversed(long number, int radix)
    {
        var (value, unit) = (0.0, 1.0);

        for (var rest = number; rest > 0; rest /= radix)
        {
            unit /= radix;
            value += unit * (rest % radix);
        }

        return value;
    }
}
