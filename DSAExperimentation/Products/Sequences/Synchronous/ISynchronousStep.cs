namespace DSAExperimentation.Products.Sequences.Synchronous;

/// <summary>Gives every position its next value at once, from the values that all positions have now.</summary>
/// <typeparam name="Element">The type of the values.</typeparam>
public interface ISynchronousStep<Element>
{
    /// <summary>Takes one step.</summary>
    /// <param name="current">The value at each position now.</param>
    /// <param name="next">Receives the next value at each position. It is as long, and must not overlap the current values.</param>
    void Step(ReadOnlySpan<Element> current, Span<Element> next);
}
