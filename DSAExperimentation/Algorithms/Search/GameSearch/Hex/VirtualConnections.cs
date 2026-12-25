using System.Numerics;
using DSAExperimentation.Domain.Games.Hex;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Hex;

// Which cells a player can join whatever the opponent does (Anshelevich, "A hierarchical approach to
// computer Hex", 2002). Two points are fully connected when the player joins them even if the opponent
// moves first, and semi-connected when they do so by moving first; the empty cells the plan needs are
// its carrier, and what happens elsewhere cannot upset it. Neighbors are fully connected with nothing
// needed, and two rules build the rest:
//
//   and: full connections from a to m and from m to b with nothing in common give one from a to b - full
//        when m is the player's stone, and semi when m is empty, by moving there first;
//   or:  semi-connections from a to b that no single cell is common to give a full one, since the
//        opponent's move leaves one of them standing. Two cells touching the same pair are Hex's bridge.
//
// When the player's two sides come out joined the game is decided, many moves before it is over, so this
// is a proof a search can end on. The rules are sound and not complete: some positions are won with no
// connection found, and mostPerPair, which bounds the carriers kept for a pair, trades more of them for
// time. A player's joined stones count as one point, and so does each side with the stones touching it.
/// <summary>The connections a Hex player can hold against any defense, found by the and-rule and the or-rule.</summary>
public sealed class VirtualConnections
{
    // The or-rule is tried on at most this many semi-connections together.
    private const int MostAlternatives = 4;

    private const int SideNodes = 2;

    private readonly HexCells _cells;
    private readonly int _cellCount;
    private readonly int _nearNode;
    private readonly int _farNode;
    private readonly ulong _open;
    private readonly int _mostPerPair;
    private readonly List<int> _nodes = [];
    private readonly List<ulong>?[] _full;
    private readonly List<(ulong Carrier, int Key)>?[] _semi;
    private readonly Queue<(int First, int Second, ulong Carrier)> _unread = [];

    private VirtualConnections(HexCells cells, HexPosition position, HexPlayer player, int mostPerPair)
    {
        _cells = cells;
        _cellCount = cells.Side * cells.Side;
        _open = cells.All & ~position.Occupied;
        _mostPerPair = mostPerPair;
        var own = HexCells.StonesOf(position, player);
        var groups = GroupsOf(own, cells.NearSide(player), cells.FarSide(player));
        (_nearNode, _farNode) = (groups.Find(_cellCount), groups.Find(_cellCount + 1));
        var nodeCount = _cellCount + SideNodes;
        _full = new List<ulong>?[nodeCount * nodeCount];
        _semi = new List<(ulong, int)>?[nodeCount * nodeCount];

        for (var node = 0; node < nodeCount; node++)
        {
            var isPoint = node >= _cellCount || ((_open | own) >> node & 1) != 0;

            if (isPoint && groups.Find(node) == node)
            {
                _nodes.Add(node);
            }
        }

        if (!AlreadyJoined)
        {
            JoinNeighbors(groups, own, cells.NearSide(player), cells.FarSide(player));
            Close();
        }
    }

    /// <summary>Whether the player joins their sides even if the opponent moves first.</summary>
    public bool SidesAreJoined => AlreadyJoined || FullBetween(_nearNode, _farNode) is { Count: > 0 };

    private bool AlreadyJoined => _nearNode == _farNode;

    /// <summary>Finds the connections a player holds in a position.</summary>
    /// <param name="cells">The board.</param>
    /// <param name="position">The position; whose turn it is does not matter.</param>
    /// <param name="player">The player whose connections to find.</param>
    /// <param name="mostPerPair">How many carriers to keep for a pair of points, at least 1; more find more.</param>
    /// <returns>The connections found.</returns>
    public static VirtualConnections Of(HexCells cells, HexPosition position, HexPlayer player, int mostPerPair)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(mostPerPair, 1);

