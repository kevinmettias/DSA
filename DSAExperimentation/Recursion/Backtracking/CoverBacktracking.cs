using DSAExperimentation.Relations.Constraints.ExactCovers;

namespace DSAExperimentation.Recursion.Backtracking;

// Exact cover as an ordinary backtracking search: from the rows chosen so far, take the primary column fewest rows can
// still meet and try each of those rows. Everything about searching is Backtrack's; what is said here is only what a
// choice is and what choosing one changes.
//
// AlgorithmX makes the same choices in the same order, so it reports the same covers in the same order, and is the one
// to use: where this looks at every row to find the hardest column, dancing links keep each column's rows and their
// number up to date as rows are taken out and put back.
//
// The problem must be well formed, each row meeting columns the problem has and none of them twice. AlgorithmX refuses
// one that is not.
/// <summary>Finds exact covers by the library's general backtracking search.</summary>
public static class CoverBacktracking
{
    /// <summary>Searches for the covers that contain some rows, handing each to a visitor.</summary>
    /// <typeparam name="TProblem">The problem.</typeparam>
    /// <typeparam name="TVisitor">What is told of each cover, and says whether to go on.</typeparam>
    /// <param name="problem">The problem.</param>
    /// <param name="chosenRows">The rows every cover must contain, which start each cover reported.</param>
    /// <param name="visitor">The visitor, holding what it gathered when the search ends.</param>
    /// <returns>Whether the visitor stopped the search; false as well when the chosen rows clash.</returns>
    public static bool TrySearch<TProblem, TVisitor>(
        TProblem problem, ReadOnlySpan<int> chosenRows, ref TVisitor visitor)
        where TProblem : struct, IExactCoverProblem
        where TVisitor : struct, ICoverVisitor
    {
        var cover = PartialCover<TVisitor>.Of(problem, visitor);

        foreach (var row in chosenRows)
        {
            if (!cover.Fits(row))
            {
                return false;
            }

            cover.Choose(row);
        }

        var isStopped = Backtrack.TrySearch<PartialCover<TVisitor>, int, Rules<TVisitor>>(cover, default);
        visitor = cover.Visitor;

        return isStopped;
    }

    private readonly struct Rules<TVisitor> : IBacktrackingRules<PartialCover<TVisitor>, int>
        where TVisitor : struct, ICoverVisitor
    {
        public bool IsSolution(PartialCover<TVisitor> state) => state.IsCover;

        public IEnumerable<int> Candidates(PartialCover<TVisitor> state) => state.RowsForTheHardestColumn();

        public void Choose(PartialCover<TVisitor> state, int choice) => state.Choose(choice);

        public void Unchoose(PartialCover<TVisitor> state, int choice) => state.Unchoose(choice);

        public bool ShouldStopAt(PartialCover<TVisitor> state) => state.Visitor.ShouldStopAfter(state.Rows);
    }
}
