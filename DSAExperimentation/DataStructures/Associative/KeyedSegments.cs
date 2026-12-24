using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.DataStructures.Associative;

// Keys dealt out among a few ordered lists, each key in one of them: what a cache policy that tells keys
// used once from keys used often keeps, with the keys it gave up lately in a list of their own. A map from
// each key to its node makes finding, moving and removing a key O(1), whichever list it is in.
/// <summary>Distinct keys divided among a fixed number of lists, the latest placed first in each.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public sealed class KeyedSegments<TKey>
    where TKey : notnull
{
    private const string EmptySegmentMessage = "The segment holds no key.";

    private readonly HashMap<TKey, DoublyLinkedListNode<(TKey Key, int Segment)>> _nodes = new();
    private readonly DoublyLinkedList<(TKey Key, int Segment)>[] _segments;

    /// <summary>The number of keys in all the segments.</summary>
    public int Count => _nodes.Count;

    /// <summary>Creates segments with no keys.</summary>
    /// <param name="segments">How many there are, at least 1.</param>
    public KeyedSegments(int segments)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(segments, 1);
        _segments = [.. Enumerable.Range(0, segments).Select(_ => new DoublyLinkedList<(TKey, int)>())];
    }

    /// <summary>Counts the keys of one segment.</summary>
    /// <param name="segment">The segment, counted from 0.</param>
    /// <returns>How many keys it holds.</returns>
    public int CountOf(int segment) => _segments[segment].Count;

    /// <summary>Finds which segment a key is in.</summary>
    /// <param name="key">The key.</param>
    /// <param name="segment">Its segment, or 0 when it is in none.</param>
    /// <returns>Whether it is in one.</returns>
    public bool TryFind(TKey key, out int segment)
    {
        var isFound = _nodes.TryGetValue(key, out var node);
        segment = isFound ? node.Value.Segment : 0;

        return isFound;
    }

    /// <summary>Puts a key first in a segment, taking it out of the one it was in.</summary>
    /// <param name="key">The key, new or not.</param>
    /// <param name="segment">The segment to put it in.</param>
    public void PlaceFirst(TKey key, int segment)
    {
        if (_nodes.TryGetValue(key, out var node))
        {
            _segments[node.Value.Segment].Remove(node);
        }
        else
        {
            node = new();
            _nodes.Set(key, node);
        }

        node.Value = (key, segment);
        _segments[segment].AddFront(node);
    }

    /// <summary>Reads the last key of a segment, of those in it the one placed longest ago.</summary>
    /// <param name="segment">The segment.</param>
    /// <returns>The key, which stays where it is.</returns>
    /// <exception cref="InvalidOperationException">The segment is empty.</exception>
    public TKey LastOf(int segment)
    {
        if (_segments[segment].Count == 0)
        {
            throw new InvalidOperationException(EmptySegmentMessage);
        }

        return _segments[segment].Back.Value.Key;
    }

    /// <summary>Takes the last key out of a segment.</summary>
    /// <param name="segment">The segment.</param>
    /// <returns>The key, which is then in none.</returns>
    /// <exception cref="InvalidOperationException">The segment is empty.</exception>
    public TKey TakeLast(int segment)
    {
        var key = LastOf(segment);
        Remove(key);

        return key;
    }

    /// <summary>Takes a key out of its segment.</summary>
    /// <param name="key">The key.</param>
    /// <returns>Whether it was in one.</returns>
    public bool Remove(TKey key)
    {
        if (!_nodes.TryGetValue(key, out var node))
        {
            return false;
        }

        _segments[node.Value.Segment].Remove(node);
        _nodes.TryRemove(key);

        return true;
    }
}
