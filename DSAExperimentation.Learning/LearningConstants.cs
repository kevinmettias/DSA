namespace DSAExperimentation.Learning;

// The names and separators the learning program's generated outputs share (ARCHITECTURE 21.4): the
// project's folder, the Generated directory both writers place files under, and the line feed they
// join lines with. Declared once so the index writer and the page writer cannot drift apart by each
// holding its own copy of the same value.
internal static class LearningConstants
{
    internal const string LearningFolder = "DSAExperimentation.Learning";

    internal const string GeneratedFolder = "Generated";

    internal const string LineFeed = "\n";
}
