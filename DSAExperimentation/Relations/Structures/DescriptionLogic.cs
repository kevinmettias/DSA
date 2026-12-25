using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Structures;

/// <summary>Abstract concept expressions for description logic.</summary>
[TermFamily]
public abstract partial record Concept;

/// <summary>An atomic concept name.</summary>
/// <param name="Name">The concept name.</param>
public sealed record AtomicConcept([Occurrence] string Name) : Concept;

/// <summary>The top concept.</summary>
public sealed record TopConcept : Concept;

/// <summary>The bottom concept.</summary>
public sealed record BottomConcept : Concept;

/// <summary>Concept negation.</summary>
/// <param name="Inner">The negated concept.</param>
public sealed record NotConcept(Concept Inner) : Concept;

/// <summary>Concept conjunction.</summary>
/// <param name="Left">The left conjunct.</param>
/// <param name="Right">The right conjunct.</param>
public sealed record AndConcept(Concept Left, Concept Right) : Concept;

/// <summary>Concept disjunction.</summary>
/// <param name="Left">The left disjunct.</param>
/// <param name="Right">The right disjunct.</param>
public sealed record OrConcept(Concept Left, Concept Right) : Concept;

/// <summary>Existential role restriction ∃Role.Filler.</summary>
/// <param name="Role">The role name.</param>
/// <param name="Filler">The filler concept.</param>
public sealed record ExistsConcept([Label] string Role, Concept Filler) : Concept;

/// <summary>Universal role restriction ∀Role.Filler.</summary>
/// <param name="Role">The role name.</param>
/// <param name="Filler">The filler concept.</param>
public sealed record ForallConcept([Label] string Role, Concept Filler) : Concept;

/// <summary>A finite ALC description-logic tableau for satisfiability and subsumption.</summary>
public static class DescriptionLogic
{
    private abstract record Nnf;

    private sealed record NnfTop : Nnf;

    private sealed record NnfBottom : Nnf;

    private sealed record NnfAtom(string Name, bool Positive) : Nnf;

    private sealed record NnfAnd(Nnf Left, Nnf Right) : Nnf;

    private sealed record NnfOr(Nnf Left, Nnf Right) : Nnf;

    private sealed record NnfExists(string Role, Nnf Filler) : Nnf;

    private sealed record NnfForall(string Role, Nnf Filler) : Nnf;

    /// <summary>Decides satisfiability of an ALC concept by tableau expansion.</summary>
    /// <param name="concept">The concept expression.</param>
    /// <returns>True when a finite interpretation satisfies the concept.</returns>
    public static bool IsSatisfiable(Concept concept)
    {
        ArgumentNullException.ThrowIfNull(concept);
        return Satisfiable([concept.Fold(new NegationNormalForm()).Asserted]);
    }

    /// <summary>Decides concept subsumption C ⊑ D by checking C ∧ ¬D for unsatisfiability.</summary>
    /// <param name="subsumed">The candidate subclass C.</param>
    /// <param name="super">The candidate superclass D.</param>
    /// <returns>True when every model of C is a model of D.</returns>
    public static bool Subsumes(Concept subsumed, Concept super)
    {
        ArgumentNullException.ThrowIfNull(subsumed);
        ArgumentNullException.ThrowIfNull(super);
        return !IsSatisfiable(new AndConcept(subsumed, new NotConcept(super)));
    }

    // A concept and its complement, each with "not" at the atoms only. The two are made together, since the complement of
    // a concept is made from the complements of its parts.
    private sealed class NegationNormalForm : Concept.IReading<(Nnf Asserted, Nnf Denied)>
    {
        public (Nnf Asserted, Nnf Denied) AtomicConcept(string name) => (new NnfAtom(name, true), new NnfAtom(name, false));

        public (Nnf Asserted, Nnf Denied) TopConcept() => (new NnfTop(), new NnfBottom());

        public (Nnf Asserted, Nnf Denied) BottomConcept() => (new NnfBottom(), new NnfTop());

        public (Nnf Asserted, Nnf Denied) NotConcept((Nnf Asserted, Nnf Denied) inner) => (inner.Denied, inner.Asserted);

        public (Nnf Asserted, Nnf Denied) AndConcept((Nnf Asserted, Nnf Denied) left, (Nnf Asserted, Nnf Denied) right) =>
            (new NnfAnd(left.Asserted, right.Asserted), new NnfOr(left.Denied, right.Denied));

        public (Nnf Asserted, Nnf Denied) OrConcept((Nnf Asserted, Nnf Denied) left, (Nnf Asserted, Nnf Denied) right) =>
            (new NnfOr(left.Asserted, right.Asserted), new NnfAnd(left.Denied, right.Denied));

        public (Nnf Asserted, Nnf Denied) ExistsConcept(string role, (Nnf Asserted, Nnf Denied) filler) =>
            (new NnfExists(role, filler.Asserted), new NnfForall(role, filler.Denied));

        public (Nnf Asserted, Nnf Denied) ForallConcept(string role, (Nnf Asserted, Nnf Denied) filler) =>
            (new NnfForall(role, filler.Asserted), new NnfExists(role, filler.Denied));
    }

    private static bool Satisfiable(HashSet<Nnf> constraints)
    {
        while (true)
        {
            if (constraints.Any(item => item is NnfBottom))
            {
                return false;
            }

            var positives = constraints.OfType<NnfAtom>().Where(atom => atom.Positive).Select(atom => atom.Name).ToHashSet();
            var negatives = constraints.OfType<NnfAtom>().Where(atom => !atom.Positive).Select(atom => atom.Name).ToHashSet();
            if (positives.Overlaps(negatives))
            {
                return false;
            }

            var conjunction = constraints.OfType<NnfAnd>().FirstOrDefault();
            if (conjunction is null)
            {
                break;
            }

            constraints.Remove(conjunction);
            constraints.Add(conjunction.Left);
            constraints.Add(conjunction.Right);
        }

        var disjunction = constraints.OfType<NnfOr>().FirstOrDefault();
        if (disjunction is not null)
        {
            var left = new HashSet<Nnf>(constraints);
            left.Remove(disjunction);
            left.Add(disjunction.Left);
            if (Satisfiable(left))
            {
                return true;
            }

            var right = new HashSet<Nnf>(constraints);
            right.Remove(disjunction);
            right.Add(disjunction.Right);
            return Satisfiable(right);
        }

        var existential = constraints.OfType<NnfExists>().FirstOrDefault();
        if (existential is not null)
        {
            var successor = new HashSet<Nnf> { existential.Filler };
            foreach (var universal in constraints.OfType<NnfForall>().Where(item => item.Role == existential.Role))
            {
                successor.Add(universal.Filler);
            }

            if (!Satisfiable(successor))
            {
                return false;
            }

            constraints.Remove(existential);
            return Satisfiable(constraints);
        }

        return true;
    }
}
