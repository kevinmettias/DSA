using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.RealFunctions.Roots;

// A continuous function with opposite signs at two points is 0 somewhere between them, and stays so between
// any new point and one of the two. That is all the engine relies on; the step decides how fast it goes.
/// <summary>Finds a root of a function between two points where it has opposite signs.</summary>
public static class BracketedRoot
{
    // Points are rounded, so a bracket never gets narrower than some roundoffs of its ends. A step is asked for half of
    // that allowance: one that aims exactly at the width asked for would else miss it by the last digit.
    private const double Allowance = 4 * Binary64.MachineEpsilon;
    private const int UsualMostEvaluations = 1000;

    /// <summary>Finds a root by the parabola through the last three points.</summary>
    /// <param name="function">The function, continuous between the points.</param>
    /// <param name="low">One point.</param>
    /// <param name="high">The other.</param>
    /// <param name="tolerance">How narrow to make the bracket, besides what the rounding of points of its size makes of it.</param>
    /// <returns>The root.</returns>
    public static RootEstimate Find(Func<double, double> function, double low, double high, double tolerance = 0) =>
        Find(function, low, high, default(InverseQuadraticStep), tolerance);

    /// <summary>Finds a root by a given step.</summary>
    /// <typeparam name="TStep">The step.</typeparam>
    /// <param name="function">The function, continuous between the points.</param>
    /// <param name="low">One point.</param>
    /// <param name="high">The other.</param>
    /// <param name="step">Chooses where to look next.</param>
    /// <param name="tolerance">How narrow to make the bracket, besides what the rounding of points of its size makes of it.</param>
    /// <param name="mostEvaluations">The most looks at the function.</param>
    /// <returns>The root.</returns>
    /// <exception cref="ArgumentException">The function does not have opposite signs at the points, or is not a number there.</exception>
    /// <exception cref="InvalidOperationException">The function is not a number at a point between them.</exception>
    public static RootEstimate Find<TStep>(
        Func<double, double> function, double low, double high, TStep step, double tolerance = 0, int mostEvaluations = UsualMostEvaluations)
        where TStep : struct, IBracketStep
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegative(tolerance);
        var (lowValue, highValue) = (function(low), function(high));

        if (!double.IsFinite(low) || !double.IsFinite(high) || !(lowValue <= 0 ? highValue >= 0 : highValue <= 0))
        {
            throw new ArgumentException("The function must have opposite signs at two finite points.", nameof(function));
        }

        var bracket = Narrowed(new RootBracket(high, highValue, low, lowValue, low, lowValue, Math.Abs(high - low), 0, 0));
        var evaluations = 2;

        // The steps compute with widths. That of a bracket wider than the largest number is none, and either half's is one.
        if (double.IsInfinity(bracket.FirstWidth) && evaluations < mostEvaluations)
        {
            var half = LookAt(bracket.Middle);
            bracket = Narrowed(half with { Replaced = half.Opposite, ReplacedValue = half.OppositeValue, FirstWidth = half.Width, Steps = 0 });
        }

        while (!IsDone(bracket, Enough(bracket)) && evaluations < mostEvaluations)
        {
            bracket = Narrowed(LookAt(MovedIn(step.Choose(bracket), bracket)));
        }

        var isExact = bracket.LatestValue == 0 || bracket.OppositeValue == 0;

        return new(
            bracket.IsLatestNearer ? bracket.Latest : bracket.Opposite,
            isExact ? 0 : bracket.Width,
            evaluations,
            IsDone(bracket, Enough(bracket)));

        // What the rounding of a point allows is read from the bracket as it stands, never once from the ends it began
        // with: between the farthest numbers that allowance is itself astronomical, and the search would stop there.
        double Rounding(in RootBracket narrowed) =>
            Allowance * Math.Max(Math.Abs(narrowed.Latest), Math.Abs(narrowed.Opposite));

        double Enough(in RootBracket narrowed) => tolerance + Rounding(narrowed);

        RootBracket Narrowed(in RootBracket narrowed) => narrowed with { Resolution = tolerance + (Rounding(narrowed) / 2) };

        RootBracket LookAt(double point)
        {
            var value = function(point);
            evaluations++;

            return double.IsNaN(value)
                ? throw new InvalidOperationException($"The function is not a number at {point}.")
                : Next(bracket, point, value);
        }
    }

    // The last of these is for ends so near 0 that they are next to each other and the rounding of their size is none.
    private static bool IsDone(in RootBracket bracket, double enough) =>
        bracket.Width <= enough || bracket.LatestValue == 0 || bracket.OppositeValue == 0 || !bracket.Holds(bracket.Middle);

    // Half the resolution in from either end at least. A step that has all but found the root from one side lands
    // just past it that way, and the far end follows.
    private static double MovedIn(double point, in RootBracket bracket)
    {
        var margin = bracket.Resolution / 2;
        var (low, high) = (Math.Min(bracket.Latest, bracket.Opposite), Math.Max(bracket.Latest, bracket.Opposite));

        return bracket.Holds(point) ? Math.Clamp(point, low + margin, high - margin)
            : Math.Abs(point - bracket.Latest) <= margin ? bracket.Latest + Math.CopySign(margin, bracket.Opposite - bracket.Latest)
            : bracket.Middle;
    }

    private static RootBracket Next(in RootBracket bracket, double point, double value) =>
        value > 0 == bracket.LatestValue > 0
            ? bracket with
            {
                Latest = point, LatestValue = value,
                Replaced = bracket.Latest, ReplacedValue = bracket.LatestValue, Steps = bracket.Steps + 1,
            }
            : bracket with
            {
                Latest = point, LatestValue = value,
                Opposite = bracket.Latest, OppositeValue = bracket.LatestValue,
                Replaced = bracket.Opposite, ReplacedValue = bracket.OppositeValue, Steps = bracket.Steps + 1,
            };
}
