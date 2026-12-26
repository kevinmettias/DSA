namespace DSAExperimentation.Relations.Structures;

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
        int known;

        do
        {
            known = closure.Count;
            closure.UnionWith([.. InOneStepFrom([.. closure])]);
        }
        while (closure.Count > known);

        return closure;
    }

    private static IEnumerable<(string Subject, string Predicate, string Object)> InOneStepFrom(
        IReadOnlyList<(string Subject, string Predicate, string Object)> known)
    {
        var bySubject = known.ToLookup(triple => (triple.Subject, triple.Predicate), triple => triple.Object);
        var inverses = known.Where(triple => triple.Predicate == InverseOf)
            .SelectMany(triple => new[] { (Of: triple.Subject, Is: triple.Object), (Of: triple.Object, Is: triple.Subject) })
            .ToLookup(pair => pair.Of, pair => pair.Is);

        return known.SelectMany(triple => triple.Predicate switch
        {
            // What is under a class or a property is under whatever that one is under, and so is what belongs to it.
            SubClassOf or SubPropertyOf => bySubject[(triple.Object, triple.Predicate)].Select(above => (triple.Subject, triple.Predicate, above)),
            Type => bySubject[(triple.Object, SubClassOf)].Select(above => (triple.Subject, Type, above)),
            Domain or Range or InverseOf => [],
            _ => FromAnAssertion(triple),
        }).Concat(Chained());

        IEnumerable<(string Subject, string Predicate, string Object)> FromAnAssertion((string Subject, string Predicate, string Object) told) =>
        [
            .. bySubject[(told.Predicate, SubPropertyOf)].Select(above => (told.Subject, above, told.Object)),
            .. bySubject[(told.Predicate, Domain)].Select(domain => (told.Subject, Type, domain)),
            .. bySubject[(told.Predicate, Range)].Select(range => (told.Object, Type, range)),

            // Being inverse is symmetric, so the declaration was read from both sides.
            .. inverses[told.Predicate].Select(inverse => (told.Object, inverse, told.Subject)),
            .. bySubject[(told.Predicate, Type)].Where(kind => kind == SymmetricProperty).Select(_ => (told.Object, told.Predicate, told.Subject)),
        ];

        IEnumerable<(string Subject, string Predicate, string Object)> Chained() =>
            known.Where(triple => bySubject[(triple.Predicate, Type)].Contains(TransitiveProperty))
                .SelectMany(triple => bySubject[(triple.Object, triple.Predicate)].Select(end => (triple.Subject, triple.Predicate, end)));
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
