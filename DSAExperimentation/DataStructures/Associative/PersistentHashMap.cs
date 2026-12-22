using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.DataStructures.Associative;

// A persistent hash array-mapped trie: five-bit radix levels, path-copying Set/Remove, and
// structural sharing of every untouched branch with the prior version. Hash collisions are kept
// in a small leaf list; prior versions are immutable values over the same node objects.
/// <summary>An immutable path-copying hash array-mapped trie map.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class PersistentHashMap<TKey, TValue>
    where TKey : notnull
{
    private readonly TrieNode? _root;

    private PersistentHashMap(TrieNode? root)
    {
        _root = root;
    }

    /// <summary>The empty persistent map.</summary>
    public static PersistentHashMap<TKey, TValue> Empty { get; } = new(null);

    /// <summary>The number of keys.</summary>
    public int Count => _root?.Count ?? 0;

    /// <summary>Reads a key.</summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="value">The value when present.</param>
    /// <returns>True when present.</returns>
    public bool TryGetValue(TKey key, out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        var hash = StableHash.Of(key);

        if (_root is not null && _root.TryGet(hash, key, 0, out var found))
        {
            value = found!;
            return true;
        }

        value = default!;
        return false;
    }

    /// <summary>Returns a new map with one key set, sharing all untouched trie branches.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    /// <returns>The updated persistent map.</returns>
    public PersistentHashMap<TKey, TValue> Set(TKey key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        var hash = StableHash.Of(key);
        var root = _root is null
            ? new LeafNode(hash, [(key, value)])
            : _root.Set(hash, key, value, 0);
        return new PersistentHashMap<TKey, TValue>(root);
    }

    /// <summary>Returns a new map without a key, sharing untouched branches.</summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>The updated persistent map.</returns>
    public PersistentHashMap<TKey, TValue> Remove(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_root is null)
        {
            return this;
        }

        var root = _root.Remove(StableHash.Of(key), key, 0);
        return root is null ? Empty : new PersistentHashMap<TKey, TValue>(root);
    }

    /// <summary>Counts trie node objects shared by reference with another version.</summary>
    /// <param name="other">The other version.</param>
    /// <returns>The number of shared node objects.</returns>
    public int SharedNodeCount(PersistentHashMap<TKey, TValue> other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return TrieNode.SharedCount(_root, other._root);
    }

    private abstract class TrieNode
    {
        protected const int BitsPerLevel = 5;

        public abstract int Count { get; }

        public abstract bool TryGet(uint hash, TKey key, int shift, out TValue value);

        public abstract TrieNode Set(uint hash, TKey key, TValue value, int shift);

        public abstract TrieNode? Remove(uint hash, TKey key, int shift);

        public static int SharedCount(TrieNode? left, TrieNode? right)
        {
            if (ReferenceEquals(left, right))
            {
                return left is null ? 0 : 1 + ChildSharedCount(left, right!);
            }

            if (left is null || right is null)
            {
                return 0;
            }

            return ChildSharedCount(left, right);
        }

        private static int ChildSharedCount(TrieNode left, TrieNode right) =>
            left is BranchNode leftBranch && right is BranchNode rightBranch
                ? leftBranch.Children.Select((child, index) =>
                    child is null ? 0 : SharedCount(child, rightBranch.Children[index])).Sum()
                : 0;
    }

    private sealed class LeafNode : TrieNode
    {
        private readonly uint _hash;
        private readonly List<(TKey Key, TValue Value)> _entries;

        public uint HashValue => _hash;

        public LeafNode(uint hash, List<(TKey Key, TValue Value)> entries)
        {
            _hash = hash;
            _entries = entries;
        }

        public override int Count => _entries.Count;

        public override bool TryGet(uint hash, TKey key, int shift, out TValue value)
        {
            if (hash != _hash)
            {
                value = default!;
                return false;
            }

            foreach (var entry in _entries)
            {
                if (EqualityComparer<TKey>.Default.Equals(entry.Key, key))
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default!;
            return false;
        }

        public override TrieNode Set(uint hash, TKey key, TValue value, int shift)
        {
            if (hash == _hash)
            {
                var entries = new List<(TKey Key, TValue Value)>(_entries);
                var replaced = false;

                for (var index = 0; index < entries.Count; index++)
                {
                    if (EqualityComparer<TKey>.Default.Equals(entries[index].Key, key))
                    {
                        entries[index] = (key, value);
                        replaced = true;
                        break;
                    }
                }

                if (!replaced)
                {
                    entries.Add((key, value));
                }

                return new LeafNode(hash, entries);
            }

            return BranchNode.CreateDifferingBranch(this, _hash, new LeafNode(hash, [(key, value)]), hash, shift);
        }

        public override TrieNode? Remove(uint hash, TKey key, int shift)
        {
            if (hash != _hash)
            {
                return this;
            }

            var entries = _entries.Where(entry => !EqualityComparer<TKey>.Default.Equals(entry.Key, key)).ToList();
            return entries.Count == 0 ? null : new LeafNode(hash, entries);
        }
    }

    private sealed class BranchNode : TrieNode
    {
        public TrieNode?[] Children { get; } = new TrieNode?[32];

        public override int Count => Children.Sum(child => child?.Count ?? 0);

        public static TrieNode CreateDifferingBranch(
            TrieNode first,
            uint firstHash,
            TrieNode second,
            uint secondHash,
            int shift)
        {
            var branch = new BranchNode();
            var firstSlot = (int)((firstHash >> shift) & 31);
            var secondSlot = (int)((secondHash >> shift) & 31);

            if (firstSlot != secondSlot)
            {
                branch.Children[firstSlot] = first;
                branch.Children[secondSlot] = second;
            }
            else
            {
                branch.Children[firstSlot] = CreateDifferingBranch(first, firstHash, second, secondHash, shift + BitsPerLevel);
            }

            return branch;
        }

        public override bool TryGet(uint hash, TKey key, int shift, out TValue value)
        {
            var slot = (int)((hash >> shift) & 31);
            var child = Children[slot];

            if (child is null)
            {
                value = default!;
                return false;
            }

            return child.TryGet(hash, key, shift + BitsPerLevel, out value);
        }

        public override TrieNode Set(uint hash, TKey key, TValue value, int shift)
        {
            var slot = (int)((hash >> shift) & 31);
            var branch = Clone();
            var child = Children[slot];
            branch.Children[slot] = child is null ? new LeafNode(hash, [(key, value)]) : child.Set(hash, key, value, shift + BitsPerLevel);
            return branch;
        }

        public override TrieNode? Remove(uint hash, TKey key, int shift)
        {
            var slot = (int)((hash >> shift) & 31);
            var child = Children[slot];

            if (child is null)
            {
                return this;
            }

            var updated = child.Remove(hash, key, shift + BitsPerLevel);

            var branch = Clone();
            branch.Children[slot] = updated;

            if (updated is null)
            {
                var remaining = Children.Where(other => other is not null).ToArray();

                if (remaining.Length == 1 && remaining[0] is LeafNode)
                {
                    return remaining[0];
                }
            }

            return branch;
        }

        private BranchNode Clone()
        {
            var branch = new BranchNode();
            Array.Copy(Children, branch.Children, Children.Length);
            return branch;
        }

    }
}
