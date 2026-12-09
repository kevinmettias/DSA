namespace DSAExperimentation.Benchmarks.StrategySwaps;

// A seeded editing session (program S): each step types a character, deletes back a few, or moves the cursor a few
// places left or right - typing three times in six, so the text grows as the cursor wanders. Built outside any timed
// call.
internal static class EditScript
{
    private const int Seed = 2296;
    private const int Sixths = 6;
    private const int TypingSixths = 3;
    private const int LongestReach = 8;

    public static (EditOperation Operation, int Reach)[] Build(int steps)
    {
        var random = new Random(Seed);

        return [.. Enumerable.Range(0, steps).Select(_ => StepOf(random))];
    }

    private static (EditOperation Operation, int Reach) StepOf(Random random)
    {
        var roll = random.Next(Sixths);
        var reach = random.Next(1, LongestReach + 1);

        if (roll < TypingSixths)
        {
            return (EditOperation.Type, 1);
        }

        return (roll - TypingSixths) switch
        {
            0 => (EditOperation.Delete, reach),
            1 => (EditOperation.Left, reach),
            _ => (EditOperation.Right, reach),
        };
    }
}
