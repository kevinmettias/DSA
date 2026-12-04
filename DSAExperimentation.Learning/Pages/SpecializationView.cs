using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// One specialization record as a page writes it (ARCHITECTURE 21.4): the record the code carries, the
// heading its prose lives under, and that prose when the To concept's document still has it. Null
// prose is written as "not written yet", as an unwritten authored section is.
internal sealed record SpecializationView(
    SpecializationRecord Record,
    string Heading,
    string? Prose);
