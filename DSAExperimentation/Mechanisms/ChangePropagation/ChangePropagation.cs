namespace DSAExperimentation.Mechanisms.ChangePropagation;

/// <summary>A dirty-set change-propagation graph over a finite acyclic computation DAG.</summary>
public sealed class ComputationGraph
{
    private readonly Dictionary<int, Node> _nodes = [];
    private readonly Dictionary<int, List<int>> _dependents = [];
    private readonly List<int> _lastOrder = [];

    /// <summary>Adds a computation node.</summary>
    /// <param name="id">The node id.</param>
    /// <param name="dependencies">The prerequisite node ids.</param>
    /// <param name="evaluate">The evaluator over dependency values.</param>
    public void AddNode(int id, IReadOnlyList<int> dependencies, Func<IReadOnlyList<double>, double> evaluate)
    {
        ArgumentNullException.ThrowIfNull(dependencies);
        ArgumentNullException.ThrowIfNull(evaluate);
        _nodes[id] = new Node(id, [.. dependencies], evaluate);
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
        MarkDirty(id, new HashSet<int>());
    }

    /// <summary>Re-evaluates only dirty nodes in a valid topological order.</summary>
    public void RecomputeDirty()
    {
        _lastOrder.Clear();
        var order = TopologicalOrder(X => _nodes[X].Dependencies);

        foreach (var id in order)
        {
            var node = _nodes[id];

            if (!node.InputValue.HasValue && !node.Dirty)
            {
                continue;
            }

            if (node.Dependencies.Count == 0)
            {
                if (!node.Dirty)
                {
                    continue;
                }

                node.Value = node.InputValue ?? 0.0;
                node.HasValue = true;
                node.Dirty = false;
                node.EvaluationCount++;
                _lastOrder.Add(id);
                continue;
            }

            if (!node.Dirty && node.HasValue)
            {
                continue;
            }

            var inputs = node.Dependencies.Select(dependency => _nodes[dependency].Value).ToArray();
            node.Value = node.Evaluate(inputs);
            node.HasValue = true;
            node.Dirty = false;
            node.EvaluationCount++;
            _lastOrder.Add(id);
        }
    }

    private void MarkDirty(int node, HashSet<int> visited)
    {
        if (!visited.Add(node))
        {
            return;
        }

        _nodes[node].Dirty = true;

        if (!_dependents.TryGetValue(node, out var dependents))
        {
            return;
        }

        foreach (var dependent in dependents)
        {
            MarkDirty(dependent, visited);
        }
    }

    private List<int> TopologicalOrder(Func<int, IReadOnlyList<int>> dependencies)
    {
        var inDegree = _nodes.Keys.ToDictionary(id => id, id => dependencies(id).Count);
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
