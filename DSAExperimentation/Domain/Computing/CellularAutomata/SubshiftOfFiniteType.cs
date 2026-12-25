using System.Numerics;
using DSAExperimentation.Algorithms.Matrices.Spectra;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Adjacency;

namespace DSAExperimentation.Domain.Computing.CellularAutomata;

// The rows of symbols, infinite both ways, in which none of some words occurs. With m the length of the longest word, whether a symbol
// may come next depends on the m - 1 before it, so the rows are the paths, infinite both ways, through a finite graph: a vertex for
// each block of m - 1 symbols and an edge for each allowed block of m. Vertices that no such path visits are dropped first, since a
// word may avoid the forbidden ones and still occur in no row, having no way to go on.
/// <summary>The infinite rows of symbols that avoid finitely many words.</summary>
public sealed class SubshiftOfFiniteType
{
    private readonly int _symbolCount;
    private readonly int[][] _forbidden;
    private readonly int _memory;

    // The allowed blocks that occur in some row, each with its number, and the numbers that can follow each.
    private readonly Dictionary<string, int> _blocks;
    private readonly int[][] _next;

    /// <summary>Creates the shift that avoids some words.</summary>
    /// <param name="symbolCount">How many symbols there are: 0, 1, ….</param>
    /// <param name="forbidden">The words that may not occur, none of them empty.</param>
    /// <exception cref="ArgumentException">A word is empty or has another symbol.</exception>
    public SubshiftOfFiniteType(int symbolCount, params IReadOnlyList<int[]> forbidden)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(symbolCount, 1);
        ArgumentNullException.ThrowIfNull(forbidden);

        if (forbidden.Any(word => word.Length == 0 || word.Any(symbol => symbol < 0 || symbol >= symbolCount)))
        {
            throw new ArgumentException($"A forbidden word needs symbols, from 0 to {symbolCount - 1}.", nameof(forbidden));
        }

        _symbolCount = symbolCount;
        _forbidden = [.. forbidden];
        _memory = Math.Max(1, forbidden.Select(word => word.Length).DefaultIfEmpty(1).Max() - 1);
        IEnumerable<int[]> blocks = [[]];

        for (var length = 0; length < _memory; length++)
        {
            blocks = [.. blocks.SelectMany(block => Enumerable.Range(0, symbolCount).Select(symbol => (int[])[.. block, symbol])).Where(Avoids)];
        }

        var kept = blocks.ToDictionary(KeyOf);

        while (true)
        {
            var reached = kept.Values.SelectMany(Followers).Select(KeyOf).ToHashSet();
            var alive = kept.Where(pair => reached.Contains(pair.Key) && Followers(pair.Value).Any(next => kept.ContainsKey(KeyOf(next)))).ToDictionary();

            if (alive.Count == kept.Count)
            {
                break;
            }

            kept = alive;
        }

