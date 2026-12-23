namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Formal concept analysis over a finite binary context.</summary>
public sealed class FormalContext
{
    private readonly int[] _objectAttributes;
    private readonly int _attributeCount;
    private readonly int _allAttributes;

    /// <summary>Creates a context from per-object attribute bitmasks.</summary>
    /// <param name="objectCount">The number of objects.</param>
    /// <param name="attributeCount">The number of attributes.</param>
    /// <param name="objectAttributeMasks">One attribute bitmask per object.</param>
    public FormalContext(int objectCount, int attributeCount, IReadOnlyList<int> objectAttributeMasks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(objectCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attributeCount);
        if (objectCount > 20 || attributeCount > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(objectCount), "The finite witness supports at most 20 objects and attributes.");
        }

        ArgumentNullException.ThrowIfNull(objectAttributeMasks);
        if (objectAttributeMasks.Count != objectCount)
        {
            throw new ArgumentException("One mask is needed per object.", nameof(objectAttributeMasks));
        }

        _attributeCount = attributeCount;
        _allAttributes = (1 << attributeCount) - 1;
        _objectAttributes = [.. objectAttributeMasks];
    }

    /// <summary>The number of objects in the context.</summary>
    public int ObjectCount => _objectAttributes.Length;

    /// <summary>The number of attributes in the context.</summary>
    public int AttributeCount => _attributeCount;

    /// <summary>Derives the attributes common to every object in the given extent.</summary>
    /// <param name="objectMask">A bitmask of objects.</param>
    /// <returns>The common-attribute bitmask.</returns>
    public int DerivedAttributes(int objectMask)
    {
        var result = _allAttributes;
        var any = false;
        for (var obj = 0; obj < _objectAttributes.Length; obj++)
        {
            if ((objectMask & (1 << obj)) != 0)
            {
                result &= _objectAttributes[obj];
                any = true;
            }
        }

        return any ? result : _allAttributes;
    }

    /// <summary>Derives the objects having every attribute in the given intent.</summary>
    /// <param name="attributeMask">A bitmask of attributes.</param>
    /// <returns>The object bitmask.</returns>
    public int DerivedObjects(int attributeMask)
    {
        var result = 0;
        for (var obj = 0; obj < _objectAttributes.Length; obj++)
        {
            if ((_objectAttributes[obj] & attributeMask) == attributeMask)
            {
                result |= 1 << obj;
            }
        }

        return result;
    }

    /// <summary>Applies the Galois closure to an object set.</summary>
    /// <param name="objectMask">The object bitmask.</param>
    /// <returns>The closed object bitmask.</returns>
    public int Close(int objectMask) => DerivedObjects(DerivedAttributes(objectMask));

    /// <summary>Enumerates all formal concepts as (extent, intent) bitmask pairs.</summary>
    /// <returns>The formal concepts.</returns>
    public IReadOnlyList<(int Extent, int Intent)> Concepts()
    {
        var seen = new HashSet<(int, int)>();
        var concepts = new List<(int Extent, int Intent)>();
        for (var attributeMask = 0; attributeMask <= _allAttributes; attributeMask++)
        {
            var extent = DerivedObjects(attributeMask);
            var intent = DerivedAttributes(extent);
            if (seen.Add((extent, intent)))
            {
                concepts.Add((extent, intent));
            }
        }

        return concepts;
    }
}

/// <summary>Finite mereology: strict part-of relations, overlap and atoms.</summary>
public static class Mereology
{
    /// <summary>Checks that a proper-part relation is irreflexive and transitive.</summary>
    /// <param name="properPart">The square proper-part matrix.</param>
    /// <returns>True when the relation is a strict partial order.</returns>
    public static bool IsStrictPartialOrder(bool[][] properPart)
    {
        ArgumentNullException.ThrowIfNull(properPart);
        var count = properPart.Length;
        if (count == 0 || properPart.Any(row => row.Length != count))
        {
            throw new ArgumentException("The part-of matrix must be nonempty and square.", nameof(properPart));
        }

        for (var first = 0; first < count; first++)
        {
            if (properPart[first][first])
            {
                return false;
            }

            for (var second = 0; second < count; second++)
            {
                if (!properPart[first][second])
                {
                    continue;
                }

                for (var third = 0; third < count; third++)
                {
                    if (properPart[second][third] && !properPart[first][third])
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Checks whether two objects share a common part.</summary>
    /// <param name="first">The first object.</param>
    /// <param name="second">The second object.</param>
    /// <param name="properPart">The proper-part matrix.</param>
    /// <returns>True when some object is (improperly) part of both.</returns>
    public static bool Overlaps(int first, int second, bool[][] properPart)
    {
        ArgumentNullException.ThrowIfNull(properPart);
        var count = properPart.Length;
        if (first < 0 || first >= count || second < 0 || second >= count)
        {
            throw new ArgumentOutOfRangeException(nameof(first));
        }

        for (var part = 0; part < count; part++)
        {
            var partOfFirst = part == first || properPart[part][first];
            var partOfSecond = part == second || properPart[part][second];
            if (partOfFirst && partOfSecond)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks whether an object has no proper part.</summary>
    /// <param name="candidate">The candidate atom.</param>
    /// <param name="properPart">The proper-part matrix.</param>
    /// <returns>True when no other object is a proper part of candidate.</returns>
    public static bool IsAtom(int candidate, bool[][] properPart)
    {
        ArgumentNullException.ThrowIfNull(properPart);
        if (candidate < 0 || candidate >= properPart.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(candidate));
        }

        for (var other = 0; other < properPart.Length; other++)
        {
            if (properPart[other][candidate])
            {
                return false;
            }
        }

        return true;
    }
}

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
