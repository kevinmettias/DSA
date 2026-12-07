using System.Numerics;
using DSAExperimentation.Algorithms.NumberTheory;
using DSAExperimentation.Domain.Games.Minesweeper;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Minesweeper;

// What a Minesweeper player can know: every hidden cell a revealed number touches (the frontier) is
// tried as a mine and as safe by backtracking, a placement kept only while no number can still be
// exceeded or left short, and each complete placement counted by how many mines it holds and where.
// From the numbers alone, a cell is a certain mine when every placement hides a mine there and safe
// when none does; a hidden cell no number touches stays undetermined. With the board's mine total
// too, a placement of k mines leaves the rest to the untouched cells, which take them in
// C(untouched, total - k) ways, so the layouts of the whole board are counted exactly, and each cell's
// share of them, which decides untouched cells as well (none left, or all of them mines) and weighs
// every cell's chance (MineLayouts). This is exact, and exponential in the frontier at worst: deciding
// whether numbers can be satisfied at all is NP-complete (Kaye, 2000), so no shortcut is exact in
// general. Independent parts of the frontier are searched together, not apart.
/// <summary>Finds which hidden cells a Minesweeper board's revealed numbers prove safe or mined, and with its mine total counts every layout, by backtracking over the frontier.</summary>
public static class MinesweeperInference
{
    /// <summary>Finds what the revealed numbers prove about every cell.</summary>
    /// <param name="board">The board's rules.</param>
    /// <param name="revealed">Which cells are revealed, numbered row by row; a revealed cell is safe.</param>
    /// <param name="clues">Each revealed cell's number, the mines among its neighbors; read only where revealed.</param>
    /// <param name="certainty">What is proven about each cell; every cell undetermined when the numbers allow no placement.</param>
    /// <returns>Whether some placement of mines agrees with every revealed number.</returns>
    public static bool TryInfer(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues, out CellCertainty[] certainty)
    {
        var search = new FrontierSearch(board, revealed, clues);
        var consistent = search.Run();
        certainty = new CellCertainty[board.Region.CellCount];

        // An array starts undetermined, which is what numbers that cannot all hold leave every cell.
        for (var cell = 0; consistent && cell < certainty.Length; cell++)
        {
            certainty[cell] = revealed[cell] ? CellCertainty.Safe : search.Certainty(cell);
        }

        return consistent;
    }

    /// <summary>Finds what the revealed numbers and the board's mine total prove about every cell.</summary>
    /// <param name="board">The board's rules.</param>
    /// <param name="revealed">Which cells are revealed, numbered row by row; a revealed cell is safe.</param>
    /// <param name="clues">Each revealed cell's number, the mines among its neighbors; read only where revealed.</param>
    /// <param name="mines">How many mines the board hides in all.</param>
    /// <param name="certainty">What is proven about each cell; every cell undetermined when no layout agrees.</param>
    /// <returns>Whether some layout of that many mines agrees with every revealed number.</returns>
    public static bool TryInfer(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues, int mines, out CellCertainty[] certainty)
    {
        var consistent = TryCount(board, revealed, clues, mines, out var layouts);
        certainty = [.. Enumerable.Range(0, board.Region.CellCount).Select(layouts.Certainty)];
        return consistent;
    }

