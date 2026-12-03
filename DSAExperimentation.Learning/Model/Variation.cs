namespace DSAExperimentation.Learning.Model;

// One named variation of a concept (ARCHITECTURE 21.4): the concept it belongs to, the title a page
// shows, and the one line naming what changes from the general structure. It is declared as a static
// property on the concept type, such as MonotoneBoundarySearch.ComputedFeasibility; the explanation
// belongs in the concept's Markdown, which is where prose lives.
internal sealed record Variation
{
    public required Type Concept { get; init; }

    public required string Title { get; init; }

    public required string Change { get; init; }
}
