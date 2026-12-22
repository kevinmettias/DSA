using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The functional-successor contract (ARCHITECTURE.md §2, §13.5): a partial relation answering each
// vertex with at most one successor. One law suite holds LinkedSuccessors' TryNext view and the two
// Fenwick parent steps to the same facts - the relation's successor on every vertex, determinism,
// closure in the domain, and every walk ending or repeating within the domain - while
// IParentStep's refinement adds that no walk repeats and every walk ends.
public abstract class FunctionalSuccessorContractTests<TVertex, TStep>
    where TVertex : notnull
    where TStep : struct, ITrySuccessor<TVertex>
{
    protected abstract TStep Step { get; }

    protected abstract IReadOnlyList<TVertex> Vertices { get; }

    protected abstract bool TryExpectedSuccessor(TVertex vertex, out TVertex next);

    [Fact]
    public void TryNext_AgreesWithTheRelationsSuccessorOnEveryVertex()
    {
        var step = Step;
        var identity = EqualityComparer<TVertex>.Default;

        foreach (var vertex in Vertices)
        {
            var expected = TryExpectedSuccessor(vertex, out var expectedNext);
            var actual = step.TryNext(vertex, out var actualNext);

            Assert.Equal(expected, actual);

            if (expected)
            {
                Assert.True(
                    identity.Equals(expectedNext, actualNext),
                    $"{vertex} has successor {expectedNext}, but TryNext reported {actualNext}.");
            }
        }
    }

    [Fact]
    public void TryNext_RepeatedCalls_AgreeOnPresenceAndSuccessor()
    {
        var step = Step;
        var identity = EqualityComparer<TVertex>.Default;

        foreach (var vertex in Vertices)
        {
            var first = step.TryNext(vertex, out var firstNext);
            var second = step.TryNext(vertex, out var secondNext);

            Assert.Equal(first, second);

            if (first)
            {
                Assert.True(
                    identity.Equals(firstNext, secondNext),
                    $"{vertex}'s successor changed between calls: {firstNext} then {secondNext}.");
            }
        }
    }

    [Fact]
    public void TryNext_WhenTrue_NamesAVertexOfTheDomain()
    {
        var step = Step;
        var domain = new HashSet<TVertex>(Vertices, EqualityComparer<TVertex>.Default);

        foreach (var vertex in Vertices)
        {
            if (step.TryNext(vertex, out var next))
            {
                Assert.True(domain.Contains(next), $"{vertex}'s successor {next} lies outside the relation's domain.");
            }
        }
    }

    [Fact]
    public void SuccessorWalk_FromEveryVertex_EndsOrRepeatsWithinTheDomain()
    {
        var step = Step;
        var identity = EqualityComparer<TVertex>.Default;

        foreach (var start in Vertices)
        {
            var visited = new HashSet<TVertex>(identity);
            var vertex = start;
            var settled = false;

            for (var steps = 0; steps <= Vertices.Count; steps++)
            {
                if (!visited.Add(vertex) || !step.TryNext(vertex, out vertex))
                {
                    settled = true;
                    break;
                }
            }

            Assert.True(settled, $"The walk from {start} neither ended nor repeated within {Vertices.Count} vertices.");
        }
    }
}

// The tree-tier refinement's added law: a parent step is acyclic, so every walk ends without
// revisiting a vertex. The generic functional-successor laws above still apply unchanged.
public abstract class AcyclicParentStepContractTests<TVertex, TStep> : FunctionalSuccessorContractTests<TVertex, TStep>
    where TVertex : notnull
    where TStep : struct, IParentStep<TVertex>
{
    [Fact]
    public void ParentStepWalk_FromEveryVertex_EndsWithoutRepeating()
    {
        var step = Step;
        var identity = EqualityComparer<TVertex>.Default;

        foreach (var start in Vertices)
        {
            var visited = new HashSet<TVertex>(identity);
            var vertex = start;
            var ended = false;

            for (var steps = 0; steps <= Vertices.Count; steps++)
            {
                Assert.True(visited.Add(vertex), $"The parent walk from {start} re-entered {vertex}, so the relation has a cycle.");

                if (!step.TryNext(vertex, out vertex))
                {
                    ended = true;
                    break;
                }
            }

            Assert.True(ended, $"The parent walk from {start} did not end within {Vertices.Count} vertices.");
        }
    }
}

