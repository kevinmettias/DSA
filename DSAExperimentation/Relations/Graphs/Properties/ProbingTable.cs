using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using DSAExperimentation.Products.Sequences.Arrays;

namespace DSAExperimentation.Relations.Graphs.Properties;

// An open-addressing table under a static identity (program S, R5): keys and values in two parallel arrays
// whose length is a power of two, a key found by probing linearly from its home slot. There is no chain and
// no per-entry link - the collision resolution HashMap and Dictionary do by chaining is done here by
// position. The property contracts have no removal, so a slot once filled stays filled until Clear and no
// tombstone is needed. The home slot multiplies the identity's hash by the golden ratio and keeps the top
// bits, so a hash that varies only in its high or low bits still spreads; the table doubles before it is
// half full, which keeps probe runs short.
internal sealed class ProbingTable<TVertex, TValue, TIdentity>
    where TVertex : notnull
    where TIdentity : struct, IVertexIdentity<TVertex>
{
    private const int InitialCapacity = 8;

    // The table doubles before more than one slot in this many is filled.
    private const int SlotsPerKey = 2;
    private const uint GoldenRatio = 0x9E3779B9u;
    private const int HashBits = 32;

    private TVertex[] _keys = new TVertex[InitialCapacity];
    private TValue[] _values = new TValue[InitialCapacity];
    private bool[] _filled = new bool[InitialCapacity];
    private int _count;

    // Reads the value kept for a vertex, if one was set since the last Clear.
    public bool TryGetValue(TVertex vertex, [MaybeNullWhen(false)] out TValue value)
    {
        var slot = SlotOf(vertex);

        if (!_filled[slot])
        {
            value = default;
            return false;
        }

        value = _values[slot];
        return true;
    }

    // Keeps a value for a vertex, in the vertex's slot if it has one, else in the empty slot its probe ends at.
    public void Set(TVertex vertex, TValue value)
    {
        var slot = SlotOf(vertex);

        if (!_filled[slot])
        {
            if ((_count + 1) * SlotsPerKey > _keys.Length)
            {
                Grow();
                slot = SlotOf(vertex);
            }

            _filled[slot] = true;
            _keys[slot] = vertex;
            _count++;
        }

        _values[slot] = value;
    }

    // Doubles the arrays and puts every key back by probing from its home slot in the new length.
    private void Grow()
    {
        var (keys, values, filled) = (_keys, _values, _filled);
        var capacity = keys.Length * ArrayGrowth.GrowthFactor;
        (_keys, _values, _filled) = (new TVertex[capacity], new TValue[capacity], new bool[capacity]);

        for (var slot = 0; slot < keys.Length; slot++)
        {
            if (filled[slot])
            {
                var home = SlotOf(keys[slot]);
                _filled[home] = true;
                _keys[home] = keys[slot];
                _values[home] = values[slot];
            }
        }
    }

    // Empties every slot, keeping the arrays.
    public void Clear()
    {
        Array.Clear(_filled);
        Array.Clear(_keys);
        Array.Clear(_values);
        _count = 0;
    }

    // The slot holding the vertex, or the first empty slot of its probe from the home slot.
    private int SlotOf(TVertex vertex)
    {
        var mask = _keys.Length - 1;
        var slot = (int)(((uint)TIdentity.HashOf(vertex) * GoldenRatio) >> (HashBits - BitOperations.Log2((uint)_keys.Length)));

        while (_filled[slot] && !TIdentity.Same(_keys[slot], vertex))
        {
            slot = (slot + 1) & mask;
        }

        return slot;
    }
}
