using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The heap array's complete binary tree as an instance topology: children 2i+1 then 2i+2 below
// Count, the same steps HeapArrayIndex names. The tree is the array's own arithmetic, so the relation
// is read from the storage once when the witness is made rather than stored beside it. Internal,
// like HeapArray: the witness carries the storage, so it is no more public than the storage is
// (ARCHITECTURE 21.9 and P2.3's decision that a capability witness is a struct over what it reads).
//
// Realization (ARCHITECTURE.md §21.7): construction-preserved - the child relation is the array's
// index arithmetic within the count it reads, so no position below that count has two parents or
// an ancestor cycle, and the built tables are read-only afterwards.
//
// The two tables are built once and never written again, so a copy shares an answer nobody changes;
// that is why check-value-sharing's finding here is waived in suppressions.json rather than repaired
// by an identity type, which P2.3's struct-witness decision rules out.
/// <summary>The complete binary tree a heap array holds, as its node indices' children.</summary>
/// <typeparam name="Element">The heap array's element type.</typeparam>
[Represents(typeof(HeapArray<>), "complete binary tree")]
internal readonly struct HeapArraySuccessors<Element> : ITreeSuccessors<int, OffsetChildren>
{
    private readonly int[] _children;

    private readonly int[] _offsets;

    /// <summary>Reads a heap array's current complete binary tree.</summary>
    /// <param name="storage">The heap array whose slots are the vertices.</param>
    public HeapArraySuccessors(HeapArray<Element> storage)
    {
        var count = storage.Count;
        var childCount = 0;

        for (var index = 0; index < count; index++)
        {
            childCount += ChildCountOf(index, count);
        }

        _children = new int[childCount];
        _offsets = new int[count + 1];

        var next = 0;

        for (var index = 0; index < count; index++)
        {
            _offsets[index + 1] = _offsets[index] + ChildCountOf(index, count);

            var left = HeapArrayIndex.LeftChild(index);

            if (left < count)
            {
                _children[next++] = left;
            }

            var right = left + 1;

            if (right < count)
            {
                _children[next++] = right;
            }
        }
    }

    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex)
    {
        var start = _offsets[vertex];

        return new OffsetChildren(_children, start, _offsets[vertex + 1] - start);
    }

    private static int ChildCountOf(int index, int count)
    {
        var left = HeapArrayIndex.LeftChild(index);

        if (left >= count)
        {
            return 0;
        }

        if (left + 1 < count)
        {
            return AlgorithmConstants.BranchingFactor;
        }

        return 1;
    }
}
