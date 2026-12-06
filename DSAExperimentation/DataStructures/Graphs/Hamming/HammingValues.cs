namespace DSAExperimentation.DataStructures.Graphs.Hamming;

// The value representation a Hamming graph's vertices need to be dense: no HammingNode per string, so
// a walk's visited set can be a bool array keyed by the string's own rank. HammingGraph names no value
// it holds beyond TryGetNode, so the set is the values a caller supplies - the same ones it handed
// Build - and, for the graph form, the graph's Root, which Build always seeds even when the values omit
// it. The rank table is the one identity every value's index is read from (ARCHITECTURE 3.2, 13.7).
/// <summary>The distinct strings a Hamming representation ranks, each one its own dense index.</summary>
/// <param name="ordered">The ranked strings, in rank order.</param>
/// <param name="ranks">Each string's rank, the inverse of <paramref name="ordered"/>.</param>
public sealed class HammingValues(string[] ordered, Dictionary<string, int> ranks)
{
    /// <summary>How many distinct strings the representation ranks.</summary>
    public int Count => ordered.Length;

    /// <summary>Builds the representation over a value set, in the order the values are given.</summary>
    /// <param name="values">The strings to rank; a repeated string shares one rank.</param>
    /// <returns>The representation, one rank per distinct value.</returns>
    public static HammingValues Build(IEnumerable<string> values) => BuildRanked(values, root: null);

    // The graph form: the value set plus the graph's root, which Build seeds whether or not the values
    // include it, so every node the reference graph holds is a vertex of this universe.
    /// <summary>Builds the representation over a graph's values, appending its root when the values omit it.</summary>
    /// <param name="graph">The graph whose root is added when the values do not hold it.</param>
    /// <param name="values">
    /// The strings to rank, in the order given; a repeated string shares one rank. Every value the graph
    /// was built over must appear here, since only its root is added for it.
    /// </param>
    /// <returns>The representation, one rank per distinct value plus the graph's root.</returns>
    public static HammingValues Build(HammingGraph graph, IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(graph);

        return BuildRanked(values, graph.Root.Value);
    }

    internal string ValueAt(int rank)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rank);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(rank, ordered.Length);

        return ordered[rank];
    }

    internal bool TryRankOf(string value, out int rank) => ranks.TryGetValue(value, out rank);

    private static HammingValues BuildRanked(IEnumerable<string> values, string? root)
    {
        ArgumentNullException.ThrowIfNull(values);

        var ranks = new Dictionary<string, int>(StringComparer.Ordinal);
        var ordered = new List<string>();

        foreach (var value in values)
        {
            if (ranks.TryAdd(value, ordered.Count))
            {
                ordered.Add(value);
            }
        }

        if (root is not null && ranks.TryAdd(root, ordered.Count))
        {
            ordered.Add(root);
        }

        return new HammingValues([.. ordered], ranks);
    }
}
