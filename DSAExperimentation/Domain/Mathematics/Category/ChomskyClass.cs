namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The Chomsky hierarchy levels and their inclusion order.</summary>
public enum ChomskyClass
{
    /// <summary>Regular languages (type 3).</summary>
    Regular = 0,

    /// <summary>Context-free languages (type 2).</summary>
    ContextFree = 1,

    /// <summary>Context-sensitive languages (type 1).</summary>
    ContextSensitive = 2,

    /// <summary>Recursively enumerable languages (type 0).</summary>
    RecursivelyEnumerable = 3,
}
