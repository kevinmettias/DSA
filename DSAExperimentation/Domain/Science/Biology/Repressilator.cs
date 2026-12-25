namespace DSAExperimentation.Domain.Science.Biology;

/// <summary>Three genes in a ring, each of which switches the next one off. No state is at rest, so it goes round for ever.</summary>
public static class Repressilator
{
    /// <summary>Switches all three genes once.</summary>
    /// <param name="state">Whether each gene is on.</param>
    /// <returns>Whether each is on afterwards.</returns>
    public static bool[] Step(IReadOnlyList<bool> state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Count != 3)
        {
            throw new ArgumentException("The repressilator has three genes.", nameof(state));
        }

        return [!state[2], !state[0], !state[1]];
    }
}
