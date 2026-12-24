namespace DSAExperimentation.Learning.Corpus.Grading;

// The exercises over the corpus. Each asks for a value of one object, for the law that gives it for every
// object of the file, and for an object that shows why the law needs a hypothesis.
internal static class CorpusExercises
{
    internal static IReadOnlyList<CorpusExercise> All { get; } =
    [
        SurfaceExercises.Edges(),
        SurfaceExercises.FirstBettiNumber(),
        CurveExercise.PointsOverTheLargerField(),
        CharacterExercise.SumOfSquares(),
    ];

    internal static CorpusExercise Find(string name) =>
        All.FirstOrDefault(exercise => exercise.Name == name)
        ?? throw new FormatException($"'{name}' is no exercise. There are {string.Join(", ", All.Select(exercise => exercise.Name))}.");
}
