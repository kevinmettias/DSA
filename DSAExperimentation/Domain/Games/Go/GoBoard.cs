using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.Go;

// A Go board as an immutable value: a side by side grid of points, numbered row by row, each empty or
// holding a stone, points joined to their four orthogonal neighbors (Mathematics/Lattices'
// GridRegion, bounded). A group is a largest set of same-colored stones joined through one another,
// and its liberties are the empty points next to any of them. Placing a stone or removing groups
// returns a new board, so a game can keep every position it has passed through, as positional
// superko asks. Two boards are equal when every point holds the same, which is what a position is
// under positional superko.
/// <summary>A Go board: stones on points, groups and their liberties, and area scoring.</summary>
public sealed class GoBoard : IEquatable<GoBoard>
{
    private readonly GridRegion _region;
    private readonly GoStone[] _points;

    /// <summary>Makes an empty board.</summary>
    /// <param name="side">The board's side, one or more; 19, 13 and 9 are the common ones.</param>
    public GoBoard(int side)
        : this(side, EmptyPoints(side))
    {
    }

    private GoBoard(int side, GoStone[] points)
    {
        _region = new GridRegion(side, side, wraps: false);
        _points = points;
    }

    /// <summary>The board's side.</summary>
    public int Side => _region.Rows;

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
        var color = _points[point];
        var group = new List<int> { point };
        var seen = new HashSet<int> { point };
        var neighbors = new List<int>(GridDirections.Orthogonal.Length);

        for (var index = 0; index < group.Count; index++)
        {
            neighbors.Clear();
            _region.AddNeighbors(group[index], GridDirections.Orthogonal, neighbors);

            foreach (var neighbor in neighbors)
            {
                if (_points[neighbor] == color && seen.Add(neighbor))
                {
                    group.Add(neighbor);
                }
            }
        }

        return group;
    }

    /// <summary>Counts the liberties of the group a stone belongs to.</summary>
    /// <param name="point">A point holding a stone.</param>
    /// <returns>How many empty points touch the group.</returns>
    public int LibertiesOf(int point)
    {
        var liberties = new HashSet<int>();
        var neighbors = new List<int>(GridDirections.Orthogonal.Length);

        foreach (var stone in GroupOf(point))
        {
            neighbors.Clear();
            _region.AddNeighbors(stone, GridDirections.Orthogonal, neighbors);
            liberties.UnionWith(neighbors.Where(neighbor => _points[neighbor] == GoStone.Empty));
        }

        return liberties.Count;
    }

    /// <summary>Removes every group of a color that has no liberty.</summary>
    /// <param name="color">The color whose dead groups leave the board.</param>
    /// <returns>A new board without them; this board itself when none has died.</returns>
    public GoBoard WithoutDeadGroups(GoStone color)
    {
        var dead = new HashSet<int>();

        for (var point = 0; point < PointCount; point++)
        {
            var inAGroupNotYetJudged = _points[point] == color && !dead.Contains(point);

            if (inAGroupNotYetJudged && LibertiesOf(point) == 0)
            {
                dead.UnionWith(GroupOf(point));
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

    // The empty points each color alone reaches, region by region.
    private (int Black, int White) Territory()
    {
        var black = 0;
        var white = 0;
        var counted = new bool[PointCount];

        for (var point = 0; point < PointCount; point++)
        {
            if (_points[point] != GoStone.Empty || counted[point])
            {
                continue;
            }

            var (size, borders) = EmptyRegion(point, counted);
            black += borders == GoStone.Black ? size : 0;
            white += borders == GoStone.White ? size : 0;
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

    // The empty region through a point, marked counted, and the one color it borders: Black or
    // White when it touches only that color, Empty when it touches both or neither.
    private (int Size, GoStone Borders) EmptyRegion(int start, bool[] counted)
    {
        var region = new List<int> { start };
        var neighbors = new List<int>(GridDirections.Orthogonal.Length);
        var touchesBlack = false;
        var touchesWhite = false;
        counted[start] = true;

        for (var index = 0; index < region.Count; index++)
        {
            neighbors.Clear();
            _region.AddNeighbors(region[index], GridDirections.Orthogonal, neighbors);

            foreach (var neighbor in neighbors)
            {
                touchesBlack |= _points[neighbor] == GoStone.Black;
                touchesWhite |= _points[neighbor] == GoStone.White;

                if (_points[neighbor] == GoStone.Empty && !counted[neighbor])
                {
                    counted[neighbor] = true;
                    region.Add(neighbor);
                }
            }
        }

        var borders = (touchesBlack, touchesWhite) switch
        {
            (true, false) => GoStone.Black,
            (false, true) => GoStone.White,
            _ => GoStone.Empty,
        };

        return (region.Count, borders);
    }
}
