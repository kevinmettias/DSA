namespace DSAExperimentation.Learning.Index;

// A strategy's identity in the index (ARCHITECTURE 21.4): its solution type's full name and its
// method, joined by a dot. The rows that start or end at a strategy - its library uses and its
// verified implementation of its question - are keyed on this one spelling.
internal static class StrategyIdentity
{
    internal static string Of(Type solution, string strategyName) => $"{solution.FullName}.{strategyName}";
}
