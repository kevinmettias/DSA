using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Practice;

// One family's summary (ARCHITECTURE 21.7, P1.6). An attempt counts under a family when its concept
// declares that family, so a concept in two families counts in both.
internal sealed record FamilyProgress(ConceptFamily Family, ProgressMeasures Measures);
