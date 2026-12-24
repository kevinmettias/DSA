namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A finite RDFS/OWL-Lite triple store with closure-based entailment.</summary>
public sealed class RdfOntology
{
    /// <summary>RDFS subclass predicate.</summary>
    public const string SubClassOf = "rdfs:subClassOf";

    /// <summary>RDF type predicate.</summary>
    public const string Type = "rdf:type";

    /// <summary>RDFS subproperty predicate.</summary>
    public const string SubPropertyOf = "rdfs:subPropertyOf";

    /// <summary>RDFS domain predicate.</summary>
    public const string Domain = "rdfs:domain";

    /// <summary>RDFS range predicate.</summary>
    public const string Range = "rdfs:range";

    /// <summary>OWL transitive-property marker.</summary>
    public const string TransitiveProperty = "owl:TransitiveProperty";

    /// <summary>OWL symmetric-property marker.</summary>
    public const string SymmetricProperty = "owl:SymmetricProperty";

    /// <summary>OWL inverse-property predicate.</summary>
    public const string InverseOf = "owl:inverseOf";

    /// <summary>OWL class disjointness predicate.</summary>
    public const string DisjointWith = "owl:disjointWith";

    private readonly HashSet<(string Subject, string Predicate, string Object)> _triples = [];

    /// <summary>Adds one RDF triple.</summary>
    /// <param name="subject">The subject node.</param>
    /// <param name="predicate">The predicate or relation.</param>
    /// <param name="obj">The object node.</param>
    public void Add(string subject, string predicate, string obj)
    {
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(predicate) || string.IsNullOrWhiteSpace(obj))
        {
            throw new ArgumentException("Triple nodes must be nonempty.");
        }

        _triples.Add((subject, predicate, obj));
    }

    /// <summary>Computes the finite RDFS/OWL-Lite closure of all triples.</summary>
    /// <returns>The entailed triples.</returns>
    public IReadOnlySet<(string Subject, string Predicate, string Object)> Closure()
    {
        var closure = new HashSet<(string Subject, string Predicate, string Object)>(_triples);
        var changed = true;
        while (changed)
        {
            changed = false;
            var snapshot = closure.ToList();

            // Subclass and subproperty transitivity.
            foreach (var first in snapshot.Where(t => t.Predicate is SubClassOf or SubPropertyOf))
            {
                foreach (var second in snapshot.Where(t => t.Predicate == first.Predicate && t.Subject == first.Object))
                {
                    changed |= closure.Add((first.Subject, first.Predicate, second.Object));
                }
            }

            // Type propagation through subclass hierarchy.
            foreach (var typeAssertion in snapshot.Where(t => t.Predicate == Type))
            {
                foreach (var subclass in snapshot.Where(t => t.Predicate == SubClassOf && t.Subject == typeAssertion.Object))
                {
                    changed |= closure.Add((typeAssertion.Subject, Type, subclass.Object));
                }
            }

            // Subproperty propagation, domain, range.
            foreach (var assertion in snapshot.Where(t => t.Predicate is not (Type or SubClassOf or SubPropertyOf or Domain or Range or InverseOf)))
            {
                foreach (var subproperty in snapshot.Where(t => t.Predicate == SubPropertyOf && t.Subject == assertion.Predicate))
                {
                    changed |= closure.Add((assertion.Subject, subproperty.Object, assertion.Object));
                }

                foreach (var domain in snapshot.Where(t => t.Predicate == Domain && t.Subject == assertion.Predicate))
                {
                    changed |= closure.Add((assertion.Subject, Type, domain.Object));
                }

                foreach (var range in snapshot.Where(t => t.Predicate == Range && t.Subject == assertion.Predicate))
                {
                    changed |= closure.Add((assertion.Object, Type, range.Object));
                }

                // Being inverse is symmetric, so the declaration is read from both sides.
                foreach (var inverse in snapshot.Where(t => t.Predicate == InverseOf))
                {
                    if (inverse.Subject == assertion.Predicate)
                    {
                        changed |= closure.Add((assertion.Object, inverse.Object, assertion.Subject));
                    }

                    if (inverse.Object == assertion.Predicate)
                    {
                        changed |= closure.Add((assertion.Object, inverse.Subject, assertion.Subject));
                    }
                }

                if (snapshot.Contains((assertion.Predicate, Type, SymmetricProperty)))
                {
                    changed |= closure.Add((assertion.Object, assertion.Predicate, assertion.Subject));
                }
            }

            // Transitive properties.
            foreach (var transitive in snapshot.Where(t => t.Predicate == Type && t.Object == TransitiveProperty))
            {
                var property = transitive.Subject;
                foreach (var left in snapshot.Where(t => t.Predicate == property))
                {
                    foreach (var right in snapshot.Where(t => t.Predicate == property && t.Subject == left.Object))
                    {
                        changed |= closure.Add((left.Subject, property, right.Object));
                    }
                }
            }
        }

        return closure;
    }

    /// <summary>Checks whether a triple is entailed by the finite ontology.</summary>
    /// <param name="subject">The subject node.</param>
    /// <param name="predicate">The predicate.</param>
    /// <param name="obj">The object node.</param>
    /// <returns>True when the closure contains the triple.</returns>
    public bool Entails(string subject, string predicate, string obj) =>
        Closure().Contains((subject, predicate, obj));

    /// <summary>Checks that no individual or class belongs to two disjoint classes.</summary>
    /// <returns>True when the finite closure is consistent with disjointness axioms.</returns>
    public bool IsConsistent()
    {
        var closure = Closure();
        var disjointPairs = new HashSet<(string First, string Second)>();
        foreach (var (first, second) in closure
            .Where(triple => triple.Predicate == DisjointWith)
            .Select(triple => (triple.Subject, triple.Object)))
        {
            disjointPairs.Add((first, second));
            disjointPairs.Add((second, first));
        }

        foreach (var (subject, _, type) in closure.Where(triple => triple.Predicate == Type))
        {
            foreach (var (_, _, otherType) in closure.Where(triple =>
                triple.Predicate == Type && triple.Subject == subject))
            {
                if (disjointPairs.Contains((type, otherType)))
                {
                    return false;
                }
            }
        }

        foreach (var classNode in closure.Where(triple => triple.Predicate == SubClassOf))
        {
            foreach (var superClass in closure.Where(triple =>
                triple.Predicate == SubClassOf && triple.Subject == classNode.Subject))
            {
                foreach (var otherSuper in closure.Where(triple =>
                    triple.Predicate == SubClassOf && triple.Subject == classNode.Subject))
                {
                    if (disjointPairs.Contains((superClass.Object, otherSuper.Object)))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
}
