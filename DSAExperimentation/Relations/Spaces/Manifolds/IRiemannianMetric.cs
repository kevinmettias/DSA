using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

// A metric states its components and nothing about their derivatives. It is asked for them over the numbers of the caller,
// and over dual numbers the derivatives come along. So there is no second statement that could contradict the first, and
// the connection and the curvature, which are derivatives of it, belong to this metric whatever it is.
/// <summary>A manifold with a metric: at each point an inner product of the directions there.</summary>
public interface IRiemannianMetric : IManifold
{
    /// <summary>The metric component g_ij at a coordinate point.</summary>
    /// <typeparam name="TNumber">The numbers to work it out over.</typeparam>
    /// <param name="first">The first tensor index.</param>
    /// <param name="second">The second tensor index. The component is the same with the two exchanged.</param>
    /// <param name="point">The coordinates of the point.</param>
    /// <returns>The component, with as many derivatives as the numbers carry.</returns>
    TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber>;
}
