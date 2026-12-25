using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Products.Sequences.Statistics;

namespace DSAExperimentation.Operations.Measures;

/// <summary>The normal distribution of mean 0 and variance 1.</summary>
public static class StandardNormal
{
    private const double TailStart = 3.0;
    private const int TailTerms = 100;

    // Near the middle the density times x + x³/3 + x⁵/(3·5) + ... is the area from 0 to x. In the tails that would be the
    // difference of two numbers close to one half, so there Laplace's continued fraction gives the small area directly.
    /// <summary>The chance of a value no larger than a given one.</summary>
    /// <param name="value">The largest value counted.</param>
    /// <returns>Φ(value), with a small relative error also when it is close to 0.</returns>
    public static double Cumulative(double value)
    {
        if (double.IsNaN(value))
        {
            return value;
        }

        var distance = Math.Abs(value);
        var density = NormalKernel.Density(value);

        if (distance >= TailStart)
        {
            var fraction = distance;
            for (var term = TailTerms; term > 0; term--)
            {
                fraction = distance + (term / fraction);
            }

            return value < 0 ? density / fraction : 1 - (density / fraction);
        }

        var (sum, power) = (value, value);
        for (var odd = 3; Math.Abs(power) > Binary64.MachineEpsilon * Math.Abs(sum); odd += 2)
        {
            power *= value * value / odd;
            sum += power;
        }

        return 0.5 + (density * sum);
    }
}