        _blocks = kept.Keys.Select((key, index) => (key, index)).ToDictionary(pair => pair.key, pair => pair.index);
        _next = [.. kept.Values.Select(block => Followers(block).Select(KeyOf).Where(_blocks.ContainsKey).Select(key => _blocks[key]).ToArray())];
    }

    /// <summary>Whether no row avoids all the words.</summary>
    public bool IsEmpty => _blocks.Count == 0;

    /// <summary>Whether any two words that occur can occur in one row, the second after the first.</summary>
    public bool IsIrreducible => !IsEmpty && Enumerable.Range(0, _next.Length).All(start => ReachableFrom(start).Count == _next.Length);

    /// <summary>Whether a word contains none of the forbidden ones.</summary>
    /// <param name="word">The symbols.</param>
    /// <returns>True when it contains none. It may still occur in no row.</returns>
    public bool Avoids(IReadOnlyList<int> word)
    {
        ArgumentNullException.ThrowIfNull(word);
        return _forbidden.All(ban => Enumerable.Range(0, Math.Max(0, word.Count - ban.Length + 1))
            .All(start => !Enumerable.Range(0, ban.Length).All(offset => word[start + offset] == ban[offset])));
    }

    /// <summary>Whether a word occurs in some row of the shift.</summary>
    /// <param name="word">The symbols.</param>
    /// <returns>True when it does.</returns>
    public bool Occurs(IReadOnlyList<int> word)
    {
        ArgumentNullException.ThrowIfNull(word);
        return word.Count < _memory
            ? _blocks.Keys.Any(key => key == KeyOf(word) || word.Count == 0 || key.StartsWith(KeyOf(word) + ' ', StringComparison.Ordinal))
            : Avoids(word) && Enumerable.Range(0, word.Count - _memory + 1).All(start => _blocks.ContainsKey(KeyOf(word.Skip(start).Take(_memory))));
    }

    /// <summary>How many words of a length occur.</summary>
    /// <param name="length">The length.</param>
    /// <returns>The number of words.</returns>
    public BigInteger CountWords(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        if (length < _memory)
        {
            return _blocks.Keys.Select(key => string.Join(' ', key.Split(' ').Take(length))).Distinct().Count();
        }

        var counts = Enumerable.Repeat(BigInteger.One, _next.Length).ToArray();

        for (var step = _memory; step < length; step++)
        {
            counts = StepBack(counts);
        }

        return Sum(counts);
    }

    /// <summary>How many rows repeat after a number of symbols, whether or not they also repeat earlier.</summary>
    /// <param name="period">The number of symbols, at least 1.</param>
    /// <returns>The number of rows.</returns>
    public BigInteger CountPeriodic(int period)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(period, 1);
        return Sum(Enumerable.Range(0, _next.Length).Select(start =>
        {
            var counts = Enumerable.Range(0, _next.Length).Select(block => block == start ? BigInteger.One : BigInteger.Zero).ToArray();

            for (var step = 0; step < period; step++)
            {
                counts = StepBack(counts);
            }

            return counts[start];
        }));
    }

    // The number of words of length n grows like the n-th power of the largest eigenvalue of the graph's matrix.
    /// <summary>The growth rate of the number of words: the limit of log(words of length n)/n.</summary>
    /// <returns>The entropy in nats, or minus infinity when no row is left.</returns>
    public double Entropy()
    {
        if (IsEmpty)
        {
            return double.NegativeInfinity;
        }

        var matrix = new double[_next.Length, _next.Length];

        foreach (var (from, to) in _next.SelectMany((successors, from) => successors.Select(to => (from, to))))
        {
            matrix[from, to] = 1;
        }

        return Math.Log(SchurDecomposition.Of(matrix).Eigenvalues.Max(value => value.Magnitude));
    }

    private static BigInteger Sum(IEnumerable<BigInteger> numbers) => numbers.Aggregate(BigInteger.Zero, BigInteger.Add);

    private static string KeyOf(IEnumerable<int> block) => string.Join(' ', block);

    private IEnumerable<int[]> Followers(int[] block) =>
        Enumerable.Range(0, _symbolCount).Where(symbol => Avoids([.. block, symbol])).Select(symbol => (int[])[.. block[1..], symbol]);

    // How many words each block begins: the sum over the blocks that may follow it of how many words
    // those begin. That is one weighted step read backwards over the graph of blocks, whose edges all
    // weigh One (WeightedStep, Program Y proof B), so no table of ones is built and only the edges the
    // graph has are read.
    private BigInteger[] StepBack(BigInteger[] counts) =>
        WeightedStep.Back<
            PlusTimes<BigInteger>,
            BigInteger,
            UnitEdges<PlusTimes<BigInteger>, BigInteger, OffsetChildren>,
            UnitWeights<PlusTimes<BigInteger>, BigInteger, OffsetChildren, AdjacencyArraySuccessors>>(
            new(new(_next)), counts, _next.Length);

    private HashSet<int> ReachableFrom(int start)
    {
        var reached = new HashSet<int>();
        var waiting = new Stack<int>(_next[start]);

        while (waiting.TryPop(out var block))
        {
            if (reached.Add(block))
            {
                foreach (var next in _next[block])
                {
                    waiting.Push(next);
                }
            }
        }

        return reached;
    }
}
