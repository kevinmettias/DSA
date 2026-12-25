namespace DSAExperimentation.Relations.Orders.Preferences;

// The first choice is between one million for certain, and five million with chance 10 %, one million with 89 % and nothing with
// 1 %. The second is between five million with chance 10 % and one million with chance 11 %. Most people take the certainty and
// then the five million. The 89 % of one million that both sides of the first choice share is 89 % of nothing in the second,
// and without it both choices compare the same two lotteries, but the other way round.
/// <summary>The two choices of Allais, which many people make and no expected utility explains.</summary>
public static class AllaisParadox
{
    /// <summary>The amounts won, in millions.</summary>
    public static IReadOnlyList<double> Outcomes { get; } = [0, 1, 5];

    /// <summary>The chances of the amounts in the lottery that most people take, and in the one they leave.</summary>
    public static IReadOnlyList<(double[] Taken, double[] Left)> Choices { get; } =
    [
        ([0, 1, 0], [0.01, 0.89, 0.10]),
        ([0.90, 0, 0.10], [0.89, 0.11, 0]),
    ];
}
