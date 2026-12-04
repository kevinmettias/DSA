namespace DSAExperimentation.Learning.Model;

// One problem that applies a concept under one of the concept's variations (ARCHITECTURE 21.4): its
// LeetCode title and slug, the constraints its statement states, and the strategies that apply the
// concept this way. A problem appears once per variation it takes, and a strategy is discovered from
// the reduction that names it rather than listed by hand.
internal sealed record ProblemApplication(
    string Title,
    string TitleSlug,
    IReadOnlyList<string> Constraints,
    IReadOnlyList<StrategyApplication> Strategies);
