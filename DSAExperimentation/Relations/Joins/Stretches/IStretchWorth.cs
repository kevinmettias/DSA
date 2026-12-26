namespace DSAExperimentation.Relations.Joins.Stretches;

// What a stretch is worth is a product of a part that its beginning gives and a part that its end gives. Only then can the
// beginnings under one key be added up before the end is known, which is the distributive law.
/// <summary>What a stretch between two places is worth, one part from each end.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IStretchWorth<TValue>
{
    /// <summary>The part of a stretch that begins here.</summary>
    /// <param name="place">The number of steps up to this place.</param>
    /// <returns>The left factor.</returns>
    TValue From(int place);

    /// <summary>The part of a stretch that ends here.</summary>
    /// <param name="place">The number of steps up to this place.</param>
    /// <returns>The right factor.</returns>
    TValue To(int place);
}
