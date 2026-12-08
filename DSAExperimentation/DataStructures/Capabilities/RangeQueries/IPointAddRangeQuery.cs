namespace DSAExperimentation.DataStructures.Capabilities.RangeQueries;

// A range query over a sequence whose elements are accumulated into (program S, S3; a substitution
// boundary under ARCHITECTURE 21.9 as revised): the intersection of IRangeQuery and point accumulation,
// the Fenwick tree's native update, named because FenwickTree over Addition and the dedicated
// SumFenwickTree are verified and compared under it. Law: after Add(i, d), position i holds its old value
// combined with d, and every Query reads the sequence as it now is.
/// <summary>A range query over a sequence whose elements can be accumulated into one at a time.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public interface IPointAddRangeQuery<Element> : IRangeQuery<Element>
{
    /// <summary>Combines a value into one position.</summary>
    /// <param name="index">The position, from 0 below <see cref="IRangeQuery{Element}.Count"/>.</param>
    /// <param name="delta">The value combined into it.</param>
    /// <exception cref="ArgumentOutOfRangeException">The position is outside the sequence.</exception>
    void Add(int index, Element delta);
}
