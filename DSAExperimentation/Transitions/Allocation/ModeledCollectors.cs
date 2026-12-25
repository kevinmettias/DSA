namespace DSAExperimentation.Transitions.Allocation;

/// <summary>A modeled object graph with root references, not CLR memory.</summary>
public sealed class ModeledObjectGraph
{
    private readonly Dictionary<int, HashSet<int>> _edges = [];
    private readonly HashSet<int> _roots = [];

    /// <summary>The modeled object ids.</summary>
    public IReadOnlyCollection<int> Objects => _edges.Keys;

    /// <summary>Adds a modeled object node.</summary>
    /// <param name="id">The object id.</param>
    public void AddObject(int id) => _edges.TryAdd(id, []);

    /// <summary>Adds a reference from one object to another.</summary>
    /// <param name="from">The referencing object.</param>
    /// <param name="to">The referenced object.</param>
    public void AddReference(int from, int to)
    {
        _edges.TryAdd(from, []);
        _edges.TryAdd(to, []);
        _edges[from].Add(to);
    }

    /// <summary>Removes a reference between objects.</summary>
    /// <param name="from">The referencing object.</param>
    /// <param name="to">The referenced object.</param>
    public void RemoveReference(int from, int to)
    {
        if (_edges.TryGetValue(from, out var targets))
        {
            targets.Remove(to);
        }
    }

    /// <summary>Adds a root reference to an object.</summary>
    /// <param name="id">The root object.</param>
    public void AddRoot(int id)
    {
        _edges.TryAdd(id, []);
        _roots.Add(id);
    }

    /// <summary>Removes a root reference.</summary>
    /// <param name="id">The root object.</param>
    public void RemoveRoot(int id) => _roots.Remove(id);

    /// <summary>All objects reachable from any root, including the roots themselves.</summary>
    /// <returns>The reachable object ids.</returns>
    public HashSet<int> Reachable()
    {
        var visited = new HashSet<int>();
        var stack = new Stack<int>(_roots);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (!visited.Add(current))
            {
                continue;
            }

            foreach (var target in _edges[current])
            {
                stack.Push(target);
            }
        }

        return visited;
    }

    /// <summary>Outgoing references of an object.</summary>
    /// <param name="id">The object id.</param>
    /// <returns>The referenced ids.</returns>
    public IReadOnlyCollection<int> ReferencesOf(int id) =>
        _edges.TryGetValue(id, out var targets) ? targets : [];
}

/// <summary>Mark-sweep collection over a modeled object graph.</summary>
public static class MarkSweepCollector
{
    /// <summary>Returns exactly the unreachable objects as reclaimed garbage.</summary>
    /// <param name="graph">The modeled graph.</param>
    /// <returns>The reclaimed object ids.</returns>
    public static IReadOnlyList<int> Collect(ModeledObjectGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var reachable = graph.Reachable();
        return [.. graph.Objects.Where(id => !reachable.Contains(id)).Order()];
    }
}

/// <summary>Reference-counting reclamation, exact for acyclic garbage and conservative on cycles.</summary>
public sealed class ReferenceCountingCollector
{
    private readonly Dictionary<int, int> _counts = [];
    private readonly Dictionary<int, int> _rootCounts = [];
    private readonly Dictionary<int, List<int>> _references = [];

    /// <summary>Adds a modeled object with reference count zero.</summary>
    /// <param name="id">The object id.</param>
    public void AddObject(int id)
    {
        _counts.TryAdd(id, 0);
        _references.TryAdd(id, []);
    }

    /// <summary>
    /// Adds a counted reference from an object to a target. An object may hold several references to one target,
    /// and each is counted and has to be removed on its own.
    /// </summary>
    /// <param name="from">The referencing object id.</param>
    /// <param name="to">The referenced object id.</param>
    public void AddReference(int from, int to)
    {
        _references.TryAdd(from, []);
        _references.TryAdd(to, []);
        _counts.TryAdd(from, 0);
        _counts.TryAdd(to, 0);
        _references[from].Add(to);
        _counts[to]++;
    }

    /// <summary>Removes a reference, cascading frees when a count reaches zero.</summary>
    /// <param name="from">The referencing object id.</param>
    /// <param name="to">The referenced object id.</param>
    /// <returns>The objects freed by this decrement.</returns>
    public IReadOnlyList<int> RemoveReference(int from, int to)
    {
        if (!_references.TryGetValue(from, out var targets) || !targets.Remove(to))
        {
            return [];
        }

        return Decrement(to);
    }

    /// <summary>Increments a root reference to an object.</summary>
    /// <param name="id">The root object id.</param>
    public void AddRoot(int id)
    {
        _counts.TryAdd(id, 0);
        _references.TryAdd(id, []);
        _rootCounts[id] = _rootCounts.GetValueOrDefault(id) + 1;
        _counts[id]++;
    }

    /// <summary>Removes a root reference and cascades frees.</summary>
    /// <param name="id">The root object id.</param>
    /// <returns>The objects freed by this decrement, none when the object is not a root.</returns>
    public IReadOnlyList<int> RemoveRoot(int id)
    {
        var held = _rootCounts.GetValueOrDefault(id);
        if (held == 0)
        {
            return [];
        }

        _rootCounts[id] = held - 1;
        return Decrement(id);
    }

