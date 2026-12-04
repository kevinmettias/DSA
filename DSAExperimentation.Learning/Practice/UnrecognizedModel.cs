namespace DSAExperimentation.Learning.Practice;

// A row whose model names no concept (ARCHITECTURE 21.7, P1.6): its line in the log and the model as
// written, so the progress page reports it where the owner can find it rather than dropping it.
internal sealed record UnrecognizedModel(int LineNumber, string Model);
