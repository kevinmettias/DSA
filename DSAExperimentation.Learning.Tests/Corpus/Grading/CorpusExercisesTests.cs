using DSAExperimentation.Learning.Corpus.Grading;

namespace DSAExperimentation.Learning.Tests.Corpus.Grading;

// The exercises are sound: the known law settles the asked quantity for every object of the corpus, and
// each hypothesis can be shown to be needed. The answers here are worked out by hand.
public sealed class CorpusExercisesTests
{
    private const string Ball = "1 2 3, 1 2 4, 1 3 4, 2 3 4";
    private const string ProjectivePlane = "1 2 3, 1 2 6, 1 3 5, 1 4 5, 1 4 6, 2 3 4, 2 4 5, 2 5 6, 3 4 6, 3 5 6";

    public static TheoryData<string> Names => [.. CorpusExercises.All.Select(exercise => exercise.Name)];

    [Theory]
    [MemberData(nameof(Names))]
    public void TheKnownLaw_SettlesTheQuantityForEveryObject(string name)
    {
        var exercise = CorpusExercises.Find(name);

        Assert.True(exercise.Objects.Count > 30);
        Assert.All(exercise.Objects, specimen =>
        {
            Assert.True(exercise.Law.Settles(exercise.Unknown, specimen.Quantities), specimen.Name);
            Assert.All(exercise.Hypotheses, hypothesis => Assert.Contains(hypothesis.Name, specimen.Hypotheses));
        });
        Assert.DoesNotContain(exercise.Law.Text, $"{exercise.Task} {exercise.Shown} {exercise.HowToWrite}", StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("edges-of-a-surface", "21", "3*f = 2*e", "closed", "1 2 3")]
    [InlineData("first-betti-number", "4", "v - e + f + b1 = 2", "closed", "1 2 3")]
    [InlineData("first-betti-number", "4", "b1 = 2 - (v - e + f)", "connected", Ball + ", 5 6 7, 5 6 8, 5 7 8, 6 7 8")]
    [InlineData("first-betti-number", "4", "-b1 = v - e + f - 2", "orientable", ProjectivePlane)]
    [InlineData("points-over-the-larger-field", "60", "n2 = 2*n1*(q + 1) - n1*n1", "smooth", "y^2 = x^3 over 5")]
    [InlineData("points-over-the-larger-field", "60", "n2 = n1*(2*q + 2 - n1)", "smooth", "y^2 = x^3 + 4*x + 2 over 7")]
    [InlineData("squares-of-a-character", "24", "g = s", "irreducible", "6.1.1a + 6.1.2a")]
    [InlineData("squares-of-a-character", "24", "s = g", "irreducible", "3.1.1b1 + 3.1.1b1")]
    public void AFullAnswer_GetsAllThreeGrades(string name, string value, string law, string hypothesis, string without) =>
        Assert.Equal(new CorpusGrade(name, null, null, null), CorpusGrader.Grade(CorpusExercises.Find(name), new(name, value, law, hypothesis, without)));

    [Fact]
    public void AnUnknownExercise_IsRefusedWithTheNamesThereAre() =>
        Assert.Contains("first-betti-number", Assert.Throws<FormatException>(() => CorpusExercises.Find("betti")).Message, StringComparison.Ordinal);
}
