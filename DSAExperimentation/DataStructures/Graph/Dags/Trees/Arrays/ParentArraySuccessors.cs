using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

// A parent array read as a tree topology: node i's parent is parent[i], and the children table is
// built once by scanning in id order, which is the order ParentArrayTree.Build lists the same
// children in. The unique-ancestry promise is kept by construction: the array is validated here,
// with exactly the rule P2.5's row states (one root, in-range entries, every id reaching the root),
// so a cyclic, second-root or unreachable array cannot become a vertex of a tree-tier walk. The
// structure itself is not checked here: ParentArrayTree.Build validates the same rule since P2.5-W3,
// but this witness checks its own array and does not presume Build's.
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
        var count = parent.Count;

        Validate(parent, count);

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

    private static int Validate(IReadOnlyList<int> parent, int count)
    {
        var root = -1;
        var rootCount = 0;

        for (var node = 0; node < count; node++)
        {
            var entry = parent[node];

            if (entry < 0)
            {
                root = node;
                rootCount++;
            }
            else if (entry >= count)
            {
                throw new ArgumentException(OutOfRangeMessage, nameof(parent));
            }
        }

        if (rootCount != 1)
        {
            throw new ArgumentException(RootCountMessage, nameof(parent));
        }

        ValidateReachable(parent, root);

        return root;
    }

    private static void ValidateReachable(IReadOnlyList<int> parent, int root)
    {
        for (var start = 0; start < parent.Count; start++)
        {
            var node = start;
            var steps = 0;

            while (parent[node] >= 0)
            {
                node = parent[node];
                steps++;

                if (steps > parent.Count)
                {
                    throw new ArgumentException(UnreachableMessage, nameof(parent));
                }
            }

            if (node != root)
            {
                throw new ArgumentException(UnreachableMessage, nameof(parent));
            }
        }
    }
}
