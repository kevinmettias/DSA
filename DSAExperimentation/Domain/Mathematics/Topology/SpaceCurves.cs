using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>A place on one of several curves.</summary>
/// <param name="Curve">The number of the curve.</param>
/// <param name="Piece">The number of its straight piece.</param>
/// <param name="Along">How far along the piece, between 0 and 1.</param>
public readonly record struct CurvePlace(int Curve, int Piece, Rational Along);

/// <summary>Two places that lie one above the other.</summary>
/// <param name="Over">The upper place.</param>
/// <param name="Under">The lower place.</param>
/// <param name="Sign">1 when the shortest turn from the upper direction to the lower one is counterclockwise, otherwise −1.</param>
public readonly record struct CurveCrossing(CurvePlace Over, CurvePlace Under, int Sign);

// Knots, links and graphs in space are studied through a drawing: the view from above, which says at each crossing which
// curve is the upper one. A drawing is only good when no more than two places lie on one line of sight, none of them is a
// corner, and no piece is seen as a point. If the view from straight above is not good, the curves are sheared by k and k²
// along the two axes, for k = 1, 2, …, which looks at them from another side and does not change how they lie in space.
// Only finitely many k can fail for curves that do not touch.
/// <summary>Curves of straight pieces in space that do not touch, with the crossings of a drawing of them.</summary>
public sealed class SpaceCurves
{
    private readonly (int X, int Y, int Z)[][] _curves;

    /// <summary>Initializes a new instance of the <see cref="SpaceCurves"/> class.</summary>
    /// <param name="curves">The corners of each curve in order. A curve is closed when its first point is repeated at its end.</param>
    /// <exception cref="ArgumentException">Curves touch elsewhere than at the ends of open curves, or a curve stays at one point.</exception>
    public SpaceCurves(params IReadOnlyList<IReadOnlyList<(int X, int Y, int Z)>> curves)
    {
        ArgumentNullException.ThrowIfNull(curves);
        if (curves.Any(curve => curve.Count < 2))
        {
            throw new ArgumentException("A curve has two points or more.", nameof(curves));
        }

        _curves = [.. curves.Select(curve => curve.ToArray())];
        var ends = _curves.Where((_, curve) => !IsClosed(curve)).SelectMany(curve => new[] { curve[0], curve[^1] }).ToHashSet();
        var inner = _curves.SelectMany((curve, index) => IsClosed(index) ? curve[1..] : curve[1..^1]).ToArray();
        if (inner.Distinct().Count() < inner.Length || inner.Any(ends.Contains))
        {
            throw Touching();
        }

        // Two pieces with the same two ends cover each other, and a piece with one end is no piece.
        var spans = _curves.SelectMany(curve => curve.Zip(curve.Skip(1), (from, to) => from.CompareTo(to) < 0 ? (from, to) : (to, from))).ToArray();
        if (spans.Distinct().Count() < spans.Length || spans.Any(span => span.Item1 == span.Item2))
        {
            throw Touching();
        }

        Crossings = Enumerable.Range(0, int.MaxValue).Select(Drawing).First(drawing => drawing is not null)!;
    }

    /// <summary>The number of curves.</summary>
    public int Count => _curves.Length;

    /// <summary>The crossings of a good drawing.</summary>
    public IReadOnlyList<CurveCrossing> Crossings { get; }

    /// <summary>Whether a curve comes back to its start.</summary>
    /// <param name="curve">The number of the curve.</param>
    /// <returns>True for a closed curve.</returns>
    public bool IsClosed(int curve) => _curves[curve][0] == _curves[curve][^1];

    /// <summary>The first and the last point of a curve.</summary>
    /// <param name="curve">The number of the curve.</param>
    /// <returns>The two points, the same for a closed curve.</returns>
    public ((int X, int Y, int Z) First, (int X, int Y, int Z) Last) Ends(int curve) => (_curves[curve][0], _curves[curve][^1]);

    /// <summary>The image in a mirror.</summary>
    /// <returns>The curves with all heights negated.</returns>
    public SpaceCurves Mirrored() => new([.. _curves.Select(curve => curve.Select(point => (point.X, point.Y, -point.Z)).ToArray())]);

