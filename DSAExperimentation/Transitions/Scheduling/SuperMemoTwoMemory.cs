namespace DSAExperimentation.Transitions.Scheduling;

/// <summary>What <see cref="SuperMemoTwo"/> keeps about one item between reviews.</summary>
/// <param name="Passes">The answers in a row graded 3 or better.</param>
/// <param name="Interval">The days from the last review to the next, 0 before the first review.</param>
/// <param name="EasinessPercent">The easiness factor times 100, so 250 for the starting factor 2.5.</param>
public readonly record struct SuperMemoTwoMemory(int Passes, int Interval, int EasinessPercent);
