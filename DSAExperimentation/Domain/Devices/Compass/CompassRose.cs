using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Domain.Devices.Compass;

// A compass rose of any number of points, numbered clockwise from north at 0. Turning is exact for any
// count, the points being the cyclic group of that order: a turn of k points clockwise adds k modulo
// the count, and the opposite point is half a turn away when the count is even. A point's bearing is
// 360 / count degrees per point. Two facts hold only for some roses, and the rose says so rather than
// approximating:
//
// - Names. The mariner's thirty-two points are named by boxing the compass (N, N by E, NNE, NE by N,
//   NE, ...), and every rose whose count divides 32 takes its names from them at a stride: the
//   sixteen winds, the eight principal winds, the four cardinal points. Other roses have no names.
// - Steps. A heading on the square lattice's eight directions, a multiple of 45 degrees, has a step
//   to the next cell (CompassStep, east and north each -1, 0 or 1); a heading between them, such as
//   NNE, has no lattice step, since its direction is irrational on the grid.
//
// The four-point rose is CompassRules' compass, which keeps its own table for the problems' hot
// loops; a test holds the two to the same turns and steps.
/// <summary>A compass rose of any number of points: turns, opposites and bearings, with names and lattice steps where they exist.</summary>
/// <typeparam name="TPoints">How many points the rose has, such as <see cref="ThirtyTwoPointRose"/>.</typeparam>
public static class CompassRose<TPoints>
    where TPoints : struct, ICompassPoints
{
    private const int MarinersPoints = 32;
    private const int LatticeDirections = 8;
    private const double DegreesPerTurn = 360;

    // Boxing the compass, clockwise from north.
    private static readonly string[] MarinersNames =
    [
        "N", "NbE", "NNE", "NEbN", "NE", "NEbE", "ENE", "EbN",
        "E", "EbS", "ESE", "SEbE", "SE", "SEbS", "SSE", "SbE",
        "S", "SbW", "SSW", "SWbS", "SW", "SWbW", "WSW", "WbS",
        "W", "WbN", "WNW", "NWbW", "NW", "NWbN", "NNW", "NbW",
    ];

    // The square lattice's eight directions, clockwise from north, as steps east and north.
    private static readonly CompassStep[] LatticeSteps =
    [
        CompassStep.From(GridStep.Up), CompassStep.From(GridStep.UpRight),
        CompassStep.From(GridStep.Right), CompassStep.From(GridStep.DownRight),
        CompassStep.From(GridStep.Down), CompassStep.From(GridStep.DownLeft),
        CompassStep.From(GridStep.Left), CompassStep.From(GridStep.UpLeft),
    ];

    /// <summary>Finds the point a turn reaches.</summary>
    /// <param name="point">The point turned from, from 0 below the rose's count.</param>
    /// <param name="clockwise">How many points to turn clockwise; negative turns anticlockwise.</param>
    /// <returns>The point reached, from 0 below the rose's count.</returns>
    public static int Turn(int point, int clockwise) =>
        (int)LeastResidue.Of((long)point + clockwise, TPoints.Count);

    /// <summary>Finds the point opposite a point, half a turn away.</summary>
    /// <param name="point">The point, from 0 below the rose's count.</param>
    /// <returns>The opposite point.</returns>
    /// <exception cref="InvalidOperationException">The rose has an odd number of points, so no point is opposite another.</exception>
    public static int Opposite(int point)
    {
        if (TPoints.Count % 2 != 0)
        {
            throw new InvalidOperationException("A rose of an odd number of points has no opposite points.");
        }

        return Turn(point, TPoints.Count / 2);
    }

    /// <summary>Finds a point's bearing: degrees clockwise from north.</summary>
    /// <param name="point">The point, from 0 below the rose's count.</param>
    /// <returns>360 times the point over the count, from 0 below 360.</returns>
    public static double DegreesOf(int point) => DegreesPerTurn * point / TPoints.Count;

    /// <summary>Finds a point's name, when the rose's points are named.</summary>
    /// <param name="point">The point, from 0 below the rose's count.</param>
    /// <param name="name">The mariner's name for the point, such as "NNE"; empty when the rose has no names.</param>
    /// <returns>Whether the rose's count divides 32, which names its points.</returns>
    public static bool TryNameOf(int point, out string name)
    {
        var named = MarinersPoints % TPoints.Count == 0;
        name = named ? MarinersNames[point * (MarinersPoints / TPoints.Count)] : string.Empty;
        return named;
    }

    /// <summary>Finds the lattice step along a point's heading, when it has one.</summary>
    /// <param name="point">The point, from 0 below the rose's count.</param>
    /// <param name="step">The step to the neighboring cell that way, east and north; default when there is none.</param>
    /// <returns>Whether the heading is a multiple of 45 degrees, one of the square lattice's eight directions.</returns>
    public static bool TryStepOf(int point, out CompassStep step)
    {
        var eighths = (long)point * LatticeDirections;
        var onLattice = eighths % TPoints.Count == 0;
        step = onLattice ? LatticeSteps[eighths / TPoints.Count] : default;
        return onLattice;
    }
}
