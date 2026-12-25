using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// The range family's partially specialized rung (program S, R5) where it differs from the dedicated sum
// tree: under a monoid that does not commute - permutations of four points, composed in turn - random
// point assignments and range queries read exactly what the general SegmentTree reads and what composing
// the range's permutations left to right gives, so the tree combines a query's slots in sequence order.
// The range frontier suite holds it, under addition and minimum, to the plain array beside the general
// and dedicated trees. Out-of-range arguments and a null sequence are refused.
public sealed partial class BottomUpSegmentTreeTests
{
    private const int Seed = 2026;
    private const int Length = 23;
    private const int Operations = 1500;
    private const int DegreeOfFour = 4;

    [Fact]
    public void Query_UnderAMonoidThatDoesNotCommute_ComposesInSequenceOrder()
    {
        var random = new Random(Seed);
        var model = Enumerable.Range(0, Length).Select(_ => RandomPermutation(random)).ToArray();
        var bottomUp = new BottomUpSegmentTree<Permutation, SymmetricGroup<Four>>(model);
        var general = new SegmentTree<Permutation, SymmetricGroup<Four>>(model);

        for (var operation = 0; operation < Operations; operation++)
        {
            var left = random.Next(Length);
            var right = random.Next(left, Length);
            var expected = Composed(model, left, right);

            Assert.Equal(expected, bottomUp.Query(left, right));
            Assert.Equal(expected, general.Query(left, right));

            var index = random.Next(Length);
            model[index] = RandomPermutation(random);
            bottomUp.Update(index, model[index]);
            general.Update(index, model[index]);
        }
    }

    [Fact]
    public void Count_IsTheSequencesLength()
    {
        var tree = new BottomUpSegmentTree<Permutation, SymmetricGroup<Four>>(
            Enumerable.Repeat(Permutation.Identity(DegreeOfFour), Length).ToArray());

        Assert.Equal(Length, tree.Count);
    }

    [Fact]
    public void Update_OutsideTheSequence_IsRefused()
    {
        var tree = new BottomUpSegmentTree<Permutation, SymmetricGroup<Four>>([Permutation.Identity(DegreeOfFour)]);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Update(1, Permutation.Identity(DegreeOfFour)));
    }

    [Fact]
    public void Query_OutsideTheSequence_OrReversed_IsRefused()
    {
        var tree = new BottomUpSegmentTree<Permutation, SymmetricGroup<Four>>([Permutation.Identity(DegreeOfFour)]);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Query(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Query(1, 0));
    }

    [Fact]
    public void BottomUpSegmentTree_OverANullSequence_IsRefused() =>
        Assert.Throws<ArgumentNullException>(() => new BottomUpSegmentTree<Permutation, SymmetricGroup<Four>>(null!));

    // The range's permutations composed in turn, the leftmost applied first.
    private static Permutation Composed(Permutation[] model, int left, int right) =>
        model.Skip(left).Take(right - left + 1).Aggregate(SymmetricGroup<Four>.Identity, SymmetricGroup<Four>.Combine);

    private static Permutation RandomPermutation(Random random)
    {
        var images = Enumerable.Range(0, DegreeOfFour).ToArray();
        random.Shuffle(images);
        return Permutation.FromImages(images);
    }

    private readonly struct Four : IPermutationDegree
    {
        public static int Degree => DegreeOfFour;
    }
}
