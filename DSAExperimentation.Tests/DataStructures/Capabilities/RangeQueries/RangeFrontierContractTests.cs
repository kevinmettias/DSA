using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The range family's frontier (program S, S3), each rung held to the contract it substitutes under, against
// a plain array: under random point assignments and range queries, SegmentTree over addition and over
// minimum, the partially specialized BottomUpSegmentTree over both (R5), and the dedicated SumSegmentTree
// (IPointAssignRangeQuery); under random point additions and range
// queries, FenwickTree over addition and over xor, the dedicated SumFenwickTree, the point-assign trees made to
// accumulate, the square-root blocks under addition and minimum, and the plain array (IPointAddRangeQuery);
// and over a fixed sequence, every structure whose algebra the workload allows (IRangeQuery) - SparseTable
// only under minimum, since it needs an idempotent operation. The dedicated Fenwick tree's linear build
// leaves the slots the general tree's element-by-element build leaves, read through every prefix.
public sealed partial class RangeFrontierContractTests
{
    private const int Seed = 2026;
    private const int Length = 37;
    private const int Operations = 2000;
    private const int MaxValue = 50;

    public static TheoryData<string> AssignStructures =>
        ["SegmentTreeSum", "BottomUpSegmentTreeSum", "SumSegmentTree", "SegmentTreeMin", "BottomUpSegmentTreeMin"];

    public static TheoryData<string> AddStructures =>
        ["FenwickTreeSum", "SumFenwickTree", "FenwickTreeXor", "AccumulatingSegmentTreeSum", "AccumulatingSumSegmentTree", "AccumulatingBottomUpMin", "SqrtBlocksSum", "SqrtBlocksMin", "PointAddArraySum"];

    public static TheoryData<string> StaticStructures =>
        ["SegmentTreeSum", "BottomUpSegmentTreeSum", "SumSegmentTree", "FenwickTreeSum", "SumFenwickTree", "PrefixSums", "SegmentTreeMin", "BottomUpSegmentTreeMin", "SparseTableMin"];

    [Theory]
    [MemberData(nameof(AssignStructures))]
    public void PointAssignment_AnswersAsAnArray(string name)
    {
        var random = new Random(Seed);
        var model = RandomValues(random);
        var (structure, combine) = Assigning(name, model);

        for (var operation = 0; operation < Operations; operation++)
        {
            if (random.Next(2) == 0)
            {
                var index = random.Next(Length);
                var value = random.Next(-MaxValue, MaxValue);
                structure.Update(index, value);
                model[index] = value;
            }
            else
            {
                AssertQuery(structure, model, combine, random);
            }
        }
    }

    [Theory]
    [MemberData(nameof(AddStructures))]
    public void PointAddition_AnswersAsAnArray(string name)
    {
        var random = new Random(Seed);
        var model = RandomValues(random);
        var (structure, combine) = Adding(name, model);

        for (var operation = 0; operation < Operations; operation++)
        {
            if (random.Next(2) == 0)
            {
                var index = random.Next(Length);
                var delta = random.Next(-MaxValue, MaxValue);
                structure.Add(index, delta);
                model[index] = combine(model[index], delta);
            }
            else
            {
                AssertQuery(structure, model, combine, random);
            }
        }
    }

    [Theory]
    [MemberData(nameof(StaticStructures))]
    public void EveryRangeOfAFixedSequence_AnswersAsAnArray(string name)
    {
        var model = RandomValues(new Random(Seed));
        var (structure, combine) = Static(name, model);

        for (var left = 0; left < Length; left++)
        {
            for (var right = left; right < Length; right++)
            {
                Assert.Equal(Fold(model, left, right, combine), structure.Query(left, right));
            }
        }
    }

