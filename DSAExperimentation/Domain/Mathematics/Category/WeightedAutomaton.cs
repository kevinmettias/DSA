using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Domain.Mathematics.Category;

// Reading a symbol is one weighted step over the transitions that carry that symbol (WeightedStep,
// Program Y proof B), so the edges are grouped by their symbol once, when the automaton is made, and a
// word of n symbols takes n steps over the edges of its own symbols instead of n passes over all of them.
// A symbol the automaton has no transition for leaves every state with the semiring's Zero, which is what
// a step over no edges gives, so no case of its own is needed.
//
// The weight of a word is the sum over its accepting paths of the product along each, which is one number whatever the
// order only if the laws hold. They may hold up to rounding: the answer is then off by a little of the sum of the
// paths' sizes.
/// <summary>A semiring-weighted automaton over a finite alphabet.</summary>
/// <typeparam name="TWeight">The weight type.</typeparam>
/// <typeparam name="TSemiring">The semiring witness.</typeparam>
public sealed class WeightedAutomaton<TWeight, TSemiring>
    where TSemiring : struct, IRoundedSemiring<TWeight>
{
    private readonly Dictionary<char, List<(TWeight Weight, int Target)>[]> _bySymbol = [];
    private readonly List<(TWeight Weight, int Target)>[] _noEdges;
    private readonly int _stateCount;

    /// <summary>Creates a weighted automaton from its edges.</summary>
    /// <param name="stateCount">The number of states.</param>
    /// <param name="edges">The weighted transitions.</param>
    /// <exception cref="ArgumentOutOfRangeException">A transition leaves or enters a state the automaton has not got.</exception>
    public WeightedAutomaton(int stateCount, IReadOnlyList<(int From, char Symbol, int To, TWeight Weight)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stateCount);
        ArgumentNullException.ThrowIfNull(edges);
        _stateCount = stateCount;
        _noEdges = States();

        foreach (var (from, symbol, to, weight) in edges)
        {
            if ((uint)from >= (uint)stateCount || (uint)to >= (uint)stateCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(edges), (from, to), "A transition leaves or enters a state the automaton has not got.");
            }

            if (!_bySymbol.TryGetValue(symbol, out var leaving))
            {
                leaving = States();
                _bySymbol.Add(symbol, leaving);
            }

            leaving[from].Add((weight, to));
        }

        List<(TWeight Weight, int Target)>[] States() =>
            [.. Enumerable.Range(0, stateCount).Select(_ => new List<(TWeight Weight, int Target)>())];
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
        Array.Fill(current, TSemiring.Zero);
        current[initial] = TSemiring.One;

        foreach (var symbol in input)
        {
            var leaving = _bySymbol.TryGetValue(symbol, out var found) ? found : _noEdges;
            current = WeightedStep.Over<TSemiring, TWeight, ListEdges<int, TWeight>, WeightedAdjacencyArray<TWeight>>(
                new(leaving), current, _stateCount);
        }

        var total = TSemiring.Zero;
        foreach (var (state, finalWeight) in finalWeights)
        {
            total = TSemiring.Add(total, TSemiring.Multiply(current[state], finalWeight));
        }

        return total;
    }
}
