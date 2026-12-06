using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// The review's algebraic separation: prefix combination needs only a commutative monoid. The sum
// case mirrors FenwickTree's point-add/prefix-query behaviour; the maximum case is the capability the
// abelian-group contract refused, because max has no inverse.
public sealed partial class PrefixFenwickTreeTests
{
    [Fact]
    public void SumPrefixes_MatchTheRunningTotals()
    {
        var tree = new PrefixFenwickTree<int, Addition<int>>(5);

        tree.Combine(0, 3);
        tree.Combine(1, 5);
        tree.Combine(3, 2);

        Assert.Equal(3, tree.PrefixQuery(0));
        Assert.Equal(8, tree.PrefixQuery(1));
        Assert.Equal(8, tree.PrefixQuery(2));
        Assert.Equal(10, tree.PrefixQuery(3));
        Assert.Equal(10, tree.PrefixQuery(4));
    }

    [Fact]
    public void InitialList_AnswersItsWholePrefix()
    {
        var tree = new PrefixFenwickTree<int, Addition<int>>([1, 2, 3]);

        Assert.Equal(6, tree.PrefixQuery(2));
        Assert.Equal(3, tree.PrefixQuery(1));
    }

    [Fact]
    public void MaximumPrefix_CombinesTheLargerValues()
    {
        var tree = new PrefixFenwickTree<int, Maximum<int>>(3);

        tree.Combine(0, 3);
        tree.Combine(1, 5);

        Assert.Equal(3, tree.PrefixQuery(0));
        Assert.Equal(5, tree.PrefixQuery(1));
        Assert.Equal(5, tree.PrefixQuery(2));
    }

    [Fact]
    public void Combine_OutOfRange_Throws()
    {
        var tree = new PrefixFenwickTree<int, Addition<int>>(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Combine(-1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Combine(2, 1));
    }

    [Fact]
    public void PrefixQuery_OutOfRange_Throws()
    {
        var tree = new PrefixFenwickTree<int, Addition<int>>(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.PrefixQuery(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.PrefixQuery(2));
    }
}
