namespace DSAExperimentation.Mechanisms.ChangePropagation;

/// <summary>A dirty-set change-propagation graph over a finite acyclic computation DAG.</summary>
public sealed class ComputationGraph
{
    private readonly Dictionary<int, Node> _nodes = [];
    private readonly Dictionary<int, List<int>> _dependents = [];
    private readonly List<int> _lastOrder = [];

    /// <summary>Adds a computation node, which the next recomputation evaluates.</summary>
    /// <param name="id">The node id.</param>
    /// <param name="dependencies">The prerequisite node ids, which may be added later.</param>
    /// <param name="evaluate">The evaluator over dependency values; for a node without any, its value until an input is set.</param>
    /// <exception cref="ArgumentException">There is a node with this id already.</exception>
    public void AddNode(int id, IReadOnlyList<int> dependencies, Func<IReadOnlyList<double>, double> evaluate)
    {
        ArgumentNullException.ThrowIfNull(dependencies);
        ArgumentNullException.ThrowIfNull(evaluate);

        if (!_nodes.TryAdd(id, new Node(id, [.. dependencies], evaluate) { Dirty = true }))
        {
            throw new ArgumentException($"There is a node {id} already.", nameof(id));
        }

        _dependents.TryAdd(id, []);

        foreach (var dependency in dependencies)
        {
            if (!_dependents.TryGetValue(dependency, out var list))
            {
                list = [];
                _dependents[dependency] = list;
            }

            list.Add(id);
        }
    }

    /// <summary>The evaluation order of the last Evaluate call.</summary>
    public IReadOnlyList<int> LastEvaluationOrder => _lastOrder;

    /// <summary>Reads the last value of a node.</summary>
    /// <param name="id">The node id.</param>
    /// <returns>The computed value.</returns>
    public double ValueOf(int id) => _nodes[id].HasValue
        ? _nodes[id].Value
        : throw new InvalidOperationException("The node has not been evaluated.");

    /// <summary>The number of evaluations a node has performed.</summary>
    /// <param name="id">The node id.</param>
    /// <returns>The count.</returns>
    public int EvaluationCount(int id) => _nodes[id].EvaluationCount;

    /// <summary>Changes an input node's value and marks it and every dependent dirty.</summary>
    /// <param name="id">The input node id.</param>
    /// <param name="value">The new value.</param>
    public void SetInput(int id, double value)
    {
        var node = _nodes[id];

        if (node.Dependencies.Count != 0)
        {
            throw new InvalidOperationException("Only source nodes are inputs.");
        }

        node.InputValue = value;
        MarkDirty(id);
    }

    /// <summary>Re-evaluates only dirty nodes in a valid topological order.</summary>
    public void RecomputeDirty()
    {
        _lastOrder.Clear();

        foreach (var id in TopologicalOrder())
        {
            var node = _nodes[id];

            if (!node.Dirty)
            {
                continue;
            }

            node.Value = node.InputValue ?? node.Evaluate([.. node.Dependencies.Select(dependency => _nodes[dependency].Value)]);
            node.HasValue = true;
            node.Dirty = false;
            node.EvaluationCount++;
            _lastOrder.Add(id);
        }
    }

    // What depends on a dirty node is dirty already, so the marking stops there. A chain of nodes can be as long as the
    // graph is large, so the nodes still to mark wait in a list and not in calls.
    private void MarkDirty(int changed)
    {
        _nodes[changed].Dirty = true;
        var marked = new Stack<int>([changed]);

        while (marked.TryPop(out var node))
        {
            foreach (var dependent in _dependents[node].Where(dependent => !_nodes[dependent].Dirty))
            {
                _nodes[dependent].Dirty = true;
                marked.Push(dependent);
            }
        }
    }

    private List<int> TopologicalOrder()
    {
        if (_dependents.Keys.Where(id => !_nodes.ContainsKey(id)).ToArray() is [var missing, ..])
        {
            throw new InvalidOperationException($"A node depends on node {missing}, which was never added.");
        }

        var inDegree = _nodes.ToDictionary(pair => pair.Key, pair => pair.Value.Dependencies.Count);
        var queue = new Queue<int>(_nodes.Keys.Where(id => inDegree[id] == 0).Order());
        var order = new List<int>();

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            order.Add(current);

            foreach (var dependent in _dependents[current])
            {
                inDegree[dependent]--;

                if (inDegree[dependent] == 0)
                {
                    queue.Enqueue(dependent);
                }
            }
        }

        if (order.Count != _nodes.Count)
        {
            throw new InvalidOperationException("The computation graph contains a cycle.");
        }

        return order;
    }

    private sealed class Node(int id, List<int> dependencies, Func<IReadOnlyList<double>, double> evaluate)
    {
        public int Id { get; } = id;

        public List<int> Dependencies { get; } = dependencies;

        public Func<IReadOnlyList<double>, double> Evaluate { get; } = evaluate;

        public double Value { get; set; }

        public double? InputValue { get; set; }

        public bool HasValue { get; set; }

        public bool Dirty { get; set; }

        public int EvaluationCount { get; set; }
    }
}
