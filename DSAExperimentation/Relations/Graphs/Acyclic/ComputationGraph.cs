using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic;

// A maintained fold in which each vertex brings its own way of combining: what a node makes of the values it reads is a
// function, and an input is a node that reads nothing and gives a constant. The graph, the order and the way a change is
// followed are EditableDag's and PushInOrder's.
//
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
    private readonly EditableDag _graph = new();
    private readonly List<Node> _nodes = [];
    private readonly List<Node> _evaluated = [];
    private readonly MaintainedFold<TValue, RecombineChildren<TValue, Evaluation>, PushInOrder> _values;

    /// <summary>Makes a graph without nodes.</summary>
    public ComputationGraph() => _values = new(_graph, new(new Evaluation(_nodes, _evaluated)));

    /// <summary>Adds a value that is given and not computed.</summary>
    /// <param name="value">The value at first.</param>
    /// <returns>The input, which <see cref="Set(Input, TValue)"/> changes.</returns>
    public Input AddInput(TValue value) => Add(new Input(this, _nodes.Count, value));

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

        // Computed before the node is made, so that nothing is added when that throws. The node gives this value until the
        // graph has taken it over.
        var value = evaluate([.. dependencies.Select(dependency => dependency.Value)]);
        var node = Add(new Node(this, _nodes.Count, _ => value), [.. dependencies.Select(dependency => dependency.Vertex)]);
        node.Evaluate = evaluate;

        return node;
    }

    /// <summary>Changes an input and everything that follows from it.</summary>
    /// <param name="input">The input.</param>
    /// <param name="value">Its new value.</param>
    /// <returns>The nodes that were evaluated, in the order in which they were.</returns>
    /// <exception cref="ArgumentException">The input belongs to another graph.</exception>
    public IReadOnlyList<Node> Set(Input input, TValue value) => Set([(input, value)]);

    /// <summary>Changes several inputs together, so that a node which reads more than one of them is evaluated once.</summary>
    /// <param name="changes">
    /// The inputs and their new values. When an evaluation throws, every value is again what it was; nodes that had a new
    /// one are evaluated once more for that.
    /// </param>
    /// <returns>The nodes that were evaluated, in the order in which they were.</returns>
    /// <exception cref="ArgumentException">An input belongs to another graph.</exception>
    public IReadOnlyList<Node> Set(IReadOnlyList<(Input Input, TValue Value)> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        RequireOwn(changes.Select(change => change.Input), nameof(changes));
        (Input Input, TValue Value)[] before = [.. changes.Select(change => (change.Input, change.Input.Value))];

        try
        {
            return Follow(changes);
        }
        catch
        {
            Follow(before);

            throw;
        }
    }

    private TNode Add<TNode>(TNode node, params ReadOnlySpan<int> dependencies)
        where TNode : Node
    {
        _nodes.Add(node);
        _graph.AddVertex(dependencies);
        _values.ResultAt(node.Vertex);

        return node;
    }

    private List<Node> Follow(IReadOnlyList<(Input Input, TValue Value)> changes)
    {
        _evaluated.Clear();

        foreach (var (input, value) in changes)
        {
            input.Evaluate = _ => value;
            _values.Refresh(input.Vertex);
        }

        if (changes.Count > 0)
        {
            // The schedule repairs all that is stale, whichever vertex is asked for.
            _values.ResultAt(changes[0].Input.Vertex);
        }

        return [.. _evaluated.Where(node => node is not Input)];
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
        internal Node(ComputationGraph<TValue> graph, int vertex, Func<IReadOnlyList<TValue>, TValue> evaluate) =>
            (Graph, Vertex, Evaluate) = (graph, vertex, evaluate);

        /// <summary>The value, as the inputs are now.</summary>
        public TValue Value => Graph._values.ResultAt(Vertex);

        internal ComputationGraph<TValue> Graph { get; }

        internal int Vertex { get; }

        internal Func<IReadOnlyList<TValue>, TValue> Evaluate { get; set; }
    }

    /// <summary>A value of the graph that is given and not computed.</summary>
    public sealed class Input : Node
    {
        internal Input(ComputationGraph<TValue> graph, int vertex, TValue value)
            : base(graph, vertex, _ => value)
        {
        }
    }

    // What a node makes of the values it reads is its own function.
    private readonly struct Evaluation(List<Node> nodes, List<Node> evaluated) : IFoldAlgebra<int, TValue>
    {
        public TValue Empty => default!;

        public TValue Combine(int node, ReadOnlySpan<TValue> children)
        {
            evaluated.Add(nodes[node]);

            return nodes[node].Evaluate(children.ToArray());
        }
    }
}
