using DSAExperimentation.DataStructures.Sequences.Linked;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Linked;

// The skip list (program S, R5) at its edges; the ordered-set contract suite holds it to a sorted set under
// random inserts, lookups and deletions beside the five search trees. A duplicate is kept once, an absent
// value is not deleted, deleting the greatest member leaves the next one greatest, and a reversed comparer
// reverses which member is least.
public sealed partial class SkipListTests
{
    private const int Seed = 2026;
    private static readonly int[] Members = [5, 1, 9, 3, 7];

    [Fact]
    public void Insert_ADuplicate_KeepsOneMember()
    {
        var set = Filled(new SkipList<int>(new Random(Seed)));

        set.Insert(Members[0]);

        Assert.Equal(Members.Length, set.Count);
    }

    [Fact]
    public void TryDelete_AnAbsentValue_RemovesNothing()
    {
        var set = Filled(new SkipList<int>(new Random(Seed)));

        var deleted = set.TryDelete(Members.Max() + 1);

        Assert.False(deleted);
        Assert.Equal(Members.Length, set.Count);
    }

    [Fact]
    public void TryGetMinimum_ReadsTheLeast()
    {
        var set = Filled(new SkipList<int>(new Random(Seed)));

        Assert.True(set.TryGetMinimum(out var least));
        Assert.Equal(Members.Min(), least);
    }

    [Fact]
    public void TryGetMaximum_AfterTheGreatestIsDeleted_ReadsTheNext()
    {
        var set = Filled(new SkipList<int>(new Random(Seed)));
        set.TryDelete(Members.Max());

        Assert.True(set.TryGetMaximum(out var maximum));
        Assert.Equal(Members.Order().SkipLast(1).Last(), maximum);
    }

    [Fact]
    public void Has_AndTheMinimum_UnderAReversedComparer_FollowThatOrder()
    {
        var set = Filled(new SkipList<int>(Comparer<int>.Create((left, right) => right.CompareTo(left)), new Random(Seed)));

        Assert.True(set.TryGetMinimum(out var least));
        Assert.Equal(Members.Max(), least);
        Assert.True(set.Has(Members[0]));
    }

    private static SkipList<int> Filled(SkipList<int> set)
    {
        foreach (var member in Members)
        {
            set.Insert(member);
        }

        return set;
    }
}
