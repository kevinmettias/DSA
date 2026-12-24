using System.Diagnostics;
using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// Solves the 3x3x3 cube in few moves (Kociemba's two-phase algorithm, 1992). Its 43 quintillion
// positions cannot be tabled, so the way home goes through a subgroup: the 19.5 billion positions that
// the up and down faces, and half turns of the other four, reach.
//
//   Phase one brings a position into the subgroup. That is done when three colorings look solved: the
//   corners' twists (2,187 looks), the edges' flips (2,048), and which places the four edges of the
//   middle layer hold (495). It takes at most 12 moves.
//   Phase two solves it with the subgroup's ten moves, and three colorings again: the corners (40,320
//   looks), the eight edges of the up and down layers (40,320) and the middle layer's four (24). It
//   takes at most 18.
//
// Every line is cut by distances of two colorings together. Joining a shortest phase one to a shortest
// phase two is not a shortest solution, so the search goes through every phase one, the short ones
// first, each leaving phase two what remains of the moves allowed. A phase one may run the whole way, so
// nothing is missed: a solution of at most that many moves is found whenever there is one. Asking for 22
// or 23 is quick; asking for 20, which every position has (Rokicki, Kociemba, Davidson and Dethridge,
// 2010), can be very slow.
/// <summary>Solves the 3x3x3 cube in at most a given number of face turns, by way of a subgroup.</summary>
public sealed class TwoPhaseCubeSolver
{
    // No position needs more: 12 moves for the first phase and 18 for the second.
    private const int EnoughForAny = 30;
    private const int Side = 3;
    private const int MostQuarterTurns = 3;
    private const int NoFace = -1;
    private const int FacesPerAxis = 2;
    private const int UpDownAxis = 1;
    private const int FrontBackAxis = 2;

    private readonly RubiksCube _cube = new(Side);
    private readonly StabilizerChain _reachable;
    private readonly FaceMove[] _moves;
    private readonly Permutation[] _turns;
    private readonly ColoringOrbit _twists;
    private readonly ColoringOrbit _flips;
    private readonly ColoringOrbit _middleSets;
    private readonly OrbitPairDistances _twistDistances;
    private readonly OrbitPairDistances _flipDistances;
    private readonly FaceMove[] _innerMoves;
    private readonly InnerOrbits _inner;

    /// <summary>Initializes the solver, building its tables: about four million distances, a second or two.</summary>
    public TwoPhaseCubeSolver()
    {
        _moves = [.. Enum.GetValues<CubeFace>().SelectMany(face => Enumerable.Range(1, MostQuarterTurns).Select(turns => new FaceMove(face, turns)))];
        _turns = [.. _moves.Select(move => move.On(_cube))];
        _reachable = new(_cube.Facelets.Length, _cube.FaceTurns());
        _twists = new(Painted(TwistColor), _turns);
        _flips = new(Painted(FlipColor), _turns);
        _middleSets = new(Painted(facelet => IsMiddleEdge(facelet) ? 1 : 0), _turns);
        _twistDistances = new(_twists, _middleSets);
        _flipDistances = new(_flips, _middleSets);
        _innerMoves = [.. _moves.Where(move => AxisOf(move.Face) == UpDownAxis || move.QuarterTurns == FacesPerAxis)];
        Permutation[] innerTurns = [.. _innerMoves.Select(move => move.On(_cube))];
        _inner = new(
            new(Painted(facelet => IsCorner(facelet) ? PieceNumber(facelet) : 0), innerTurns),
            new(Painted(facelet => IsEdge(facelet) && !IsMiddleEdge(facelet) ? PieceNumber(facelet) : 0), innerTurns),
            new(Painted(facelet => IsMiddleEdge(facelet) ? PieceNumber(facelet) : 0), innerTurns),
            [.. _innerMoves.Select(move => (int)move.Face)]);
    }

