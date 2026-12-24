using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Algorithms.Search.LocalSearch;

// A walk that always takes a better neighbor and takes a worse one with the probability e^(−loss/temperature). At a
// fixed temperature it visits each state in proportion to e^(−cost/temperature), provided a neighbor is proposed as
// often as it proposes back. A slowly falling temperature therefore gathers the walk in the cheapest states, where a
// walk that only goes down stops in the first hollow.
/// <summary>A search for a cheap state that goes uphill less and less often.</summary>
public static class SimulatedAnnealing
{
    private const double UnitsInARandomWord = 4294967296.0;

    /// <summary>Walks from a state and returns the cheapest one met.</summary>
    /// <typeparam name="TState">The states, which the walk does not change.</typeparam>
    /// <param name="start">The first state.</param>
    /// <param name="neighbor">Makes a neighbor of a state, given a source of numbers below a bound.</param>
    /// <param name="cost">The cost of a state.</param>
    /// <param name="temperature">The temperature at each step, counted from 0; at 0 only downhill steps are taken.</param>
    /// <param name="steps">The number of steps.</param>
    /// <param name="seed">The seed of the random choices.</param>
    /// <returns>The cheapest state met and its cost.</returns>
    public static (TState State, double Cost) Minimize<TState>(
        TState start, Func<TState, Func<int, int>, TState> neighbor, Func<TState, double> cost, Func<int, double> temperature,
        int steps, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(neighbor);
        ArgumentNullException.ThrowIfNull(cost);
        ArgumentNullException.ThrowIfNull(temperature);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        var random = new Pcg32(seed);
        var here = (State: start, Cost: cost(start));
        var best = here;

        for (var step = 0; step < steps; step++)
        {
            var proposed = neighbor(here.State, Below);
            var there = (State: proposed, Cost: cost(proposed));
            var loss = there.Cost - here.Cost;
            if (loss <= 0.0 || Fraction() < Math.Exp(-loss / temperature(step)))
            {
                here = there;
                best = here.Cost < best.Cost ? here : best;
            }
        }

        return best;

        double Fraction() => random.NextUInt32() / UnitsInARandomWord;

        int Below(int bound) => (int)(Fraction() * bound);
    }
}
