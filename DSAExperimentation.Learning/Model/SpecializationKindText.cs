namespace DSAExperimentation.Learning.Model;

// How a specialization record's kind is written on the generated specialization index and concept pages:
// one spelling of each kind, kept beside the enum so the text cannot drift from what the record claims.
internal static class SpecializationKindText
{
    internal static string Of(SpecializationKind kind) => kind switch
    {
        SpecializationKind.Refinement => "refinement",
        SpecializationKind.Representation => "representation",
        SpecializationKind.Composition => "composition",
        SpecializationKind.Reduction => "reduction",
        SpecializationKind.AlternativeImplementation => "alternative implementation",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown specialization kind."),
    };
}
