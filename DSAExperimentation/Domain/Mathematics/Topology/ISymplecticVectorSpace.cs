namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>A finite symplectic vector space with an alternating bilinear form.</summary>
/// <typeparam name="TVector">The vector type.</typeparam>
public interface ISymplecticVectorSpace<TVector>
{
    /// <summary>The even vector-space dimension.</summary>
    int Dimension { get; }

    /// <summary>The symplectic pairing Ω(left, right).</summary>
    /// <param name="left">The left vector.</param>
    /// <param name="right">The right vector.</param>
    /// <returns>The pairing value.</returns>
    double Pair(TVector left, TVector right);
}
