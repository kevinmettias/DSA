namespace DSAExperimentation.Learning.Model;

// The five forms a relationship's end takes (ARCHITECTURE 21.4): a concept type, a library type, a
// strategy, a question, or a Domain model. The kind is part of the end's identity, so a library type
// and a question are not confused merely because both are Types.
internal enum RelationshipEndKind
{
    Concept,
    LibraryType,
    Strategy,
    Question,
    DomainModel,
}
