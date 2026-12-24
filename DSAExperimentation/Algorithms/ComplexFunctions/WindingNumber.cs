using System.Numerics;

namespace DSAExperimentation.Algorithms.ComplexFunctions;

// As z goes once round a path, a function's value goes round 0 once for each zero inside and back once for each pole:
// the argument principle. Only the turns have to be counted, so no integral is needed and the answer is whole. A piece of
// the path is taken as seen when the value turns by less than a quarter over it and its two halves say the same; where a
// function turns all the way round between two looks that agree, it is missed, which a finer first cut prevents.
/// <summary>How often a function's value goes round 0 along a path.</summary>
public static class WindingNumber
{
    private const int UsualPieces = 32;
    private const int MostHalvings = 40;
    private const double LargestTurn = Math.PI / 2;
    private const double Agreement = 1e-6;

    /// <summary>Counts the zeros of a function inside a circle, less its poles there, each as often as its order.</summary>
    /// <param name="function">The function, without a zero or a pole on the circle.</param>
    /// <param name="center">The middle of the circle.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="pieces">Into how many pieces to cut the circle at first.</param>
    /// <returns>The zeros less the poles.</returns>
    /// <exception cref="InvalidOperationException">The function is 0, infinite or not a number on the circle, or as good as.</exception>
    public static int AroundCircle(Func<Complex, Complex> function, Complex center, double radius, int pieces = UsualPieces)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        ArgumentOutOfRangeException.ThrowIfLessThan(pieces, 3);
        var turned = 0.0;

        for (var index = 0; index < pieces; index++)
        {
            var (from, to) = (2 * Math.PI * index / pieces, 2 * Math.PI * (index + 1) / pieces);
            turned += TurnOver(from, to, ValueAt(from), ValueAt(to), MostHalvings);
        }

        return (int)Math.Round(turned / (2 * Math.PI));

        Complex ValueAt(double angle)
        {
            var value = function(center + Complex.FromPolarCoordinates(radius, angle));

            return Complex.IsFinite(value) && value != 0 ? value
                : throw new InvalidOperationException("The function has a zero or a pole on the circle.");
        }

        double TurnOver(double from, double to, Complex first, Complex last, int halvingsLeft)
        {
            var middle = from + ((to - from) / 2);
            var between = ValueAt(middle);
            var (whole, left, right) = (Turn(first, last), Turn(first, between), Turn(between, last));

            if (Math.Abs(left) < LargestTurn && Math.Abs(right) < LargestTurn && Math.Abs(left + right - whole) < Agreement)
            {
                return whole;
            }

            return halvingsLeft > 0
                ? TurnOver(from, middle, first, between, halvingsLeft - 1) + TurnOver(middle, to, between, last, halvingsLeft - 1)
                : throw new InvalidOperationException("The function has a zero or a pole on the circle.");
        }
    }

    private static double Turn(Complex from, Complex to) => (to / from).Phase;
}
