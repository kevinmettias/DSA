namespace DSAExperimentation.Algorithms.Graphs.Cuts;

// Fiduccia and Mattheyses move one cell at a time across the cut. The gain of a cell is the number of nets its move
// would uncut less the number it would cut, and it changes only when a net of the cell gets its first or last cell on a
// side, or one more or one fewer than that. So over a whole pass, in which every cell moves once, the gains change at
// most a few times for each pin, and with cells of one size kept in lists by gain a pass takes time in proportion to the
// pins. A pass goes on through bad moves and then keeps its best moment, which is how it leaves a hollow that no single
// move leads out of. Moves stay within the balance, unless it is too narrow for the largest cell to move at all; then
// they may leave it on the way, but a moment out of balance is not kept.
/// <summary>Splits the cells of a hypergraph into two sides that few nets cross.</summary>
public static class HypergraphBisection
{
    /// <summary>The number of nets with cells on both sides.</summary>
    /// <param name="nets">The cells of each net.</param>
    /// <param name="isSecond">Whether each cell is on the second side.</param>
    /// <returns>The size of the cut.</returns>
    public static int CutSize(IReadOnlyList<int[]> nets, bool[] isSecond)
    {
        ArgumentNullException.ThrowIfNull(nets);
        ArgumentNullException.ThrowIfNull(isSecond);
        return nets.Count(net => net.Any(cell => isSecond[cell]) && net.Any(cell => !isSecond[cell]));
    }

    /// <summary>Improves a split until a whole pass finds nothing better.</summary>
    /// <param name="sizes">The size of each cell.</param>
    /// <param name="nets">The cells of each net, without repeats.</param>
    /// <param name="start">Whether each cell starts on the second side; the split must be in balance.</param>
    /// <param name="least">The least total size of the second side.</param>
    /// <param name="most">The greatest total size of the second side.</param>
    /// <param name="pinned">The cells that must stay where they start, if any.</param>
    /// <returns>Whether each cell is on the second side.</returns>
    public static bool[] FiducciaMattheyses(
        IReadOnlyList<int> sizes, IReadOnlyList<int[]> nets, IReadOnlyList<bool> start, int least, int most,
        IReadOnlySet<int>? pinned = null)
    {
        ArgumentNullException.ThrowIfNull(sizes);
        ArgumentNullException.ThrowIfNull(nets);
        ArgumentNullException.ThrowIfNull(start);
        var second = sizes.Where((_, cell) => start[cell]).Sum();
        if (sizes.Count != start.Count || second < least || second > most)
        {
            throw new ArgumentException("The first split must cover every cell and be in balance.", nameof(start));
        }

        bool[] sides = [.. start];
        while (new Pass(sizes, nets, sides, least, most, pinned).Best() is { } better)
        {
            sides = better;
        }

        return sides;
    }

    private sealed class Pass
    {
        private readonly IReadOnlyList<int> _sizes;
        private readonly IReadOnlyList<int[]> _nets;
        private readonly List<int>[] _netsOf;
        private readonly bool[] _sides;
        private readonly int[][] _onSide;
        private readonly int[] _gains;
        private readonly bool[] _moved;
        private readonly LinkedListNode<int>[] _places;
        private readonly LinkedList<int>[][] _byGain;
        private readonly int[] _highest;
        private readonly int _mostNets;
        private readonly int _smallest;
        private readonly int _slack;
        private readonly (int Least, int Most) _balance;
        private int _second;

