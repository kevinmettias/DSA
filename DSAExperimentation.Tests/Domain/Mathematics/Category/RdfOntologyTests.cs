using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class RdfOntologyTests
{
    [Fact]
    public void RdfOntology_ClosesSubclassTypesTransitiveSymmetricAndInverseRules()
    {
        var ontology = new RdfOntology();
        ontology.Add("Dog", RdfOntology.SubClassOf, "Animal");
        ontology.Add("Animal", RdfOntology.SubClassOf, "Thing");
        ontology.Add("Fido", RdfOntology.Type, "Dog");
        ontology.Add("knows", RdfOntology.Type, RdfOntology.SymmetricProperty);
        ontology.Add("parentOf", RdfOntology.Type, RdfOntology.TransitiveProperty);
        ontology.Add("parentOf", RdfOntology.InverseOf, "childOf");
        ontology.Add("hasOwner", RdfOntology.Domain, "Thing");
        ontology.Add("hasOwner", RdfOntology.Range, "Person");
        ontology.Add("alice", "parentOf", "bob");
        ontology.Add("bob", "parentOf", "carol");
        ontology.Add("alice", "knows", "carol");
        ontology.Add("fido", "hasOwner", "alice");

        Assert.True(ontology.Entails("Fido", RdfOntology.Type, "Animal"));
        Assert.True(ontology.Entails("Fido", RdfOntology.Type, "Thing"));
        Assert.True(ontology.Entails("alice", "parentOf", "carol"));
        Assert.True(ontology.Entails("bob", "childOf", "alice"));
        Assert.True(ontology.Entails("carol", "knows", "alice"));
        Assert.True(ontology.Entails("fido", RdfOntology.Type, "Thing"));
        Assert.True(ontology.Entails("alice", RdfOntology.Type, "Person"));
        Assert.True(ontology.IsConsistent());
    }

    [Fact]
    public void RdfOntology_DetectsDisjointClassViolation()
    {
        var ontology = new RdfOntology();
        ontology.Add("Animal", RdfOntology.DisjointWith, "Machine");
        ontology.Add("Dog", RdfOntology.SubClassOf, "Animal");
        ontology.Add("fido", RdfOntology.Type, "Dog");
        Assert.True(ontology.IsConsistent());

        ontology.Add("fido", RdfOntology.Type, "Machine");
        Assert.False(ontology.IsConsistent());
    }

    // owl:inverseOf relates the two properties in both directions.
    [Fact]
    public void RdfOntology_ReadsAnInverseFromEitherSide()
    {
        var ontology = new RdfOntology();
        ontology.Add("parentOf", RdfOntology.InverseOf, "childOf");
        ontology.Add("bob", "childOf", "alice");

        Assert.True(ontology.Entails("alice", "parentOf", "bob"));
        Assert.False(ontology.Entails("bob", "parentOf", "alice"));
    }

    // Rule rdfs5 of RDF Schema: subproperties are transitive, whether or not a triple uses them.
    [Fact]
    public void RdfOntology_ClosesSubpropertiesTransitively()
    {
        var ontology = new RdfOntology();
        ontology.Add("motherOf", RdfOntology.SubPropertyOf, "parentOf");
        ontology.Add("parentOf", RdfOntology.SubPropertyOf, "ancestorOf");

        Assert.True(ontology.Entails("motherOf", RdfOntology.SubPropertyOf, "ancestorOf"));
        Assert.False(ontology.Entails("ancestorOf", RdfOntology.SubPropertyOf, "motherOf"));
    }
}
