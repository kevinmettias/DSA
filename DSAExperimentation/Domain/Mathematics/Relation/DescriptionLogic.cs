namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Abstract concept expressions for description logic.</summary>
public abstract record Concept;

/// <summary>An atomic concept name.</summary>
/// <param name="Name">The concept name.</param>
public sealed record AtomicConcept(string Name) : Concept;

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
public sealed record ExistsConcept(string Role, Concept Filler) : Concept;

/// <summary>Universal role restriction ∀Role.Filler.</summary>
/// <param name="Role">The role name.</param>
/// <param name="Filler">The filler concept.</param>
public sealed record ForallConcept(string Role, Concept Filler) : Concept;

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
        return Satisfiable([ToNnf(concept, negated: false)]);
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

    private static Nnf ToNnf(Concept concept, bool negated)
    {
        return concept switch
        {
            TopConcept => negated ? new NnfBottom() : new NnfTop(),
            BottomConcept => negated ? new NnfTop() : new NnfBottom(),
            AtomicConcept atom => new NnfAtom(atom.Name, !negated),
            NotConcept negation => ToNnf(negation.Inner, !negated),
            AndConcept conjunction when !negated => new NnfAnd(ToNnf(conjunction.Left, false), ToNnf(conjunction.Right, false)),
            AndConcept conjunction => new NnfOr(ToNnf(conjunction.Left, true), ToNnf(conjunction.Right, true)),
            OrConcept disjunction when !negated => new NnfOr(ToNnf(disjunction.Left, false), ToNnf(disjunction.Right, false)),
            OrConcept disjunction => new NnfAnd(ToNnf(disjunction.Left, true), ToNnf(disjunction.Right, true)),
            ExistsConcept exists when !negated => new NnfExists(exists.Role, ToNnf(exists.Filler, false)),
            ExistsConcept exists => new NnfForall(exists.Role, ToNnf(exists.Filler, true)),
            ForallConcept forall when !negated => new NnfForall(forall.Role, ToNnf(forall.Filler, false)),
            ForallConcept forall => new NnfExists(forall.Role, ToNnf(forall.Filler, true)),
            _ => throw new NotSupportedException("Unknown concept expression."),
        };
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
