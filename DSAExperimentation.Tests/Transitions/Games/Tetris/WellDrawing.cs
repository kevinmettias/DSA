using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Tests.Transitions.Games.Tetris;

// A well drawn as its rows, top first, # for a filled cell. It is built by locking single squares, which
// clears a row that is drawn full, so none may be.
internal static class WellDrawing
{
    private static readonly Polyform<GridStep, SquareCells> Square = Polyform<GridStep, SquareCells>.Of([new GridStep(0, 0)]);

    public static TetrisWell Of(params string[] rows)
    {
        var well = new TetrisWell(rows[0].Length, rows.Length);

        foreach (var (row, column) in Cells(rows))
        {
            well.Lock(Square, row, column);
        }

        return well;
    }

    private static IEnumerable<(int Row, int Column)> Cells(string[] rows) =>
        rows.SelectMany((line, row) => line.Select((cell, column) => (cell, row, column)))
            .Where(at => at.cell == '#')
            .Select(at => (at.row, at.column));
}
