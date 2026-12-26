namespace DSAExperimentation.Transitions.Machines;

/// <summary>The relations that a hierarchy of quantifiers is built over.</summary>
public interface IAlternationBase
{
    /// <summary>What the relations are called.</summary>
    static abstract string Name { get; }
}
