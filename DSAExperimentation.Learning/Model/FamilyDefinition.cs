namespace DSAExperimentation.Learning.Model;

// A family's definition for study (ARCHITECTURE 21.7, P1.6): the family it defines, the title a study
// page shows, and the order its concepts are studied in. A family with concepts needs one, declared as
// a sealed record under Families and discovered by reflection, never listed by hand; its prose lives
// in the Markdown beside that record. The study order is explicit concept types rather than a name, a
// count or the relationship graph, because only the definition knows which concept to meet first.
internal abstract record FamilyDefinition
{
    public abstract ConceptFamily Family { get; }

    public abstract string Title { get; }

    public abstract IReadOnlyList<Type> StudyOrder { get; }
}