    /// <summary>Finds a solution, short but not the shortest.</summary>
    /// <param name="position">The stickers' arrangement, a product of face turns of a RubiksCube of side 3.</param>
    /// <returns>The moves, first to last, at most 30.</returns>
    /// <exception cref="ArgumentException">The arrangement is not one face turns reach.</exception>
    public FaceMove[] Solve(Permutation position) =>
        TrySolve(position, EnoughForAny, out var solution) ? solution : throw new UnreachableException();

    /// <summary>Finds a solution of at most a number of moves.</summary>
    /// <param name="position">The stickers' arrangement, a product of face turns of a RubiksCube of side 3.</param>
    /// <param name="atMost">The most face turns allowed, 0 or more; a half turn counts one.</param>
    /// <param name="solution">The moves, first to last, when there are any so few; otherwise empty.</param>
    /// <returns>Whether the position is at most that many moves from solved.</returns>
    /// <exception cref="ArgumentException">The arrangement is not one face turns reach.</exception>
    public bool TrySolve(Permutation position, int atMost, out FaceMove[] solution)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(atMost);

        if (!_reachable.Contains(position))
        {
            throw new ArgumentException("The arrangement is not one that turning faces reaches.", nameof(position));
        }

        _twists.TryFind(position, out var twist);
        _flips.TryFind(position, out var flip);
        _middleSets.TryFind(position, out var middleSet);
        var line = new List<int>();

        for (var length = 0; length <= atMost; length++)
        {
            if (EntersAndSolves(new(twist, flip, middleSet), length, atMost - length, position, line, out solution))
            {
                return true;
            }
        }

