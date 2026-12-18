namespace DSAExperimentation.Learning.Model;

// What a specialization record claims about the two concepts it connects (ARCHITECTURE 21.4), apart from the
// evidence class and the aspects its prose argues. A refinement adds a guarantee or narrows a domain; a
// representation presents the general concept through a chosen representation; a composition builds the
// specialized concept from the general one as a sub-computation; a reduction reformulates the general
// computation in terms of the specialized one; an alternative implementation answers the same capability
// another way. Keeping the kind out of prose keeps one relationship from reading as another.
internal enum SpecializationKind
{
    Refinement,
    Representation,
    Composition,
    Reduction,
    AlternativeImplementation,
}
