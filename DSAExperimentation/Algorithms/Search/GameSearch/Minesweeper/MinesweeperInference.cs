using DSAExperimentation.Domain.Games.Minesweeper;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Minesweeper;

// What a Minesweeper player can be sure of: every hidden cell a revealed number touches (the frontier)
// is tried as a mine and as safe by backtracking, a placement kept only while no number can still be
// exceeded or left short, and a cell is a certain mine when every complete placement hides a mine
// there, safe when none does. This is exact, and exponential in the frontier at worst: deciding
// whether numbers can be satisfied at all is NP-complete (Kaye, 2000), so no shortcut is exact in
// general. The total number of mines is not used, so a hidden cell no number touches stays
// undetermined; counting the mines left would decide some of them, and is outside this.
/// <summary>Finds which hidden cells a Minesweeper board's revealed numbers prove safe or mined, by backtracking over the frontier.</summary>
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

    // The backtracking state: the frontier in order, each number's constraint, and for each frontier
    // cell whether some complete placement hid a mine there and whether some left it safe.
    private sealed class FrontierSearch
    {
        private readonly List<int> _frontier = [];
        private readonly Dictionary<int, int> _frontierIndex = [];
        private readonly List<Constraint> _constraints = [];
        private readonly List<int>[] _constraintsOf;
        private readonly bool[] _assignment;
        private readonly bool[] _seenMine;
        private readonly bool[] _seenSafe;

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
            _seenMine = new bool[_frontier.Count];
            _seenSafe = new bool[_frontier.Count];
        }

        public bool Run() => _constraints.All(IsSatisfiable) && Place(0);

        // A cell off the frontier is touched by no number, so nothing is proven about it.
        public CellCertainty Certainty(int cell)
        {
            if (!_frontierIndex.TryGetValue(cell, out var index))
            {
                return CellCertainty.Undetermined;
            }

            return (_seenMine[index], _seenSafe[index]) switch
            {
                (false, _) => CellCertainty.Safe,
                (true, false) => CellCertainty.Mine,
                _ => CellCertainty.Undetermined,
            };
        }

        // Tries both values for the next frontier cell; returns whether any complete placement followed.
        private bool Place(int index)
        {
            if (index == _frontier.Count)
            {
                Record();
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

        private void Record()
        {
            for (var index = 0; index < _assignment.Length; index++)
            {
                _seenMine[index] |= _assignment[index];
                _seenSafe[index] |= !_assignment[index];
            }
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
}
