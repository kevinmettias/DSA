namespace DSAExperimentation.DataStructures.Capabilities.RangeQueries;

// The review's range-query discussion (the architecture review of 2026-12-04, its range-query section)
// says the family's best common abstraction "is not necessarily a tree" but a sequence equipped with a
// decomposable aggregate and a workload of queries and updates, and that the structures should be
// organized around workload, decomposition and algebra. This contract states the query half alone: a
// fixed-length sequence's combined value over an inclusive range. The decomposition - recursive
// interval partition, low-bit alignment, a prefix encoding - and the algebra's strength stay each
// structure's own, so a consumer that only asks ranges names neither.
/// <summary>A fixed-length sequence whose elements can be combined over an inclusive range.</summary>
/// <typeparam name="Element">The element type the structure combines.</typeparam>
public interface IRangeQuery<Element>
{
    /// <summary>The number of elements, fixed at construction.</summary>
    int Count { get; }

    /// <summary>Combines the elements of the inclusive range from <paramref name="left"/> through <paramref name="right"/>.</summary>
    /// <param name="left">The 0-based index of the range's first element.</param>
    /// <param name="right">The 0-based index of the range's last element, not before <paramref name="left"/>.</param>
    /// <returns>The elements' combined value, in index order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The range is reversed or reaches outside the sequence.</exception>
    Element Query(int left, int right);
}
