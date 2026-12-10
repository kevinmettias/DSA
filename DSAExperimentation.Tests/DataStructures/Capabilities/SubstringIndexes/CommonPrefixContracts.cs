using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Text;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.SubstringIndexes;

// The common-prefix queries' configurations, each running CommonPrefixContractTests (program S): the suffix array
// under a segment tree, under the bottom-up segment tree and under a sparse table, the rolling hash searched by length,
// and the direct comparison.
public static partial class CommonPrefixContracts
{
    /// <summary>The suffix array over a segment tree's range minimum.</summary>
    public sealed class SuffixArrayOverSegmentTree : CommonPrefixContractTests<LongestCommonPrefixQueries<SegmentTree<int, Minimum<int>>>>
    {
        protected override LongestCommonPrefixQueries<SegmentTree<int, Minimum<int>>> Create(string text) => new(new SuffixArray(text), values => new(values));
    }

    /// <summary>The suffix array over the bottom-up segment tree's range minimum.</summary>
    public sealed class SuffixArrayOverBottomUpTree : CommonPrefixContractTests<LongestCommonPrefixQueries<BottomUpSegmentTree<int, Minimum<int>>>>
    {
        protected override LongestCommonPrefixQueries<BottomUpSegmentTree<int, Minimum<int>>> Create(string text) =>
            new(new SuffixArray(text), values => new(values));
    }

    /// <summary>The suffix array over a sparse table's range minimum.</summary>
    public sealed class SuffixArrayOverSparseTable : CommonPrefixContractTests<LongestCommonPrefixQueries<SparseTable<int, Minimum<int>>>>
    {
        protected override LongestCommonPrefixQueries<SparseTable<int, Minimum<int>>> Create(string text) => new(new SuffixArray(text), values => new(values));
    }

    /// <summary>The rolling hash searched by length.</summary>
    public sealed class Hashed : CommonPrefixContractTests<HashedCommonPrefix>
    {
        protected override HashedCommonPrefix Create(string text) => new(text);
    }

    /// <summary>The direct comparison.</summary>
    public sealed class Direct : CommonPrefixContractTests<DirectCommonPrefix>
    {
        protected override DirectCommonPrefix Create(string text) => new(text);
    }
}
