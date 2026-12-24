using DSAExperimentation.Learning.Corpus.Grading;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests.Corpus.Grading;

// What each of the three grades refuses. They do not depend on each other, so the other two parts are left out.
public sealed class CorpusGraderTests
{
    private const string Betti = "first-betti-number";

    // With one more triangle on a corner it is not closed, and has the same Betti numbers and the same characteristic.
    private const string Torus = "1 2 4, 1 2 6, 1 3 4, 1 3 7, 1 5 6, 1 5 7, 2 3 5, 2 3 7, 2 4 5, 2 6 7, 3 4 6, 3 5 6, 4 5 7, 4 6 7";

    [Fact]
    public void AnEmptyAnswer_GetsNothing()
    {
        var grade = GradeOf(Betti);

        Assert.Equal((0, "nothing given", "nothing given", "nothing given"), (grade.Right, grade.Value, grade.Law, grade.Reason));
    }

    [Theory]
    [InlineData("5", "5 is not the b1 of the object")]
    [InlineData("four", "'four' is no whole number")]
    public void AWrongValue_IsRefused(string value, string fault)
    {
        var grade = GradeOf(Betti, value: value);

        Assert.Equal((0, fault), (grade.Right, grade.Value));
    }

    [Theory]
    [InlineData("b1 = 2 - v + e", "it fails for manifold_2_4_5_1, where v = 4, e = 6, f = 4, b1 = 0")]
    [InlineData("2*e = 3*f", "it is true, but it does not say what b1 is")]
    [InlineData("b1 - b1 = 0", "it is true, but it does not say what b1 is")]
    [InlineData("b1 = 2*g", "'g' is no quantity of this exercise")]
    [InlineData("b1 = 2 -", "'b1 = 2 -' is no equation: a number or a name is missing at the end")]
    public void AWrongLaw_IsRefused(string law, string fault)
    {
        var grade = GradeOf(Betti, law: law);

        Assert.Equal((0, fault), (grade.Right, grade.Law));
    }

    [Theory]
    [InlineData(Betti, "closed", "", "it needs both a hypothesis and an object without it")]
    [InlineData(Betti, "compact", "1 2 3", "'compact' is no hypothesis of this exercise")]
    [InlineData(Betti, "orientable", "1 2 3", "the object is orientable")]
    [InlineData(Betti, "closed", "1 2 3, 5 6 7", "the object is not connected either, so it does not show which of the two the law needs")]
    [InlineData(Betti, "closed", "1 2", "'1 2' is no triangle written as 1 2 3")]
    [InlineData("edges-of-a-surface", "closed", "1 2 3, 1 2 4, 1 3 4, 2 3 4, 1 5 6, 1 5 7, 1 6 7, 5 6 7", "the law holds for this object all the same")]
    [InlineData(Betti, "closed", Torus + ", 1 8 9", "the law holds for this object all the same")]
    [InlineData("points-over-the-larger-field", "smooth", "y^2=x^3+x+1 over 7", "the object is smooth")]
    [InlineData("points-over-the-larger-field", "smooth", "y^2=x^3", "'y^2=x^3' is no curve written as y^2=x^3+2*x+1 over 7")]
    [InlineData("squares-of-a-character", "irreducible", "6.1.2a", "the object is irreducible")]
    [InlineData("squares-of-a-character", "irreducible", "6.1.2a + 3.1.1a", "'6.1.2a + 3.1.1a' adds characters of different groups")]
    [InlineData("squares-of-a-character", "irreducible", "6.1.9z", "'6.1.9z' is no character of the corpus")]
    public void AReasonThatShowsNothing_IsRefused(string exercise, string hypothesis, string without, string fault)
    {
        var grade = GradeOf(exercise, hypothesis: hypothesis, without: without);

        Assert.Equal((0, fault), (grade.Right, grade.Reason));
    }

    [Fact]
    public void ARightPart_CountsWithoutTheOthers()
    {
        Assert.Equal(1, GradeOf(Betti, value: "4").Right);
        Assert.Equal(1, GradeOf(Betti, law: "b1 = 2 - v + e - f").Right);
        Assert.Equal(1, GradeOf(Betti, hypothesis: "closed", without: "1 2 3").Right);
    }

    [Fact]
    public void AFileOfAnswers_IsReadLineByLine()
    {
        var answers = CorpusAnswer.Parse("# mine\r\n\r\nexercise: a\r\nvalue: 4\r\nlaw: x = 1\r\n\r\nexercise: b\r\n  hypothesis: closed\r\nwithout: y^2=x^3 over 5\r\n");

        Assert.Equal(
            [new("a", "4", "x = 1", string.Empty, string.Empty), new("b", string.Empty, string.Empty, "closed", "y^2=x^3 over 5")],
            answers);
        Assert.Throws<FormatException>(() => CorpusAnswer.Parse("value: 4"));
        Assert.Throws<FormatException>(() => CorpusAnswer.Parse("exercise: a\nanswer: 4"));
    }

    [Fact]
    public void TheReport_NamesTheThreeParts() => Assert.Equal(
        "a: 2 of 3\n  value: right\n  law: nothing given\n  reason: right\n",
        CorpusPage.Report([new CorpusGrade("a", null, "nothing given", null)]));

    // The page asks, and gives neither the known laws nor the numbers.
    [Fact]
    public void ThePage_AsksEveryExerciseWithoutItsAnswer()
    {
        var page = CorpusPage.Render("study");

        Assert.All(CorpusExercises.All, exercise =>
        {
            Assert.Contains($"## {exercise.Name}\n\n{exercise.Task}\n\n> {exercise.Shown}\n", page, StringComparison.Ordinal);
            Assert.DoesNotContain(exercise.Law.Text, page, StringComparison.Ordinal);
            Assert.All(exercise.Quantities, quantity => Assert.Contains($"- `{quantity.Name}`: {quantity.Meaning}\n", page, StringComparison.Ordinal));
        });
    }

    private static CorpusGrade GradeOf(string exercise, string value = "", string law = "", string hypothesis = "", string without = "") =>
        CorpusGrader.Grade(CorpusExercises.Find(exercise), new CorpusAnswer(exercise, value, law, hypothesis, without));
}
