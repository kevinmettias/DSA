namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

// Gauss (1814): when the places are free too, n of them are right for every polynomial of degree 2n - 1, and
// they are where Legendre's polynomial of degree n is 0. Each is found by a few of Newton's steps from a guess
// that is good from the start, the polynomial and its slope coming from the recurrence of three terms.
/// <summary>The rule of n places that is right for polynomials of the highest degree, 2n - 1.</summary>
public readonly struct GaussLegendreRule : IQuadratureRule
{
    private const int NewtonSteps = 6;

    // The rule of one place, where the default value of the type has none: it is the middle of the panel, which is right
    // for every straight line, and not an empty rule whose every integral is 0.
    private static readonly double[] OnePlace = [0];
    private static readonly double[] OneWeight = [2];

    private readonly double[] _nodes;
    private readonly double[] _weights;

    /// <inheritdoc/>
    public ReadOnlySpan<double> Nodes => _nodes ?? OnePlace;

    /// <inheritdoc/>
    public ReadOnlySpan<double> Weights => _weights ?? OneWeight;

    /// <summary>Works out the rule of a number of places.</summary>
    /// <param name="count">How many places.</param>
    public GaussLegendreRule(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        (_nodes, _weights) = (new double[count], new double[count]);

        for (var index = 0; index < (count + 1) / 2; index++)
        {
            var node = Math.Cos(Math.PI * (index + 0.75) / (count + 0.5));

            for (var step = 0; step < NewtonSteps; step++)
            {
                var (value, slope) = Legendre(count, node);
                node -= value / slope;
            }

            node = (2 * index) + 1 == count ? 0 : node;
            var last = Legendre(count, node).Slope;
            (_nodes[index], _nodes[count - 1 - index]) = (-node, node);
            _weights[index] = _weights[count - 1 - index] = 2 / ((1 - (node * node)) * last * last);
        }
    }

    private static (double Value, double Slope) Legendre(int degree, double at)
    {
        var (before, value) = (1.0, at);

        for (var index = 2; index <= degree; index++)
        {
            (before, value) = (value, (((2 * index) - 1) * at * value - ((index - 1) * before)) / index);
        }

        return (value, degree * ((at * value) - before) / ((at * at) - 1));
    }
}
