namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

/// <summary>A method whose stages also make a second method, of one order less.</summary>
public interface IEmbeddedTableau : IButcherTableau
{
    /// <summary>What the difference between the two takes from each stage; together 0.</summary>
    static abstract ReadOnlySpan<double> ErrorWeights { get; }
}
