using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Places on a circle as fractions of a turn: the rationals with whole turns set aside, Q/Z, so 5/4 of a
// turn and 1/4 are one place. Two places cut the circle into two arcs that make a whole turn together,
// and the smaller, never more than half a turn, is what "the angle between" them means.
/// <summary>Places on a circle and the arcs between them, as exact fractions of a turn.</summary>
public static class CircleArcs
{
    /// <summary>Finds the place some turns come to.</summary>
    /// <param name="turns">The turns, of either sign.</param>
    /// <returns>The same place from 0 and below 1.</returns>
    public static Rational PartOfTurn(Rational turns)
    {
        var whole = BigInteger.DivRem(turns.Numerator, turns.Denominator, out var remainder);
        var floor = remainder.Sign < 0 ? whole - 1 : whole;

        return turns - new Rational(floor, BigInteger.One);
    }

    /// <summary>Finds the arc from one place round to another, going on in the direction of turning.</summary>
    /// <param name="start">The first place, in turns.</param>
    /// <param name="end">The second place, in turns.</param>
    /// <returns>The arc in turns, from 0 and below 1.</returns>
    public static Rational From(Rational start, Rational end) => PartOfTurn(end - start);

    /// <summary>Finds the smaller of the two arcs between two places.</summary>
    /// <param name="one">One place, in turns.</param>
    /// <param name="other">The other, in turns.</param>
    /// <returns>The arc in turns, from 0 to a half.</returns>
    public static Rational SmallerBetween(Rational one, Rational other)
    {
        var (there, back) = (From(one, other), From(other, one));

        return there < back ? there : back;
    }
}
