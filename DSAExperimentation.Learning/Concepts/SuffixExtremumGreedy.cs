using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Suffix-extremum greedy cutting: one of the direct computations recorded beside the core concept families.
internal sealed record SuffixExtremumGreedy : Concept
{
    public override string Title => "Suffix-extremum greedy cutting";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SequenceScanning];

    // The extremum over a suffix is monotone as the scan advances; greedily cutting the shortest
    // prefix that attains the suffix extremum maximizes the lexicographic result.
    public static Variation SuffixExtremumCut { get; } = new()
    {
        Concept = typeof(SuffixExtremumGreedy),
        Title = "Suffix extremum cut",
        Change = "the extremum of each suffix determines the next greedy cut, taking the shortest prefix that attains it before continuing on the remainder",
    };
}
