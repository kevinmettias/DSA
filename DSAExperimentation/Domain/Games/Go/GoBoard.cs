using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Grids;

namespace DSAExperimentation.Domain.Games.Go;

// A Go board as an immutable value: a side by side grid of points, numbered row by row, each empty or
// holding a stone, points joined to their four orthogonal neighbors on a bounded board. A group is a
// largest set of same-colored stones joined through one another, and its liberties are the empty
// points next to any of them. Placing a stone or removing groups returns a new board, so a game can
// keep every position it has passed through, as positional superko asks. Two boards are equal when
// every point holds the same, which is what a position is under positional superko.
//
// Every search here is a walk the graph library already makes (the review of cc92615f, finding 10,
// where the board had flood fills of its own). The points holding one color - Black, White or empty -
// are a Grid whose open cells are exactly those points (Grid.Where), made once per color since the
// board never changes: a group is a component of a stone color's grid, an empty region one of the
// empty grid's, and Reduce.Graph and ConnectedComponents.ReduceEach walk them. What a walk folds in
// about the other colors is read off their grids too: a stone's liberties are its open neighbors on
// the empty grid, and the colors an empty region borders are whether its points have open neighbors
// on either stone grid.
/// <summary>A Go board: stones on points, groups and their liberties, and area scoring.</summary>
public sealed class GoBoard : IEquatable<GoBoard>
{
    // Empty, Black and White: what a point can hold, and so how many color grids there are.
    private const int ColorCount = 3;

    private readonly GoStone[] _points;

    // Each color's grid, by GoStone's value, made the first time a walk needs it.
    private readonly Grid?[] _colorGrids = new Grid?[ColorCount];

    /// <summary>Makes an empty board.</summary>
    /// <param name="side">The board's side, one or more; 19, 13 and 9 are the common ones.</param>
    public GoBoard(int side)
        : this(side, EmptyPoints(side))
    {
    }

    private GoBoard(int side, GoStone[] points)
    {
        Side = side;
        _points = points;
    }

    /// <summary>The board's side.</summary>
    public int Side { get; }

    /// <summary>How many points the board has: the side squared.</summary>
    public int PointCount => _points.Length;

    /// <summary>Reads a point.</summary>
    /// <param name="point">The point, numbered row by row.</param>
    /// <returns>What the point holds.</returns>
    public GoStone StoneAt(int point) => _points[point];

    /// <summary>Puts a stone on a point, or empties it.</summary>
    /// <param name="point">The point.</param>
    /// <param name="stone">What the point holds afterwards.</param>
    /// <returns>A new board, the same but for that point.</returns>
    public GoBoard With(int point, GoStone stone)
    {
        var points = (GoStone[])_points.Clone();
        points[point] = stone;
        return new GoBoard(Side, points);
    }

    /// <summary>Finds the group a stone belongs to.</summary>
    /// <param name="point">A point holding a stone.</param>
    /// <returns>Every point of the stone's group, the stone's first.</returns>
    public List<int> GroupOf(int point)
    {
        var successors = ColorSuccessors(_points[point]);
        var collected = new PointCollector(Side, []);

        return Reduce.Graph<
            GridSuccessors, GridVertices, GridCell, CellChildren, NaturalChildOrder<GridCell, CellChildren>, CellChildren,
            BreadthFirstReduceOrder<GridCell>, CollectPoints, PointCollector>(
            successors, new GridVertices(ColorGrid(_points[point])), CellOf(point), collected).Points;
    }

    /// <summary>Counts the liberties of the group a stone belongs to.</summary>
    /// <param name="point">A point holding a stone.</param>
    /// <returns>How many empty points touch the group.</returns>
    public int LibertiesOf(int point)
    {
        var empty = ColorSuccessors(GoStone.Empty);
        var liberties = new HashSet<GridCell>();

        foreach (var stone in GroupOf(point))
        {
            var open = empty.Successors(CellOf(stone));

            for (var index = 0; index < open.Count; index++)
            {
                liberties.Add(open.Get(index));
            }
        }

        return liberties.Count;
    }

    /// <summary>Removes every group of a color that has no liberty.</summary>
    /// <param name="color">The color whose dead groups leave the board.</param>
    /// <returns>A new board without them; this board itself when none has died.</returns>
    public GoBoard WithoutDeadGroups(GoStone color)
    {
        var groups = ConnectedComponents.ReduceEach<
            GridSuccessors, GridVertices, GridCell, CellChildren, BreadthFirstReduceOrder<GridCell>, JudgeLiberty, GroupLiberty>(
            ColorSuccessors(color), new GridVertices(ColorGrid(color)), new GroupLiberty(ColorSuccessors(GoStone.Empty), null, false));
        var dead = new List<int>();

        foreach (var group in groups)
        {
            if (!group.HasLiberty)
            {
                dead.AddRange(GroupOf(PointOf(group.First!.Value)));
            }
        }

        if (dead.Count == 0)
        {
            return this;
        }

        var points = (GoStone[])_points.Clone();

        foreach (var point in dead)
        {
            points[point] = GoStone.Empty;
        }

        return new GoBoard(Side, points);
    }

