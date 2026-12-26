using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Relations.Joins.Stretches;

// The remainder of a sum is the remainder of the sum of remainders, so the remainder of the way so far is all that has to be
// known of it. There are no more keys than the modulus, and their table can be an array.
/// <summary>Looks for the stretches whose total leaves a given remainder.</summary>
/// <typeparam name="TStep">The step type.</typeparam>
/// <typeparam name="TWeight">What each step adds.</typeparam>
/// <param name="modulus">What the total is divided by, above 0.</param>
/// <param name="remainder">The remainder that is looked for, from 0 up to the modulus.</param>
/// <param name="weight">What each step adds.</param>
public readonly struct RemainderOfTotal<TStep, TWeight>(int modulus, int remainder, TWeight weight) : IStretchKeys<TStep, int>
    where TWeight : struct, IVertexWeight<TStep, int>
{
    private readonly TWeight _weight = weight;

    /// <inheritdoc/>
    public int Start => 0;

    /// <inheritdoc/>
    public int After(int key, TStep step) => (int)LeastResidue.Of((long)key + _weight.Of(step), modulus);

    /// <inheritdoc/>
    public int PartnerOf(int key) => (int)LeastResidue.Of((long)key - remainder, modulus);
}
