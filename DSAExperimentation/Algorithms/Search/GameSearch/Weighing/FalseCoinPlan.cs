using DSAExperimentation.Domain.Devices.Scales;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Weighing;

// The fewest weighings that find a false coin among some and say whether it is heavy or light, and a plan
// that does it. The balance is the opponent: a weighing divides the possible answers three ways, and the
// plan must settle whichever part the balance picks. So it is a minimax over what is known (CoinSuspicion),
// small because coins of a kind are alike; w weighings can settle at most 3^w possibilities, which cuts
// it. From coins alone the answer is Dyson's (1946): w weighings do for three to (3^w - 3) / 2 coins, so
// twelve in three; with a good coin to hand, one more.
/// <summary>Plans the weighings that find a false coin and whether it is heavy or light.</summary>
public sealed class FalseCoinPlan
{
    private const int Outcomes = 3;

    // Whether a state can be settled in a number of weighings, and by which pans first.
    private readonly Dictionary<(CoinSuspicion State, int Weighings), (PanLoad Left, PanLoad Right)?> _plans = [];

    /// <summary>Finds the fewest weighings that always settle the matter.</summary>
    /// <param name="known">What is known, at least one coin still suspected.</param>
    /// <param name="atMost">The most weighings to consider, 0 or more.</param>
    /// <returns>The fewest, or -1 when that many never suffice.</returns>
    public int Fewest(CoinSuspicion known, int atMost)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(atMost);

        for (var weighings = 0; weighings <= atMost; weighings++)
        {
            if (Settles(known, weighings))
            {
                return weighings;
            }
        }

        return -1;
    }

    /// <summary>Finds what to weigh first when the matter can be settled in a number of weighings.</summary>
    /// <param name="known">What is known.</param>
    /// <param name="weighings">How many weighings are left, one or more.</param>
    /// <param name="left">What goes in the left pan.</param>
    /// <param name="right">What goes in the right pan, as many coins.</param>
    /// <returns>Whether that many weighings suffice and one is needed.</returns>
    public bool TryFirst(CoinSuspicion known, int weighings, out PanLoad left, out PanLoad right)
    {
        (left, right) = Settles(known, weighings) && _plans.TryGetValue((known, weighings), out var pans) && pans is { } found
            ? found
            : default;

        return left.Count > 0;
    }

    /// <summary>Finds what is known once the balance has answered.</summary>
    /// <param name="known">What was known.</param>
    /// <param name="left">What lay in the left pan.</param>
    /// <param name="right">What lay in the right pan.</param>
    /// <param name="outcome">What the balance showed.</param>
    /// <returns>What is known now; coins cleared by the answer are good.</returns>
    public static CoinSuspicion After(CoinSuspicion known, PanLoad left, PanLoad right, WeighingOutcome outcome)
    {
        var coins = known.Either + known.Heavy + known.Light + known.Good;
        var (either, heavy, light) = outcome switch
        {
            WeighingOutcome.LeftHeavier => (0, left.Either + left.Heavy, right.Either + right.Light),
            WeighingOutcome.RightHeavier => (0, right.Either + right.Heavy, left.Either + left.Light),
            _ => (known.Either - left.Either - right.Either, known.Heavy - left.Heavy - right.Heavy, known.Light - left.Light - right.Light),
        };

        return new(either, heavy, light, coins - either - heavy - light);
    }

    private bool Settles(CoinSuspicion known, int weighings)
    {
        if (known.Possibilities <= 1)
        {
            return true;
        }

        if (weighings == 0 || known.Possibilities > Math.Pow(Outcomes, weighings))
        {
            return false;
        }

        if (!_plans.TryGetValue((known, weighings), out var plan))
        {
            plan = FirstWeighing(known, weighings);
            _plans[(known, weighings)] = plan;
        }

        return plan is not null;
    }

    // Tries every pair of pans that hold as many coins, good ones making up the smaller; pans exchanged
    // are the same weighing, and good coins in both pans tell nothing.
    private (PanLoad Left, PanLoad Right)? FirstWeighing(CoinSuspicion known, int weighings)
    {
        foreach (var left in Loads(known.Either, known.Heavy, known.Light))
        {
            foreach (var right in Loads(known.Either - left.Either, known.Heavy - left.Heavy, known.Light - left.Light))
            {
                var missing = left.Count - right.Count;

                if (left.Count == 0 || missing < 0 || missing > known.Good)
                {
                    continue;
                }

                var filled = right with { Good = missing };

                if (Enum.GetValues<WeighingOutcome>().All(outcome => Settles(After(known, left, filled, outcome), weighings - 1)))
                {
                    return (left, filled);
                }
            }
        }

        return null;
    }

    // Every choice of so many coins of each kind at most, none of them known good.
    private static IEnumerable<PanLoad> Loads(int either, int heavy, int light)
    {
        for (var first = 0; first <= either; first++)
        {
            for (var second = 0; second <= heavy; second++)
            {
                for (var third = 0; third <= light; third++)
                {
                    yield return new(first, second, third, 0);
                }
            }
        }
    }
}