        solution = [];
        return false;
    }

    // Every way into the subgroup in exactly the moves left, and phase two from each.
    private bool EntersAndSolves(
        Outer state, int left, int afterwards, Permutation position, List<int> line, out FaceMove[] solution)
    {
        solution = [];
        var needed = Math.Max(_twistDistances.Of(state.Twist, state.MiddleSet), _flipDistances.Of(state.Flip, state.MiddleSet));

        if (needed > left)
        {
            return false;
        }

        if (left == 0)
        {
            return SolvesInside(position, afterwards, line, out solution);
        }

        var last = line.Count == 0 ? NoFace : (int)_moves[line[^1]].Face;

        for (var move = 0; move < _moves.Length; move++)
        {
            if (!MayFollow(last, (int)_moves[move].Face))
            {
                continue;
            }

            line.Add(move);
            var next = new Outer(_twists.Next(state.Twist, move), _flips.Next(state.Flip, move), _middleSets.Next(state.MiddleSet, move));

            if (EntersAndSolves(next, left - 1, afterwards, position, line, out solution))
            {
                return true;
            }

            line.RemoveAt(line.Count - 1);
        }

        return false;
    }

    private bool SolvesInside(Permutation position, int atMost, List<int> line, out FaceMove[] solution)
    {
        solution = [];
        var arrived = line.Aggregate(position, (state, move) => _turns[move].After(state));
        var last = line.Count == 0 ? NoFace : (int)_moves[line[^1]].Face;

        if (!FewestMoves.TryFind<InnerOrbits, InnerOrbits, Inner>(_inner, _inner, _inner.Look(arrived, last), atMost, out var inside))
        {
            return false;
        }

        solution = [.. line.Select(move => _moves[move]), .. _inner.TurnsOf(_inner.Look(arrived, last), inside).Select(turn => _innerMoves[turn])];
        return true;
    }

    // Two turns of one face are one, and two of opposite faces are the same in either order, so of the
    // moves about one axis only the lower-numbered face's may come first.
    private static bool MayFollow(int last, int face) => last == NoFace || last / FacesPerAxis != face / FacesPerAxis || last < face;

    private IEnumerable<int> Painted(Func<Facelet, int> color) => _cube.Facelets.Select(color);

    // A corner's twist is where its up or down sticker is.
    private static int TwistColor(Facelet facelet) => IsCorner(facelet) && AxisOf(facelet.Face) == UpDownAxis ? 1 : 0;

    // An edge's flip is where one of its two stickers is: its up or down one, or in the middle layer its
    // front or back one. Turning the up and down faces, or any other face by half, flips none.
    private static int FlipColor(Facelet facelet) =>
        IsEdge(facelet) && AxisOf(facelet.Face) == (IsMiddleEdge(facelet) ? FrontBackAxis : UpDownAxis) ? 1 : 0;

    private static int AxisOf(CubeFace face) => (int)face / FacesPerAxis;

    private static int ZeroCoordinates(Facelet facelet) =>
        (facelet.X == 0 ? 1 : 0) + (facelet.Y == 0 ? 1 : 0) + (facelet.Z == 0 ? 1 : 0);

    private static bool IsCorner(Facelet facelet) => ZeroCoordinates(facelet) == 0;

    private static bool IsEdge(Facelet facelet) => ZeroCoordinates(facelet) == 1;

    private static bool IsMiddleEdge(Facelet facelet) => IsEdge(facelet) && facelet.Y == 0;

    // A piece's place at home, read in base 3 from its coordinates of -2, 0 and 2, and never 0.
    private static int PieceNumber(Facelet facelet) =>
        1 + ((((facelet.X / 2) + 1) * Side * Side) + (((facelet.Y / 2) + 1) * Side) + (facelet.Z / 2) + 1);

    private readonly record struct Outer(int Twist, int Flip, int MiddleSet);

    private readonly record struct Inner(int Corners, int Edges, int Middle, int LastFace);

    // The subgroup as a puzzle of its own: its three colorings, its moves and the bound that cuts them.
    private readonly struct InnerOrbits : ITransition<Inner>, IMovesLeft<Inner>
    {
        private readonly ColoringOrbit _corners;
        private readonly ColoringOrbit _edges;
        private readonly ColoringOrbit _middle;
        private readonly OrbitPairDistances _cornerDistances;
        private readonly OrbitPairDistances _edgeDistances;
        private readonly int[] _faces;

        // The turns that may follow each face, by the face's number plus one, and first those that may start.
        private readonly int[][] _following;

        public InnerOrbits(ColoringOrbit corners, ColoringOrbit edges, ColoringOrbit middle, int[] faces)
        {
            (_corners, _edges, _middle, _faces) = (corners, edges, middle, faces);
            _cornerDistances = new(corners, middle);
            _edgeDistances = new(edges, middle);
            _following =
            [
                .. Enumerable.Range(NoFace, Enum.GetValues<CubeFace>().Length + 1)
                    .Select(last => Enumerable.Range(0, faces.Length).Where(turn => MayFollow(last, faces[turn])).ToArray()),
            ];
        }

        public Inner Look(Permutation position, int lastFace)
        {
            _corners.TryFind(position, out var corner);
            _edges.TryFind(position, out var edge);
            _middle.TryFind(position, out var middleEdge);

            return new(corner, edge, middleEdge, lastFace);
        }

        // The turns a line of moves makes, a move's number meaning a turn only beside the face before it.
        public List<int> TurnsOf(Inner start, int[] moves)
        {
            var turns = new List<int>();
            var state = start;

            foreach (var move in moves)
            {
                turns.Add(_following[state.LastFace + 1][move]);
                state = Next(state, move);
            }

            return turns;
        }

        public int MoveCount(Inner state) => _following[state.LastFace + 1].Length;

        public Inner Next(Inner state, int move)
        {
            var turn = _following[state.LastFace + 1][move];

            return new(_corners.Next(state.Corners, turn), _edges.Next(state.Edges, turn), _middle.Next(state.Middle, turn), _faces[turn]);
        }

        public int AtLeast(Inner state) =>
            Math.Max(_cornerDistances.Of(state.Corners, state.Middle), _edgeDistances.Of(state.Edges, state.Middle));
    }
}
