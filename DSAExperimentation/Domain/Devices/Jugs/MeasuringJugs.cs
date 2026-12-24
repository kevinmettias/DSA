using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Devices.Jugs;

// Jugs without marks: all one can do for certain is fill one, empty one, or pour one into another until
// the first is empty or the second full. So the volumes that come up are whole-number combinations of the
// capacities, multiples of their greatest common divisor, and every such multiple that fits comes up
// (Bezout); 3 and 5 measure 4 and 3 and 6 do not. The jugs are the moves alone (ITransition), and what can
// be measured and how soon is a walk's to find.
/// <summary>Measuring jugs with no marks: filling, emptying and pouring.</summary>
public readonly struct MeasuringJugs : ITransition<JugVolumes>
{
    private readonly ImmutableArray<int> _capacities;

    /// <summary>Sets out some jugs.</summary>
    /// <param name="capacities">What each holds when full, one or more jugs of one or more.</param>
    public MeasuringJugs(params ReadOnlySpan<int> capacities)
    {
        ArgumentOutOfRangeException.ThrowIfZero(capacities.Length);

        foreach (var capacity in capacities)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        }

        _capacities = [.. capacities];
    }

    /// <summary>Every jug empty.</summary>
    public JugVolumes Empty => new([.. new int[_capacities.Length]]);

    /// <summary>Counts what can be done: each jug filled, each emptied, and each poured into each other one.</summary>
    /// <param name="state">What the jugs hold; an action may leave it unchanged.</param>
    /// <returns>The number of actions, the square of the jugs and one jug more: n fills, n empties and n(n - 1) pours.</returns>
    public int MoveCount(JugVolumes state) => _capacities.Length * (_capacities.Length + 1);

    /// <summary>Does one thing.</summary>
    /// <param name="state">What the jugs hold.</param>
    /// <param name="move">The action: jug m filled, then jug m - n emptied, then the pours, by the jug poured from and then the one poured into.</param>
    /// <returns>What they hold afterwards.</returns>
    public JugVolumes Next(JugVolumes state, int move)
    {
        var jugs = _capacities.Length;

        if (move < jugs)
        {
            return new(state.Volumes.SetItem(move, _capacities[move]));
        }

        if (move < 2 * jugs)
        {
            return new(state.Volumes.SetItem(move - jugs, 0));
        }

        var (from, other) = Math.DivRem(move - (2 * jugs), jugs - 1);

        // The other jugs in order leave out the one poured from.
        var into = other < from ? other : other + 1;
        var poured = Math.Min(state[from], _capacities[into] - state[into]);

        return new(state.Volumes.SetItem(from, state[from] - poured).SetItem(into, state[into] + poured));
    }
}
