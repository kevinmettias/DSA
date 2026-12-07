namespace DSAExperimentation.Learning.Model;

// A strategy's complexity under its problem's constraints (ARCHITECTURE 21.4; owner, 2026-12-06,
// P2.168 Q2, O11). The library owns the general contracts - a binary search's O(log n) comparisons, a
// fold's one Combine per node - and this record the application's derivation: time and auxiliary space
// in the problem's own quantities, each quantity defined, the assumptions the bounds rest on, the
// bound's kind, what each composed operation costs, and the preparation a strategy does before its main
// work where that differs from the work itself. A cost field holds only an expression, so the variables
// a bound uses can be checked against those the record defines; what an operation is goes beside it.
// The strategy is its solution type and method, so a rename breaks the build.
internal sealed record ComplexityRecord(
    Type Solution,
    string Method,
    string Time,
    ComplexityBound Bound,
    string AuxiliarySpace,
    IReadOnlyList<ComplexityVariable> Variables,
    IReadOnlyList<string> Assumptions,
    IReadOnlyList<ComposedCost> ComposedOf,
    ComposedCost? Preparation = null)
{
    // Every cost expression the record states: the ones its variables must cover.
    internal IEnumerable<string> CostExpressions =>
        new[] { Time, AuxiliarySpace }
            .Concat(ComposedOf.Select(operation => operation.Cost))
            .Concat(Preparation is { } preparation ? [preparation.Cost] : []);
}

// What a bound ranges over: every input, the input's distribution, or a sequence of operations.
internal enum ComplexityBound
{
    WorstCase,
    Expected,
    Amortized,
}

// A quantity a complexity expression names, and what it measures in the problem's terms.
internal sealed record ComplexityVariable(string Name, string Definition);

// An operation a strategy runs and what it costs: the library's general contract read in the
// problem's quantities.
internal sealed record ComposedCost(string Operation, string Cost);
