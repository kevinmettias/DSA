namespace DSAExperimentation.Learning.Model;

// One strategy of a problem as it applies a concept (ARCHITECTURE 21.4): the roles it carries
// (P1.3), the verdicts its judged run reached per class (P0.3), and the concepts it requires beyond
// the one it applies (P1.3), each named by title. A verdict count is its class's name and how many
// cases landed in it, so the model carries the fact without naming the harness's enum.
internal sealed record StrategyApplication(
    string Name,
    IReadOnlyList<string> Roles,
    IReadOnlyList<(string Kind, int Count)> VerdictCounts,
    IReadOnlyList<string> RequiredConcepts);
