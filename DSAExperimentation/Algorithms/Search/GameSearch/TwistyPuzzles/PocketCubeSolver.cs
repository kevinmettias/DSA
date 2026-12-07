using System.Collections.Immutable;
using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// The 2x2x2 cube solved optimally in the half-turn metric, by breadth-first search over every position
// from the solved one. The cube has only corners, and turning the right, up and front faces never moves
// the corner where left, down and back meet, so holding that corner still loses nothing: any position
// is a whole-cube rotation of one with it home, and the other seven corners' arrangement (7! ways) and
// twists (3^6 ways, the last fixed by the rest) make 3,674,160 positions. A position is two numbers,
// its arrangement's rank and its twists read in base 3, and each of the nine moves (R, U and F, each
// one, two or three quarter turns) a table on each number, both built from RubiksCube's sticker
// permutations, so the search is the cube's own. Every position's distance from solved is kept, and a
// position is solved by stepping to a neighbor one move nearer until none is left, which no shorter
// solution can beat. A position given with its fixed corner elsewhere is first turned, as a whole cube,
// to bring it home, and the solution's faces are turned back, a whole-cube rotation carrying a
// clockwise face turn to the clockwise turn of the face it carries the face to. The distances are
// Pocket Cube's known distribution, the farthest 11 moves away, God's number for it.
/// <summary>Solves the 2x2x2 cube optimally in the half-turn metric, from a table of every position's distance.</summary>
public sealed class PocketCubeSolver
{
    private const int Side = 2;
    private const int MostQuarterTurns = 3;
    private const byte Unreached = byte.MaxValue;
    private static readonly CubeFace[] TurnedFaces = [CubeFace.Right, CubeFace.Up, CubeFace.Front];

    private readonly RubiksCube _cube = new(Side);
    private readonly CornerFrame _frame;
    private readonly FaceMove[] _moves;
    private readonly int[,] _arrangementMoves;
    private readonly int[,] _twistMoves;
    private readonly byte[] _distances;
    private readonly Permutation[] _rotations;

    /// <summary>Initializes the solver, building every position's distance: some 3.7 million, a fraction of a second.</summary>
    public PocketCubeSolver()
    {
        _frame = new CornerFrame(_cube);
        _moves = [.. TurnedFaces.SelectMany(face => Enumerable.Range(1, MostQuarterTurns).Select(turns => new FaceMove(face, turns)))];
        var moveMaps = _moves.Select(move => _frame.MapOf(move.On(_cube))).ToArray();
        _arrangementMoves = CornerCoordinates.ArrangementTable(moveMaps);
        _twistMoves = CornerCoordinates.TwistTable(moveMaps);
        _distances = DistancesFromSolved();
        _rotations = WholeCubeRotations();
        PositionsByDistance = [.. Enumerable.Range(0, _distances.Where(distance => distance != Unreached).Max() + 1).Select(distance => _distances.Count(reached => reached == distance))];
    }

    /// <summary>Gets how many positions lie at each distance from solved, from 0 to the farthest.</summary>
    public ImmutableArray<int> PositionsByDistance { get; }

    /// <summary>Finds a position's distance from solved: the fewest moves that solve it.</summary>
    /// <param name="position">The stickers' arrangement, a product of face turns of a RubiksCube of side 2.</param>
    /// <returns>The distance, in half-turn moves.</returns>
    /// <exception cref="ArgumentException">The arrangement is not one face turns reach.</exception>
    public int Distance(Permutation position) => _distances[Normalize(position).Index];

    /// <summary>Finds a shortest sequence of moves that solves a position, up to turning the whole cube.</summary>
    /// <param name="position">The stickers' arrangement, a product of face turns of a RubiksCube of side 2.</param>
    /// <returns>The moves, in the cube's own frame, each face turned as it is seen; as many as the distance.</returns>
    /// <exception cref="ArgumentException">The arrangement is not one face turns reach.</exception>
    public FaceMove[] Solve(Permutation position)
    {
        var (index, rotation) = Normalize(position);
        var back = rotation.Inverse();
        var solution = new List<FaceMove>();

        while (_distances[index] > 0)
        {
            var (move, nearer) = NearerStep(index);
            solution.Add(move with { Face = FaceUnder(back, move.Face) });
            index = nearer;
        }

        return [.. solution];
    }

    private (FaceMove Move, int Index) NearerStep(int index)
    {
        var (arrangement, twists) = (index / CornerCoordinates.TwistCodes, index % CornerCoordinates.TwistCodes);

        for (var move = 0; move < _moves.Length; move++)
        {
            var next = (_arrangementMoves[arrangement, move] * CornerCoordinates.TwistCodes) + _twistMoves[twists, move];

            if (_distances[next] == _distances[index] - 1)
            {
                return (_moves[move], next);
            }
        }

        throw new InvalidOperationException("A position at a positive distance has a neighbor one move nearer.");
    }

    // The position's index once a whole-cube rotation brings its fixed corner home, and that rotation.
    private (int Index, Permutation Rotation) Normalize(Permutation position)
    {
        foreach (var rotation in _rotations)
        {
            var turned = rotation.After(position);

            if (_frame.HoldsTheFixedCornerHome(turned))
            {
                var index = _frame.IndexOf(turned);
                return _distances[index] == Unreached ? throw NotAPosition() : (index, rotation);
            }
        }

        throw NotAPosition();
    }

    private static ArgumentException NotAPosition() => new("The arrangement is not one that turning faces reaches.", "position");

    // The face a whole-cube rotation carries a face to: where it moves a sticker of that face.
    private CubeFace FaceUnder(Permutation rotation, CubeFace face)
    {
        var sticker = _cube.Facelets.ToList().FindIndex(facelet => facelet.Face == face);
        return _cube.Facelets[rotation.Apply(sticker)].Face;
    }

    private byte[] DistancesFromSolved()
    {
        var distances = new byte[CornerCoordinates.Arrangements * CornerCoordinates.TwistCodes];
        Array.Fill(distances, Unreached);
        distances[0] = 0;
        var ring = new List<int> { 0 };

        for (byte distance = 1; ring.Count > 0; distance++)
        {
            var nextRing = new List<int>();

            foreach (var index in ring)
            {
                var (arrangement, twists) = (index / CornerCoordinates.TwistCodes, index % CornerCoordinates.TwistCodes);

                for (var move = 0; move < _moves.Length; move++)
                {
                    var next = (_arrangementMoves[arrangement, move] * CornerCoordinates.TwistCodes) + _twistMoves[twists, move];

                    if (distances[next] == Unreached)
                    {
                        distances[next] = distance;
                        nextRing.Add(next);
                    }
                }
            }

            ring = nextRing;
        }

        return distances;
    }

    // The 24 rotations of the whole cube: every product of quarter turns of both layers about x and y.
    private Permutation[] WholeCubeRotations()
    {
        Permutation[] generators = [_cube.LayerTurn(0, 0, 1).After(_cube.LayerTurn(0, 1, 1)), _cube.LayerTurn(1, 0, 1).After(_cube.LayerTurn(1, 1, 1))];
        var rotations = new List<Permutation> { Permutation.Identity(_cube.Facelets.Length) };
        var seen = rotations.ToHashSet();

        for (var next = 0; next < rotations.Count; next++)
        {
            foreach (var generator in generators)
            {
                var product = generator.After(rotations[next]);

                if (seen.Add(product))
                {
                    rotations.Add(product);
                }
            }
        }

        return [.. rotations];
    }
}