// LinkedSuccessors over the one linked node: the domain holds an acyclic path, a cycle, and a
// merge where two vertices share one successor. The fixture expects the node's Next field, so the
// TryNext view is held to the field's relation without giving up the general laws.
public abstract class LinkedSuccessorsFunctionalSuccessorContractTests<TNode>
    : FunctionalSuccessorContractTests<TNode, LinkedSuccessors<TNode, int>>
    where TNode : LinkedNode<TNode, int>
{
    private const int PathLength = 4;
    private const int CycleLength = 3;
    private const int MergeCount = 3;

    private readonly IReadOnlyList<TNode> _vertices;

    protected LinkedSuccessorsFunctionalSuccessorContractTests(Func<int, TNode> make)
    {
        var path = Enumerable.Range(0, PathLength).Select(make).ToArray();
        Link(path);
        var cycle = Enumerable.Range(10, CycleLength).Select(make).ToArray();
        Link(cycle);
        cycle[^1].Next = cycle[0];
        var merge = Enumerable.Range(20, MergeCount).Select(make).ToArray();
        merge[0].Next = merge[2];
        merge[1].Next = merge[2];
        _vertices = [.. path, .. cycle, .. merge];
    }

    protected override LinkedSuccessors<TNode, int> Step => default;

    protected override IReadOnlyList<TNode> Vertices => _vertices;

    protected override bool TryExpectedSuccessor(TNode vertex, out TNode next)
    {
        var successor = vertex.Next;

        if (successor is null)
        {
            next = null!;

            return false;
        }

        next = successor;

        return true;
    }

    private static void Link(TNode[] nodes)
    {
        for (var index = 0; index + 1 < nodes.Length; index++)
        {
            nodes[index].Next = nodes[index + 1];
        }
    }
}

public sealed class SinglyLinkedSuccessorsFunctionalSuccessorContractTests()
    : LinkedSuccessorsFunctionalSuccessorContractTests<SinglyLinkedListNode<int>>(value => new(value));

public sealed class DoublyLinkedSuccessorsFunctionalSuccessorContractTests()
    : LinkedSuccessorsFunctionalSuccessorContractTests<DoublyLinkedListNode<int>>(value => new() { Value = value });

public sealed class RandomPointerLinkedSuccessorsFunctionalSuccessorContractTests()
    : LinkedSuccessorsFunctionalSuccessorContractTests<RandomLinkedListNode<int>>(value => new(value));

// The update tree over positions 1..8: 1 -> 2 -> 4 -> 8, 3 -> 4, 5 -> 6 -> 8, 7 -> 8, and 8 has no
// successor because its step (16) passes the size.
public sealed class FenwickUpdateTreeParentFunctionalSuccessorContractTests
    : AcyclicParentStepContractTests<int, FenwickUpdateTreeParent>
{
    private const int Size = 8;

    // Indexed by position; 0 is not a vertex and is never queried.
    private static readonly int?[] Successors = [null, 2, 4, 4, 8, 6, 8, 8, null];

    protected override FenwickUpdateTreeParent Step => new(Size);

    protected override IReadOnlyList<int> Vertices => [1, 2, 3, 4, 5, 6, 7, 8];

    protected override bool TryExpectedSuccessor(int vertex, out int next)
    {
        if (Successors[vertex] is not { } successor)
        {
            next = 0;

            return false;
        }

        next = successor;

        return true;
    }
}

// The query tree over positions 1..8: 3 -> 2, 5 -> 4, 6 -> 4, 7 -> 6, while 1, 2, 4 and 8 have no
// successor because their step reaches 0, which is never a vertex.
public sealed class FenwickQueryTreeParentFunctionalSuccessorContractTests
    : AcyclicParentStepContractTests<int, FenwickQueryTreeParent>
{
    // Indexed by position; 0 is not a vertex and is never queried.
    private static readonly int?[] Successors = [null, null, null, 2, null, 4, 4, 6, null];

    protected override FenwickQueryTreeParent Step => default;

    protected override IReadOnlyList<int> Vertices => [1, 2, 3, 4, 5, 6, 7, 8];

    protected override bool TryExpectedSuccessor(int vertex, out int next)
    {
        if (Successors[vertex] is not { } successor)
        {
            next = 0;

            return false;
        }

        next = successor;

        return true;
    }
}