    /// <summary>Runs some of the curves backwards.</summary>
    /// <param name="isReversed">Whether a curve is among them.</param>
    /// <returns>The same places in space, with other directions.</returns>
    public SpaceCurves Reversed(Func<int, bool> isReversed)
    {
        ArgumentNullException.ThrowIfNull(isReversed);
        return new SpaceCurves([.. _curves.Select((curve, index) => isReversed(index) ? curve.Reverse().ToArray() : curve)]);
    }

    private static BigInteger Cross(Vector first, Vector second) => (first.X * second.Y) - (first.Y * second.X);

    private static ArgumentException Touching() => new("Curves meet only at the ends of open curves.");

    // The crossings seen from one side, or null when the drawing is not good.
    private List<CurveCrossing>? Drawing(int shear)
    {
        var pieces = _curves.SelectMany((curve, index) => curve.Zip(curve.Skip(1), (from, to) => (Seen(from), Seen(to)))
            .Select((piece, number) => new Piece(index, number, piece.Item1, piece.Item2))).ToArray();
        if (pieces.Any(piece => piece.Way is { X.IsZero: true, Y.IsZero: true }) || HasCornerOnPiece(pieces))
        {
            return null;
        }

        var crossings = new List<CurveCrossing>();
        for (var i = 0; i < pieces.Length; i++)
        {
            for (var j = 0; j < i; j++)
            {
                if (Crossing(pieces[i], pieces[j]) is { } crossing)
                {
                    crossings.Add(crossing);
                }
            }
        }

        var places = crossings.SelectMany(crossing => new[] { crossing.Over, crossing.Under }).ToArray();
        return places.Distinct().Count() == places.Length ? crossings : null;

        Vector Seen((int X, int Y, int Z) point) =>
            new(point.X + ((BigInteger)shear * point.Z), point.Y + ((BigInteger)shear * shear * point.Z), point.Z);
    }

    private static bool HasCornerOnPiece(Piece[] pieces)
    {
        var isAny = false;
        foreach (var corner in pieces.SelectMany(piece => new[] { piece.From, piece.To }).Distinct())
        {
            foreach (var piece in pieces.Where(piece => piece.From != corner && piece.To != corner))
            {
                var (way, off) = (piece.Way, corner - piece.From);
                var (reached, whole) = ((way.X * off.X) + (way.Y * off.Y), (way.X * way.X) + (way.Y * way.Y));
                if (!Cross(way, off).IsZero || reached.Sign < 0 || reached > whole)
                {
                    continue;
                }

                isAny = off.Z * whole != way.Z * reached ? true : throw Touching();
            }
        }

        return isAny;
    }

    private static CurveCrossing? Crossing(Piece first, Piece second)
    {
        var turn = Cross(first.Way, second.Way);
        if (turn.IsZero)
        {
            return null;
        }

        var off = second.From - first.From;
        var (onFirst, onSecond) = (new Rational(Cross(off, second.Way), turn), new Rational(Cross(off, first.Way), turn));
        if (onFirst.Sign <= 0 || onFirst >= Rational.One || onSecond.Sign <= 0 || onSecond >= Rational.One)
        {
            return null;
        }

        var above = first.Height(onFirst).CompareTo(second.Height(onSecond));
        var (atFirst, atSecond) = (new CurvePlace(first.Curve, first.Number, onFirst), new CurvePlace(second.Curve, second.Number, onSecond));
        return above switch
        {
            > 0 => new CurveCrossing(atFirst, atSecond, turn.Sign),
            < 0 => new CurveCrossing(atSecond, atFirst, -turn.Sign),
            _ => throw Touching(),
        };
    }

    private readonly record struct Vector(BigInteger X, BigInteger Y, BigInteger Z)
    {
        public static Vector operator -(Vector left, Vector right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
    }

    private readonly record struct Piece(int Curve, int Number, Vector From, Vector To)
    {
        public Vector Way => To - From;

        public Rational Height(Rational along) => new Rational(From.Z, BigInteger.One) + (along * new Rational(Way.Z, BigInteger.One));
    }
}
