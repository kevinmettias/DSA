namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

// Reduced ordered binary decision diagrams (ROBDDs): a canonical DAG for Boolean functions over
// ordered variables, with the apply operation, negation and equivalence by node identity.
/// <summary>A reduced ordered binary decision diagram manager.</summary>
public sealed class BddManager
{
    private readonly List<Node> _nodes =
    [
        new Node(-1, 0, 0),
        new Node(-1, 1, 1),
    ];

    private readonly Dictionary<(int Variable, int Low, int High), int> _unique = new();
    private readonly Dictionary<(int Op, int First, int Second), int> _applyMemo = new();
    private readonly Dictionary<int, int> _notMemo = new();

    /// <summary>The false terminal node id.</summary>
    public int False => 0;

    /// <summary>The true terminal node id.</summary>
    public int True => 1;

    /// <summary>The node id for one variable.</summary>
    /// <param name="variable">The variable index.</param>
    /// <returns>The variable's BDD root.</returns>
    public int Variable(int variable) => Make(variable, False, True);

    /// <summary>The number of distinct nodes, terminals included.</summary>
    public int NodeCount => _nodes.Count;

    /// <summary>Conjunction of two BDD roots.</summary>
    /// <param name="first">One root.</param>
    /// <param name="second">The other root.</param>
    /// <returns>The conjunction root.</returns>
    public int And(int first, int second) => Apply(0, first, second);

    /// <summary>Disjunction of two BDD roots.</summary>
    /// <param name="first">One root.</param>
    /// <param name="second">The other root.</param>
    /// <returns>The disjunction root.</returns>
    public int Or(int first, int second) => Apply(1, first, second);

    /// <summary>Exclusive disjunction of two BDD roots.</summary>
    /// <param name="first">One root.</param>
    /// <param name="second">The other root.</param>
    /// <returns>The exclusive-or root.</returns>
    public int Xor(int first, int second) => Apply(2, first, second);

    /// <summary>Negation of a BDD root.</summary>
    /// <param name="root">The root.</param>
    /// <returns>The negated root.</returns>
    public int Not(int root)
    {
        if (root == False)
        {
            return True;
        }

        if (root == True)
        {
            return False;
        }

        if (_notMemo.TryGetValue(root, out var cached))
        {
            return cached;
        }

        var node = _nodes[root];
        var result = Make(node.Variable, Not(node.Low), Not(node.High));
        _notMemo[root] = result;
        return result;
    }

    /// <summary>Evaluates a BDD root on an assignment.</summary>
    /// <param name="root">The root node id.</param>
    /// <param name="assignment">The variable values.</param>
    /// <returns>Whether the function is true.</returns>
    public bool Evaluate(int root, bool[] assignment)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        var current = root;

        while (_nodes[current].Variable >= 0)
        {
            var node = _nodes[current];
            current = assignment[node.Variable] ? node.High : node.Low;
        }

        return current == True;
    }

    private int Make(int variable, int low, int high)
    {
        if (low == high)
        {
            return low;
        }

        var key = (variable, low, high);
        if (_unique.TryGetValue(key, out var existing))
        {
            return existing;
        }

        var id = _nodes.Count;
        _nodes.Add(new Node(variable, low, high));
        _unique[key] = id;
        return id;
    }

    private int Apply(int operation, int first, int second)
    {
        if (first == second)
        {
            return operation switch
            {
                0 => first,
                1 => first,
                _ => False,
            };
        }

        if (operation == 0 && (first == False || second == False))
        {
            return False;
        }

        if (operation == 0 && first == True)
        {
            return second;
        }

        if (operation == 0 && second == True)
        {
            return first;
        }

        if (operation == 1 && (first == True || second == True))
        {
            return True;
        }

        if (operation == 1 && first == False)
        {
            return second;
        }

        if (operation == 1 && second == False)
        {
            return first;
        }

        if (operation == 2 && first == False)
        {
            return second;
        }

        if (operation == 2 && second == False)
        {
            return first;
        }

        if (operation == 2 && first == True)
        {
            return Not(second);
        }

        if (operation == 2 && second == True)
        {
            return Not(first);
        }

        var orderedFirst = Math.Min(first, second);
        var orderedSecond = Math.Max(first, second);
        var memoKey = (operation, orderedFirst, orderedSecond);
        if (_applyMemo.TryGetValue(memoKey, out var cached))
        {
            return cached;
        }

        var variable = Math.Min(VariableOf(first), VariableOf(second));
        var firstLow = first == False || first == True ? first : _nodes[first].Variable == variable ? _nodes[first].Low : first;
        var firstHigh = first == False || first == True ? first : _nodes[first].Variable == variable ? _nodes[first].High : first;
        var secondLow = second == False || second == True ? second : _nodes[second].Variable == variable ? _nodes[second].Low : second;
        var secondHigh = second == False || second == True ? second : _nodes[second].Variable == variable ? _nodes[second].High : second;
        var low = Apply(operation, firstLow, secondLow);
        var high = Apply(operation, firstHigh, secondHigh);
        var result = Make(variable, low, high);
        _applyMemo[memoKey] = result;
        return result;
    }

    private int VariableOf(int node) => node is 0 or 1 ? int.MaxValue : _nodes[node].Variable;

    private readonly record struct Node(int Variable, int Low, int High);
}
