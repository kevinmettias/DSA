using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// A trie stored as one map of labelled edges (program S; the graph-general arm of IPrefixMap): every edge of the
// whole tree is an entry from a (state, letter) pair to the state it reaches, the way a general labelled graph
// keeps its adjacency, rather than a child store inside each node. The topology is a tree because Set only ever
// adds an edge to a fresh state; the representation would hold any labelled graph. Against Trie, whose nodes own
// their children under an injected store, each step of a walk is one hash of a pair into one shared table.
/// <summary>A string map with prefix queries, its trie held as one map of labelled edges.</summary>
/// <typeparam name="TValue">The value each key maps to.</typeparam>
public sealed class EdgeMapTrie<TValue> : IPrefixMap<TValue>
{
    private const int Root = 0;

    private readonly Dictionary<(int State, char Letter), int> _edges = [];
    private readonly List<bool> _isKey = [false];
    private readonly List<TValue?> _values = [default];

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <inheritdoc/>
    public void Set(string key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        var state = Root;

        foreach (var letter in key)
        {
            state = ChildOrNew(state, letter);
        }

        CountIfNew(state);
        _values[state] = value;
    }

    /// <inheritdoc/>
    public bool HasKey(string key) => StateOf(key) is { } state && _isKey[state];

    /// <inheritdoc/>
    public bool TryGetValue(string key, out TValue value)
    {
        if (StateOf(key) is not { } state || !_isKey[state])
        {
            // presumption: allow -- value is only meaningful when this returns true, the standard
            // TryGetValue out-parameter contract.
            value = default!;
            return false;
        }

        value = _values[state]!;
        return true;
    }

    /// <inheritdoc/>
    public bool HasPrefix(string prefix)
    {
        ArgumentNullException.ThrowIfNull(prefix);

        if (prefix.Length == 0)
        {
            return Count > 0;
        }

        return StateOf(prefix) is not null;
    }

    // The state a letter leads to from another, made with a fresh edge when there is none.
    private int ChildOrNew(int state, char letter)
    {
        if (_edges.TryGetValue((state, letter), out var child))
        {
            return child;
        }

        child = _isKey.Count;
        _edges.Add((state, letter), child);
        _isKey.Add(false);
        _values.Add(default);

        return child;
    }

    private void CountIfNew(int state)
    {
        if (!_isKey[state])
        {
            _isKey[state] = true;
            Count++;
        }
    }

    // The state the whole key leads to from the root, or none when an edge is missing.
    private int? StateOf(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var state = Root;

        foreach (var letter in key)
        {
            if (!_edges.TryGetValue((state, letter), out state))
            {
                return null;
            }
        }

        return state;
    }
}
