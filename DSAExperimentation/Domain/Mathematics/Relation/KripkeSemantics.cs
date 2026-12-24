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

/// <summary>Finite frame enumeration for modal validity witnesses.</summary>
public static class KripkeValidity
{
    /// <summary>Checks validity over every relational frame and valuation up to a state bound.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <param name="maximumStates">The largest frame size, between 1 and 2.</param>
    /// <returns>True when every enumerated frame and valuation forces the formula.</returns>
    public static bool IsValidOnAllSmallFrames(ModalFormula formula, int maximumStates = 2)
    {
        ArgumentNullException.ThrowIfNull(formula);
        if (maximumStates < 1 || maximumStates > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumStates));
        }

        var atoms = new List<string>();
        CollectAtoms(formula, atoms);
        if (maximumStates * atoms.Count > 62)
        {
            throw new ArgumentException("The formula has too many atoms to try every valuation.", nameof(formula));
        }

        // The valuations are the outer loop: a formula refuted at all is mostly refuted by an early valuation on
        // some frame, and the frames are few.
        for (var states = 1; states <= maximumStates; states++)
        {
            var frames = Enumerable.Range(0, 1 << (states * states)).Select(relation => Accessibility(states, relation)).ToArray();
            var valuationCount = 1L << (states * atoms.Count);
            for (var valuationMask = 0L; valuationMask < valuationCount; valuationMask++)
            {
                var valuation = valuationMask;

                foreach (var accessibility in frames)
                {
                    var model = new KripkeModel(
                        accessibility,
                        (state, atom) =>
                        {
                            var atomIndex = atoms.IndexOf(atom);
                            return atomIndex >= 0
                                && ((valuation >> ((state * atoms.Count) + atomIndex)) & 1) != 0;
                        });
                    if (!model.IsValid(formula))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private static int[][] Accessibility(int states, int relationMask) =>
        [.. Enumerable.Range(0, states).Select(state =>
            Enumerable.Range(0, states).Where(target => (relationMask & (1 << ((state * states) + target))) != 0).ToArray())];

    private static void CollectAtoms(ModalFormula formula, List<string> atoms)
    {
        switch (formula)
        {
            case ModalAtom atom:
                if (!atoms.Contains(atom.Name))
                {
                    atoms.Add(atom.Name);
                }

                break;
            case ModalNot negation:
                CollectAtoms(negation.Inner, atoms);
                break;
            case ModalAnd conjunction:
                CollectAtoms(conjunction.Left, atoms);
                CollectAtoms(conjunction.Right, atoms);
                break;
            case ModalImplies implication:
                CollectAtoms(implication.Left, atoms);
                CollectAtoms(implication.Right, atoms);
                break;
            case ModalBox box:
                CollectAtoms(box.Inner, atoms);
                break;
            case ModalDiamond diamond:
                CollectAtoms(diamond.Inner, atoms);
                break;
        }
    }
}
