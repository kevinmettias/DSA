namespace DSAExperimentation.Relations.Joins.Stretches;

/// <summary>What it takes to go back over a step.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
/// <param name="KeyBefore">The key of the place the step came from.</param>
/// <param name="WorthBefore">What the key of the place it led to was worth before.</param>
public readonly record struct StretchPlace<TKey, TValue>(TKey KeyBefore, TValue WorthBefore);
