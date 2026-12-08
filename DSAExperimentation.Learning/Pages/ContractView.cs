namespace DSAExperimentation.Learning.Pages;

// One contract a concept page names (owner, 2026-12-08; ARCHITECTURE 21.4, states): the interface that states
// the concept in code, where the curation says so, and what the index derives about it from the code - the
// library types that implement it and the contracts that refine it, each a declared interface row. The
// concept stays knowledge and the contract code; the page shows the connection and the implementations it
// leads to without a list kept beside the code.
internal sealed record ContractView(
    string Identity,
    string Source,
    IReadOnlyList<string> Implementations,
    IReadOnlyList<string> Refinements);
