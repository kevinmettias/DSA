using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.DataStructures.Storage;

/// <summary>A structure-of-arrays component store partitioned by component-set archetypes.</summary>
public sealed class ColumnarArchetypeStore
{
    private readonly SlotMap<Location> _entities = new();
    private readonly Dictionary<string, Archetype> _archetypes = [];

    /// <summary>Creates an entity with the given component signature and returns its handle.</summary>
    /// <param name="components">The component names the entity carries.</param>
    /// <returns>The entity handle.</returns>
    public SlotKey Create(params string[] components)
    {
        ArgumentNullException.ThrowIfNull(components);
        var signature = Signature(components);

        if (!_archetypes.TryGetValue(signature, out var archetype))
        {
            archetype = new Archetype(components.ToArray());
            _archetypes[signature] = archetype;
        }

        var row = archetype.AddKey(default);
        var key = _entities.Insert(new Location(archetype, row));
        archetype.Keys[row] = key;
        return key;
    }

    /// <summary>The number of live entities.</summary>
    public int Count => _entities.Count;

    /// <summary>Sets a component value on a live entity.</summary>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The entity handle.</param>
    /// <param name="component">The component name.</param>
    /// <param name="value">The value.</param>
    public void Set<T>(SlotKey entity, string component, T value)
    {
        if (!_entities.TryGet(entity, out var location))
        {
            throw new ArgumentException("The entity handle is stale.", nameof(entity));
        }

        location.Archetype.Set(location.Row, component, value);
    }

    /// <summary>Reads a component value from a live entity.</summary>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The entity handle.</param>
    /// <param name="component">The component name.</param>
    /// <returns>The value.</returns>
    public T Get<T>(SlotKey entity, string component)
    {
        if (!_entities.TryGet(entity, out var location))
        {
            throw new ArgumentException("The entity handle is stale.", nameof(entity));
        }

        return (T)location.Archetype.Get(location.Row, component)!;
    }

    /// <summary>Removes a live entity.</summary>
    /// <param name="entity">The entity handle.</param>
    /// <returns>True when removed; false for a stale handle.</returns>
    public bool Remove(SlotKey entity)
    {
        if (!_entities.TryGet(entity, out var location))
        {
            return false;
        }

        var moved = location.Archetype.RemoveRow(location.Row);

        if (moved is { } movedKey)
        {
            _entities.TryUpdate(movedKey, new Location(location.Archetype, location.Row));
        }

        return _entities.Remove(entity);
    }

    /// <summary>Returns live entities carrying all requested components.</summary>
    /// <param name="components">The required component names.</param>
    /// <returns>The matching entity handles.</returns>
    public IReadOnlyList<SlotKey> Query(params string[] components)
    {
        ArgumentNullException.ThrowIfNull(components);
        var required = components.ToHashSet(StringComparer.Ordinal);
        var result = new List<SlotKey>();

        foreach (var archetype in _archetypes.Values)
        {
            if (!required.All(archetype.Components.Contains))
            {
                continue;
            }

            for (var row = 0; row < archetype.Keys.Count; row++)
            {
                if (_entities.TryGet(archetype.Keys[row], out _))
                {
                    result.Add(archetype.Keys[row]);
                }
            }
        }

        return result;
    }

    private static string Signature(IEnumerable<string> components) =>
        string.Join("|", components.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));

    private readonly record struct Location(Archetype Archetype, int Row);

    private sealed class Archetype
    {
        public Archetype(string[] components)
        {
            Components = components.ToHashSet(StringComparer.Ordinal);

            foreach (var component in components)
            {
                Columns[component] = [];
            }
        }

        public HashSet<string> Components { get; }

        public Dictionary<string, List<object?>> Columns { get; } = new(StringComparer.Ordinal);

        public List<SlotKey> Keys { get; } = [];

        public int AddKey(SlotKey key)
        {
            var row = Keys.Count;
            Keys.Add(key);

            foreach (var column in Columns.Values)
            {
                column.Add(null);
            }

            return row;
        }

        public void Set(int row, string component, object? value) => Columns[component][row] = value;

        public object? Get(int row, string component) => Columns[component][row];

        public SlotKey? RemoveRow(int row)
        {
            var last = Keys.Count - 1;
            var moved = row == last ? (SlotKey?)null : Keys[last];
            Keys[row] = Keys[last];
            Keys.RemoveAt(last);

            foreach (var column in Columns.Values)
            {
                column[row] = column[last];
                column.RemoveAt(last);
            }

            return moved;
        }
    }
}
