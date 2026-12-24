namespace DSAExperimentation.Learning.Corpus.Grading;

// A question about the objects of one corpus file. Task says what to find for the object named Asked and
// Shown is what the learner is given of it. Quantities and Hypotheses explain the names a law and a reason
// may use. Law is the known answer; the grader needs it to judge a reason apart from the learner's own law.
// Read turns an object the learner writes, in the way HowToWrite says, into a specimen.
internal sealed record CorpusExercise(
    string Name,
    string Task,
    string Shown,
    IReadOnlyList<(string Name, string Meaning)> Quantities,
    string Unknown,
    IReadOnlyList<(string Name, string Meaning)> Hypotheses,
    string HowToWrite,
    string Asked,
    IReadOnlyList<Specimen> Objects,
    StatedLaw Law,
    Func<string, Specimen> Read);
