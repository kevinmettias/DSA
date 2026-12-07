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
// every cell's chance (MineLayouts). The frontier falls into parts no number joins, and each part is
// searched alone and its placements counted by the mines they hold; the parts' placements combine
// freely, so the whole frontier's counts are the parts' convolved, and a cell's counts are its part's
// convolved with the others'. A board of many separate clusters costs the sum of their searches, not
// the product. This is exact, and exponential in the largest part at worst: deciding whether numbers
// can be satisfied at all is NP-complete (Kaye, 2000), so no shortcut is exact in general.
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

    // The backtracking state: the frontier in order, each number's constraint, the frontier's parts,
    // and the complete placements counted by how many mines they hold, in all and with each cell mined.
    private sealed class FrontierSearch
    {
        private readonly List<int> _frontier = [];
        private readonly Dictionary<int, int> _frontierIndex = [];
        private readonly List<Constraint> _constraints = [];
        private readonly List<int>[] _constraintsOf;
        private readonly bool[] _assignment;
        private readonly List<int[]> _parts;
        private FrontierCounts _counts;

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
            _parts = Parts();
            _counts = FrontierCounts.None(_frontier.Count);
        }

        // Searches each part alone, then combines their counts; false, every count zero, when the
        // numbers allow no placement.
        public bool Run()
        {
            if (!_constraints.All(IsSatisfiable))
            {
                return false;
            }

            var counts = new List<PartCounts>(_parts.Count);

            foreach (var part in _parts)
            {
                var partCounts = new PartCounts(part);
                Place(part, 0, partCounts);

                if (partCounts.IsEmpty)
                {
                    return false;
                }

                counts.Add(partCounts);
            }

            _counts = FrontierCounts.Combine(counts, _frontier.Count);
            return true;
        }

        // A cell off the frontier is touched by no number, so the numbers alone prove nothing about it.
        public CellCertainty Certainty(int cell)
        {
            if (!_frontierIndex.TryGetValue(cell, out var index))
            {
                return CellCertainty.Undetermined;
            }

            var mined = _counts.Mining(index);
            return mined.IsZero ? CellCertainty.Safe
                : mined == _counts.All ? CellCertainty.Mine
                : CellCertainty.Undetermined;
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

        // The frontier's parts: the cells joined through the numbers that touch them, each part's
        // indexes rising, by breadth-first search.
        private List<int[]> Parts()
        {
            var part = new int[_frontier.Count];
            Array.Fill(part, -1);
            var parts = new List<int[]>();

            for (var start = 0; start < _frontier.Count; start++)
            {
                if (part[start] >= 0)
                {
                    continue;
                }

                var members = new List<int> { start };
                part[start] = parts.Count;

                for (var next = 0; next < members.Count; next++)
                {
                    foreach (var neighbor in _constraintsOf[members[next]].SelectMany(constraint => _constraints[constraint].Members))
                    {
                        if (part[neighbor] < 0)
                        {
                            part[neighbor] = parts.Count;
                            members.Add(neighbor);
                        }
                    }
                }

                members.Sort();
                parts.Add([.. members]);
            }

            return parts;
        }

        // Tries both values for the part's next cell, in rising order, counting each complete
        // placement of the part.
        private void Place(int[] part, int position, PartCounts counts)
        {
            if (position == part.Length)
            {
                counts.Add(_assignment);
                return;
            }

            var index = part[position];

            foreach (var mine in (ReadOnlySpan<bool>)[true, false])
            {
                _assignment[index] = mine;

                if (_constraintsOf[index].All(constraint => IsStillSatisfiable(constraint, index)))
                {
                    Place(part, position + 1, counts);
                }
            }
        }

        // With the part placed up to and including assigned, the number can still be met: the mines
        // placed do not exceed it, and the members still open could make up the rest. A number's
        // members all lie in one part, placed in rising order, so a member below assigned is placed.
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

    // One part's complete placements, counted by how many mines each holds: in all, and with each of
    // the part's cells mined.
    //
    // The counts are longs, widened to BigInteger only when combined, and stay exact in any run that
    // finishes: each count rises by one per placement the search visits, so passing long.MaxValue would
    // take some 9.2e18 visits of one part (the review of cc92615f asked that the bound be stated).
    private sealed class PartCounts(int[] part)
    {
        // _holding[k]: placements of k mines; _holdingAndMining[j][k]: those of them mining the part's j-th cell.
        private readonly long[] _holding = new long[part.Length + 1];
        private readonly long[][] _holdingAndMining = [.. part.Select(_ => new long[part.Length + 1])];

        public int[] Cells => part;

        public bool IsEmpty => _holding.All(count => count == 0);

        public BigInteger[] Holding => [.. _holding.Select(count => new BigInteger(count))];

        public BigInteger[] HoldingAndMining(int position) => [.. _holdingAndMining[position].Select(count => new BigInteger(count))];

        public void Add(bool[] assignment)
        {
            var mines = part.Count(cell => assignment[cell]);
            _holding[mines]++;

            for (var position = 0; position < part.Length; position++)
            {
                if (assignment[part[position]])
                {
                    _holdingAndMining[position][mines]++;
                }
            }
        }
    }

    // The whole frontier's placements, counted by how many mines each holds, in all and with each cell
    // mined: a part's placements go with any of the others', so the counts are the parts' convolved,
    // and a cell's are its part's convolved with every other part's, each part's neighbors on either
    // side convolved once, from the left and from the right.
    private sealed class FrontierCounts
    {
        private readonly BigInteger[] _holding;
        private readonly BigInteger[][] _holdingAndMining;

        private FrontierCounts(BigInteger[] holding, BigInteger[][] holdingAndMining)
        {
            _holding = holding;
            _holdingAndMining = holdingAndMining;
        }

        public BigInteger All => _holding.Aggregate(BigInteger.Zero, BigInteger.Add);

        public static FrontierCounts None(int frontier) =>
            new(new BigInteger[frontier + 1], [.. Enumerable.Range(0, frontier).Select(_ => new BigInteger[frontier + 1])]);

        public static FrontierCounts Combine(List<PartCounts> parts, int frontier)
        {
            var before = new BigInteger[parts.Count + 1][];
            var after = new BigInteger[parts.Count + 1][];
            before[0] = [BigInteger.One];
            after[parts.Count] = [BigInteger.One];

            for (var part = 0; part < parts.Count; part++)
            {
                before[part + 1] = Convolve(before[part], parts[part].Holding);
                after[parts.Count - part - 1] = Convolve(after[parts.Count - part], parts[parts.Count - part - 1].Holding);
            }

            var holdingAndMining = new BigInteger[frontier][];

            for (var part = 0; part < parts.Count; part++)
            {
                var others = Convolve(before[part], after[part + 1]);

                for (var position = 0; position < parts[part].Cells.Length; position++)
                {
                    holdingAndMining[parts[part].Cells[position]] = Convolve(others, parts[part].HoldingAndMining(position));
                }
            }

            return new FrontierCounts(before[parts.Count], holdingAndMining);
        }

        public BigInteger Holding(int mines) => _holding[mines];

        public BigInteger HoldingAndMining(int mines, int index) => _holdingAndMining[index][mines];

        public BigInteger Mining(int index) => _holdingAndMining[index].Aggregate(BigInteger.Zero, BigInteger.Add);

        // The counts of a sum of two independent choices: entry k adds left[i] right[k - i] over i.
        private static BigInteger[] Convolve(BigInteger[] left, BigInteger[] right)
        {
            var sum = new BigInteger[left.Length + right.Length - 1];

            for (var i = 0; i < left.Length; i++)
            {
                for (var j = 0; j < right.Length; j++)
                {
                    sum[i + j] += left[i] * right[j];
                }
            }

            return sum;
        }
    }
}