    /// <summary>Scores the board by area: each color's stones, and the empty points that reach only that color.</summary>
    /// <returns>Black's and White's areas; an empty region touching both colors, or neither, counts for no one.</returns>
    public (int Black, int White) AreaScore()
    {
        var (blackTerritory, whiteTerritory) = Territory();

        return (
            _points.Count(point => point == GoStone.Black) + blackTerritory,
            _points.Count(point => point == GoStone.White) + whiteTerritory);
    }

    // The empty points each color alone reaches, region by region: each empty region's size and the
    // stone colors it borders, a region of the empty grid reduced at a time.
    private (int Black, int White) Territory()
    {
        var regions = ConnectedComponents.ReduceEach<
            GridSuccessors, GridVertices, GridCell, CellChildren, BreadthFirstReduceOrder<GridCell>, MeasureRegion, EmptyRegion>(
            ColorSuccessors(GoStone.Empty), new GridVertices(ColorGrid(GoStone.Empty)),
            new EmptyRegion(ColorSuccessors(GoStone.Black), ColorSuccessors(GoStone.White), 0, false, false));
        var black = 0;
        var white = 0;

        foreach (var region in regions)
        {
            black += region.TouchesBlack && !region.TouchesWhite ? region.Size : 0;
            white += region.TouchesWhite && !region.TouchesBlack ? region.Size : 0;
        }

        return (black, white);
    }

    /// <inheritdoc/>
    public bool Equals(GoBoard? other) => other is not null && _points.AsSpan().SequenceEqual(other._points);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as GoBoard);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var point in _points)
        {
            hash.Add(point);
        }

        return hash.ToHashCode();
    }

    private static GoStone[] EmptyPoints(int side)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(side);
        return new GoStone[side * side];
    }

    // The grid whose open cells are the points holding a color.
    private Grid ColorGrid(GoStone color) =>
        _colorGrids[(int)color] ??= Grid.Where(new GridSize(Side, Side), new HoldsColor(_points, Side, color));

    private GridSuccessors ColorSuccessors(GoStone color) => new(ColorGrid(color));

    private GridCell CellOf(int point) => new(point / Side, point % Side);

    private int PointOf(GridCell cell) => (cell.Row * Side) + cell.Col;

    // Opens the points holding one color.
    private readonly struct HoldsColor(GoStone[] points, int side, GoStone color) : IGridCellFilter
    {
        public bool CanEnter(int row, int col) => points[(row * side) + col] == color;
    }

    // The points a walk reaches, in the order it reaches them.
    private readonly record struct PointCollector(int Side, List<int> Points);

    private readonly struct CollectPoints : IReduceAlgebra<GridCell, PointCollector>
    {
        public static PointCollector Seed => new(0, []);

        public static PointCollector Enter(PointCollector state, GridCell node, int depth)
        {
            state.Points.Add((node.Row * state.Side) + node.Col);
            return state;
        }
    }

    // A group's first stone and whether any of its stones has an empty neighbor: a value, so each group
    // reduced from the seed keeps its own.
    private readonly record struct GroupLiberty(GridSuccessors Empty, GridCell? First, bool HasLiberty);

    private readonly struct JudgeLiberty : IReduceAlgebra<GridCell, GroupLiberty>
    {
        public static GroupLiberty Seed => default;

        public static GroupLiberty Enter(GroupLiberty state, GridCell node, int depth) =>
            state with { First = state.First ?? node, HasLiberty = state.HasLiberty || state.Empty.Successors(node).Count > 0 };
    }

    // An empty region's size and whether it touches each stone color: a value, so each region reduced
    // from the seed keeps its own.
    private readonly record struct EmptyRegion(GridSuccessors Black, GridSuccessors White, int Size, bool TouchesBlack, bool TouchesWhite);

    private readonly struct MeasureRegion : IReduceAlgebra<GridCell, EmptyRegion>
    {
        public static EmptyRegion Seed => default;

        public static EmptyRegion Enter(EmptyRegion state, GridCell node, int depth) =>
            state with
            {
                Size = state.Size + 1,
                TouchesBlack = state.TouchesBlack || state.Black.Successors(node).Count > 0,
                TouchesWhite = state.TouchesWhite || state.White.Successors(node).Count > 0,
            };
    }
}
