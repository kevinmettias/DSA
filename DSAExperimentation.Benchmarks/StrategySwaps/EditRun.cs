using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The cursor experiment's loop (program S): every step of the session applied through the contract, generic in the
// sequence, answering how far the edits and moves reached in all and the text's length before the cursor at the end.
internal static class EditRun
{
    public static long Of<TSequence>(TSequence sequence, (EditOperation Operation, int Reach)[] script)
        where TSequence : ICursorSequence<int>
    {
        var reached = 0L;

        for (var step = 0; step < script.Length; step++)
        {
            reached += Apply(sequence, script[step], step);
        }

        return reached + sequence.CountBeforeCursor;
    }

    // One step: typing writes the step's number and reaches nothing; a deletion or a move reaches as far as it went.
    private static int Apply<TSequence>(TSequence sequence, (EditOperation Operation, int Reach) edit, int step)
        where TSequence : ICursorSequence<int>
    {
        switch (edit.Operation)
        {
            case EditOperation.Type:
                sequence.InsertBeforeCursor(step);

                return 0;
            case EditOperation.Delete:
                return sequence.RemoveBeforeCursor(edit.Reach);
            case EditOperation.Left:
                return sequence.MoveLeft(edit.Reach);
            default:
                return sequence.MoveRight(edit.Reach);
        }
    }
}
