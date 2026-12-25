using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// The lowest-common-ancestor laws (program S), held by every arm over three trees: a hand-derived seven-node sample, a
// seeded random tree checked pair by pair against a climb of the parent array, and a chain, the deepest tree, where
// every pair's ancestor is the shallower node. Find is symmetric, a node is its own ancestor, and the count is the
// tree's.
public abstract class LowestCommonAncestorsContractTests<TAncestors>
    where TAncestors : ILowestCommonAncestors
{
    // 0 -> [1, 2], 1 -> [3, 4], 2 -> [5], 3 -> [6].
    private static readonly int[] SampleParents = [-1, 0, 0, 1, 1, 2, 3];

    private const int RandomTreeSize = 60;
    private const int RandomTreeSeed = 909;
    private const int ChainLength = 300;
    private const int ChainStride = 7;

    [Fact]
    public void Find_TheSample_MeetsWhereTheHandDerivationSays()
    {
        var ancestors = Create(SampleParents);

        Assert.Equal([1, 0, 1, 2, 3], new[] { ancestors.Find(6, 4), ancestors.Find(6, 5), ancestors.Find(1, 6), ancestors.Find(5, 2), ancestors.Find(3, 3) });
    }

    [Fact]
    public void Find_EveryPairOfARandomTree_IsTheClimbsMeetingInEitherOrder()
    {
        var parents = RandomParents();
        var ancestors = Create(parents);

        for (var first = 0; first < parents.Length; first++)
        {
            for (var second = 0; second < parents.Length; second++)
            {
                Assert.Equal(MeetingByClimbing(parents, first, second), ancestors.Find(first, second));
            }
        }
    }

    [Fact]
    public void Find_PairsOnAChain_IsTheShallowerNode()
    {
        var ancestors = Create([.. Enumerable.Range(-1, ChainLength)]);

        for (var deeper = 0; deeper < ChainLength; deeper += ChainStride)
        {
            Assert.Equal(deeper / ChainStride, ancestors.Find(deeper, deeper / ChainStride));
        }
    }

    [Fact]
    public void Count_IsTheTreesNodes() => Assert.Equal(SampleParents.Length, Create(SampleParents).Count);

    protected abstract TAncestors Create(PreOrderTour tour);

    private TAncestors Create(int[] parents)
    {
        var nodes = ParentArrayTree.Build(parents);

        return Create(PreOrderTour.Build(nodes[0], nodes.Length));
    }

    // Each node after the root hangs off a uniformly drawn earlier one.
    private static int[] RandomParents()
    {
        var random = new Random(RandomTreeSeed);

        return [-1, .. Enumerable.Range(1, RandomTreeSize - 1).Select(node => random.Next(node))];
    }

    // The first of second's ancestors, itself included, that is also one of first's.
    private static int MeetingByClimbing(int[] parents, int first, int second)
    {
        var firstsAncestors = new HashSet<int>();

        for (var node = first; node >= 0; node = parents[node])
        {
            firstsAncestors.Add(node);
        }

        var meeting = second;

        while (!firstsAncestors.Contains(meeting))
        {
            meeting = parents[meeting];
        }

        return meeting;
    }
}
