using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

// The laws a symmetry witness owes a shared transposition table (program S, R7), checked over seeded positions reached
// by random play on the witness's own game, each law giving a line per violation. One instance per board, held behind
// ISymmetryLaws so the public test class names boards by string and no internal board shape reaches a public signature.
internal sealed class SymmetryLaws<TSymmetry, TPlacement, TShape>(int expectedOrder) : ISymmetryLaws
    where TSymmetry : struct, IPositionSymmetry<BitboardPosition>
    where TPlacement : struct, IBitboardPlacement
    where TShape : struct, IMnkShape
{
    private const int Seed = 2026;
    private const int Playouts = 40;

    private static readonly BitboardGame<TPlacement> Game = new(MnkGame<TShape>.Board, MnkGame<TShape>.Lines);

    // One law at one position and symmetry.
    private interface ILaw
    {
        static abstract bool IsSatisfied(BitboardPosition position, int symmetry);
    }

    public IEnumerable<string> Violations(SymmetryLaw law) => law switch
    {
        SymmetryLaw.Order => OrderViolations(),
        SymmetryLaw.Group => Violations<GroupLaw>(),
        SymmetryLaw.Canonical => Violations<CanonicalLaw>(),
        SymmetryLaw.Equivariance => Violations<EquivarianceLaw>(),
        _ => Violations<InvarianceLaw>(),
    };

    private IEnumerable<string> OrderViolations()
    {
        if (TSymmetry.Order != expectedOrder)
        {
            yield return $"order {TSymmetry.Order}, expected {expectedOrder}";
        }
    }

    // Each reached position and symmetry for which a law does not hold, named.
    private static IEnumerable<string> Violations<TLaw>()
        where TLaw : struct, ILaw =>
        ReachedPositions()
            .SelectMany(position => Enumerable.Range(0, TSymmetry.Order).Select(symmetry => (Position: position, Symmetry: symmetry)))
            .Where(pair => !TLaw.IsSatisfied(pair.Position, pair.Symmetry))
            .Select(pair => $"symmetry {pair.Symmetry} at {pair.Position}");

    // Every position along seeded random playouts from the empty board to the end of the game.
    private static List<BitboardPosition> ReachedPositions()
    {
        var random = new Random(Seed);
        var positions = new List<BitboardPosition>();

        for (var playout = 0; playout < Playouts; playout++)
        {
            var position = default(BitboardPosition);
            positions.Add(position);

            while (Game.MoveCount(position) > 0)
            {
                position = Game.Next(position, random.Next(Game.MoveCount(position)));
                positions.Add(position);
            }
        }

        return positions;
    }

    // The identity leaves every position, and each symmetry's inverse undoes it.
    private readonly struct GroupLaw : ILaw
    {
        public static bool IsSatisfied(BitboardPosition position, int symmetry) =>
            TSymmetry.Apply(position, 0) == position
            && TSymmetry.Apply(TSymmetry.Apply(position, symmetry), TSymmetry.Inverse(symmetry)) == position;
    }

    // The canonical position is the position's image under the symmetry named, and every image's canonical position.
    private readonly struct CanonicalLaw : ILaw
    {
        public static bool IsSatisfied(BitboardPosition position, int symmetry)
        {
            var (canonical, named) = TSymmetry.Canonicalize(position);
            return TSymmetry.Apply(position, named) == canonical
                && TSymmetry.Canonicalize(TSymmetry.Apply(position, symmetry)).Canonical == canonical;
        }
    }

    // The image of each move's result is the result of the image move.
    private readonly struct EquivarianceLaw : ILaw
    {
        public static bool IsSatisfied(BitboardPosition position, int symmetry) =>
            Enumerable.Range(0, Game.MoveCount(position)).All(move =>
                Game.Next(TSymmetry.Apply(position, symmetry), TSymmetry.MapMove(position, move, symmetry))
                == TSymmetry.Apply(Game.Next(position, move), symmetry));
    }

    // Every image keeps the move count and the value when the game is over.
    private readonly struct InvarianceLaw : ILaw
    {
        public static bool IsSatisfied(BitboardPosition position, int symmetry)
        {
            var image = TSymmetry.Apply(position, symmetry);
            return Game.MoveCount(image) == Game.MoveCount(position) && Game.ValueWhenOver(image) == Game.ValueWhenOver(position);
        }
    }
}
