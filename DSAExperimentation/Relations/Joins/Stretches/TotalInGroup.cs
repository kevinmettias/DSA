using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

namespace DSAExperimentation.Relations.Joins.Stretches;

// The key of a place is the total of the way to it. A stretch leads from one total to the other, so its own total is the
// later one with the earlier taken off, and here is where the inverse of a group is needed.
/// <summary>Looks for the stretches with a given total.</summary>
/// <typeparam name="TStep">The step type.</typeparam>
/// <typeparam name="TValue">The type of a total.</typeparam>
/// <typeparam name="TGroup">Adds up steps.</typeparam>
/// <typeparam name="TWeight">What each step adds.</typeparam>
/// <param name="total">The total that is looked for.</param>
/// <param name="weight">What each step adds.</param>
public readonly struct TotalInGroup<TStep, TValue, TGroup, TWeight>(TValue total, TWeight weight) : IStretchKeys<TStep, TValue>
    where TGroup : struct, IGroup<TValue>
    where TWeight : struct, IVertexWeight<TStep, TValue>
{
    private readonly TValue _undone = TGroup.Invert(total);
    private readonly TWeight _weight = weight;

    /// <inheritdoc/>
    public TValue Start => TGroup.Identity;

    /// <inheritdoc/>
    public TValue After(TValue key, TStep step) => TGroup.Combine(key, _weight.Of(step));

    /// <inheritdoc/>
    public TValue PartnerOf(TValue key) => TGroup.Combine(key, _undone);
}
