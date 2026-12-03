namespace DSAExperimentation.Learning.Model;

// From, kind and to: the statement a relationship makes, apart from the evidence for it. The three
// travel together in every row the index writes (ARCHITECTURE 21.4), and grouping them keeps a
// Relationship's constructor inside the four-parameter limit.
internal readonly record struct RelationshipStatement(RelationshipEnd From, RelationshipKind Kind, RelationshipEnd To);
