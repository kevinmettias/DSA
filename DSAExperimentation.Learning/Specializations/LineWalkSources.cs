using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Specializations;

// The walks along a line that are written out. What is fixed is fixed one thing after another, and what is not stays open:
//   the longest step                       ShortStepWalks: any semiring, and any weight for each step
//   that, the semiring and the weights     WrittenOutWalks: what one would write by hand for int
/// <summary>Writes the sums over the walks along a line out, from the general recurrence.</summary>
internal static class LineWalkSources
{
    private const string Place = "place";

    /// <summary>The longest steps that are written out, with the name of the method.</summary>
    public static IReadOnlyList<(string Name, string Reach, int Longest)> Reaches { get; } = [("ReachingTwo", "two places", 2), ("ReachingThree", "three places", 3)];

    /// <summary>The written-out types, each at its place in the repository.</summary>
    public static IReadOnlyList<GeneratedPage> Render() =>
    [
        new("DSAExperimentation/Recursion/Recurrences/ShortStepWalks.cs", LibrarySource()),
        new("DSAExperimentation.Experiments/Families/Folding/WrittenOutWalks.cs", ClosedWalk.Source()),
        new($"{LearningConstants.LearningFolder}/{LearningConstants.GeneratedFolder}/{LineWalkPage.LinkFromGeneratedRoot}", LineWalkPage.Render()),
    ];

    /// <summary>What is left of the general recurrence when only the longest step is fixed.</summary>
    /// <param name="longest">The length of the longest step.</param>
    public static LineWalkProgram ReachAlone(int longest) => LineWalkProgram.Of(longest, _ => false);

    private static string LibrarySource() =>
        $$"""
        using DSAExperimentation.Operations.Semirings;
        using DSAExperimentation.Relations.Graphs.Lines;

        namespace DSAExperimentation.Recursion.Recurrences;

        // Not written by hand: {{SpecializedSources.RefreshCommand}}
        //
        // It is what WalkSumRecurrence does on a line, place after place, for a longest step that is known. The edges to a place are
        // gone, with the loop over them, and so is the ring of kept results: there is a variable for each. The first places have
        // fewer steps to them, and each of those has its own formula before the loop.
        //
        // Nothing is used here but that adding "no way" and multiplying by "the empty way" change nothing.
        /// <summary>The sum over the ways to walk along a line, written out for steps that reach back a few places.</summary>
        public static class ShortStepWalks
        {

        """ + string.Join("\n", Reaches.Select(reach => Method(reach.Name, reach.Reach, reach.Longest))) + "}\n";

    private static string Method(string name, string reach, int longest) =>
        $$"""
            /// <summary>The sum for steps that reach back {{reach}} at most.</summary>
            /// <typeparam name="TSemiring">Adds up walks, and multiplies along one.</typeparam>
            /// <typeparam name="TValue">What a walk is worth.</typeparam>
            /// <typeparam name="TSteps">The weights of the steps.</typeparam>
            /// <param name="steps">The weights of the steps, the longest of them {{longest}} long.</param>
            /// <param name="place">The place the walks lead to.</param>
            /// <returns>The sum.</returns>
            public static TValue {{name}}<TSemiring, TValue, TSteps>(TSteps steps, int place)
                where TSemiring : struct, ISemiringOperations<TValue>
                where TSteps : struct, IStepWeights<TValue>
            {
                ArgumentOutOfRangeException.ThrowIfNegative(place);
                ArgumentOutOfRangeException.ThrowIfNotEqual(steps.Longest, {{longest}}, nameof(steps));


        """ + new LineWalkText(ReachAlone(longest), SemiringWords.Open, (at, length) => $"steps.Of({at}, {length})", Place, nearest: 0).Write() + "    }\n";
}
