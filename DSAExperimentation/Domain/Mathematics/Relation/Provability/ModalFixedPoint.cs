namespace DSAExperimentation.Domain.Mathematics.Relation.Provability;

// The fixed-point theorem of de Jongh and Sambin. When every occurrence of p in A(p) lies under a box, GL has
// a formula H without p that says of itself what A says: H <-> A(H) is a theorem, and any two such H are
// equivalent. Goedel's sentence is the case A(p) = not-□p, whose fixed point is not-□false: the sentence that
// says "I am not provable" is equivalent to the theory's consistency.
//
// H is built by removing boxes one at a time. Write A(p) as B(□C1(p), ..., □Cn(p)), the outermost boxes that
// mention p, so B itself does not. With none, A is its own fixed point. Otherwise put true for the box Ci and
// call the result Ai: it has one box fewer, so it has a fixed point Hi. Then H = B(□C1(H1), ..., □Cn(Hn)).
// It works because in GL a box may be proved assuming itself (Löb), and under that assumption Ai is A.
/// <summary>Fixed points of modal formulas in GL.</summary>
public static class ModalFixedPoint
{
    /// <summary>Solves p ↔ A(p) for a formula in which the atom occurs only under boxes.</summary>
    /// <param name="formula">A(p).</param>
    /// <param name="atom">The name of p.</param>
    /// <returns>A formula H without the atom for which H ↔ A(H) is a theorem of GL.</returns>
    /// <exception cref="ArgumentException">The atom occurs outside every box, where a fixed point need not exist: p ↔ ¬p has none.</exception>
    public static ModalFormula Of(ModalFormula formula, string atom)
    {
        ArgumentNullException.ThrowIfNull(formula);
        ArgumentNullException.ThrowIfNull(atom);

        var boxes = new List<ModalBox>();
        CollectOutermostBoxes(formula, atom, boxes);

        if (boxes.Count == 0)
        {
            return formula;
        }

        var solved = boxes.ToDictionary(
            box => box,
            box =>
            {
                var withoutIt = MapOutermostBoxes(formula, atom, other => other == box ? ModalFormula.True : other);
                return ModalFormula.Box(box.Inner.Substitute(atom, Of(withoutIt, atom)));
            });

        return MapOutermostBoxes(formula, atom, box => solved[box]);
    }

    private static void CollectOutermostBoxes(ModalFormula formula, string atom, List<ModalBox> boxes)
    {
        switch (formula)
        {
            case ModalAtom own when own.Name == atom:
                throw new ArgumentException($"The atom {atom} occurs outside every box.", nameof(formula));
            case ModalNot negation:
                CollectOutermostBoxes(negation.Inner, atom, boxes);
                break;
            case ModalAnd conjunction:
                CollectOutermostBoxes(conjunction.Left, atom, boxes);
                CollectOutermostBoxes(conjunction.Right, atom, boxes);
                break;
            case ModalBox box when box.Mentions(atom) && !boxes.Contains(box):
                boxes.Add(box);
                break;
        }
    }

    private static ModalFormula MapOutermostBoxes(ModalFormula formula, string atom, Func<ModalBox, ModalFormula> map) => formula switch
    {
        ModalNot negation => ModalFormula.Not(MapOutermostBoxes(negation.Inner, atom, map)),
        ModalAnd conjunction => ModalFormula.And(
            MapOutermostBoxes(conjunction.Left, atom, map),
            MapOutermostBoxes(conjunction.Right, atom, map)),
        ModalBox box when box.Mentions(atom) => map(box),
        _ => formula,
    };
}