    /// <summary>The current reference count of an object (0 after free).</summary>
    /// <param name="id">The object id.</param>
    /// <returns>The count.</returns>
    public int CountOf(int id) => _counts.TryGetValue(id, out var count) ? count : 0;

    private IReadOnlyList<int> Decrement(int id)
    {
        var freed = new List<int>();
        var pending = new Queue<int>();
        pending.Enqueue(id);

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();

            if (!_counts.TryGetValue(current, out var count) || count <= 0)
            {
                continue;
            }

            _counts[current] = count - 1;

            if (_counts[current] == 0)
            {
                freed.Add(current);

                foreach (var target in _references[current])
                {
                    pending.Enqueue(target);
                }

                // The freed object's references are gone with it, so none can be removed a second time.
                _references[current].Clear();
            }
        }

        return freed;
    }
}

/// <summary>Generational reclamation collecting the nursery without scanning the old generation.</summary>
public sealed class GenerationalCollector
{
    private readonly HashSet<int> _nursery = [];
    private readonly HashSet<int> _old = [];
    private readonly HashSet<int> _roots = [];
    private readonly Dictionary<int, HashSet<int>> _edges = [];
    private readonly Dictionary<int, HashSet<int>> _incoming = [];
    private readonly Dictionary<int, HashSet<int>> _remembered = [];

    /// <summary>Allocates an object in the nursery.</summary>
    /// <param name="id">The object id.</param>
    public void Allocate(int id)
    {
        _nursery.Add(id);
        _edges.TryAdd(id, []);
        if (_incoming.TryGetValue(id, out var sources))
        {
            foreach (var source in sources)
            {
                if (_old.Contains(source))
                {
                    Remember(source, id);
                }
            }
        }
    }

    /// <summary>Promotes an object to the old generation.</summary>
    /// <param name="id">The object id.</param>
    public void Promote(int id)
    {
        _nursery.Remove(id);
        _old.Add(id);
        if (_edges.TryGetValue(id, out var targets))
        {
            foreach (var target in targets)
            {
                if (_nursery.Contains(target))
                {
                    Remember(id, target);
                }
            }
        }
    }

    /// <summary>Adds an edge, recording old-to-nursery references through the write barrier.</summary>
    /// <param name="from">The source object.</param>
    /// <param name="to">The target object.</param>
    public void AddEdge(int from, int to)
    {
        _edges.TryAdd(from, []);
        _edges.TryAdd(to, []);
        _edges[from].Add(to);
        if (!_incoming.TryGetValue(to, out var sources))
        {
            sources = [];
            _incoming[to] = sources;
        }

        sources.Add(from);
        if (_old.Contains(from) && _nursery.Contains(to))
        {
            Remember(from, to);
        }
    }

    /// <summary>Adds a root.</summary>
    /// <param name="id">The root id.</param>
    public void AddRoot(int id) => _roots.Add(id);

    /// <summary>The number of remembered old-to-nursery references.</summary>
    public int RememberedEdgeCount => _remembered.Values.Sum(targets => targets.Count);

    /// <summary>Removes nursery objects unreachable from roots and remembered old references.</summary>
    /// <returns>The reclaimed nursery object ids.</returns>
    public IReadOnlyList<int> CollectNursery()
    {
        var reachable = new HashSet<int>();
        var stack = new Stack<int>();

        foreach (var root in _roots)
        {
            if (_nursery.Contains(root) && reachable.Add(root))
            {
                stack.Push(root);
            }
        }

        foreach (var targets in _remembered.Values)
        {
            foreach (var target in targets)
            {
                if (_nursery.Contains(target) && reachable.Add(target))
                {
                    stack.Push(target);
                }
            }
        }

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (!_edges.TryGetValue(current, out var targets))
            {
                continue;
            }

            foreach (var target in targets)
            {
                if (_nursery.Contains(target) && reachable.Add(target))
                {
                    stack.Push(target);
                }
            }
        }

        var reclaimed = _nursery.Where(id => !reachable.Contains(id)).Order().ToList();

        foreach (var id in reclaimed)
        {
            _nursery.Remove(id);
            _edges.Remove(id);
            _incoming.Remove(id);
        }

        foreach (var source in _remembered.Keys.ToArray())
        {
            _remembered[source].RemoveWhere(target => !_nursery.Contains(target));
            if (_remembered[source].Count == 0)
            {
                _remembered.Remove(source);
            }
        }

        return reclaimed;
    }

    private void Remember(int from, int to)
    {
        if (!_remembered.TryGetValue(from, out var targets))
        {
            targets = [];
            _remembered[from] = targets;
        }

        targets.Add(to);
    }

    /// <summary>Says whether an object is still held in the old generation.</summary>
    /// <param name="id">The object id.</param>
    /// <returns>True when old-generation held.</returns>
    public bool IsOld(int id) => _old.Contains(id);
}