        public Pass(
            IReadOnlyList<int> sizes, IReadOnlyList<int[]> nets, bool[] sides, int least, int most, IReadOnlySet<int>? pinned)
        {
            (_sizes, _nets, _sides, _balance) = (sizes, nets, (bool[])sides.Clone(), (least, most));
            _netsOf = [.. sizes.Select(_ => new List<int>())];
            _onSide = [new int[nets.Count], new int[nets.Count]];
            for (var net = 0; net < nets.Count; net++)
            {
                foreach (var cell in nets[net])
                {
                    _netsOf[cell].Add(net);
                    _onSide[Side(cell)][net]++;
                }
            }

            _smallest = sizes.DefaultIfEmpty(0).Min();
            _slack = Math.Max(0, sizes.DefaultIfEmpty(0).Max() - (most - least));
            _second = sizes.Where((_, cell) => sides[cell]).Sum();
            _mostNets = _netsOf.Select(list => list.Count).DefaultIfEmpty(0).Max();
            _byGain = [.. new int[2].Select(_ => Enumerable.Range(0, (2 * _mostNets) + 1).Select(_ => new LinkedList<int>()).ToArray())];
            _highest = [2 * _mostNets, 2 * _mostNets];
            _moved = [.. Enumerable.Range(0, sizes.Count).Select(cell => pinned?.Contains(cell) ?? false)];
            _gains = [.. Enumerable.Range(0, sizes.Count).Select(FirstGain)];
            _places = [.. Enumerable.Range(0, sizes.Count).Select(cell => new LinkedListNode<int>(cell))];
            foreach (var cell in Enumerable.Range(0, sizes.Count).Where(cell => !_moved[cell]))
            {
                _byGain[Side(cell)][_gains[cell] + _mostNets].AddLast(_places[cell]);
            }
        }

        // The sides after the best number of moves, or null when that is none at all.
        public bool[]? Best()
        {
            var (total, best, kept) = (0, 0, 0);
            var moves = new List<int>();
            while (NextCell() is { } cell)
            {
                total += _gains[cell];
                Move(cell);
                moves.Add(cell);
                if (total > best && _second >= _balance.Least && _second <= _balance.Most)
                {
                    (best, kept) = (total, moves.Count);
                }
            }

            foreach (var cell in moves.Skip(kept))
            {
                _sides[cell] = !_sides[cell];
            }

            return kept == 0 ? null : _sides;
        }

        private int Side(int cell) => _sides[cell] ? 1 : 0;

        private int FirstGain(int cell) => _netsOf[cell].Sum(net =>
            (_onSide[Side(cell)][net] == 1 ? 1 : 0) - (_onSide[1 - Side(cell)][net] == 0 ? 1 : 0));

        private int? NextCell()
        {
            var (first, second) = (BestOf(0), BestOf(1));
            return first is not { } one ? second : second is not { } other || _gains[one] >= _gains[other] ? first : second;
        }

        // The cell of one side with the greatest gain among those that the balance lets go.
        private int? BestOf(int side)
        {
            while (_highest[side] >= 0 && _byGain[side][_highest[side]].Count == 0)
            {
                _highest[side]--;
            }

            for (var grade = MayMove(side, _smallest) ? _highest[side] : -1; grade >= 0; grade--)
            {
                foreach (var cell in _byGain[side][grade])
                {
                    if (MayMove(side, _sizes[cell]))
                    {
                        return cell;
                    }
                }
            }

            return null;
        }

        private bool MayMove(int side, int size) => side == 0
            ? _second + size <= _balance.Most + _slack
            : _second - size >= _balance.Least - _slack;

        private void Move(int cell)
        {
            var (from, to) = (Side(cell), 1 - Side(cell));
            _byGain[from][_gains[cell] + _mostNets].Remove(_places[cell]);
            _moved[cell] = true;

            foreach (var net in _netsOf[cell])
            {
                // Before the move: a net with no cell over there gets one, and a net with one gets company for it.
                ChangeIfFew(net, _onSide[to][net], to, onNone: 1, onOne: -1);
                _onSide[from][net]--;
                _onSide[to][net]++;

                // After the move: a net with no cell left here cannot be cut from here, and with one left it hangs on that.
                ChangeIfFew(net, _onSide[from][net], from, onNone: -1, onOne: 1);
            }

            _sides[cell] = !_sides[cell];
            _second += to == 1 ? _sizes[cell] : -_sizes[cell];
        }

        private void ChangeIfFew(int net, int count, int side, int onNone, int onOne)
        {
            if (count > 1)
            {
                return;
            }

            foreach (var cell in _nets[net])
            {
                if (!_moved[cell] && (count == 0 || Side(cell) == side))
                {
                    Regrade(cell, count == 0 ? onNone : onOne);
                }
            }
        }

        private void Regrade(int cell, int change)
        {
            var lists = _byGain[Side(cell)];
            lists[_gains[cell] + _mostNets].Remove(_places[cell]);
            _gains[cell] += change;
            var grade = _gains[cell] + _mostNets;
            lists[grade].AddFirst(_places[cell]);
            _highest[Side(cell)] = Math.Max(_highest[Side(cell)], grade);
        }
    }
}
