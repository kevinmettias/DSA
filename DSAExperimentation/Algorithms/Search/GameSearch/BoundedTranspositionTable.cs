using System.Numerics;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// A transposition table of fixed size (program S, R5): a resource strategy beside the unbounded tables
// (TranspositionTable's dictionary, PropertyMapTranspositionTable over any property map), as a game engine
// keeps one - a power-of-two array of slots, each holding one position and its entry, the slot chosen from
// the position's hash under a static identity. It never grows: when a different position wants an occupied
// slot, the replacement policy decides which entry stays. A recall answers only for the very position the
// slot holds, so what is evicted is merely searched again; the search's values are those of a search with
// no table, which its tests check with a table small enough to evict constantly.
//
// A struct over shared arrays, so a search's copy of it uses the one table.
/// <summary>A transposition table of a fixed number of slots, displacing entries by a replacement policy.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TScore">The score type.</typeparam>
/// <typeparam name="TIdentity">Which positions are the same position, and their hash.</typeparam>
/// <typeparam name="TReplacement">Which entry stays when two positions want one slot.</typeparam>
public readonly struct BoundedTranspositionTable<TState, TScore, TIdentity, TReplacement> : ITranspositionTable<TState, TScore>
    where TState : notnull
    where TScore : INumber<TScore>, IMinMaxValue<TScore>
    where TIdentity : struct, IVertexIdentity<TState>
    where TReplacement : struct, ITableReplacement
{
    private const int LargestSlotBits = 30;
    private const uint GoldenRatio = 0x9E3779B9u;
    private const int HashBits = 32;

    private readonly TState[] _positions;
    private readonly TableEntry<TScore>[] _entries;
    private readonly bool[] _filled;
    private readonly int _shift;

    /// <summary>Creates an empty table of 2^slotBits slots.</summary>
    /// <param name="slotBits">The base-two logarithm of the number of slots, from 1 to 30.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="slotBits"/> is outside 1 to 30.</exception>
    public BoundedTranspositionTable(int slotBits)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(slotBits, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(slotBits, LargestSlotBits);
        var slots = 1 << slotBits;
        _positions = new TState[slots];
        _entries = new TableEntry<TScore>[slots];
        _filled = new bool[slots];
        _shift = HashBits - slotBits;
    }

    /// <inheritdoc/>
    public bool TryRecall(TState state, out TableEntry<TScore> entry)
    {
        var slot = SlotOf(state);

        if (_filled[slot] && TIdentity.Same(_positions[slot], state))
        {
            entry = _entries[slot];
            return true;
        }

        entry = default;
        return false;
    }

    /// <inheritdoc/>
    public void Remember(TState state, TableEntry<TScore> entry)
    {
        var slot = SlotOf(state);
        var isFree = !_filled[slot] || TIdentity.Same(_positions[slot], state);

        if (isFree || TReplacement.ShouldReplace(_entries[slot], entry))
        {
            _positions[slot] = state;
            _entries[slot] = entry;
            _filled[slot] = true;
        }
    }

    // The slot a position hashes to: the identity's hash times the golden ratio, its top bits.
    private int SlotOf(TState state) => (int)(((uint)TIdentity.HashOf(state) * GoldenRatio) >> _shift);
}