        return new(cells, position, player, mostPerPair);
    }

    /// <summary>Finds a cell that decides the game for the player when they move there now.</summary>
    /// <param name="cell">An empty cell after which the sides are joined, otherwise -1.</param>
    /// <returns>Whether one was found.</returns>
    public bool TryJoinSides(out int cell)
    {
        cell = -1;

        if (AlreadyJoined)
        {
            return false;
        }

        if (_semi[PairOf(_nearNode, _farNode)] is { Count: > 0 } semi)
        {
            cell = semi[0].Key;
        }
        else if (FullBetween(_nearNode, _farNode) is { Count: > 0 } full)
        {
            // Joined already whatever is played: a stone of one's own never hurts in Hex, so any cell
            // of the carrier does.
            cell = BitOperations.TrailingZeroCount(full[0]);
        }

        return cell >= 0;
    }

    private int PairOf(int first, int second) =>
        (Math.Min(first, second) * (_cellCount + SideNodes)) + Math.Max(first, second);

    private List<ulong>? FullBetween(int first, int second) => _full[PairOf(first, second)];

    // A node's bit when it is an empty cell; a player's own point is never in a carrier and has none.
    private ulong OpenBit(int node) => node < _cellCount ? _open & (1UL << node) : 0;

    // The player's stones joined into groups, each side a node of its own beside the cells.
    private DisjointSet GroupsOf(ulong own, ulong near, ulong far)
    {
        var groups = new DisjointSet(_cellCount + SideNodes);

        foreach (var cell in CellsOf(own))
        {
            foreach (var neighbor in CellsOf(_cells.Around(1UL << cell) & own))
            {
                groups.Union(cell, neighbor);
            }

            foreach (var side in SidesOf(cell, near, far))
            {
                groups.Union(cell, side);
            }
        }

        return groups;
    }

    private void JoinNeighbors(DisjointSet groups, ulong own, ulong near, ulong far)
    {
        foreach (var cell in CellsOf(_open))
        {
            foreach (var neighbor in CellsOf(_cells.Around(1UL << cell) & (_open | own)))
            {
                AddFull(cell, groups.Find(neighbor), 0);
            }

            foreach (var side in SidesOf(cell, near, far))
            {
                AddFull(cell, groups.Find(side), 0);
            }
        }
    }

    // The side nodes a cell lies on.
    private IEnumerable<int> SidesOf(int cell, ulong near, ulong far)
    {
        if ((near >> cell & 1) != 0)
        {
            yield return _cellCount;
        }

        if ((far >> cell & 1) != 0)
        {
            yield return _cellCount + 1;
        }
    }

    // Reads each full connection once against every other that shares an end with it.
    private void Close()
    {
        while (_unread.TryDequeue(out var connection))
        {
            var (first, second, carrier) = connection;

            if (FullBetween(first, second)!.Contains(carrier))
            {
                Extend(first, second, carrier);
                Extend(second, first, carrier);
            }
        }
    }

    // The and-rule: a connection from an end to a middle, with each one from that middle on.
    private void Extend(int end, int middle, ulong carrier)
    {
        var middleBit = OpenBit(middle);

        foreach (var other in _nodes)
        {
            if (other == end || other == middle || (carrier & OpenBit(other)) != 0 || FullBetween(middle, other) is not { } onward)
            {
                continue;
            }

            foreach (var rest in onward)
            {
                if ((rest & (carrier | OpenBit(end))) != 0)
                {
                    continue;
                }

                if (middleBit == 0)
                {
                    AddFull(end, other, carrier | rest);
                }
                else
                {
                    AddSemi(end, other, carrier | rest | middleBit, middle);
                }
            }
        }
    }

    private void AddFull(int first, int second, ulong carrier)
    {
        var kept = _full[PairOf(first, second)] ??= [];

        if (kept.Exists(other => (other & carrier) == other))
        {
            return;
        }

        kept.RemoveAll(other => (other & carrier) == carrier);

        if (kept.Count < _mostPerPair)
        {
            kept.Add(carrier);
            _unread.Enqueue((first, second, carrier));
        }
    }

    private void AddSemi(int first, int second, ulong carrier, int key)
    {
        var pair = PairOf(first, second);
        var kept = _semi[pair] ??= [];

        // A full connection inside this carrier already says more, and so does a smaller semi-connection.
        if (_full[pair] is { } full && full.Exists(other => (other & carrier) == other)
            || kept.Exists(other => (other.Carrier & carrier) == other.Carrier))
        {
            return;
        }

        kept.RemoveAll(other => (other.Carrier & carrier) == carrier);

        if (kept.Count < _mostPerPair)
        {
            JoinAlternatives(first, second, 0, carrier, carrier, MostAlternatives - 1);
            kept.Add((carrier, key));
        }
    }

    // The or-rule: adds semi-connections to the ones taken until no cell is common to them all.
    private void JoinAlternatives(int first, int second, int from, ulong union, ulong common, int left)
    {
        var kept = _semi[PairOf(first, second)]!;

        for (var index = from; index < kept.Count; index++)
        {
            var carrier = kept[index].Carrier;
            var stillCommon = common & carrier;

            if (stillCommon == 0)
            {
                AddFull(first, second, union | carrier);
            }
            else if (stillCommon != common && left > 1)
            {
                JoinAlternatives(first, second, index + 1, union | carrier, stillCommon, left - 1);
            }
        }
    }

    private static IEnumerable<int> CellsOf(ulong cells)
    {
        for (var rest = cells; rest != 0; rest &= rest - 1)
        {
            yield return BitOperations.TrailingZeroCount(rest);
        }
    }
}