    /// <summary>Counts every layout of the board's mines that agrees with the revealed numbers, and how many hide a mine on each cell.</summary>
    /// <param name="board">The board's rules.</param>
    /// <param name="revealed">Which cells are revealed, numbered row by row; a revealed cell is safe.</param>
    /// <param name="clues">Each revealed cell's number, the mines among its neighbors; read only where revealed.</param>
    /// <param name="mines">How many mines the board hides in all.</param>
    /// <param name="layouts">The layouts, counted in all and per cell; a count of zero when none agrees.</param>
    /// <returns>Whether some layout of that many mines agrees with every revealed number.</returns>
    public static bool TryCount(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues, int mines, out MineLayouts layouts)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mines);

        var search = new FrontierSearch(board, revealed, clues);
        search.Run();
        layouts = search.Layouts(revealed, mines);
        return !layouts.Count.IsZero;
    }

    // The backtracking state: the frontier in order, each number's constraint, and the complete
    // placements counted by how many mines they hold, in all and with each frontier cell mined.
    private sealed class FrontierSearch
    {
        private readonly List<int> _frontier = [];
        private readonly Dictionary<int, int> _frontierIndex = [];
        private readonly List<Constraint> _constraints = [];
        private readonly List<int>[] _constraintsOf;
        private readonly bool[] _assignment;
        private readonly PlacementCounts _counts;

        public FrontierSearch(MinesweeperBoard board, ReadOnlySpan<bool> revealed, ReadOnlySpan<int> clues)
        {
            var neighbors = new List<int>(board.Neighborhood.Length);

            for (var cell = 0; cell < board.Region.CellCount; cell++)
            {
                if (!revealed[cell])
                {
                    continue;
                }

                neighbors.Clear();
                board.Region.AddNeighbors(cell, board.Neighborhood, neighbors);
                var hidden = new List<int>(neighbors.Count);

                foreach (var neighbor in neighbors)
                {
                    if (!revealed[neighbor])
                    {
                        hidden.Add(IndexOf(neighbor));
                    }
                }

                _constraints.Add(new Constraint([.. hidden], clues[cell]));
            }

            _constraintsOf = [.. _frontier.Select(_ => new List<int>())];

            for (var constraint = 0; constraint < _constraints.Count; constraint++)
            {
                foreach (var member in _constraints[constraint].Members.Distinct())
                {
                    _constraintsOf[member].Add(constraint);
                }
            }

            _assignment = new bool[_frontier.Count];
            _counts = new PlacementCounts(_frontier.Count);
        }

        public bool Run() => _constraints.All(IsSatisfiable) && Place(0);

        // A cell off the frontier is touched by no number, so the numbers alone prove nothing about it.
        public CellCertainty Certainty(int cell)
        {
            if (!_frontierIndex.TryGetValue(cell, out var index))
            {
                return CellCertainty.Undetermined;
            }

            var mined = _counts.Mining(index);
            return (mined, _counts.All - mined) switch
            {
                (0, _) => CellCertainty.Safe,
                (_, 0) => CellCertainty.Mine,
                _ => CellCertainty.Undetermined,
            };
        }

        // The whole board's layouts of the given total: each placement of k mines on the frontier
        // completed by putting the other total - k on the untouched cells, C(untouched, total - k)
        // ways, of which C(untouched - 1, total - k - 1) put one on a given untouched cell.
        public MineLayouts Layouts(ReadOnlySpan<bool> revealed, int mines)
        {
            var untouched = revealed.Count(false) - _frontier.Count;
            var completions = BinomialRow.Exact(untouched);
            BigInteger[] completionsWithOne = untouched == 0 ? [] : BinomialRow.Exact(untouched - 1);
            var count = BigInteger.Zero;
            var untouchedWithMine = BigInteger.Zero;

            for (var placed = 0; placed <= _frontier.Count; placed++)
            {
                count += _counts.Holding(placed) * Ways(completions, mines - placed);
                untouchedWithMine += _counts.Holding(placed) * Ways(completionsWithOne, mines - placed - 1);
            }

            var withMine = new BigInteger[revealed.Length];

            for (var cell = 0; cell < withMine.Length; cell++)
            {
                withMine[cell] = revealed[cell] ? BigInteger.Zero
                    : _frontierIndex.TryGetValue(cell, out var index) ? FrontierWithMine(index, completions, mines)
                    : untouchedWithMine;
            }

            return new MineLayouts(count, withMine);
        }

        // C(n, chosen) read from row n, zero for a choice the row does not hold: fewer than none, or
        // more than the cells.
        private static BigInteger Ways(BigInteger[] row, int chosen) => (uint)chosen < (uint)row.Length ? row[chosen] : BigInteger.Zero;

        private BigInteger FrontierWithMine(int index, BigInteger[] completions, int mines)
        {
            var withMine = BigInteger.Zero;

            for (var placed = 0; placed <= _frontier.Count; placed++)
            {
                withMine += _counts.HoldingAndMining(placed, index) * Ways(completions, mines - placed);
            }

            return withMine;
        }

        // Tries both values for the next frontier cell; returns whether any complete placement followed.
        private bool Place(int index)
        {
            if (index == _frontier.Count)
            {
                _counts.Add(_assignment);
                return true;
            }

            var found = false;

            foreach (var mine in (ReadOnlySpan<bool>)[true, false])
            {
                _assignment[index] = mine;

                if (_constraintsOf[index].All(constraint => IsStillSatisfiable(constraint, index)))
                {
                    found |= Place(index + 1);
                }
            }

            return found;
        }

        // With the frontier placed up to and including assigned, the number can still be met: the
        // mines placed do not exceed it, and the members still open could make up the rest.
        private bool IsStillSatisfiable(int constraint, int assigned)
        {
            var (members, clue) = _constraints[constraint];
            var placed = members.Count(member => member <= assigned && _assignment[member]);
            var open = members.Count(member => member > assigned);
            return placed <= clue && placed + open >= clue;
        }

        private static bool IsSatisfiable(Constraint constraint) => constraint.Clue <= constraint.Members.Length;

        private int IndexOf(int cell)
        {
            if (!_frontierIndex.TryGetValue(cell, out var index))
            {
                index = _frontier.Count;
                _frontier.Add(cell);
                _frontierIndex[cell] = index;
            }

            return index;
        }

        // A revealed number: its hidden neighbors' frontier indexes, a neighbor reached twice listed
        // twice, and how many mines they hide.
        private readonly record struct Constraint(int[] Members, int Clue);
    }

    // The complete placements on a frontier, counted by how many mines each holds: in all, and with
    // each frontier cell mined.
    private sealed class PlacementCounts(int frontier)
    {
        // _holding[k]: placements of k mines; _holdingAndMining[i][k]: those of them mining cell i.
        private readonly long[] _holding = new long[frontier + 1];
        private readonly long[][] _holdingAndMining = [.. Enumerable.Range(0, frontier).Select(_ => new long[frontier + 1])];

        public long All => _holding.Sum();

        public long Holding(int mines) => _holding[mines];

        public long HoldingAndMining(int mines, int index) => _holdingAndMining[index][mines];

        public long Mining(int index) => _holdingAndMining[index].Sum();

        public void Add(bool[] assignment)
        {
            var mines = assignment.AsSpan().Count(true);
            _holding[mines]++;

            for (var index = 0; index < assignment.Length; index++)
            {
                if (assignment[index])
                {
                    _holdingAndMining[index][mines]++;
                }
            }
        }
    }
}
