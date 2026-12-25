using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// D* Lite: a walker heads for one target over a board whose cells turn out to be blocked or open on the way. The steps to
// the target are kept for the cells the walker has needed, and after a change only those that it makes wrong are worked out
// again.
//
// Every cell has two numbers: its steps as last settled, and what its neighbours' settled steps now say, one more than the
// least of them. A change makes the two differ at the cells beside it, and only a cell where they differ waits in the queue.
// Settling one may make its neighbours differ, and so the repair spreads as far as the change reaches and no farther.
//
// The queue is ordered as in A*, by steps to the target and the least that the walker could need to come here. Moving the
// walker would change every key. No key falls by more than the walker moved, so that much is added to the keys made after
// a move instead, and an old key that is now too small is seen when its cell comes up.
//
// It is not a caller of GraphSearch: it goes on from a cell when its number rises as well as when it falls, and it stops
// without having settled the rest.
/// <summary>The fewest steps to one target, kept up to date while cells are blocked and opened.</summary>
public sealed class RepairedGridDistances
{
    // More steps than any board has, and small enough that one more can be added.
    private const int Unreached = int.MaxValue / 2;

    private readonly bool[,] _isOpen;
    private readonly GridSize _size;
    private readonly GridCell _target;
    private readonly int[] _settled;
    private readonly int[] _expected;
    private readonly IndexedHeap<(long Whole, int ToTarget), MinHeapOrder<(long Whole, int ToTarget)>> _differing;
    private GridCell _walker;
    private long _moved;

    /// <summary>Starts from a board.</summary>
    /// <param name="isOpen">Which cells are open, copied.</param>
    /// <param name="target">The cell to measure to.</param>
    /// <exception cref="ArgumentOutOfRangeException">The target is not a cell of the board.</exception>
    public RepairedGridDistances(bool[,] isOpen, GridCell target)
    {
        ArgumentNullException.ThrowIfNull(isOpen);

        _isOpen = (bool[,])isOpen.Clone();
        _size = new(isOpen.GetLength(0), isOpen.GetLength(1));
        RequireCell(target);
        _target = _walker = target;
        _settled = new int[_size.Rows * _size.Cols];
        _expected = new int[_settled.Length];
        _differing = new(_settled.Length);
        Array.Fill(_settled, Unreached);
        Array.Fill(_expected, Unreached);
        Expect(target);
    }

    /// <summary>How many times a cell was settled, over every question so far: the work done.</summary>
    public int CellsSettled { get; private set; }

    /// <summary>Blocks a cell.</summary>
    /// <param name="cell">The cell.</param>
    /// <exception cref="ArgumentOutOfRangeException">It is not a cell of the board.</exception>
    public void Block(GridCell cell) => Change(cell, isOpen: false);

    /// <summary>Opens a cell.</summary>
    /// <param name="cell">The cell.</param>
    /// <exception cref="ArgumentOutOfRangeException">It is not a cell of the board.</exception>
    public void Open(GridCell cell) => Change(cell, isOpen: true);

    /// <summary>The fewest orthogonal steps from the walker's cell to the target.</summary>
    /// <param name="walker">Where the walker stands now.</param>
    /// <returns>The number of steps, or null when no path of open cells joins the two.</returns>
    /// <exception cref="ArgumentOutOfRangeException">It is not a cell of the board.</exception>
    public int? From(GridCell walker)
    {
        RequireCell(walker);
        _moved += Apart(walker, _walker);
        _walker = walker;

        while (_differing.TryPeek(out var next, out var key) && (key.CompareTo(KeyOf(walker)) < 0 || IsDiffering(IndexOf(walker))))
        {
            var cell = new GridCell(next / _size.Cols, next % _size.Cols);
            var current = KeyOf(cell);

            if (key.CompareTo(current) < 0)
            {
                _differing.Update(next, current);
                continue;
            }

            _differing.TryPop(out _, out _);

            // A cell whose two numbers came to agree while it waited has nothing to settle.
            if (IsDiffering(next))
            {
                Settle(cell);
            }
        }

        var steps = _expected[IndexOf(walker)];
        return steps < Unreached ? steps : null;
    }

    private void Change(GridCell cell, bool isOpen)
    {
        RequireCell(cell);

        if (_isOpen[cell.Row, cell.Col] != isOpen)
        {
            _isOpen[cell.Row, cell.Col] = isOpen;
            Expect(cell);
            ExpectBeside(cell);
        }
    }

    // A cell whose steps fell is settled at once. One whose steps rose is first settled as unreached, so that no neighbour goes
    // on counting on it, and comes back with what they then say.
    private void Settle(GridCell cell)
    {
        CellsSettled++;

        var index = IndexOf(cell);
        var isNearer = _expected[index] < _settled[index];
        _settled[index] = isNearer ? _expected[index] : Unreached;

        if (!isNearer)
        {
            Expect(cell);
        }

        ExpectBeside(cell);
    }

    private void ExpectBeside(GridCell cell)
    {
        foreach (var (rows, cols) in GridDirections.Orthogonal)
        {
            if (_size.HasCell(cell.Row + rows, cell.Col + cols))
            {
                Expect(new(cell.Row + rows, cell.Col + cols));
            }
        }
    }

    // Works out what the neighbours say of a cell, and queues it when that is not what is settled.
    private void Expect(GridCell cell)
    {
        var index = IndexOf(cell);
        _expected[index] = _isOpen[cell.Row, cell.Col] ? StepsFrom(cell) : Unreached;

        if (_differing.Contains(index))
        {
            _differing.Update(index, KeyOf(cell));
        }
        else if (IsDiffering(index))
        {
            _differing.Push(index, KeyOf(cell));
        }
    }

    private int StepsFrom(GridCell cell)
    {
        if (cell == _target)
        {
            return 0;
        }

        var steps = Unreached;

        foreach (var (rows, cols) in GridDirections.Orthogonal)
        {
            if (_size.HasCell(cell.Row + rows, cell.Col + cols))
            {
                steps = Math.Min(steps, _settled[IndexOf(new(cell.Row + rows, cell.Col + cols))] + 1);
            }
        }

        return steps;
    }

    private bool IsDiffering(int index) => _expected[index] != _settled[index];

    private int IndexOf(GridCell cell) => (cell.Row * _size.Cols) + cell.Col;

    private (long Whole, int ToTarget) KeyOf(GridCell cell)
    {
        var toTarget = Math.Min(_settled[IndexOf(cell)], _expected[IndexOf(cell)]);
        return (toTarget + Apart(cell, _walker) + _moved, toTarget);
    }

    private static int Apart(GridCell one, GridCell other) => Math.Abs(one.Row - other.Row) + Math.Abs(one.Col - other.Col);

    private void RequireCell(GridCell cell)
    {
        if (!_size.HasCell(cell.Row, cell.Col))
        {
            throw new ArgumentOutOfRangeException(nameof(cell), cell, message: null);
        }
    }
}
