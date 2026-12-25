using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

// They leave gaps and make clusters, as chance does, and the error falls with the root of their number, the same in
// any number of dimensions.
/// <summary>Points as if drawn at random.</summary>
/// <param name="dimension">How many coordinates a point has.</param>
/// <param name="seed">Which points.</param>
public sealed class PseudorandomPoints(int dimension, ulong seed) : IPointSequence
{
    private Pcg32 _random = new(seed);

    /// <inheritdoc/>
    public int Dimension => dimension;

    /// <inheritdoc/>
    public void Next(Span<double> point)
    {
        for (var axis = 0; axis < point.Length; axis++)
        {
            point[axis] = _random.NextFraction();
        }
    }
}
