using DSAExperimentation.DataStructures.Associative.Bitwise;

namespace DSAExperimentation.DataStructures.Sequences.Text;

/// <summary>Burrows-Wheeler transform, inverse via LF mapping, and an FM-index search structure.</summary>
public static class BurrowsWheeler
{
    /// <summary>Transforms text into its BWT last column and primary index.</summary>
    /// <param name="text">The input text.</param>
    /// <returns>The last column and the primary rotation index.</returns>
    public static (string LastColumn, int PrimaryIndex) Transform(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (text.Length == 0)
        {
            return (string.Empty, 0);
        }

        var rotations = new List<(string Rotation, int Index)>();

        for (var index = 0; index < text.Length; index++)
        {
            rotations.Add((text[index..] + text[..index], index));
        }

        rotations.Sort((left, right) => string.CompareOrdinal(left.Rotation, right.Rotation));
        var lastColumn = new char[text.Length];

        for (var rank = 0; rank < rotations.Count; rank++)
        {
            lastColumn[rank] = rotations[rank].Rotation[^1];
        }

        var primary = rotations.FindIndex(entry => entry.Index == 0);
        return (new string(lastColumn), primary);
    }

    /// <summary>Inverts the BWT using the LF mapping.</summary>
    /// <param name="lastColumn">The BWT last column.</param>
    /// <param name="primary">The primary rotation index.</param>
    /// <returns>The reconstructed text.</returns>
    public static string Inverse(string lastColumn, int primary)
    {
        ArgumentNullException.ThrowIfNull(lastColumn);

        if (lastColumn.Length == 0)
        {
            return string.Empty;
        }

        var sorted = lastColumn.Order().ToArray();
        var next = new Dictionary<char, int>();

        foreach (var character in sorted.Distinct())
        {
            next[character] = Array.IndexOf(sorted, character);
        }

        var lf = new int[lastColumn.Length];

        for (var index = 0; index < lastColumn.Length; index++)
        {
            lf[index] = next[lastColumn[index]];
            next[lastColumn[index]]++;
        }

        var text = new char[lastColumn.Length];
        var current = primary;

        for (var position = lastColumn.Length - 1; position >= 0; position--)
        {
            text[position] = lastColumn[current];
            current = lf[current];
        }

        return new string(text);
    }
}

/// <summary>A finite FM-index supporting backward search over the BWT.</summary>
public sealed class FmIndex
{
    private readonly string _lastColumn;
    private readonly Dictionary<char, (int Low, int High)> _ranges;
    private readonly Dictionary<char, RankSelectBitVector> _bitVectors;

    /// <summary>Builds an FM-index from text.</summary>
    /// <param name="text">The text.</param>
    public FmIndex(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var (lastColumn, primary) = BurrowsWheeler.Transform(text);
        _lastColumn = lastColumn;
        PrimaryIndex = primary;
        _ranges = [];
        _bitVectors = [];

        var sorted = lastColumn.Order().ToArray();

        foreach (var character in sorted.Distinct())
        {
            var low = Array.IndexOf(sorted, character);
            var high = low + sorted.Count(item => item == character);
            _ranges[character] = (low, high);
            _bitVectors[character] = new RankSelectBitVector(lastColumn.Select(item => item == character).ToArray());
        }
    }

    /// <summary>The number of occurrences of the pattern.</summary>
    /// <param name="pattern">The search pattern.</param>
    /// <returns>The occurrence count.</returns>
    public int Count(string pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        var low = 0;
        var high = _lastColumn.Length;

        for (var index = pattern.Length - 1; index >= 0; index--)
        {
            var character = pattern[index];

            if (!_ranges.TryGetValue(character, out var range))
            {
                return 0;
            }

            var bitVector = _bitVectors[character];
            var newLow = range.Low + bitVector.Rank1(low);
            var newHigh = range.Low + bitVector.Rank1(high);
            low = newLow;
            high = newHigh;

            if (low >= high)
            {
                return 0;
            }
        }

        return high - low;
    }

    /// <summary>The primary BWT index.</summary>
    public int PrimaryIndex { get; }

    /// <summary>Reconstructs the indexed text through the LF mapping.</summary>
    /// <returns>The original text.</returns>
    public string Reconstruct() => BurrowsWheeler.Inverse(_lastColumn, PrimaryIndex);
}

/// <summary>De Bruijn graph of k-mers with Hierholzer Eulerian walk assembly.</summary>
public static class DeBruijnAssembly
{
    /// <summary>Assembles kmers into an Eulerian sequence when an Eulerian path exists.</summary>
    /// <param name="kmers">The k-mers as edges over (k-1)-mer vertices.</param>
    /// <returns>The assembled sequence, or null when no Eulerian path exists.</returns>
    public static string? Assemble(IReadOnlyList<string> kmers)
    {
        ArgumentNullException.ThrowIfNull(kmers);

        if (kmers.Count == 0)
        {
            return string.Empty;
        }

        var k = kmers[0].Length;

        if (kmers.Any(kmer => kmer.Length != k))
        {
            throw new ArgumentException("All k-mers must have the same length.", nameof(kmers));
        }

        if (k <= 1)
        {
            return string.Concat(kmers);
        }

        var adjacency = new Dictionary<string, Queue<string>>();
        var indegree = new Dictionary<string, int>();

        foreach (var kmer in kmers)
        {
            var from = kmer[..^1];
            var to = kmer[1..];

            if (!adjacency.TryGetValue(from, out var edges))
            {
                edges = new Queue<string>();
                adjacency[from] = edges;
            }

            edges.Enqueue(to);
            indegree[to] = indegree.GetValueOrDefault(to) + 1;
            indegree.TryAdd(from, indegree.GetValueOrDefault(from));
        }

        var start = adjacency.Keys
            .FirstOrDefault(vertex => adjacency[vertex].Count > indegree.GetValueOrDefault(vertex))
            ?? adjacency.Keys.First();
        var stack = new Stack<string>();
        var trail = new List<string>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            var vertex = stack.Peek();

            if (adjacency.TryGetValue(vertex, out var edges) && edges.Count > 0)
            {
                stack.Push(edges.Dequeue());
            }
            else
            {
                trail.Add(stack.Pop());
            }
        }

        trail.Reverse();

        if (trail.Count != kmers.Count + 1)
        {
            return null;
        }

        var assembled = trail[0];

        for (var index = 1; index < trail.Count; index++)
        {
            assembled += trail[index][^1];
        }

        return assembled;
    }
}
