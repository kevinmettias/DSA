using DSAExperimentation.DataStructures.Capabilities.Intervals;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Associative.Intervals;

// The general interval collection over a bounded universe (program S; the injected arm of IIntervalOverlaps): each
// point's coverage counted in any range-add range query, its type a type argument and its construction a function -
// an interval adds one across its points, and an overlap is a nonzero sum across the asked points. Every
// IRangeAddRangeQuery the library has - the range Fenwick tree, the lazy segment tree, the difference trees, the
// plain array - becomes an interval collection without one of its own, for points 0 to the universe's size less one.
/// <summary>Closed intervals over 0 to a bound, kept as coverage counts in any range-add range query.</summary>
/// <typeparam name="TRanges">The range-add range query the counts are kept in.</typeparam>
public sealed class CoverageOverlaps<TRanges> : IIntervalOverlaps<int>
    where TRanges : IRangeAddRangeQuery<long>
{
    private readonly TRanges _coverage;

    /// <summary>The number of points, 0 to Universe - 1, an interval may cover.</summary>
    public int Universe => _coverage.Count;

    /// <summary>Builds the counts over a universe of points, every count zero.</summary>
    /// <param name="universe">The number of points.</param>
    /// <param name="buildCoverage">Builds a range-add range query of zeros over a length.</param>
    public CoverageOverlaps(int universe, Func<int, TRanges> buildCoverage)
    {
        ArgumentNullException.ThrowIfNull(buildCoverage);
        _coverage = buildCoverage(universe);
    }

    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">The interval leaves the universe.</exception>
    public void Add(int start, int end) => _coverage.RangeAdd(start, end, 1);

    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">The interval leaves the universe.</exception>
    public bool HasOverlap(int start, int end) => _coverage.Query(start, end) > 0;
}
