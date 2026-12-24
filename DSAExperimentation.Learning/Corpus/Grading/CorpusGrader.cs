using System.Globalization;

namespace DSAExperimentation.Learning.Corpus.Grading;

// Grades an answer in three parts that do not depend on each other. The value is held against the record of
// the corpus. The law is tried on every object of the corpus, and must fail when the asked quantity is
// changed a little. The reason is an object of the learner's own that lacks one hypothesis and no other,
// and for which the known law fails: this shows that the law needs the hypothesis.
internal static class CorpusGrader
{
    private const string NothingGiven = "nothing given";

    internal static CorpusGrade Grade(CorpusExercise exercise, CorpusAnswer answer) => new(
        exercise.Name,
        FaultOfValue(exercise, answer.Value),
        FaultOfLaw(exercise, answer.Law),
        FaultOfReason(exercise, answer.Hypothesis, answer.Without));

    private static string? FaultOfValue(CorpusExercise exercise, string text)
    {
        if (text.Length == 0)
        {
            return NothingGiven;
        }

        var asked = exercise.Objects.Single(specimen => specimen.Name == exercise.Asked);

        return long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value)
            ? value == asked.Quantities[exercise.Unknown] ? null : $"{value} is not the {exercise.Unknown} of the object"
            : $"'{text}' is no whole number";
    }

    private static string? FaultOfLaw(CorpusExercise exercise, string text)
    {
        if (text.Length == 0)
        {
            return NothingGiven;
        }

        StatedLaw law;

        try
        {
            law = StatedLaw.Parse(text);
        }
        catch (FormatException fault)
        {
            return PhraseOf(fault);
        }

        if (law.Names.FirstOrDefault(name => exercise.Quantities.All(quantity => quantity.Name != name)) is { } unknown)
        {
            return $"'{unknown}' is no quantity of this exercise";
        }

        if (exercise.Objects.FirstOrDefault(specimen => !law.HoldsFor(specimen.Quantities)) is { } broken)
        {
            return $"it fails for {broken.Name}, where {string.Join(", ", broken.Quantities.Select(quantity => $"{quantity.Key} = {quantity.Value}"))}";
        }

        return exercise.Objects.All(specimen => law.Settles(exercise.Unknown, specimen.Quantities))
            ? null
            : $"it is true, but it does not say what {exercise.Unknown} is";
    }

    private static string? FaultOfReason(CorpusExercise exercise, string hypothesis, string without)
    {
        if (hypothesis.Length == 0 || without.Length == 0)
        {
            return hypothesis.Length + without.Length == 0 ? NothingGiven : "it needs both a hypothesis and an object without it";
        }

        if (exercise.Hypotheses.All(known => known.Name != hypothesis))
        {
            return $"'{hypothesis}' is no hypothesis of this exercise";
        }

        Specimen specimen;

        try
        {
            specimen = exercise.Read(without);
        }
        catch (FormatException fault)
        {
            return PhraseOf(fault);
        }

        if (specimen.Hypotheses.Contains(hypothesis))
        {
            return $"the object is {hypothesis}";
        }

        if (exercise.Hypotheses.FirstOrDefault(other => other.Name != hypothesis && !specimen.Hypotheses.Contains(other.Name)) is { Name: { } other })
        {
            return $"the object is not {other} either, so it does not show which of the two the law needs";
        }

        return exercise.Law.HoldsFor(specimen.Quantities) ? "the law holds for this object all the same" : null;
    }

    // The other faults are phrases without a full stop.
    private static string PhraseOf(FormatException fault) => fault.Message.TrimEnd('.');
}
