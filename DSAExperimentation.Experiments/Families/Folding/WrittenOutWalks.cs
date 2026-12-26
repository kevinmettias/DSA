namespace DSAExperimentation.Experiments.Families.Folding;

// Not written by hand: dotnet run --project DSAExperimentation.Learning -- specialize
//
// What is left of the general recurrence over the walks of a graph when every choice is made: the graph is a line, the
// longest step is known, and so are the semiring and the weights. The steps in between are on the page
// DSAExperimentation.Learning/Generated/Derivations/WalksAlongALine.md. No sum may leave the type.
/// <summary>Sums over the walks along a line, written out for int.</summary>
internal static class WrittenOutWalks
{
    /// <summary>The number of ways to a place in steps of one or two.</summary>
    public static int WaysInStepsOfUpToTwo(int place)
    {
        var (oneBack, twoBack) = (1, 0);

        for (var next = 1; next <= place; next++)
        {
            (oneBack, twoBack) = (oneBack + twoBack, oneBack);
        }

        return oneBack;
    }

    /// <summary>The number of ways to a place in steps of one, two or three.</summary>
    public static int WaysInStepsOfUpToThree(int place)
    {
        var (oneBack, twoBack, threeBack) = (1, 0, 0);

        for (var next = 1; next <= place; next++)
        {
            (oneBack, twoBack, threeBack) = (oneBack + twoBack + threeBack, oneBack, twoBack);
        }

        return oneBack;
    }

    /// <summary>The greatest sum of values no two of which stand side by side.</summary>
    public static int GreatestSumWithoutNeighbors(ReadOnlySpan<int> values)
    {
        var twoBack = 0;
        var oneBack = 0;

        for (var next = 2; next <= values.Length + 1; next++)
        {
            (oneBack, twoBack) = (Math.Max(oneBack, values[next - 2] + twoBack), oneBack);
        }

        return oneBack;
    }
}
