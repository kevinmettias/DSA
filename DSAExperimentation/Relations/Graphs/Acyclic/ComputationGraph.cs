using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic;

// A node is made from nodes that exist, so the graph has no cycle and no missing node, and the order in which nodes were
// added is one in which every node comes after what it depends on. It has a value from the start, and Set brings every
// value up to date before it returns, so a value read is never missing and never old.
//
// A change is followed in that order from the inputs on. A node is evaluated when something it reads came out different,
// and then once, however many of them did. One that comes out the same stops the change there.
/// <summary>Values computed from other values, of which a change recomputes no more than it reaches.</summary>
/// <typeparam name="TValue">The values, compared to see whether a change goes on.</typeparam>
public sealed class ComputationGraph<TValue>
{
    private int _count;

    /// <summary>Adds a value that is given and not computed.</summary>
    /// <param name="value">The value at first.</param>
    /// <returns>The input, which <see cref="Set(Input, TValue)"/> changes.</returns>
    public Input AddInput(TValue value) => new(this, _count++, value);

    /// <summary>Adds a computed value and computes it.</summary>
    /// <param name="dependencies">What it is computed from.</param>
    /// <param name="evaluate">Computes it from their values, which come in the same order.</param>
    /// <returns>The node.</returns>
    /// <exception cref="ArgumentException">A dependency belongs to another graph.</exception>
    public Node AddNode(IReadOnlyList<Node> dependencies, Func<IReadOnlyList<TValue>, TValue> evaluate)
    {
        ArgumentNullException.ThrowIfNull(dependencies);
        ArgumentNullException.ThrowIfNull(evaluate);
        RequireOwn(dependencies, nameof(dependencies));
        var node = new Node(this, _count, evaluate([.. dependencies.Select(dependency => dependency.Value)]), [.. dependencies], evaluate);
        _count++;

        foreach (var dependency in node.Dependencies.Distinct())
        {
            dependency.Dependents.Add(node);
        }

        return node;
    }

    /// <summary>Changes an input and everything that follows from it.</summary>
    /// <param name="input">The input.</param>
    /// <param name="value">Its new value.</param>
    /// <returns>The nodes that were evaluated, in the order in which they were.</returns>
    /// <exception cref="ArgumentException">The input belongs to another graph.</exception>
    public IReadOnlyList<Node> Set(Input input, TValue value) => Set([(input, value)]);

    /// <summary>Changes several inputs together, so that a node which reads more than one of them is evaluated once.</summary>
    /// <param name="changes">The inputs and their new values. When an evaluation throws, nothing is changed.</param>
    /// <returns>The nodes that were evaluated, in the order in which they were.</returns>
    /// <exception cref="ArgumentException">An input belongs to another graph.</exception>
    public IReadOnlyList<Node> Set(IReadOnlyList<(Input Input, TValue Value)> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        RequireOwn(changes.Select(change => change.Input), nameof(changes));
        var changed = new Dictionary<Node, TValue>();
        var reached = new Heap<(Node Node, int Priority), ByPriorityOrder<Node, int>>();
        var evaluated = new List<Node>();

        foreach (var (input, value) in changes)
        {
            Change(input, value);
        }

        while (reached.TryPop(out var next))
        {
            // One entry for each changed dependency, all with the same place in the order, so they come one after another.
            if (evaluated.Count == 0 || evaluated[^1] != next.Node)
            {
                evaluated.Add(next.Node);
                Change(next.Node, next.Node.Evaluate([.. next.Node.Dependencies.Select(Current)]));
            }
        }

        foreach (var (node, value) in changed)
        {
            node.Value = value;
        }

        return evaluated;

        TValue Current(Node node) => changed.TryGetValue(node, out var value) ? value : node.Value;

        void Change(Node node, TValue value)
        {
            if (EqualityComparer<TValue>.Default.Equals(value, Current(node)))
            {
                return;
            }

            changed[node] = value;

            foreach (var dependent in node.Dependents)
            {
                reached.Push((dependent, dependent.Place));
            }
        }
    }

    private void RequireOwn(IEnumerable<Node> nodes, string name)
    {
        if (nodes.Any(node => node.Graph != this))
        {
            throw new ArgumentException("The node belongs to another graph.", name);
        }
    }

    /// <summary>A value of the graph.</summary>
    public class Node
    {
        internal Node(
            ComputationGraph<TValue> graph, int place, TValue value, IReadOnlyList<Node> dependencies, Func<IReadOnlyList<TValue>, TValue> evaluate)
        {
            (Graph, Place, Value) = (graph, place, value);
            (Dependencies, Evaluate) = (dependencies, evaluate);
        }

        /// <summary>The value, as the inputs are now.</summary>
        public TValue Value { get; internal set; }

        internal ComputationGraph<TValue> Graph { get; }

        internal int Place { get; }

        internal IReadOnlyList<Node> Dependencies { get; }

        internal Func<IReadOnlyList<TValue>, TValue> Evaluate { get; }

        internal List<Node> Dependents { get; } = [];
    }

    /// <summary>A value of the graph that is given and not computed.</summary>
    public sealed class Input : Node
    {
        internal Input(ComputationGraph<TValue> graph, int place, TValue value)
            : base(graph, place, value, [], _ => value)
        {
        }
    }
}
