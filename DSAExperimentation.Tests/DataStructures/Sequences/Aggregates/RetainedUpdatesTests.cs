using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// What is kept has to survive being changed (program Y, proof C). Each version of the family is put through the
// same sequence of updates and, after every one of them, asked every range it has - and the answer is compared
// with a folded range rebuilt from the values as they now are. The folded range keeps nothing, so a rebuilt one
// is the sequence itself and cannot be out of step; everything kept ahead of time is what can be.
//
// Thirteen elements, which is neither a power of two nor a multiple of a block size, so no tree's padding and no
// block boundary lines up with the sequence's end. Forty steps from a stated seed, and every one of the 91
// ranges after each: 3,640 answers per version, each against a structure built fresh.
public sealed class RetainedUpdatesTests
{
    private const int Count = 13;
    private const int Steps = 40;
    private const uint Seed = 20261224;

    private static readonly long[] Initial = [3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5, 8, 9];

    [Fact]
    public void EveryVersionKeepingAnAssignment_AnswersAsARebuiltOneDoes()
    {
        OverAssignments(values => new FoldedRange<long, Addition<long>>(values));
        OverAssignments(values => new SegmentTree<long, Addition<long>>(values));
        OverAssignments(values => new BottomUpSegmentTree<long, Addition<long>>(values));
        OverAssignments(values => new SumSegmentTree<long>(values));
    }

    [Fact]
    public void EveryVersionAccumulatingIntoAPoint_AnswersAsARebuiltOneDoes()
    {
        OverAccumulations(values => new FenwickTree<long, Addition<long>>(values));
        OverAccumulations(values => new SumFenwickTree<long>(values));
        OverAccumulations(values => new SqrtBlocks<long, Addition<long>>(values));
        OverAccumulations(values => new PointAddArray<long, Addition<long>>(values));
        OverAccumulations(
            values => new PointAssignAsPointAdd<long, Addition<long>, SegmentTree<long, Addition<long>>>(new(values)));
    }

    [Fact]
    public void EveryVersionTakingARangeOfDeltas_AnswersAsARebuiltOneDoes()
    {
        OverRangeDeltas(count => new RangeFenwickTree<long, Addition<long>>(new long[count]));
        OverRangeDeltas(count => new LazySumSegmentTree<long>(count));
        OverRangeDeltas(count => new SumRangeFenwickTree<long>(count));
        OverRangeDeltas(count => new RangeAddArray<long>(count));
        OverRangeDeltas(
            count => new DifferenceTrees<long, FenwickTree<long, Addition<long>>>(
                count, size => new(new long[size])));
    }

    // A structure that is assigned to, step by step, against a rebuilt fold.
    private static void OverAssignments<TStructure>(Func<IReadOnlyList<long>, TStructure> build)
        where TStructure : IPointAssignRangeQuery<long>
    {
        long[] values = [.. Initial];
        var structure = build(values);
        var draws = new Draws(Seed);

        for (var step = 0; step < Steps; step++)
        {
            var index = draws.Below(Count);
            var value = draws.Below(100) - 50;

            structure.Update(index, value);
            values[index] = value;

            AnswersAsARebuiltOne(structure, values);
        }
    }

    // A structure that is accumulated into, step by step, against a rebuilt fold.
    private static void OverAccumulations<TStructure>(Func<IReadOnlyList<long>, TStructure> build)
        where TStructure : IPointAddRangeQuery<long>
    {
        long[] values = [.. Initial];
        var structure = build(values);
        var draws = new Draws(Seed);

        for (var step = 0; step < Steps; step++)
        {
            var index = draws.Below(Count);
            var delta = draws.Below(100) - 50;

            structure.Add(index, delta);
            values[index] += delta;

            AnswersAsARebuiltOne(structure, values);
        }
    }

    // A structure whose ranges take deltas, step by step, against a rebuilt fold. These start empty, because
    // several of them are built from a length alone.
    private static void OverRangeDeltas<TStructure>(Func<int, TStructure> build)
        where TStructure : IRangeAddRangeQuery<long>
    {
        var values = new long[Count];
        var structure = build(Count);
        var draws = new Draws(Seed);

        for (var step = 0; step < Steps; step++)
        {
            var left = draws.Below(Count);
            var right = left + draws.Below(Count - left);
            var delta = draws.Below(100) - 50;

            structure.RangeAdd(left, right, delta);

            for (var index = left; index <= right; index++)
            {
                values[index] += delta;
            }

            AnswersAsARebuiltOne(structure, values);
        }
    }

    // Every range of the sequence, answered by the structure and by a fold built from the values as they are.
    private static void AnswersAsARebuiltOne<TStructure>(TStructure structure, long[] values)
        where TStructure : IRangeQuery<long>
    {
        var rebuilt = new FoldedRange<long, Addition<long>>(values);

        Assert.Equal(values.Length, structure.Count);

        for (var left = 0; left < values.Length; left++)
        {
            for (var right = left; right < values.Length; right++)
            {
                Assert.Equal(rebuilt.Query(left, right), structure.Query(left, right));
            }
        }
    }

    // The same sequence of updates for every version: xorshift from a stated seed, so a failure can be read
    // back from the seed alone.
    private sealed class Draws(uint seed)
    {
        private uint _state = seed;

        internal int Below(int bound)
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;

            return (int)(_state % (uint)bound);
        }
    }
}
