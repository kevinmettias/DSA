using System.Collections.Immutable;
using System.Globalization;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.Life;

// A Larger than Life rule (Evans, 1996): Life's rule over a neighborhood of any range. A cell counts the
// live cells within range r of it, in Moore's box or von Neumann's diamond, and itself too when the
// rule says so; a dead cell is born when the count lies in the birth interval, and a live cell
// survives when it lies in the survival interval. With more than two states the rule is
// Generations-style: a live cell that does not survive passes through the dying states 2 to C - 1, one
// a generation, and then is dead; a dying cell is not live, so it is not counted, and not dead, so it
// is not born. The rule is written as Golly writes it, Rr,Cc,Mm,Ss..s,Bb..b,Nn: Bosco's rule is
// R5,C0,M1,S34..58,B34..45,NM, where C0 and C2 both mean two states and M1 counts the cell itself. At
// range 1 on Moore's box without the middle it is every Life-like rule whose birth and survival counts
// each make an interval: Conway's Life is R1,C0,M0,S2..3,B3..3,NM. The box and the diamond are shapes
// in any number of dimensions, so a rule plays on Z^n for any n, the board saying how many: Bays's
// three-dimensional Life 4555, survival from 4 to 5 and birth at 5 among the cube's 26 neighbors, is
// R1,C0,M0,S4..5,B5..5,NM on a box of three axes. Golly's other neighborhoods (circular, cross,
// saltire, star, hash and weighted) are not offered, and are refused.
/// <summary>A Larger than Life rule: range, states, whether the cell counts itself, survival and birth intervals, and the neighborhood's shape.</summary>
public readonly record struct LargerThanLifeRule
{
    private const char Separator = ',';
    private const string IntervalMark = "..";
    private const int PartCount = 6;
    private const int TwoStates = 2;
    private const int Dead = 0;
    private const int Live = 1;
    private const int FirstDying = 2;
    private const string MalformedMessage =
        "A Larger than Life rule is Rr,Cc,Mm,Ss..s,Bb..b,Nn as Golly writes it: a range of at least 1, C 0 or at least 2, M 0 or 1, and N M or N.";

    private LargerThanLifeRule(int range, int states, bool countsMiddle, CountInterval survival, CountInterval birth, NeighborhoodShape shape)
    {
        Range = range;
        States = states;
        CountsMiddle = countsMiddle;
        Survival = survival;
        Birth = birth;
        Shape = shape;
    }

    /// <summary>Gets Bosco's rule, R5,C0,M1,S34..58,B34..45,NM, Larger than Life's best-known rule.</summary>
    public static LargerThanLifeRule BoscosRule { get; } = Parse("R5,C0,M1,S34..58,B34..45,NM");

    /// <summary>Gets how far away a cell may be and still count: at least 1.</summary>
    public int Range { get; }

    /// <summary>Gets how many states a cell has: dead, live, and the dying states between when more than two.</summary>
    public int States { get; }

    /// <summary>Gets whether a live cell counts itself among its live neighbors.</summary>
    public bool CountsMiddle { get; }

    /// <summary>Gets the counts at which a live cell stays alive.</summary>
    public CountInterval Survival { get; }

    /// <summary>Gets the counts at which a dead cell comes to life.</summary>
    public CountInterval Birth { get; }

    /// <summary>Gets the neighborhood's shape.</summary>
    public NeighborhoodShape Shape { get; }

    /// <summary>Reads a rule written as Golly writes it, such as R5,C0,M1,S34..58,B34..45,NM.</summary>
    /// <param name="rulestring">The rule: range, states, middle, survival, birth and shape, comma separated.</param>
    /// <returns>The rule.</returns>
    /// <exception cref="FormatException">The rulestring is not a Larger than Life rule this offers.</exception>
    public static LargerThanLifeRule Parse(string rulestring)
    {
        var parts = rulestring.Split(Separator);

        if (parts.Length != PartCount)
        {
            throw new FormatException(MalformedMessage);
        }

        var range = Number(parts[0], 'R');
        var states = Number(parts[1], 'C');
        var middle = Number(parts[2], 'M');
        var isRule = range >= 1 && states != 1 && middle <= 1;

        if (!isRule)
        {
            throw new FormatException(MalformedMessage);
        }

        return new LargerThanLifeRule(range, Math.Max(states, TwoStates), middle == 1, Interval(parts[3], 'S'), Interval(parts[4], 'B'), ShapeOf(parts[5]));
    }

    /// <summary>Says whether a state is live, the one state a neighbor is counted in.</summary>
    /// <param name="state">A cell's state.</param>
    /// <returns>Whether it is live.</returns>
    public static bool IsLive(int state) => state == Live;

    /// <summary>Lists the steps to every cell in the neighborhood in a number of dimensions, the cell itself left out.</summary>
    /// <param name="dimensions">How many axes the board has; at least one.</param>
    /// <returns>A new array of steps, in lexicographic order.</returns>
    public ImmutableArray<LatticeVector> Neighborhood(int dimensions) => Shape == NeighborhoodShape.Moore
        ? LatticeNeighborhoods.Moore(dimensions, Range)
        : LatticeNeighborhoods.VonNeumann(dimensions, Range);

    /// <summary>A cell's state in the next generation.</summary>
    /// <param name="state">Its state now: 0 dead, 1 live, 2 and on dying.</param>
    /// <param name="liveNeighbors">The live cells in its neighborhood, itself included when the rule counts the middle.</param>
    /// <returns>Its next state.</returns>
    public int Next(int state, int liveNeighbors) => state switch
    {
        Dead => Birth.Contains(liveNeighbors) ? Live : Dead,
        Live => Survival.Contains(liveNeighbors) ? Live : Faded,
        _ => state + 1 < States ? state + 1 : Dead,
    };

    /// <summary>Writes the rule as Golly writes it, two states as C0.</summary>
    /// <returns>The rulestring.</returns>
    public override string ToString() => string.Create(
        CultureInfo.InvariantCulture,
        $"R{Range},C{(States == TwoStates ? 0 : States)},M{(CountsMiddle ? 1 : 0)},S{Survival.Low}..{Survival.High},B{Birth.Low}..{Birth.High},N{(Shape == NeighborhoodShape.Moore ? 'M' : 'N')}");

    // What a live cell that fails to survive becomes: the first dying state, or dead with two states.
    private int Faded => States > TwoStates ? FirstDying : Dead;

    // A part's mark, then a count, such as R5.
    private static int Number(string part, char mark) =>
        part.Length > 1 && part[0] == mark ? Count(part.AsSpan(1)) : throw new FormatException(MalformedMessage);

    // A part's mark, then two counts joined by "..", such as S34..58.
    private static CountInterval Interval(string part, char mark)
    {
        string[] ends = part.Length > 1 && part[0] == mark ? part[1..].Split(IntervalMark) : [];

        return ends.Length == 2 ? new CountInterval(Count(ends[0]), Count(ends[1])) : throw new FormatException(MalformedMessage);
    }

    // Decimal digits and nothing else: no sign, no space.
    private static int Count(ReadOnlySpan<char> digits) =>
        int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var count) ? count : throw new FormatException(MalformedMessage);

    private static NeighborhoodShape ShapeOf(string part) => part switch
    {
        "NM" => NeighborhoodShape.Moore,
        "NN" => NeighborhoodShape.VonNeumann,
        _ => throw new FormatException(MalformedMessage),
    };
}
