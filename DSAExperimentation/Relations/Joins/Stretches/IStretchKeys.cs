namespace DSAExperimentation.Relations.Joins.Stretches;

// The way is walked once, and a stretch of it is known by the two places it lies between. So whether a stretch is one that is
// looked for has to be read from the keys of its two ends.
//
// Its law: for two places on one way, the later asks for the key of the earlier exactly when the stretch between them is looked for.
/// <summary>A key for each place on a way, from which the stretches that are looked for can be told by their two ends.</summary>
/// <typeparam name="TStep">What one goes over between two places.</typeparam>
/// <typeparam name="TKey">The key type.</typeparam>
public interface IStretchKeys<TStep, TKey>
{
    /// <summary>The key of the place where the way begins.</summary>
    TKey Start { get; }

    /// <summary>The key of the next place.</summary>
    /// <param name="key">The key of a place.</param>
    /// <param name="step">The step from there.</param>
    /// <returns>The key of the place the step leads to.</returns>
    TKey After(TKey key, TStep step);

    /// <summary>The key that a stretch which ends here must begin with.</summary>
    /// <param name="key">The key of a place.</param>
    /// <returns>The key of the places where such a stretch begins.</returns>
    TKey PartnerOf(TKey key);
}
