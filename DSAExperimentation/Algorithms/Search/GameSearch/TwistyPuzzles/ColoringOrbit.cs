using System.Runtime.InteropServices;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// A puzzle seen through a coloring. Paint the pieces so that some look alike, and the arrangements fall
// into classes that look the same; the moves act on the classes, since how a move changes the look
// depends on the look alone. Painting a cube's corners by which stickers face up or down leaves the 2,187
// ways its corners can be twisted; painting four edges leaves the 495 sets of places they can hold. Each
// such orbit is numbered here in the order the moves reach it from the solved coloring, with a table of
// where each move takes each member, so a step in the search is a lookup and no piece-by-piece
// arithmetic of twists and ranks is needed: the numbering is the orbit's own.
/// <summary>Every way a coloring of a puzzle's points can look after its moves, numbered, and what each move does to each.</summary>
public sealed class ColoringOrbit
{
    private readonly string _solved;
    private readonly Dictionary<string, int> _numbers = [];

    // Where each move takes each member: member times the number of moves, plus the move.
    private readonly List<int> _next = [];
    private readonly int _moveCount;

    /// <summary>Finds a coloring's orbit.</summary>
    /// <param name="coloring">Each point's color in the solved arrangement, a small number.</param>
    /// <param name="moves">The moves, permutations of the points.</param>
    public ColoringOrbit(IEnumerable<int> coloring, IReadOnlyList<Permutation> moves)
    {
        _solved = string.Concat(coloring.Select(color => (char)color));
        _moveCount = moves.Count;
        var members = new List<string>();
        NumberOf(_solved, members);

        for (var member = 0; member < members.Count; member++)
        {
            foreach (var move in moves)
            {
                _next.Add(NumberOf(new(move.Apply<char>(members[member])), members));
            }
        }
    }

    /// <summary>How many ways the coloring can look; the solved one is number 0.</summary>
    public int Count => _numbers.Count;

    /// <summary>How many moves act on it.</summary>
    public int MoveCount => _moveCount;

    /// <summary>Finds what a move turns a member into.</summary>
    /// <param name="member">The member's number.</param>
    /// <param name="move">The move's place in the list the orbit was made from.</param>
    /// <returns>The number of the member it becomes.</returns>
    public int Next(int member, int move) => _next[(member * _moveCount) + move];

    /// <summary>Finds how an arrangement looks.</summary>
    /// <param name="position">The arrangement: where each point's piece is.</param>
    /// <param name="member">Its member's number, or -1 when the moves never make it look so.</param>
    /// <returns>Whether the arrangement looks like a member of the orbit.</returns>
    public bool TryFind(Permutation position, out int member)
    {
        if (_numbers.TryGetValue(new(position.Apply<char>(_solved)), out member))
        {
            return true;
        }

        member = -1;
        return false;
    }

    private int NumberOf(string look, List<string> members)
    {
        ref var number = ref CollectionsMarshal.GetValueRefOrAddDefault(_numbers, look, out var isKnown);

        if (!isKnown)
        {
            number = members.Count;
            members.Add(look);
        }

        return number;
    }
}
