using System.Reflection;
using System.Runtime.CompilerServices;

using DSAExperimentation.Benchmarks;
using DSAExperimentation.DataStructures;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// What the library itself declares (ARCHITECTURE 21.4, Declared evidence): the interfaces its types
// implement, the constraints its generic types and algorithms put on their parameters, and the
// structures its witnesses declare they represent (RepresentsAttribute). A row's
// ends are type full names, so a rename is a changed row rather than a stale one; a generic interface
// or constraint is named by its generic type definition, since a closed form's identity carries its
// arguments and would change with them.
internal static class DeclaredRelationships
{
    internal const string InterfaceSource = "declaration: implemented interface";

    internal const string ConstraintSource = "declaration: generic constraint";

    // A represents row's source is this prefix and then the declaration's interpretation, verbatim.
    internal const string RepresentsSourcePrefix = "declaration: represents attribute, ";

    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    internal static IEnumerable<IndexRow> OfLibrary(Assembly library)
    {
        foreach (var type in LibraryTypesIn(library))
        {
            var from = TypeIdentity.Of(type);

            foreach (var implemented in ImplementedLibraryInterfacesOf(type))
            {
                yield return new IndexRow(
                    new IndexEnds(from, TypeIdentity.Of(implemented)), RelationshipKind.Implements, EvidenceClass.Declared, InterfaceSource);
            }

            foreach (var constraint in LibraryConstraintsOf(type))
            {
                yield return new IndexRow(
                    new IndexEnds(from, TypeIdentity.Of(constraint)), RelationshipKind.Requires, EvidenceClass.Declared, ConstraintSource);
            }

            foreach (var representation in RepresentationsOf(type))
            {
                yield return representation;
            }
        }
    }

    // A witness's RepresentsAttribute declarations: one row each, from the witness to the structure it
    // presents, the interpretation kept verbatim in the source so two witnesses of one structure stay
    // apart. A declaration is refused rather than indexed when it names no interpretation, names a
    // structure outside the library, or repeats one the witness already made - the sorted row set would
    // otherwise merge a repeat silently. A row states the claim, not its correctness.
    internal static IEnumerable<IndexRow> RepresentationsOf(Type witness)
    {
        var from = TypeIdentity.Of(witness);
        var declared = new HashSet<(Type Structure, string Interpretation)>();

        foreach (var declaration in witness.GetCustomAttributes<RepresentsAttribute>(inherit: false))
        {
            var structure = DefinitionOf(declaration.Structure);

            if (string.IsNullOrWhiteSpace(declaration.Interpretation))
            {
                throw new InvalidOperationException($"{from} declares that it represents {structure} without naming the interpretation.");
            }

            if (!LibraryTiers.IsLibraryType(structure))
            {
                throw new InvalidOperationException($"{from} declares that it represents {structure}, which is not a library type.");
            }

            if (!declared.Add((structure, declaration.Interpretation)))
            {
                throw new InvalidOperationException(
                    $"{from} declares twice that it represents {structure} as its {declaration.Interpretation}.");
            }

            yield return new IndexRow(
                new IndexEnds(from, TypeIdentity.Of(structure)),
                RelationshipKind.Represents,
                EvidenceClass.Declared,
                RepresentsSourcePrefix + declaration.Interpretation);
        }
    }

    // The library's own named types: compiler-generated closures, anonymous shapes and generic
    // parameters are not concepts a page can show.
    private static IEnumerable<Type> LibraryTypesIn(Assembly library) =>
        library.GetTypes()
            .Where(type => type.FullName is not null
                && !type.IsGenericParameter
                && !type.IsDefined(typeof(CompilerGeneratedAttribute))
                && !type.Name.Contains('<'))
            .Where(LibraryTiers.IsLibraryType);

    // Interfaces the library itself declares; IComparable and IEnumerable are the BCL's, not the
    // index's, and naming them would bury the relationships that join the repository's own types.
    private static IEnumerable<Type> ImplementedLibraryInterfacesOf(Type type) =>
        type.GetInterfaces()
            .Select(DefinitionOf)
            .Where(LibraryTiers.IsLibraryType)
            .Distinct();

    private static IEnumerable<Type> LibraryConstraintsOf(Type type)
    {
        var constraints = new List<Type>();

        if (type.IsGenericTypeDefinition)
        {
            constraints.AddRange(ConstraintsOf(type.GetGenericArguments()));
        }

        foreach (var method in type.GetMethods(Declared).Where(method => method.IsGenericMethodDefinition))
        {
            constraints.AddRange(ConstraintsOf(method.GetGenericArguments()));
        }

        return constraints
            .Select(DefinitionOf)
            .Where(LibraryTiers.IsLibraryType)
            .Distinct();
    }

    private static IEnumerable<Type> ConstraintsOf(IEnumerable<Type> parameters) =>
        parameters.SelectMany(parameter => parameter.GetGenericParameterConstraints());

    private static Type DefinitionOf(Type type) => type.IsGenericType ? type.GetGenericTypeDefinition() : type;
}
