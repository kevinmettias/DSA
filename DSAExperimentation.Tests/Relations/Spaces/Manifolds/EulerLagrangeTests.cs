using DSAExperimentation.Relations.Spaces.Manifolds;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Relations.Spaces.Manifolds;

public sealed class EulerLagrangeTests
{
    private static readonly SmoothFormula Previous = SmoothFormula.Variable(0);
    private static readonly SmoothFormula Next = SmoothFormula.Variable(1);

    // Half the square of each step: the path of least action takes steps of one length. In the middle of the second path the
    // steps are 1 and 2, and the residual is their difference.
    [Fact]
    public void EulerLagrange_IsZeroOnTheStraightFreeParticlePath()
    {
        var step = Next.Expression - Previous.Expression;
        var free = new SmoothFormula(step * step / SmoothFormula.Constant(2).Expression);

        Assert.True(EulerLagrange.IsStationary(free, [0.0, 1.0, 2.0, 3.0]));
        Assert.False(EulerLagrange.IsStationary(free, [0.0, 1.0, 3.0]));
        Assert.Equal(-1, EulerLagrange.EulerLagrangeResidual(free, [0.0, 1.0, 3.0], 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => EulerLagrange.EulerLagrangeResidual(free, [0.0, 1.0, 3.0], 2));
    }

    // A pendulum: the step's half square plus cos of where it starts. A stationary path has x₊ = 2x − x₋ − sin x, and one
    // that leaves it by a hundred-millionth is told apart from it.
    [Fact]
    public void EulerLagrange_IsZeroOnThePathThatThePendulumTakes()
    {
        var path = new List<double> { 0.3, 0.35 };

        while (path.Count < 30)
        {
            path.Add((2 * path[^1]) - path[^2] - Math.Sin(path[^1]));
        }

        Assert.True(EulerLagrange.IsStationary(default(Pendulum), path));
        path[12] += 1e-8;
        Assert.False(EulerLagrange.IsStationary(default(Pendulum), path));
    }

    private readonly struct Pendulum : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber>
        {
            var step = point[1] - point[0];

            return (0.5 * step * step) + TNumber.Cos(point[0]);
        }
    }
}
