using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.DataStructures.Associative.Spatial;

// The bucketed range counter (program S; the hashing arm of IPointRectangleCounts): the plane cut into square cells
// of a fixed side, each nonempty cell's points kept in a dictionary under its cell - a rectangle's count adds the
// cells it covers whole and checks the points of the cells on its border. Its cost is the cells the rectangle
// touches, or the nonempty cells when those are fewer, so the cell side trades the border's points against the
// interior's cells.
/// <summary>Points bucketed into square cells, a rectangle's count read from the cells it covers.</summary>
public sealed class GridBuckets : IPointRectangleCounts
{
    private readonly int _cellSide;
    private readonly Dictionary<(int Column, int Row), List<(int X, int Y)>> _cells = [];

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Builds an empty grid of cells of a side.</summary>
    /// <param name="cellSide">The cells' side, at least one.</param>
    public GridBuckets(int cellSide)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(cellSide, 1);
        _cellSide = cellSide;
    }

    /// <inheritdoc/>
    public void Add(int x, int y)
    {
        var cell = (CellOf(x), CellOf(y));

        if (!_cells.TryGetValue(cell, out var points))
        {
            points = [];
            _cells[cell] = points;
        }

        points.Add((x, y));
        Count++;
    }

    /// <inheritdoc/>
    public int CountIn(int minX, int minY, int maxX, int maxY)
    {
        var box = new AxisBox(minX, minY, maxX, maxY);

        if (box.IsEmpty)
        {
            return 0;
        }

        var touched = ((long)CellOf(maxX) - CellOf(minX) + 1) * ((long)CellOf(maxY) - CellOf(minY) + 1);

        if (touched > _cells.Count)
        {
            return _cells.Sum(cell => CountInCell(box, cell.Key, cell.Value));
        }

        return CountInTouchedCells(box);
    }

    // Each cell the box touches, in turn.
    private int CountInTouchedCells(AxisBox box)
    {
        var total = 0;

        for (var column = CellOf(box.MinX); column <= CellOf(box.MaxX); column++)
        {
            for (var row = CellOf(box.MinY); row <= CellOf(box.MaxY); row++)
            {
                if (_cells.TryGetValue((column, row), out var points))
                {
                    total += CountInCell(box, (column, row), points);
                }
            }
        }

        return total;
    }

    // A cell inside the box counts whole; one on its border counts its points inside.
    private int CountInCell(AxisBox box, (int Column, int Row) cell, List<(int X, int Y)> points)
    {
        var cellBox = new AxisBox(cell.Column * _cellSide, cell.Row * _cellSide, ((cell.Column + 1) * _cellSide) - 1, ((cell.Row + 1) * _cellSide) - 1);

        if (box.Contains(cellBox))
        {
            return points.Count;
        }

        return points.Count(point => box.Contains(point.X, point.Y));
    }

    // The cell a coordinate falls in, rounding toward negative infinity so cells tile the negative half too.
    private int CellOf(int coordinate)
    {
        var cell = coordinate / _cellSide;

        if (coordinate % _cellSide < 0)
        {
            cell--;
        }

        return cell;
    }
}