    [Fact]
    public void TheDedicatedFenwickBuild_LeavesTheGeneralTreesPrefixes()
    {
        var values = RandomValues(new Random(Seed));
        var general = new FenwickTree<int, Addition<int>>(values);
        var dedicated = new SumFenwickTree<int>(values);

        Assert.All(Enumerable.Range(0, Length), index => Assert.Equal(general.PrefixQuery(index), dedicated.PrefixQuery(index)));
    }

    [Fact]
    public void TheDedicatedStructures_RefuseOutOfRangeArguments()
    {
        var segment = new SumSegmentTree<int>(4);
        var fenwick = new SumFenwickTree<int>(4);

        Assert.Throws<ArgumentOutOfRangeException>(() => segment.Update(4, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => segment.Query(2, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => fenwick.Add(-1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => fenwick.Query(0, 4));
    }

    private static (IPointAssignRangeQuery<int> Structure, Func<int, int, int> Combine) Assigning(string name, int[] values) => name switch
    {
        "SegmentTreeSum" => (new SegmentTree<int, Addition<int>>(values), Sum),
        "SumSegmentTree" => (new SumSegmentTree<int>(values), Sum),
        "BottomUpSegmentTreeSum" => (new BottomUpSegmentTree<int, Addition<int>>(values), Sum),
        "BottomUpSegmentTreeMin" => (new BottomUpSegmentTree<int, Minimum<int>>(values), Math.Min),
        _ => (new SegmentTree<int, Minimum<int>>(values), Math.Min),
    };

    private static (IPointAddRangeQuery<int> Structure, Func<int, int, int> Combine) Adding(string name, int[] values) => name switch
    {
        "FenwickTreeSum" => (new FenwickTree<int, Addition<int>>(values), Sum),
        "SumFenwickTree" => (new SumFenwickTree<int>(values), Sum),
        "AccumulatingSegmentTreeSum" => (new PointAssignAsPointAdd<int, Addition<int>, SegmentTree<int, Addition<int>>>(new(values)), Sum),
        "AccumulatingSumSegmentTree" => (new PointAssignAsPointAdd<int, Addition<int>, SumSegmentTree<int>>(new(values)), Sum),
        "AccumulatingBottomUpMin" => (new PointAssignAsPointAdd<int, Minimum<int>, BottomUpSegmentTree<int, Minimum<int>>>(new(values)), Math.Min),
        "SqrtBlocksSum" => (new SqrtBlocks<int, Addition<int>>(values), Sum),
        "SqrtBlocksMin" => (new SqrtBlocks<int, Minimum<int>>(values), Math.Min),
        "PointAddArraySum" => (new PointAddArray<int, Addition<int>>(values), Sum),
        _ => (new FenwickTree<int, BitwiseXor<int>>(values), (a, b) => a ^ b),
    };

    private static (IRangeQuery<int> Structure, Func<int, int, int> Combine) Static(string name, int[] values) => name switch
    {
        "SegmentTreeSum" or "SumSegmentTree" or "BottomUpSegmentTreeSum" or "BottomUpSegmentTreeMin" => Assigning(name, values),
        "FenwickTreeSum" or "SumFenwickTree" => Adding(name, values),
        "PrefixSums" => (new PrefixSums<int, Addition<int>>(values), Sum),
        "SegmentTreeMin" => Assigning(name, values),
        _ => (new SparseTable<int, Minimum<int>>(values), Math.Min),
    };

    private static void AssertQuery(IRangeQuery<int> structure, int[] model, Func<int, int, int> combine, Random random)
    {
        var left = random.Next(Length);
        var right = random.Next(left, Length);
        Assert.Equal(Fold(model, left, right, combine), structure.Query(left, right));
    }

    private static int Fold(int[] values, int left, int right, Func<int, int, int> combine) =>
        values.Skip(left).Take(right - left + 1).Aggregate(combine);

    private static int Sum(int left, int right) => left + right;

    private static int[] RandomValues(Random random) => [.. Enumerable.Range(0, Length).Select(_ => random.Next(-MaxValue, MaxValue))];
}
