using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

// A chain complex whose elements can be multiplied, so that degrees add up and the differential is a derivation:
// d(ab) = d(a)b ± a·d(b), with a minus when the degree of a is odd.
/// <summary>A finite differential graded algebra: a graded product over a chain complex.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface IDifferentialGradedAlgebra<TField> : IChainComplex<TField>
    where TField : struct, IField<long>
{
    /// <summary>Multiplies two homogeneous elements into their sum degree.</summary>
    /// <param name="leftDegree">The left degree.</param>
    /// <param name="left">The left coefficients.</param>
    /// <param name="rightDegree">The right degree.</param>
    /// <param name="right">The right coefficients.</param>
    /// <returns>The product coefficients in degree leftDegree + rightDegree.</returns>
    long[] Multiply(int leftDegree, long[] left, int rightDegree, long[] right);
}
