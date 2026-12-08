namespace DSAExperimentation.DataStructures.Capabilities.RangeQueries;

// A range query over a sequence whose elements are assigned in place (program S, S3; a substitution
// boundary under ARCHITECTURE 21.9 as revised): the intersection of IRangeQuery and point assignment,
// named because it is the contract a general structure configured for one algebra and a dedicated
// structure for that algebra are both verified and compared under - SegmentTree over Addition and the
// dedicated SumSegmentTree. Law: after Update(i, v), position i holds v, and every Query reads the
// sequence as it now is.
/// <summary>A range query over a sequence whose elements can be assigned one at a time.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public interface IPointAssignRangeQuery<Element> : IRangeQuery<Element>
{
    /// <summary>Assigns a value to one position.</summary>
    /// <param name="index">The position, from 0 below <see cref="IRangeQuery{Element}.Count"/>.</param>
    /// <param name="value">The value it holds afterwards.</param>
    /// <exception cref="ArgumentOutOfRangeException">The position is outside the sequence.</exception>
    void Update(int index, Element value);
}
