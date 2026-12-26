using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.Recursion.Recurrences;

// Not written by hand: dotnet run --project DSAExperimentation.Learning -- specialize
//
// It is what WalkSumRecurrence does on a line, place after place, for a longest step that is known. The edges to a place are
// gone, with the loop over them, and so is the ring of kept results: there is a variable for each. The first places have
// fewer steps to them, and each of those has its own formula before the loop.
//
// Nothing is used here but that adding "no way" and multiplying by "the empty way" change nothing.
/// <summary>The sum over the ways to walk along a line, written out for steps that reach back a few places.</summary>
public static class ShortStepWalks
{
    /// <summary>The sum for steps that reach back two places at most.</summary>
    /// <typeparam name="TSemiring">Adds up walks, and multiplies along one.</typeparam>
    /// <typeparam name="TValue">What a walk is worth.</typeparam>
    /// <typeparam name="TSteps">The weights of the steps.</typeparam>
    /// <param name="steps">The weights of the steps, the longest of them 2 long.</param>
    /// <param name="place">The place the walks lead to.</param>
    /// <returns>The sum.</returns>
    public static TValue ReachingTwo<TSemiring, TValue, TSteps>(TSteps steps, int place)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TSteps : struct, IStepWeights<TValue>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(place);
        ArgumentOutOfRangeException.ThrowIfNotEqual(steps.Longest, 2, nameof(steps));

        var twoBack = TSemiring.One;

        if (place == 0)
        {
            return twoBack;
        }

        var oneBack = steps.Of(1, 1);

        for (var next = 2; next <= place; next++)
        {
            (oneBack, twoBack) = (TSemiring.Add(TSemiring.Multiply(steps.Of(next, 1), oneBack), TSemiring.Multiply(steps.Of(next, 2), twoBack)), oneBack);
        }

        return oneBack;
    }

    /// <summary>The sum for steps that reach back three places at most.</summary>
    /// <typeparam name="TSemiring">Adds up walks, and multiplies along one.</typeparam>
    /// <typeparam name="TValue">What a walk is worth.</typeparam>
    /// <typeparam name="TSteps">The weights of the steps.</typeparam>
    /// <param name="steps">The weights of the steps, the longest of them 3 long.</param>
    /// <param name="place">The place the walks lead to.</param>
    /// <returns>The sum.</returns>
    public static TValue ReachingThree<TSemiring, TValue, TSteps>(TSteps steps, int place)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TSteps : struct, IStepWeights<TValue>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(place);
        ArgumentOutOfRangeException.ThrowIfNotEqual(steps.Longest, 3, nameof(steps));

        var threeBack = TSemiring.One;

        if (place == 0)
        {
            return threeBack;
        }

        var twoBack = steps.Of(1, 1);

        if (place == 1)
        {
            return twoBack;
        }

        var oneBack = TSemiring.Add(TSemiring.Multiply(steps.Of(2, 1), twoBack), steps.Of(2, 2));

        for (var next = 3; next <= place; next++)
        {
            (oneBack, twoBack, threeBack) = (TSemiring.Add(TSemiring.Add(TSemiring.Multiply(steps.Of(next, 1), oneBack), TSemiring.Multiply(steps.Of(next, 2), twoBack)), TSemiring.Multiply(steps.Of(next, 3), threeBack)), oneBack, twoBack);
        }

        return oneBack;
    }
}
