using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.Recursion.Recurrences;

/// <summary>The sum over the ways to walk along a line in steps of a bounded length.</summary>
public static class LineWalks
{
    /// <summary>Works out one place after another and keeps as many results as the longest step reaches back.</summary>
    /// <typeparam name="TSemiring">Adds up walks, and multiplies along one.</typeparam>
    /// <typeparam name="TValue">What a walk is worth.</typeparam>
    /// <typeparam name="TSteps">The weights of the steps.</typeparam>
    /// <param name="steps">The weights of the steps.</param>
    /// <param name="place">The place the walks lead to.</param>
    /// <returns>The sum.</returns>
    public static TValue To<TSemiring, TValue, TSteps>(TSteps steps, int place)
        where TSemiring : struct, ISemiringOperations<TValue>
        where TSteps : struct, IStepWeights<TValue> =>
        RollingTabulation.Fill(
            place + 1, steps.Longest,
            new WalkSumRecurrence<LineOfSteps<TValue, TSteps>, int, StepsBack<TValue, TSteps>, OnlyEnd<TSemiring, int, TValue>, TSemiring, TValue>(new(steps), new(0)));
}
