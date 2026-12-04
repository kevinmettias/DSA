namespace DSAExperimentation.Learning.Practice;

// One concept's summary (ARCHITECTURE 21.7, P1.6), keyed by the concept type so its title and families
// are read from the code rather than restated here.
internal sealed record ConceptProgress(Type ConceptType, ProgressMeasures Measures);
