using System.Runtime.InteropServices;
using DSAExperimentation.Relations.Constraints.ExactCovers;

namespace DSAExperimentation.Recursion.Backtracking;

// The state an exact cover search changes and restores: the rows chosen so far, and which columns they meet. A row
// fits while it meets none of them. The rows' columns are read from the problem once.
internal sealed class PartialCover<TVisitor>
    where TVisitor : struct, ICoverVisitor
{
    private readonly int[][] _columnsOf;
    private readonly bool[] _isMet;
    private readonly int _primaryColumnCount;
    private readonly List<int> _rows = [];

    // What is told of each cover found.
    internal TVisitor Visitor;

    internal ReadOnlySpan<int> Rows => CollectionsMarshal.AsSpan(_rows);

    private PartialCover(int[][] columnsOf, int primaryColumnCount, int columnCount, TVisitor visitor)
    {
        _columnsOf = columnsOf;
        _isMet = new bool[columnCount];
        _primaryColumnCount = primaryColumnCount;
        Visitor = visitor;
    }

    internal static PartialCover<TVisitor> Of<TProblem>(TProblem problem, TVisitor visitor)
        where TProblem : struct, IExactCoverProblem
    {
        var columnsOf = new int[problem.RowCount][];

        for (var row = 0; row < columnsOf.Length; row++)
        {
            columnsOf[row] = new int[problem.ColumnCountOf(row)];
            problem.WriteColumns(row, columnsOf[row]);
        }

        return new(columnsOf, problem.PrimaryColumnCount, problem.PrimaryColumnCount + problem.SecondaryColumnCount, visitor);
    }

    internal bool Fits(int row) => !_columnsOf[row].Any(column => _isMet[column]);

    internal void Choose(int row)
    {
        _rows.Add(row);
        Mark(row, isMet: true);
    }

    internal void Unchoose(int row)
    {
        _rows.RemoveAt(_rows.Count - 1);
        Mark(row, isMet: false);
    }

    // The rows that fit and meet the primary column fewest of them meet, the first such column on a tie. There are
    // none when every primary column is met, and none when some column can no longer be.
    internal IReadOnlyList<int> RowsForTheHardestColumn()
    {
        List<int>? fewest = null;

        for (var column = 0; column < _primaryColumnCount; column++)
        {
            if (_isMet[column])
            {
                continue;
            }

            var rows = Enumerable.Range(0, _columnsOf.Length).Where(row => _columnsOf[row].Contains(column) && Fits(row)).ToList();

            if (fewest is null || rows.Count < fewest.Count)
            {
                fewest = rows;
            }
        }

        return fewest ?? [];
    }

    internal bool IsCover => !_isMet.AsSpan(0, _primaryColumnCount).Contains(false);

    private void Mark(int row, bool isMet)
    {
        foreach (var column in _columnsOf[row])
        {
            _isMet[column] = isMet;
        }
    }
}
