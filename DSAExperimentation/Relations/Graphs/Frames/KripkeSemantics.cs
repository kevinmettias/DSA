using DSAExperimentation.Relations.Orders.Ordinals;

namespace DSAExperimentation.Relations.Graphs.Frames;

/// <summary>A finite Kripke model: states, an accessibility relation and an atomic valuation.</summary>
/// <param name="accessibility">For each state, the list of accessible states.</param>
/// <param name="valuation">Whether an atomic proposition holds at a state.</param>
public sealed class KripkeModel(
    IReadOnlyList<int[]> accessibility,
    Func<int, string, bool> valuation)
{
    /// <summary>The number of states.</summary>
    public int StateCount => accessibility.Count;

    /// <summary>For each state, the states it reaches.</summary>
    public IReadOnlyList<int[]> Accessibility => accessibility;

    /// <summary>Whether a formula is forced at a state.</summary>
    /// <param name="state">The state index.</param>
    /// <param name="formula">The modal formula.</param>
    /// <returns>True when the state forces the formula.</returns>
    public bool Forces(int state, ModalFormula formula) => WhereForced(formula)[state];

    /// <summary>Whether a formula is valid at every state of the model.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <returns>True when every state forces it.</returns>
    public bool IsValid(ModalFormula formula) => Array.TrueForAll(WhereForced(formula), forced => forced);

    // The answer for all states at once. A box asks about the states next to one, and with every state's answer at hand
    // the formula below it is read once and not once for each path.
    private bool[] WhereForced(ModalFormula formula)
    {
        ArgumentNullException.ThrowIfNull(formula);
        return formula.Fold(new States(accessibility, valuation));
    }

    // States start in one class for each valuation. A class is split while some of its states reach classes that others do not.
    // In the end two states share a class exactly when they are bisimilar, and then no formula tells them apart.
    /// <summary>Merges the states that agree on every formula over some atoms.</summary>
    /// <param name="atoms">The atoms.</param>
    /// <returns>The smallest model with the same truths, and the state of it that each state becomes.</returns>
    public (KripkeModel Model, int[] StateOf) Quotient(IReadOnlyList<string> atoms)
    {
        ArgumentNullException.ThrowIfNull(atoms);
        var classes = Numbered([.. Enumerable.Range(0, StateCount).Select(state => string.Concat(atoms.Select(atom => valuation(state, atom) ? '1' : '0')))]);

        while (true)
        {
            var known = classes;
            var next = Numbered([.. Enumerable.Range(0, StateCount).Select(state =>
                $"{known[state]}:{string.Join(',', accessibility[state].Select(reached => known[reached]).Distinct().Order())}")]);

            if (next.Max() == classes.Max())
            {
                break;
            }

            classes = next;
        }

        int[] first = [.. Enumerable.Range(0, classes.Max() + 1).Select(number => Array.IndexOf(classes, number))];
        return (
            new KripkeModel(
                [.. first.Select(state => accessibility[state].Select(reached => classes[reached]).Distinct().Order().ToArray())],
                (state, atom) => valuation(first[state], atom)),
            classes);
    }

    private static int[] Numbered(string[] descriptions)
    {
        var numbers = new Dictionary<string, int>(StringComparer.Ordinal);
        return [.. descriptions.Select(description => numbers.TryAdd(description, numbers.Count) ? numbers.Count - 1 : numbers[description])];
    }

    private sealed class States(IReadOnlyList<int[]> accessibility, Func<int, string, bool> valuation) : ModalFormula.IReading<bool[]>
    {
        public bool[] ModalTrue() => At(_ => true);

        public bool[] ModalAtom(string name) => At(state => valuation(state, name));

        public bool[] ModalNot(bool[] inner) => At(state => !inner[state]);

        public bool[] ModalAnd(bool[] left, bool[] right) => At(state => left[state] && right[state]);

        public bool[] ModalBox(bool[] inner) => At(state => Array.TrueForAll(accessibility[state], reached => inner[reached]));

        private bool[] At(Func<int, bool> holds) => [.. Enumerable.Range(0, accessibility.Count).Select(holds)];
    }
}

/// <summary>Kripke-frame validity checks for the modal K axiom.</summary>
public static class KripkeSemantics
{
    /// <summary>The distribution axiom □(p → q) → (□p → □q), valid on every frame.</summary>
    /// <returns>The formula.</returns>
    public static ModalFormula DistributionAxiom()
    {
        var p = ModalFormula.Atom("p");
        var q = ModalFormula.Atom("q");
        return ModalFormula.Imply(
            ModalFormula.Box(ModalFormula.Imply(p, q)),
            ModalFormula.Imply(ModalFormula.Box(p), ModalFormula.Box(q)));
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

        var atoms = formula.Atoms();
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
            for (var valuation = 0L; valuation < valuationCount; valuation++)
            {
                if (!Array.TrueForAll(frames, accessibility => ModelOf(accessibility, atoms, valuation).IsValid(formula)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static int[][] Accessibility(int states, int relationMask) =>
        [.. Enumerable.Range(0, states).Select(state =>
            Enumerable.Range(0, states).Where(target => (relationMask & (1 << ((state * states) + target))) != 0).ToArray())];

    /// <summary>The model on a frame whose valuation is written as a number: a bit for each atom, state by state.</summary>
    /// <param name="accessibility">For each state, the states it reaches.</param>
    /// <param name="atoms">The atoms, in the order of their bits.</param>
    /// <param name="valuation">The number, with no more than 63 bits used.</param>
    /// <returns>The model.</returns>
    internal static KripkeModel ModelOf(int[][] accessibility, IReadOnlyList<string> atoms, long valuation)
    {
        var positions = atoms.Select((name, position) => (name, position)).ToDictionary(pair => pair.name, pair => pair.position);

        return new KripkeModel(accessibility, (state, name) => (valuation >> ((state * atoms.Count) + positions[name]) & 1) != 0);
    }
}
