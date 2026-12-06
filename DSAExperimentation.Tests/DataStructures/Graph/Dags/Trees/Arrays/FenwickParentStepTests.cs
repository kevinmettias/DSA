using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.FenwickTree;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.Dags.Trees;
using DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees.Arrays;

// The two parent steps held to the arithmetic they name and to the forests the successor witnesses
// report, for every size up to MaxSize: a position has a parent exactly when FenwickIndex's step lands
// inside 1..size, that parent is the step's result, and a position is a child of its parent in the
// successor view. The hand chains pin the walks the tree's Add and PrefixQuery make.
public sealed class FenwickParentStepTests
{
    private const int MaxSize = 64;

    [Fact]
    public void UpdateTreeParent_AgreesWithTheStepAndTheSuccessorView()
    {
        for (var size = 1; size <= MaxSize; size++)
        {
            var step = new FenwickUpdateTreeParent(size);
            var successors = new FenwickUpdateTreeSuccessors(size);

            for (var position = 1; position <= size; position++)
            {
                var expected = FenwickIndex.UpdateTreeParent(position);
                var hasParent = step.TryParent(position, out var parent);

                Assert.Equal(expected <= size, hasParent);
                AssertParentage(successors, successors.Roots, position, hasParent, parent, expected);
            }
        }
    }

    [Fact]
    public void QueryTreeParent_AgreesWithTheStepAndTheSuccessorView()
    {
        for (var size = 1; size <= MaxSize; size++)
        {
            var step = default(FenwickQueryTreeParent);
            var successors = new FenwickQueryTreeSuccessors(size);

            for (var position = 1; position <= size; position++)
            {
                var expected = FenwickIndex.QueryTreeParent(position);
                var hasParent = step.TryParent(position, out var parent);

                Assert.Equal(expected > 0, hasParent);
                AssertParentage(successors, successors.Roots, position, hasParent, parent, expected);
            }
        }
    }

    [Fact]
    public void UpdateTreeChain_FromFiveInSixteen_ClimbsThroughEachCoveringBlock()
        => Assert.Equal([5, 6, 8, 16], Chain(5, new FenwickUpdateTreeParent(16)));

    [Fact]
    public void QueryTreeChain_FromSeven_MeetsThePrefixsThreeBlocks()
        => Assert.Equal([7, 6, 4], Chain(7, default(FenwickQueryTreeParent)));

    private static void AssertParentage<TSuccessors>(
        TSuccessors successors, IReadOnlyList<int> roots, int position, bool hasParent, int parent, int expected)
        where TSuccessors : struct, ITreeSuccessors<int, OffsetChildren>
    {
        if (!hasParent)
        {
            Assert.Contains(position, roots);
            return;
        }

        Assert.Equal(expected, parent);
        Assert.DoesNotContain(position, roots);
        Assert.Contains(position, ChildrenOf(successors, parent));
    }

    private static List<int> ChildrenOf<TSuccessors>(TSuccessors successors, int position)
        where TSuccessors : struct, ITreeSuccessors<int, OffsetChildren>
    {
        var children = successors.Successors(position);
        var list = new List<int>();

        for (var index = 0; index < children.Count; index++)
        {
            list.Add(children.Get(index));
        }

        return list;
    }

    private static List<int> Chain<TStep>(int start, TStep step)
        where TStep : struct, IParentStep<int>
        => ParentChain.Reduce(start, step, default(RecordAlgebra), new List<int>());

    private readonly struct RecordAlgebra : IChainAlgebra<int, List<int>>
    {
        public List<int> Visit(List<int> state, int vertex)
        {
            state.Add(vertex);

            return state;
        }
    }
}
