namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A modal formula over atomic propositions.</summary>
public abstract record ModalFormula;

/// <summary>An atomic proposition.</summary>
/// <param name="Name">The proposition name.</param>
public sealed record ModalAtom(string Name) : ModalFormula;

/// <summary>Negation.</summary>
/// <param name="Inner">The negated formula.</param>
public sealed record ModalNot(ModalFormula Inner) : ModalFormula;

/// <summary>Conjunction.</summary>
/// <param name="Left">The left conjunct.</param>
/// <param name="Right">The right conjunct.</param>
public sealed record ModalAnd(ModalFormula Left, ModalFormula Right) : ModalFormula;

/// <summary>Material implication.</summary>
/// <param name="Left">The antecedent.</param>
/// <param name="Right">The consequent.</param>
public sealed record ModalImplies(ModalFormula Left, ModalFormula Right) : ModalFormula;

/// <summary>Necessity □φ: φ holds at every accessible state.</summary>
/// <param name="Inner">The necessitated formula.</param>
public sealed record ModalBox(ModalFormula Inner) : ModalFormula;

/// <summary>Possibility ◇φ: φ holds at some accessible state.</summary>
/// <param name="Inner">The possible formula.</param>
public sealed record ModalDiamond(ModalFormula Inner) : ModalFormula;

/// <summary>A finite Kripke model: states, an accessibility relation and an atomic valuation.</summary>
/// <param name="accessibility">For each state, the list of accessible states.</param>
/// <param name="valuation">Whether an atomic proposition holds at a state.</param>
public sealed class KripkeModel(
    IReadOnlyList<int[]> accessibility,
    Func<int, string, bool> valuation)
{
    /// <summary>The number of states.</summary>
    public int StateCount => accessibility.Count;

    /// <summary>Whether a formula is forced at a state.</summary>
    /// <param name="state">The state index.</param>
    /// <param name="formula">The modal formula.</param>
    /// <returns>True when the state forces the formula.</returns>
    public bool Forces(int state, ModalFormula formula)
    {
        ArgumentNullException.ThrowIfNull(formula);

        return formula switch
        {
            ModalAtom atom => valuation(state, atom.Name),
            ModalNot not => !Forces(state, not.Inner),
            ModalAnd and => Forces(state, and.Left) && Forces(state, and.Right),
            ModalImplies implies => !Forces(state, implies.Left) || Forces(state, implies.Right),
            ModalBox box => accessibility[state].All(successor => Forces(successor, box.Inner)),
            ModalDiamond diamond => accessibility[state].Any(successor => Forces(successor, diamond.Inner)),
            _ => false,
        };
    }

    /// <summary>Whether a formula is valid at every state of the model.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <returns>True when every state forces it.</returns>
    public bool IsValid(ModalFormula formula) =>
        Enumerable.Range(0, StateCount).All(state => Forces(state, formula));
}

/// <summary>Kripke-frame validity checks for the modal K axiom.</summary>
public static class KripkeSemantics
{
    /// <summary>The distribution axiom □(p → q) → (□p → □q), valid on every frame.</summary>
    /// <returns>The formula.</returns>
    public static ModalFormula DistributionAxiom()
    {
        var p = new ModalAtom("p");
        var q = new ModalAtom("q");
        return new ModalImplies(
            new ModalBox(new ModalImplies(p, q)),
            new ModalImplies(new ModalBox(p), new ModalBox(q)));
    }
}
