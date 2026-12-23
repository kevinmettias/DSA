using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A semiring-weighted automaton over a finite alphabet.</summary>
/// <typeparam name="TWeight">The weight type.</typeparam>
/// <typeparam name="TSemiring">The semiring witness.</typeparam>
public sealed class WeightedAutomaton<TWeight, TSemiring>
    where TSemiring : struct, ISemiring<TWeight>
{
    private readonly IReadOnlyList<(int From, char Symbol, int To, TWeight Weight)> _edges;
    private readonly int _stateCount;

    /// <summary>Creates a weighted automaton from its edges.</summary>
    /// <param name="stateCount">The number of states.</param>
    /// <param name="edges">The weighted transitions.</param>
    public WeightedAutomaton(int stateCount, IReadOnlyList<(int From, char Symbol, int To, TWeight Weight)> edges)
    {
        _stateCount = stateCount;
        _edges = edges;
    }

    /// <summary>Evaluates the total weight of all accepting paths for an input word.</summary>
    /// <param name="input">The input word.</param>
    /// <param name="initial">The start state.</param>
    /// <param name="finalWeights">Final weights per state; absent states contribute Zero.</param>
    /// <returns>The semiring sum of weighted path products.</returns>
    public TWeight Evaluate(string input, int initial, IReadOnlyDictionary<int, TWeight> finalWeights)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(finalWeights);
        var current = new TWeight[_stateCount];
        for (var state = 0; state < _stateCount; state++)
        {
            current[state] = TSemiring.Zero;
        }

        current[initial] = TSemiring.One;

        foreach (var symbol in input)
        {
            var next = new TWeight[_stateCount];
            for (var state = 0; state < _stateCount; state++)
            {
                next[state] = TSemiring.Zero;
            }

            foreach (var (from, edgeSymbol, to, weight) in _edges)
            {
                if (edgeSymbol != symbol)
                {
                    continue;
                }

                var product = TSemiring.Multiply(current[from], weight);
                next[to] = TSemiring.Add(next[to], product);
            }

            current = next;
        }

        var total = TSemiring.Zero;
        foreach (var (state, finalWeight) in finalWeights)
        {
            total = TSemiring.Add(total, TSemiring.Multiply(current[state], finalWeight));
        }

        return total;
    }
}
