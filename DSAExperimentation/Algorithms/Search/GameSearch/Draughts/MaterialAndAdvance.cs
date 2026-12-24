using System.Numerics;
using DSAExperimentation.Domain.Games.Draughts;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Draughts;

// Samuel's first terms (1959): the pieces each side has left, a king worth more than a man, and how far
// the men have come toward crowning. A king that flies is worth more than one that steps. The most the
// estimate can be is well below the stakes ScaledGame gives the game's win, WinStakes.
/// <summary>Estimates a draughts position by the men, the kings and how far the men have advanced.</summary>
/// <typeparam name="TRules">The rule set, such as <see cref="EnglishDraughts"/>.</typeparam>
public readonly struct MaterialAndAdvance<TRules> : IStaticEvaluation<DraughtsPosition, int>
    where TRules : struct, IDraughtsRules
{
    /// <summary>What a win should be worth beside this estimate: more than any position's material.</summary>
    public const int WinStakes = 1_000_000;

    private const int ManWeight = 100;
    private const int SteppingKingWeight = 150;
    private const int FlyingKingWeight = 300;
    private const int RowWeight = 3;

    private static int KingWeight => TRules.FlyingKings ? FlyingKingWeight : SteppingKingWeight;

    private static int SquaresPerRow => TRules.Side / 2;

    /// <inheritdoc/>
    public int Evaluate(DraughtsPosition state)
    {
        var lead = Worth(state.FirstMen, state.FirstKings, climbs: true) - Worth(state.SecondMen, state.SecondKings, climbs: false);

        return state.FirstToMove ? lead : -lead;
    }

    private static int Worth(ulong men, ulong kings, bool climbs)
    {
        var worth = (BitOperations.PopCount(men) * ManWeight) + (BitOperations.PopCount(kings) * KingWeight);

        for (var rest = men; rest != 0; rest &= rest - 1)
        {
            var row = BitOperations.TrailingZeroCount(rest) / SquaresPerRow;
            worth += RowWeight * (climbs ? row : TRules.Side - 1 - row);
        }

        return worth;
    }
}
