using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>One transition of a transducer.</summary>
/// <typeparam name="TWeight">The weight type.</typeparam>
/// <param name="From">The state it leaves.</param>
/// <param name="Read">The symbol it reads, or null for none.</param>
/// <param name="Written">The symbol it writes, or null for none.</param>
/// <param name="To">The state it enters.</param>
/// <param name="Weight">Its weight.</param>
public readonly record struct TransducerEdge<TWeight>(int From, char? Read, char? Written, int To, TWeight Weight);

// A weighted automaton gives a weight to a word, and a transducer to a pair of words: the sum over all ways that read the
// first and write the second, each the product of its transitions. It is a matrix whose rows and columns are words, and
// running one transducer on what another writes multiplies the matrices.
/// <summary>A machine that turns words into words, every way of doing so having a weight in a semiring.</summary>
/// <typeparam name="TWeight">The weight type.</typeparam>
/// <typeparam name="TSemiring">The semiring witness.</typeparam>
public sealed class WeightedTransducer<TWeight, TSemiring>
    where TSemiring : struct, ISemiring<TWeight>
{
    private readonly int _stateCount;
    private readonly int _start;
    private readonly TransducerEdge<TWeight>[] _edges;
    private readonly TWeight[] _final;
    private readonly TWeight[,] _silent;

    /// <summary>Creates a transducer.</summary>
    /// <param name="stateCount">The number of states.</param>
    /// <param name="start">The state in which it starts.</param>
    /// <param name="edges">The transitions.</param>
    /// <param name="finalWeights">The weight of ending in a state. Other states have weight 0.</param>
    /// <exception cref="ArgumentException">Transitions that neither read nor write go in circles that keep adding weight. A sum without end is not taken, even where it has a value, as 1 + ½ + ¼ + … has.</exception>
    public WeightedTransducer(
        int stateCount, int start, IEnumerable<TransducerEdge<TWeight>> edges, IReadOnlyDictionary<int, TWeight> finalWeights)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stateCount);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(finalWeights);
        (_stateCount, _start, _edges) = (stateCount, start, [.. edges]);
        _final = [.. Enumerable.Range(0, stateCount).Select(state => finalWeights.TryGetValue(state, out var weight) ? weight : TSemiring.Zero)];
        _silent = SilentWays();
    }

    /// <summary>The weight of turning one word into another.</summary>
    /// <param name="read">The word that is read.</param>
    /// <param name="written">The word that is written.</param>
    /// <returns>The sum over all ways.</returns>
    public TWeight Weigh(string read, string written)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(written);
        var weights = new TWeight[read.Length + 1, written.Length + 1][];
        for (var past = 0; past <= read.Length; past++)
        {
            for (var done = 0; done <= written.Length; done++)
            {
                TWeight[] here = [.. Enumerable.Range(0, _stateCount).Select(state =>
                    past + done == 0 && state == _start ? TSemiring.One : TSemiring.Zero)];
                foreach (var edge in _edges)
                {
                    var (before, earlier) = (past - (edge.Read is null ? 0 : 1), done - (edge.Written is null ? 0 : 1));
                    if ((before, earlier) != (past, done) && before >= 0 && earlier >= 0
                        && (edge.Read is null || edge.Read == read[before]) && (edge.Written is null || edge.Written == written[earlier]))
                    {
                        here[edge.To] = TSemiring.Add(here[edge.To], TSemiring.Multiply(weights[before, earlier][edge.From], edge.Weight));
                    }
                }

                // Following the edges that neither read nor write is one weighted step over the table of
                // all such ways (WeightedStep, Program Y proof B): every pair has an entry, so the step
                // reads them all.
                weights[past, done] = WeightedStep.OverEveryPair<TSemiring, TWeight, ArrayWeights<TWeight>>(new(_silent), here);
            }
        }

        return Sum(state => TSemiring.Multiply(weights[read.Length, written.Length][state], _final[state]));
    }

    // Transitions of the two machines are paired when what one writes the other reads. When the first writes nothing or
    // the second reads nothing, it can also move alone, and the same two ways could then be interleaved in several orders
    // and count several times. The third part of the state allows one order: first both together, then one of them alone
    // until the next symbol is handed over. This is the filter of Mohri, Pereira and Riley. The semiring must be
    // commutative, since the weights of the two ways are interleaved.
    /// <summary>The transducer that turns x into z with the sum, over all y, of turning x into y here and y into z there.</summary>
    /// <param name="next">The transducer that reads what this one writes.</param>
    /// <returns>The composed transducer.</returns>
    public WeightedTransducer<TWeight, TSemiring> Then(WeightedTransducer<TWeight, TSemiring> next)
    {
        ArgumentNullException.ThrowIfNull(next);
        const int together = 0;
        const int firstAlone = 1;
        const int secondAlone = 2;
        var edges = new List<TransducerEdge<TWeight>>();
        foreach (var first in _edges)
        {
            foreach (var second in next._edges.Where(second => second.Read == first.Written))
            {
                var weight = TSemiring.Multiply(first.Weight, second.Weight);
                foreach (var order in first.Written is null ? (int[])[together] : [together, firstAlone, secondAlone])
                {
                    edges.Add(new(State(first.From, second.From, order), first.Read, second.Written, State(first.To, second.To, together), weight));
                }
            }
        }

        foreach (var order in (int[])[together, firstAlone])
        {
            edges.AddRange(_edges.Where(first => first.Written is null).SelectMany(first => Enumerable.Range(0, next._stateCount).Select(still =>
                new TransducerEdge<TWeight>(State(first.From, still, order), first.Read, null, State(first.To, still, firstAlone), first.Weight))));
        }

        foreach (var order in (int[])[together, secondAlone])
        {
            edges.AddRange(next._edges.Where(second => second.Read is null).SelectMany(second => Enumerable.Range(0, _stateCount).Select(still =>
                new TransducerEdge<TWeight>(State(still, second.From, order), null, second.Written, State(still, second.To, secondAlone), second.Weight))));
        }

        var final = Enumerable.Range(0, _stateCount * next._stateCount * 3).ToDictionary(
            state => state,
            state => TSemiring.Multiply(_final[state / 3 / next._stateCount], next._final[state / 3 % next._stateCount]));
        return new WeightedTransducer<TWeight, TSemiring>(final.Count, State(_start, next._start, together), edges, final);

        int State(int first, int second, int order) => (((first * next._stateCount) + second) * 3) + order;
    }

    // The sum over all ways that neither read nor write, by their number of steps. Without circles it ends after as many
    // steps as there are states, and with circles that do not improve on standing still it no longer changes by then.
    private TWeight[,] SilentWays()
    {
        var silent = _edges.Where(edge => edge.Read is null && edge.Written is null).ToArray();
        var (total, longest) = (Unit(), Unit());
        for (var steps = 1; steps <= _stateCount && silent.Length > 0; steps++)
        {
            var (longer, before) = (new TWeight[_stateCount, _stateCount], total);
            total = new TWeight[_stateCount, _stateCount];
            for (var from = 0; from < _stateCount; from++)
            {
                for (var to = 0; to < _stateCount; to++)
                {
                    longer[from, to] = silent.Where(edge => edge.To == to).Aggregate(TSemiring.Zero, (sum, edge) =>
                        TSemiring.Add(sum, TSemiring.Multiply(longest[from, edge.From], edge.Weight)));
                    total[from, to] = TSemiring.Add(before[from, to], longer[from, to]);
                }
            }

            if (total.Cast<TWeight>().SequenceEqual(before.Cast<TWeight>()))
            {
                return total;
            }

            longest = longer;
        }

        return silent.Length == 0 ? total : throw new ArgumentException("The transitions that neither read nor write go in circles that keep adding weight.");
    }

    private TWeight[,] Unit()
    {
        var unit = new TWeight[_stateCount, _stateCount];
        for (var from = 0; from < _stateCount; from++)
        {
            for (var to = 0; to < _stateCount; to++)
            {
                unit[from, to] = from == to ? TSemiring.One : TSemiring.Zero;
            }
        }

        return unit;
    }

    private TWeight Sum(Func<int, TWeight> weight) =>
        Enumerable.Range(0, _stateCount).Aggregate(TSemiring.Zero, (sum, state) => TSemiring.Add(sum, weight(state)));
}
