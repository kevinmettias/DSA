using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A reversible quantum gate on one or two qubits.</summary>
/// <param name="Kind">The gate kind: H, X or CNOT.</param>
/// <param name="Target">The target qubit.</param>
/// <param name="Control">The control qubit for CNOT.</param>
public readonly record struct CircuitGate(string Kind, int Target, int? Control = null);
