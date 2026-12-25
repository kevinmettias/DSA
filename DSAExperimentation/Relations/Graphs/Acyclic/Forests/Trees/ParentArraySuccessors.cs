namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

// A parent array read as a tree topology: node i's parent is parent[i], and the children table is
// built once by scanning in id order, which is the order ParentArrayTree.Build lists the same
// children in. Realization (ARCHITECTURE.md §21.7): validated, not construction-preserved and not
// trusted. The constructor validates the array with exactly the rule P2.5's row states (one root,
// in-range entries, every id reaching the root), then copies the children into tables it never
// exposes for writing, so a cyclic, second-root or unreachable array cannot become a vertex of a
// tree-tier walk and the check lasts for the witness's lifetime. The rule lives once in
// ParentArrayValidation, shared with ParentArrayTree.Build, so a witness and a built tree cannot
// disagree on which arrays are trees.
//
// The two tables are built once and never written again, so a copy shares an answer nobody changes;
// that is why check-value-sharing's finding here is waived in suppressions.json rather than repaired
// by an identity type, which P2.3's struct-witness decision rules out.
/// <summary>A parent array as a tree topology over the node ids it indexes.</summary>
public readonly struct ParentArraySuccessors : ITreeSuccessors<int, OffsetChildren>
{
    private const string RootCountMessage = "A parent array must hold exactly one negative entry, its root.";
    private const string OutOfRangeMessage = "Every non-root entry must be an id in [0, length).";
    private const string UnreachableMessage = "Every node must reach the root; a cycle never does.";

    private readonly int[] _children;

    private readonly int[] _offsets;

    /// <summary>Validates a parent array and reads the children it implies.</summary>
    /// <param name="parent">Each node's parent id, indexed by node id, with a negative entry for the root.</param>
    /// <exception cref="ArgumentException">
    /// The array holds no root or more than one, an entry lies outside the ids, or a node cannot reach the root.
    /// </exception>
    public ParentArraySuccessors(IReadOnlyList<int> parent)
    {
        ArgumentNullException.ThrowIfNull(parent);

        var count = parent.Count;
        var (fault, _) = ParentArrayValidation.Check(parent);

        if (fault != ParentArrayFault.None)
        {
            throw new ArgumentException(MessageFor(fault), nameof(parent));
        }

        _offsets = new int[count + 1];

        for (var node = 0; node < count; node++)
        {
            var entry = parent[node];

            if (entry >= 0)
            {
                _offsets[entry + 1]++;
            }
        }

        for (var node = 0; node < count; node++)
        {
            _offsets[node + 1] += _offsets[node];
        }

        _children = new int[_offsets[count]];
        var next = new int[count];
        Array.Copy(_offsets, next, count);

        for (var node = 0; node < count; node++)
        {
            var entry = parent[node];

            if (entry >= 0)
            {
                _children[next[entry]++] = node;
            }
        }
    }

    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex)
    {
        var start = _offsets[vertex];

        return new OffsetChildren(_children, start, _offsets[vertex + 1] - start);
    }

    private static string MessageFor(ParentArrayFault fault) => fault switch
    {
        ParentArrayFault.NoRoot or ParentArrayFault.SecondRoot => RootCountMessage,
        ParentArrayFault.OutOfRange => OutOfRangeMessage,
        ParentArrayFault.Unreachable => UnreachableMessage,
        _ => throw new ArgumentOutOfRangeException(nameof(fault), fault, "No parent-array fault to report."),
    };
}
