using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// On an open board there are many shortest paths between two cells that differ only in the order of their steps. This graph
// keeps one of each such family, the path that goes up or down first and then across. A path that goes across may turn up
// or down only past a blocked cell, since otherwise it could have turned earlier.
//
// With so few ways on from a cell, most cells have one, and a straight run over them is a single edge. It ends at the first
// cell where the path may turn, or at the target. A run up or down ends at a cell from which a run across would find such a
// cell. So the vertices are the few cells beside the ends of walls, each with the step it was entered by.
/// <summary>The straight runs of a board, as a graph whose shortest paths are as short as the board's own.</summary>
/// <param name="grid">The board, whose cells are joined by the four orthogonal steps.</param>
/// <param name="target">The cell the paths lead to, where every run through it ends.</param>
public readonly struct JumpPoints(Grid grid, GridCell target) : IWeightedSuccessors<ArrivedCell, ListEdges<ArrivedCell, int>, int>
{
    /// <summary>The runs that go on from a cell, each with its length.</summary>
    /// <param name="vertex">The cell, and the step it was entered by.</param>
    /// <returns>At most four runs.</returns>
    public ListEdges<ArrivedCell, int> Successors(ArrivedCell vertex)
    {
        var runs = new List<(int Data, ArrivedCell Target)>(GridDirections.Orthogonal.Length);

        foreach (var step in GridDirections.Orthogonal)
        {
            if (MayGoOn(vertex, step) && TryRun(vertex.Cell, step, out var end, out var length))
            {
                runs.Add((length, new(end, step)));
            }
        }

        return new(runs);
    }

    private bool MayGoOn(ArrivedCell vertex, GridStep step)
    {
        if (vertex.By is not { } by || step == by)
        {
            return true;
        }

        return step != -by && (IsUpright(by) || MayTurn(vertex.Cell, by, step));
    }

    private bool TryRun(GridCell from, GridStep step, out GridCell end, out int length)
    {
        end = from;
        length = 0;

        while (true)
        {
            end = new(end.Row + step.DeltaRow, end.Col + step.DeltaCol);
            length++;

            if (!grid.IsPassable(end.Row, end.Col))
            {
                return false;
            }

            if (end == target || (IsUpright(step) ? RunsAcrossFrom(end) : MayTurn(end, step, GridStep.Up) || MayTurn(end, step, GridStep.Down)))
            {
                return true;
            }
        }
    }

    private bool RunsAcrossFrom(GridCell cell) => TryRun(cell, GridStep.Left, out _, out _) || TryRun(cell, GridStep.Right, out _, out _);

    // Going across, a turn is worth keeping where the cell to that side is open and the one before it was not.
    private bool MayTurn(GridCell cell, GridStep across, GridStep turn) =>
        grid.IsPassable(cell.Row + turn.DeltaRow, cell.Col) && !grid.IsPassable(cell.Row + turn.DeltaRow, cell.Col - across.DeltaCol);

    private static bool IsUpright(GridStep step) => step.DeltaCol == 0;
}
