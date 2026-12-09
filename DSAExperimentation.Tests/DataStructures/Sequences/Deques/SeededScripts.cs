namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The scripts the queue, stack and deque contract suites run (program S): a fixed seed, a number of scripts of
// random length, each starting from a fresh implementation and a fresh model, one step applied at a time. The
// implementation is passed by reference, because a struct one - the bounded stack - must be stepped in place.
internal static class SeededScripts
{
    private const int Seed = 2026;
    private const int Scripts = 40;
    private const int LongestScript = 200;

    // One step of a script, applied to the implementation and its model alike.
    public delegate void Step<TSubject, TModel>(Random random, ref TSubject subject, TModel model);

    public static void Run<TSubject, TModel>(Func<TSubject> create, Func<TModel> model, Step<TSubject, TModel> step)
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var (subject, expected) = (create(), model());

            for (var index = 0; index < random.Next(1, LongestScript); index++)
            {
                step(random, ref subject, expected);
            }
        }
    }
}
