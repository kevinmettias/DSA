namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Universal gate-set facts and compilation statements.</summary>
public static class UniversalGateSets
{
    /// <summary>The Clifford+T gate set: H, S, T and CNOT.</summary>
    public static IReadOnlyList<string> CliffordT { get; } = ["H", "S", "T", "CNOT"];

    /// <summary>Solovay–Kitaev: an epsilon-accurate synthesis with polylogarithmic overhead.</summary>
    public const string SolovayKitaev = "Any universal gate set approximates a target unitary with polylogarithmic overhead.";
}
