using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Joins.Earlier;

namespace DSAExperimentation.Relations.Joins.Stretches;

// At each place the stretches that end there are those that begin at an earlier place with the right key. What each is worth
// is a part from its beginning times a part from its end, so the beginnings are added up first and multiplied once.
//
// A place is asked about before it is added. The other way round a stretch of no steps would be found wherever the total that is
// looked for is that of no steps.
/// <summary>The sum over all stretches that are looked for, on the way to here and on every way gone back from.</summary>
/// <typeparam name="TStep">The step type.</typeparam>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">What a stretch is worth.</typeparam>
/// <typeparam name="TSemiring">Adds up stretches, and multiplies the parts of one.</typeparam>
/// <typeparam name="TKeys">Says which stretches are looked for.</typeparam>
/// <typeparam name="TWorth">Says what each is worth.</typeparam>
/// <typeparam name="TEarlier">Keeps the earlier places.</typeparam>
public sealed class StretchSum<TStep, TKey, TValue, TSemiring, TKeys, TWorth, TEarlier>
    where TSemiring : struct, ISemiringOperations<TValue>
    where TKeys : struct, IStretchKeys<TStep, TKey>
    where TWorth : struct, IStretchWorth<TValue>
    where TEarlier : IEarlierPositions<TKey, TValue>
{
    private readonly TKeys _keys;
    private readonly TWorth _worth;
    private readonly TEarlier _earlier;
    private TKey _key;
    private int _place;

    /// <summary>Stands at the beginning of a way.</summary>
    /// <param name="keys">Says which stretches are looked for.</param>
    /// <param name="worth">Says what each is worth.</param>
    /// <param name="earlier">Keeps the earlier places; there must be none in it.</param>
    public StretchSum(TKeys keys, TWorth worth, TEarlier earlier)
    {
        _keys = keys;
        _worth = worth;
        _earlier = earlier;
        _key = keys.Start;
        _earlier.Add(_key, worth.From(0));
    }

    /// <summary>The sum so far.</summary>
    public TValue Total { get; private set; } = TSemiring.Zero;

    /// <summary>Goes over a step, and adds the stretches that end behind it.</summary>
    /// <param name="step">The step.</param>
    /// <returns>What <see cref="GoBack"/> asks for. A way that never turns has no use for it.</returns>
    public StretchPlace<TKey, TValue> Go(TStep step)
    {
        var before = _key;
        _key = _keys.After(_key, step);
        _place++;
        Total = TSemiring.Add(Total, TSemiring.Multiply(_earlier.Under(_keys.PartnerOf(_key)), _worth.To(_place)));

        return new(before, _earlier.Add(_key, _worth.From(_place)));
    }

    /// <summary>Goes back over the last step. What was found stays found.</summary>
    /// <param name="place">What <see cref="Go"/> returned for it.</param>
    public void GoBack(StretchPlace<TKey, TValue> place)
    {
        _earlier.TakeBack(_key, place.WorthBefore);
        _key = place.KeyBefore;
        _place--;
    }

    /// <summary>Goes over a whole line.</summary>
    /// <param name="line">The steps in order.</param>
    /// <returns>The sum.</returns>
    public TValue Along(ReadOnlySpan<TStep> line)
    {
        foreach (var step in line)
        {
            Go(step);
        }

        return Total;
    }
}
