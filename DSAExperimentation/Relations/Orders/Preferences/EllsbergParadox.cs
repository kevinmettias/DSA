namespace DSAExperimentation.Relations.Orders.Preferences;

// An urn holds 30 red balls and 60 that are black or yellow in unknown parts. Most people bet on red rather than on black, and on
// black or yellow rather than on red or yellow. The first choice says that red is more likely than black, and the second, in
// which both sides win on yellow, says the reverse.
/// <summary>The two choices of Ellsberg, which many people make and no chances of the colors explain.</summary>
public static class EllsbergParadox
{
    /// <summary>What the bet that most people take wins on red, black and yellow, and what the one they leave wins.</summary>
    public static IReadOnlyList<(double[] Taken, double[] Left)> Choices { get; } =
    [
        ([1, 0, 0], [0, 1, 0]),
        ([0, 1, 1], [1, 0, 1]),
    ];

    /// <summary>What a bet is worth to someone who holds several laws of the states possible and expects the worst of them.</summary>
    /// <param name="bet">What the bet wins in each state.</param>
    /// <param name="laws">The chances of the states under each law held possible.</param>
    /// <returns>The least of the expected values.</returns>
    public static double LeastExpectation(IReadOnlyList<double> bet, IEnumerable<IReadOnlyList<double>> laws)
    {
        ArgumentNullException.ThrowIfNull(laws);

        return laws.Min(law => ExpectedUtility.Value(bet, law));
    }
}
